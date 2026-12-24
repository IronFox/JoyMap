namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Removes short spikes from the state stream of one physical controller.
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
            private float? LastGood { get; set; }
            private int JumpDirection { get; set; }
            private TimeSpan JumpStart { get; set; }

            public float Apply(float value, TimeSpan now)
            {
                if (LastGood is not float lastGood || Math.Abs(value - lastGood) < jumpThreshold)
                    return Accept(value);

                // A jump to the other side is a new spike, not a continuation of the current one.
                int direction = Math.Sign(value - lastGood);
                if (direction != JumpDirection)
                {
                    JumpDirection = direction;
                    JumpStart = now;
                }
                return now - JumpStart >= maxSpikeDuration ? Accept(value) : lastGood;
            }

            private float Accept(float value)
            {
                LastGood = value;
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

            public float Apply(float value, TimeSpan now)
            {
                Samples.Enqueue((now, value));
                while (now - Samples.Peek().Time > Window)
                    Samples.Dequeue();

                Sorted.Clear();
                foreach (var sample in Samples)
                    Sorted.Add(sample.Value);
                Sorted.Sort();
                return Sorted[Sorted.Count / 2];
            }
        }
    }
}
