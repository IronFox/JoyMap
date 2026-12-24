namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Values of all analog axes at one point in time, in the order of <see cref="RawInputRecording.AnalogAxes"/>.
    /// </summary>
    [System.Runtime.CompilerServices.InlineArray(AxisCount)]
    internal struct AxisValues
    {
        public const int AxisCount = 7;
        private float _first;
    }

    internal readonly record struct RawInputSample(TimeSpan Time, AxisValues Values);

    /// <param name="ControllerName">Product name of the controller</param>
    /// <param name="StartTime">Local time that the sample times are relative to</param>
    /// <param name="Axes">Axes that moved at any time since recording began, as indexes into <see cref="RawInputRecording.AnalogAxes"/></param>
    /// <param name="Samples">Recorded samples, oldest first</param>
    internal record RawInputSnapshot(
        string ControllerName,
        DateTime StartTime,
        IReadOnlyList<int> Axes,
        IEnumerable<RawInputSample> Samples
        );

    /// <summary>
    /// Recent axis values of one physical controller.
    /// </summary>
    internal class RawInputRecording(string controllerName, TimeSpan interval, TimeSpan retention)
    {
        public static IReadOnlyList<InputAxis> AnalogAxes { get; } =
        [
            InputAxis.X,
            InputAxis.Y,
            InputAxis.Z,
            InputAxis.RotationX,
            InputAxis.RotationY,
            InputAxis.RotationZ,
            InputAxis.Slider1
        ];

        private const int ChunkSize = 4096;

        private Lock Lock { get; } = new();

        /// <summary>
        /// Samples, oldest chunk first. All chunks but the last are full. Written samples never change.
        /// </summary>
        private Queue<RawInputSample[]> Chunks { get; } = [];
        private RawInputSample[]? LastChunk { get; set; }
        private int LastChunkCount { get; set; }

        private TimeSpan NextDue { get; set; }
        private AxisValues FirstValues { get; set; }
        private bool[] HasMoved { get; } = new bool[AxisValues.AxisCount];

        /// <summary>
        /// Adds a state, unless the recording interval has not yet passed since the previous one.
        /// </summary>
        public void Add(TimeSpan now, InputState state)
        {
            lock (Lock)
            {
                if (now < NextDue)
                    return;
                // Keep the average interval even if polling does not hit it exactly.
                NextDue = LastChunk is not null && NextDue + interval > now ? NextDue + interval : now + interval;

                AxisValues values = default;
                for (int i = 0; i < AxisValues.AxisCount; i++)
                    values[i] = state.Get(AnalogAxes[i]);

                if (LastChunk is null)
                    FirstValues = values;
                var first = FirstValues;
                for (int i = 0; i < AxisValues.AxisCount; i++)
                    HasMoved[i] |= values[i] != first[i];

                if (LastChunk is null || LastChunkCount == ChunkSize)
                {
                    LastChunk = new RawInputSample[ChunkSize];
                    LastChunkCount = 0;
                    Chunks.Enqueue(LastChunk);
                }
                LastChunk[LastChunkCount++] = new(now, values);

                while (Chunks.Count > 1 && Chunks.Peek()[^1].Time < now - retention)
                    Chunks.Dequeue();
            }
        }

        public RawInputSnapshot GetSnapshot(DateTime startTime)
        {
            lock (Lock)
            {
                RawInputSample[][] chunks = [.. Chunks];
                int count = Math.Max(0, (chunks.Length - 1) * ChunkSize + LastChunkCount);
                var oldest = count > 0 ? LastChunk![LastChunkCount - 1].Time - retention : TimeSpan.Zero;
                return new(
                    ControllerName: controllerName,
                    StartTime: startTime,
                    Axes: [.. Enumerable.Range(0, AxisValues.AxisCount).Where(i => HasMoved[i])],
                    Samples: chunks.SelectMany(x => x).Take(count).SkipWhile(x => x.Time < oldest)
                    );
            }
        }
    }
}
