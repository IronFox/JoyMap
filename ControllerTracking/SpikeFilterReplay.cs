namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Result of applying the spike filter to the recording of one controller.
    /// </summary>
    /// <param name="Settings">Settings that were applied</param>
    /// <param name="Filtered">Output of the filter for each recorded sample</param>
    /// <param name="Spikes">Detected spikes of each axis, oldest first, by index into <see cref="RawInputRecording.AnalogAxes"/></param>
    internal record FilteredRecording(
        SpikeFilterSettings Settings,
        RawInputSamples Filtered,
        IReadOnlyList<IReadOnlyList<Spike>> Spikes
        );

    /// <summary>
    /// Applies the spike filter to recorded raw input, whether or not it was enabled while recording.
    /// Not thread-safe.
    /// </summary>
    internal class SpikeFilterReplay
    {
        private SpikeFilterSettings? Settings { get; set; }
        private Dictionary<Guid, ControllerReplay> Controllers { get; } = [];

        /// <summary>
        /// Processes everything recorded since the previous call.
        /// </summary>
        /// <param name="recordings">Recorded input</param>
        /// <param name="settings">Settings to filter with, even if they are not enabled. A change restarts the replay</param>
        /// <returns>Results by controller instance</returns>
        public IReadOnlyDictionary<Guid, FilteredRecording> Update(IReadOnlyList<RawInputSnapshot> recordings, SpikeFilterSettings settings)
        {
            settings = settings with { Enabled = true };
            if (settings != Settings)
            {
                Controllers.Clear();
                Settings = settings;
            }

            var result = new Dictionary<Guid, FilteredRecording>();
            foreach (var recording in recordings)
            {
                if (!Controllers.TryGetValue(recording.InstanceId, out var controller))
                    Controllers.Add(recording.InstanceId, controller = new ControllerReplay(Settings));
                result.Add(recording.InstanceId, controller.Update(recording.Samples));
            }
            return result;
        }

        private class ControllerReplay(SpikeFilterSettings settings)
        {
            private SpikeFilter Filter { get; set; } = new();
            private RawInputBuffer Filtered { get; } = new(RawInputRecorder.Retention);
            private SpikeLog[] Spikes { get; } = [.. Enumerable.Range(0, AxisValues.AxisCount).Select(_ => new SpikeLog(settings))];
            private TimeSpan? ProcessedUntil { get; set; }

            public FilteredRecording Update(RawInputSamples samples)
            {
                int first = ProcessedUntil is TimeSpan time ? samples.FindFirst(time + TimeSpan.FromTicks(1)) : 0;
                for (int i = first; i < samples.Count; i++)
                {
                    ref readonly var sample = ref samples[i];
                    if (sample.Time - ProcessedUntil > RawInputRecording.MaxGap)
                    {
                        // Nothing is known about the time in between.
                        Filter = new();
                        foreach (var log in Spikes)
                            log.Restart();
                    }
                    var filtered = Filter.Apply(sample.Values.ToState(), settings, sample.Time);
                    Filtered.Add(new(sample.Time, AxisValues.From(filtered)));
                    for (int axis = 0; axis < AxisValues.AxisCount; axis++)
                        Spikes[axis].Add(sample.Values[axis], sample.Time);
                    ProcessedUntil = sample.Time;
                }
                var oldest = samples.Count > 0 ? samples[0].Time : TimeSpan.Zero;
                return new(settings, Filtered.GetSamples(), [.. Spikes.Select(x => x.GetSpikesSince(oldest))]);
            }
        }

        /// <summary>
        /// Spikes of one axis.
        /// </summary>
        private class SpikeLog(SpikeFilterSettings settings)
        {
            private delegate void Detector(float value, TimeSpan time, List<Spike> spikes);

            private Detector Detect { get; set; } = CreateDetector(settings);
            private List<Spike> Spikes { get; } = [];

            private static Detector CreateDetector(SpikeFilterSettings settings)
            {
                var duration = TimeSpan.FromMilliseconds(settings.SpikeDurationMs);
                if (settings.Method == SpikeFilterMethod.Median)
                    return new OutlierDetector(settings.JumpThreshold, duration).Add;

                var detector = new JumpDetector(settings.JumpThreshold, duration);
                return (value, time, spikes) =>
                {
                    detector.Add(value, time, out var spike);
                    if (spike is not null)
                        spikes.Add(spike.Value);
                };
            }

            /// <summary>
            /// Forgets the input so far, but keeps the spikes found in it.
            /// </summary>
            public void Restart() => Detect = CreateDetector(settings);

            public void Add(float value, TimeSpan time) => Detect(value, time, Spikes);

            public IReadOnlyList<Spike> GetSpikesSince(TimeSpan time)
            {
                Spikes.RemoveAll(x => x.End < time);
                return [.. Spikes];
            }
        }
    }
}
