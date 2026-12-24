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

        public static AxisValues From(InputState state)
        {
            AxisValues values = default;
            for (int i = 0; i < AxisCount; i++)
                values[i] = state.Get(RawInputRecording.AnalogAxes[i]);
            return values;
        }

        /// <summary>
        /// Gets a state with these axis values and nothing else set.
        /// </summary>
        public readonly InputState ToState() => default(InputState) with
        {
            X = this[0],
            Y = this[1],
            Z = this[2],
            RotationX = this[3],
            RotationY = this[4],
            RotationZ = this[5],
            Slider1 = this[6]
        };
    }

    internal readonly record struct RawInputSample(TimeSpan Time, AxisValues Values);

    /// <param name="InstanceId">Identifies the physical controller</param>
    /// <param name="ControllerName">Product name of the controller</param>
    /// <param name="StartTime">Local time that the sample times are relative to</param>
    /// <param name="Axes">Axes that moved at any time since recording began, as indexes into <see cref="RawInputRecording.AnalogAxes"/></param>
    /// <param name="Samples">Recorded samples, oldest first</param>
    internal record RawInputSnapshot(
        Guid InstanceId,
        string ControllerName,
        DateTime StartTime,
        IReadOnlyList<int> Axes,
        RawInputSamples Samples
        );

    /// <summary>
    /// Recent axis values of one physical controller.
    /// </summary>
    internal class RawInputRecording(Guid instanceId, string controllerName, TimeSpan interval, TimeSpan retention)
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

        /// <summary>
        /// Longer pauses between samples mean that recording was interrupted, e.g. while the controller was disconnected.
        /// </summary>
        public static TimeSpan MaxGap { get; } = TimeSpan.FromMilliseconds(200);

        private Lock Lock { get; } = new();

        private RawInputBuffer Buffer { get; } = new(retention);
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
                NextDue = !Buffer.IsEmpty && NextDue + interval > now ? NextDue + interval : now + interval;

                var values = AxisValues.From(state);
                if (Buffer.IsEmpty)
                    FirstValues = values;
                var first = FirstValues;
                for (int i = 0; i < AxisValues.AxisCount; i++)
                    HasMoved[i] |= values[i] != first[i];

                Buffer.Add(new(now, values));
            }
        }

        public RawInputSnapshot GetSnapshot(DateTime startTime)
        {
            lock (Lock)
            {
                return new(
                    InstanceId: instanceId,
                    ControllerName: controllerName,
                    StartTime: startTime,
                    Axes: [.. Enumerable.Range(0, AxisValues.AxisCount).Where(i => HasMoved[i])],
                    Samples: Buffer.GetSamples()
                    );
            }
        }
    }
}
