namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Median of the values in a moving time window.
    /// </summary>
    internal class SlidingMedian
    {
        private Queue<(TimeSpan Time, float Value)> Samples { get; } = [];
        private List<float> Sorted { get; } = [];

        /// <summary>
        /// Median of the current values. There must be at least one.
        /// </summary>
        public float Median => Sorted[Sorted.Count / 2];

        public void Add(TimeSpan time, float value)
        {
            Samples.Enqueue((time, value));
            int index = Sorted.BinarySearch(value);
            Sorted.Insert(index < 0 ? ~index : index, value);
        }

        public void RemoveBefore(TimeSpan time)
        {
            while (Samples.Count > 0 && Samples.Peek().Time < time)
                Sorted.RemoveAt(Sorted.BinarySearch(Samples.Dequeue().Value));
        }
    }
}
