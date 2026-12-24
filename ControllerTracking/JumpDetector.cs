namespace JoyMap.ControllerTracking
{
    internal enum JumpState
    {
        /// <summary>The value continues the previous good values.</summary>
        None,

        /// <summary>The value has jumped, and it is not yet known whether this is a spike.</summary>
        Pending,

        /// <summary>The value has jumped, and turned out to be a real movement.</summary>
        Confirmed
    }

    /// <summary>
    /// Decides whether sudden jumps of an input are spikes or real movements.
    /// </summary>
    /// <param name="jumpThreshold">Smallest change that is a jump</param>
    /// <param name="maxSpikeDuration">Jumps that last this long are real movements</param>
    internal class JumpDetector(float jumpThreshold, TimeSpan maxSpikeDuration)
    {
        /// <summary>
        /// A spike jumps and then stays or returns. This many further steps in the direction
        /// of the jump, at a steady pace, show that the input is really moving.
        /// </summary>
        private const int StepsToConfirmMotion = 3;

        /// <summary>
        /// Smallest step that counts as motion rather than noise.
        /// </summary>
        private float MinStep { get; } = jumpThreshold / 10;

        private bool HasLastGood { get; set; }

        /// <summary>
        /// Last value that was not part of a pending jump.
        /// </summary>
        public float LastGood { get; private set; }
        public TimeSpan LastGoodTime { get; private set; }

        private int JumpDirection { get; set; }
        private TimeSpan JumpStart { get; set; }
        private float LastStepValue { get; set; }
        private float LastStep { get; set; }
        private int StepCount { get; set; }

        /// <summary>
        /// Processes the next value.
        /// </summary>
        /// <param name="value">New value</param>
        /// <param name="now">Time of the value</param>
        /// <param name="spike">Spike that has ended with this value, if any</param>
        public JumpState Add(float value, TimeSpan now, out Spike? spike)
        {
            spike = null;
            if (!HasLastGood || Math.Abs(value - LastGood) < jumpThreshold)
            {
                if (JumpDirection != 0)
                    spike = new(JumpStart, now);
                Accept(value, now);
                return JumpState.None;
            }

            // A jump to the other side is a new spike, not a continuation of the current one.
            int direction = Math.Sign(value - LastGood);
            if (direction != JumpDirection)
            {
                if (JumpDirection != 0)
                    spike = new(JumpStart, now);
                JumpDirection = direction;
                JumpStart = now;
                LastStepValue = value;
                LastStep = 0;
                StepCount = 0;
            }
            else
            {
                float step = (value - LastStepValue) * direction;
                if (Math.Abs(step) >= MinStep)
                {
                    bool isSteady = StepCount == 0 || Math.Abs(step - LastStep) < jumpThreshold;
                    StepCount = step <= 0 ? 0 : isSteady ? StepCount + 1 : 1;
                    LastStep = step;
                    LastStepValue = value;
                }
            }

            if (StepCount < StepsToConfirmMotion && now - JumpStart < maxSpikeDuration)
                return JumpState.Pending;
            Accept(value, now);
            return JumpState.Confirmed;
        }

        private void Accept(float value, TimeSpan now)
        {
            HasLastGood = true;
            LastGood = value;
            LastGoodTime = now;
            JumpDirection = 0;
        }
    }
}
