using JoyMap.Windows;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Keeps the most recent unfiltered analog axis values of all controllers in memory.
    /// </summary>
    public class RawInputRecorder
    {
        public static TimeSpan Interval { get; } = TimeSpan.FromMilliseconds(10);
        public static TimeSpan Retention { get; } = TimeSpan.FromHours(1);

        private DateTime StartTime { get; } = DateTime.Now;
        private long StartTimestamp { get; } = Stopwatch.GetTimestamp();
        private ConcurrentDictionary<Guid, RawInputRecording> Recordings { get; } = [];

        /// <summary>
        /// Whether new input is recorded. Input recorded before disabling is kept.
        /// </summary>
        public bool Enabled
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                // By default, Windows wakes the polling threads only about every 16 ms.
                TimerResolution.SetHigh(value);
            }
        }

        public bool HasData => !Recordings.IsEmpty;

        internal void Record(Guid instanceId, string controllerName, InputState raw)
        {
            if (!Enabled)
                return;
            Recordings
                .GetOrAdd(instanceId, _ => new RawInputRecording(controllerName, Interval, Retention))
                .Add(Stopwatch.GetElapsedTime(StartTimestamp), raw);
        }

        /// <summary>
        /// Gets what is currently recorded of all controllers that had any axis moved.
        /// </summary>
        internal IReadOnlyList<RawInputSnapshot> GetSnapshots()
        {
            return [.. Recordings.Values
                .Select(x => x.GetSnapshot(StartTime))
                .Where(x => x.Axes.Count > 0)
                .OrderBy(x => x.ControllerName)];
        }
    }
}
