using JoyMap.Util;

namespace JoyMap.ControllerTracking
{
    public enum SpikeFilterMethod
    {
        /// <summary>
        /// Holds the last good value when an input suddenly jumps, until the jump proves
        /// to be a real movement or has lasted longer than the maximum spike duration.
        /// Ordinary movement is not delayed.
        /// </summary>
        HoldOnJump,

        /// <summary>
        /// Reports the median of the recent past. Also catches spikes that ramp up gradually,
        /// but is slow to notice when a movement starts or changes speed.
        /// </summary>
        Median
    }

    /// <summary>
    /// Settings of the optional <see cref="SpikeFilter"/>. Immutable, so that the polling threads
    /// can pick up a replaced instance at any time.
    /// </summary>
    public record SpikeFilterSettings : IJsonCompatible
    {
        public const float MinJumpThreshold = 0.01f;
        public const float MaxJumpThreshold = 2f;
        public const int MinSpikeDurationMs = 10;
        public const int MaxSpikeDurationMs = 1000;

        public bool Enabled { get; init; }

        public SpikeFilterMethod Method { get; init; } = SpikeFilterMethod.HoldOnJump;

        /// <summary>
        /// Smallest axis change treated as a jump by <see cref="SpikeFilterMethod.HoldOnJump"/>.
        /// 1 is the distance from center to full deflection.
        /// </summary>
        public float JumpThreshold
        {
            get;
            init => field = Math.Clamp(value, MinJumpThreshold, MaxJumpThreshold);
        } = 0.15f;

        /// <summary>
        /// Spikes shorter than this are removed.
        /// </summary>
        public int SpikeDurationMs
        {
            get;
            init => field = Math.Clamp(value, MinSpikeDurationMs, MaxSpikeDurationMs);
        } = 100;

        /// <summary>
        /// Also filter buttons and POV hats. Presses shorter than the spike duration are then lost.
        /// </summary>
        public bool IncludeButtons { get; init; }
    }
}
