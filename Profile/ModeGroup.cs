using JoyMap.ControllerTracking;
using JoyMap.Profile.Processing;
using JoyMap.Util;

namespace JoyMap.Profile
{
    public record ModeEntry(
        string Id,
        string Name,
        string TriggerCombiner,
        IReadOnlyList<Trigger> Triggers
        ) : IJsonCompatible;

    public record ModeGroup(
        string Id,
        string Name,
        string DefaultModeId,
        IReadOnlyList<ModeEntry> Modes
        ) : IJsonCompatible;

    public record ModeEntryInstance(
        ModeEntry Entry,
        IReadOnlyList<TriggerInstance> TriggerInstances,
        Func<bool> IsTriggered
        )
    {
        public bool WasTriggered { get; set; }
        public string Id => Entry.Id;

        internal static ModeEntryInstance Load(InputMonitor monitor, ModeEntry entry, IReadOnlyDictionary<string, Func<bool>>? globalResolvers = null)
        {
            var triggerInstances = entry.Triggers
                .Select(t => TriggerInstance.Load(monitor, t))
                .ToList();
            var combiner = EventProcessor.BuildTriggerCombiner(entry.TriggerCombiner, triggerInstances, globalResolvers)
                ?? (() => false);
            return new ModeEntryInstance(entry, triggerInstances, combiner);
        }
    }

    /// <summary>
    /// Mutable runtime state of a mode group (the currently active mode).
    /// Shared between all <see cref="ModeGroupInstance"/> objects that represent the same group
    /// (e.g. before and after an edit), so that resolvers captured by events, global statuses
    /// and axis bindings keep observing the live mode after the group is edited.
    /// </summary>
    public sealed class ModeGroupState
    {
        public ModeGroupState(string activeModeId)
        {
            ActiveModeId = activeModeId;
        }

        public string ActiveModeId { get; set; }

        public bool IsModeActive(string entryId) => ActiveModeId == entryId;
    }

    public class ModeGroupInstance
    {
        public ModeGroup Group { get; }
        public IReadOnlyList<ModeEntryInstance> EntryInstances { get; }
        public ModeGroupState State { get; }
        private string ActiveModeId
        {
            get => State.ActiveModeId;
            set => State.ActiveModeId = value;
        }

        public string Id => Group.Id;

        public string ActiveModeName =>
            EntryInstances.FirstOrDefault(e => e.Id == ActiveModeId)?.Entry.Name
            ?? ActiveModeId;

        /// <param name="sharedState">
        /// State of the instance this one replaces (e.g. when editing a group).
        /// Reusing it keeps existing resolvers bound to the live mode.
        /// </param>
        public ModeGroupInstance(ModeGroup group, IReadOnlyList<ModeEntryInstance> entryInstances, ModeGroupState? sharedState = null)
        {
            Group = group;
            EntryInstances = entryInstances;
            // Note: does not validate a shared state here, since the edit form builds preview
            // instances while the dialog is open. EditModeGroupAction validates on apply.
            State = sharedState ?? new ModeGroupState(group.DefaultModeId);
        }

        /// <summary>
        /// Falls back to the default mode if the active mode is not part of this instance's entries.
        /// </summary>
        public void EnsureValidActiveMode()
        {
            var current = ActiveModeId;
            if (!EntryInstances.Any(e => e.Id == current))
                ActiveModeId = Group.DefaultModeId;
        }

        public bool IsModeActive(string entryId) => State.IsModeActive(entryId);

        public void Update()
        {
            foreach (var entry in EntryInstances)
            {
                var current = entry.IsTriggered();
                if (current && !entry.WasTriggered)
                    ActiveModeId = entry.Id;
                entry.WasTriggered = current;
            }
        }

        public IReadOnlyDictionary<string, Func<bool>> BuildResolvers()
        {
            var state = State;
            return EntryInstances.ToDictionary(
                e => e.Id,
                e =>
                {
                    var id = e.Id;
                    return (Func<bool>)(() => state.IsModeActive(id));
                });
        }

        internal static ModeGroupInstance Load(InputMonitor monitor, ModeGroup group, IReadOnlyDictionary<string, Func<bool>>? globalResolvers = null)
        {
            var entryInstances = group.Modes
                .Select(m => ModeEntryInstance.Load(monitor, m, globalResolvers))
                .ToList();
            return new ModeGroupInstance(group, entryInstances);
        }
    }
}
