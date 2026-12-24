namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Removes short spikes from the state stream of one physical controller. The delay that this
    /// causes is compensated by continuing the current motion at its current speed.
    /// Not thread-safe: must be used only by the thread polling that controller.
    /// </summary>
    internal class SpikeFilter
    {
        /// <summary>
        /// Buttons and hats have no gradual movement, so any change of theirs is a jump.
        /// </summary>
        private const float DigitalJumpThreshold = 0.01f;

        private SpikeFilterSettings? ActiveSettings { get; set; }
        private Dictionary<InputAxis, ISpikeFilterChannel> Channels { get; } = [];

        /// <summary>
        /// Filters the next state.
        /// </summary>
        /// <param name="raw">State as reported by the controller</param>
        /// <param name="settings">Settings to apply. Passing a different instance restarts the filter</param>
        /// <param name="now">Monotonic time at which <paramref name="raw"/> was read</param>
        public InputState Apply(InputState raw, SpikeFilterSettings settings, TimeSpan now)
        {
            if (!ReferenceEquals(settings, ActiveSettings))
            {
                Channels.Clear();
                ActiveSettings = settings;
            }
            if (!settings.Enabled)
                return raw;

            float Axis(InputAxis which, float value) =>
                Filter(which, value, settings.JumpThreshold, settings, now);
            float Digital(InputAxis which, float value) =>
                Filter(which, value, DigitalJumpThreshold, settings, now);

            var filtered = raw with
            {
                X = Axis(InputAxis.X, raw.X),
                Y = Axis(InputAxis.Y, raw.Y),
                Z = Axis(InputAxis.Z, raw.Z),
                Slider1 = Axis(InputAxis.Slider1, raw.Slider1),
                RotationX = Axis(InputAxis.RotationX, raw.RotationX),
                RotationY = Axis(InputAxis.RotationY, raw.RotationY),
                RotationZ = Axis(InputAxis.RotationZ, raw.RotationZ)
            };
            if (!settings.IncludeButtons)
                return filtered;

            ulong buttons = 0;
            int buttonCount = Math.Min(raw.ButtonCount, 64);
            for (int i = 0; i < buttonCount; i++)
            {
                var which = InputAxis.Button0 + i;
                if (Digital(which, raw.Get(which)) > 0.5f)
                    buttons |= 1UL << i;
            }
            return filtered with
            {
                PovX = Digital(InputAxis.PovX, raw.PovX),
                PovY = Digital(InputAxis.PovY, raw.PovY),
                ButtonsBits = buttons
            };
        }

        private float Filter(InputAxis which, float value, float jumpThreshold, SpikeFilterSettings settings, TimeSpan now)
        {
            if (!Channels.TryGetValue(which, out var channel))
            {
                var duration = TimeSpan.FromMilliseconds(settings.SpikeDurationMs);
                channel = settings.Method switch
                {
                    SpikeFilterMethod.Median => new MedianChannel(duration),
                    _ => new HoldOnJumpChannel(jumpThreshold, duration)
                };
                Channels.Add(which, channel);
            }
            return channel.Apply(value, now);
        }

        private interface ISpikeFilterChannel
        {
            float Apply(float value, TimeSpan now);
        }

        private class HoldOnJumpChannel(float jumpThreshold, TimeSpan maxSpikeDuration) : ISpikeFilterChannel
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

            private Trajectory Accepted { get; } = new(Trajectory.MinWindow);
            private float? LastGood { get; set; }
            private TimeSpan LastGoodTime { get; set; }

            private int JumpDirection { get; set; }
            private TimeSpan JumpStart { get; set; }
            private float LastStepValue { get; set; }
            private float LastStep { get; set; }
            private int StepCount { get; set; }

            public float Apply(float value, TimeSpan now)
            {
                if (LastGood is not float lastGood || Math.Abs(value - lastGood) < jumpThreshold)
                    return Accept(value, now);

                // A jump to the other side is a new spike, not a continuation of the current one.
                int direction = Math.Sign(value - lastGood);
                if (direction != JumpDirection)
                {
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

                if (StepCount >= StepsToConfirmMotion || now - JumpStart >= maxSpikeDuration)
                    return Accept(value, now);
                return Accepted.Extrapolate(lastGood, now - LastGoodTime, value);
            }

            private float Accept(float value, TimeSpan now)
            {
                // The motion before an accepted jump says nothing about the motion after it.
                if (JumpDirection != 0 && Math.Abs(value - LastGood!.Value) >= jumpThreshold)
                    Accepted.Clear();
                Accepted.Add(now, value);
                LastGood = value;
                LastGoodTime = now;
                JumpDirection = 0;
                return value;
            }
        }

        private class MedianChannel(TimeSpan maxSpikeDuration) : ISpikeFilterChannel
        {
            // A spike must fill less than half of the window to not affect the median.
            private TimeSpan Window { get; } = maxSpikeDuration * 2;
            private Queue<(TimeSpan Time, float Value)> Samples { get; } = [];
            private List<float> Sorted { get; } = [];

            // Errors in speed grow with the time they are extrapolated over, so the measurement must grow with it.
            private Trajectory Filtered { get; } = new(
                TimeSpan.FromTicks(Math.Max(Trajectory.MinWindow.Ticks, maxSpikeDuration.Ticks * 3 / 4)));

            public float Apply(float value, TimeSpan now)
            {
                Samples.Enqueue((now, value));
                while (now - Samples.Peek().Time > Window)
                    Samples.Dequeue();

                Sorted.Clear();
                foreach (var sample in Samples)
                    Sorted.Add(sample.Value);
                Sorted.Sort();
                float median = Sorted[Sorted.Count / 2];

                Filtered.Add(now, median);
                // During steady motion, the median is the value from half a window ago.
                return Filtered.Extrapolate(median, maxSpikeDuration, value);
            }
        }

        /// <summary>
        /// Recent spike-free motion of one input.
        /// </summary>
        /// <param name="window">Time over which the speed is measured. Longer is less noisy, but notices changes in speed later</param>
        private class Trajectory(TimeSpan window)
        {
            /// <summary>
            /// Shortest useful window, given that controllers can report less often than they are polled.
            /// </summary>
            public static TimeSpan MinWindow { get; } = TimeSpan.FromMilliseconds(30);

            private Queue<(TimeSpan Time, float Value)> Samples { get; } = [];

            public void Clear() => Samples.Clear();

            public void Add(TimeSpan time, float value)
            {
                Samples.Enqueue((time, value));
                while (time - Samples.Peek().Time > window)
                    Samples.Dequeue();
            }

            /// <summary>
            /// Continues the motion from the given value. The result never passes the raw value,
            /// so a motion that has already stopped or turned around is not continued.
            /// </summary>
            public float Extrapolate(float from, TimeSpan duration, float raw)
            {
                float target = from + GetSpeed() * (float)duration.TotalSeconds;
                return Math.Clamp(target, Math.Min(from, raw), Math.Max(from, raw));
            }

            /// <summary>
            /// Slope of the least-squares line through the samples, in units per second.
            /// </summary>
            private float GetSpeed()
            {
                if (Samples.Count < 2)
                    return 0;
                var origin = Samples.Peek().Time;
                double meanTime = Samples.Average(s => (s.Time - origin).TotalSeconds);
                double meanValue = Samples.Average(s => s.Value);
                double covariance = 0;
                double variance = 0;
                foreach (var (time, value) in Samples)
                {
                    double t = (time - origin).TotalSeconds - meanTime;
                    covariance += t * (value - meanValue);
                    variance += t * t;
                }
                return variance > 0 ? (float)(covariance / variance) : 0;
            }
        }
    }
}
