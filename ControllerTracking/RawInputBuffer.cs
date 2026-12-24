namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Keeps the samples of the most recent past. Not thread-safe, but the
    /// samples returned by <see cref="GetSamples"/> can be used by any thread.
    /// </summary>
    internal class RawInputBuffer(TimeSpan retention)
    {
        private const int ChunkSize = 4096;

        /// <summary>
        /// Samples, oldest chunk first. All chunks but the last are full. Written samples never change.
        /// </summary>
        private Queue<RawInputSample[]> Chunks { get; } = [];
        private RawInputSample[]? LastChunk { get; set; }
        private int LastChunkCount { get; set; }

        public bool IsEmpty => LastChunk is null;

        public void Add(RawInputSample sample)
        {
            if (LastChunk is null || LastChunkCount == ChunkSize)
            {
                LastChunk = new RawInputSample[ChunkSize];
                LastChunkCount = 0;
                Chunks.Enqueue(LastChunk);
            }
            LastChunk[LastChunkCount++] = sample;

            while (Chunks.Count > 1 && Chunks.Peek()[^1].Time < sample.Time - retention)
                Chunks.Dequeue();
        }

        public RawInputSamples GetSamples()
        {
            RawInputSample[][] chunks = [.. Chunks];
            if (LastChunk is null)
                return new(chunks, offset: 0, count: 0);
            int count = (chunks.Length - 1) * ChunkSize + LastChunkCount;
            return new RawInputSamples(chunks, offset: 0, count).Since(LastChunk[LastChunkCount - 1].Time - retention);
        }
    }
}
