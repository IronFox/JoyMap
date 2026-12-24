namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Detects values that are far from the median of the values before and after them.
    /// Finds the spikes that <see cref="SpikeFilterMethod.Median"/> removes, but only reports them
    /// after the maximum spike duration, because it has to know the following values.
    /// </summary>
    internal class OutlierDetector(float threshold, TimeSpan maxSpikeDuration)
    {
        /// <summary>
        /// Samples up to the maximum spike duration before and after the next one to check.
        /// </summary>
        private SlidingMedian Window { get; } = new();
        private Queue<(TimeSpan Time, float Value)> Unchecked { get; } = [];
        private TimeSpan? SpikeStart { get; set; }

        /// <summary>
        /// Processes the next value and adds all spikes that are now known to have ended.
        /// </summary>
        public void Add(float value, TimeSpan now, List<Spike> spikes)
        {
            // Everything that the new value is too late to affect
            while (Unchecked.Count > 0 && Unchecked.Peek().Time + maxSpikeDuration < now)
                Check(Unchecked.Dequeue(), spikes);

            Window.Add(now, value);
            Unchecked.Enqueue((now, value));
        }

        private void Check((TimeSpan Time, float Value) sample, List<Spike> spikes)
        {
            Window.RemoveBefore(sample.Time - maxSpikeDuration);

            bool isOutlier = Math.Abs(sample.Value - Window.Median) >= threshold;
            if (isOutlier)
                SpikeStart ??= sample.Time;
            else if (SpikeStart is TimeSpan start)
            {
                spikes.Add(new(start, sample.Time));
                SpikeStart = null;
            }
        }
    }
}
