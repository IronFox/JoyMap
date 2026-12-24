using System.Collections;

namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Immutable view of recorded samples, ordered by time.
    /// </summary>
    /// <param name="chunks">Chunks of equal size. Samples past the end of the view may still be written</param>
    /// <param name="offset">Index of the first sample of the view in the first chunk</param>
    /// <param name="count">Number of samples in the view</param>
    internal class RawInputSamples(RawInputSample[][] chunks, int offset, int count) : IReadOnlyList<RawInputSample>
    {
        private int ChunkSize { get; } = chunks.Length > 0 ? chunks[0].Length : 1;

        public int Count => count;

        public ref readonly RawInputSample this[int index]
        {
            get
            {
                ArgumentOutOfRangeException.ThrowIfNegative(index);
                ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, count);
                var (chunk, inChunk) = Math.DivRem(offset + index, ChunkSize);
                return ref chunks[chunk][inChunk];
            }
        }

        RawInputSample IReadOnlyList<RawInputSample>.this[int index] => this[index];

        /// <summary>
        /// Finds the first sample at or after the given time.
        /// </summary>
        /// <returns>Index of the sample, or <see cref="Count"/> if all samples are older</returns>
        public int FindFirst(TimeSpan time)
        {
            int low = 0;
            int high = count;
            while (low < high)
            {
                int middle = (low + high) / 2;
                if (this[middle].Time < time)
                    low = middle + 1;
                else
                    high = middle;
            }
            return low;
        }

        /// <summary>
        /// Gets the same view without the samples before the given time.
        /// </summary>
        public RawInputSamples Since(TimeSpan time)
        {
            int skip = FindFirst(time);
            return new(chunks, offset + skip, count - skip);
        }

        public IEnumerator<RawInputSample> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
                yield return this[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
