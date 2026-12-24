namespace JoyMap.ControllerTracking
{
    /// <summary>
    /// Reduces recorded samples of one axis to what is needed to draw them at a given width.
    /// </summary>
    internal static class RawInputPlotLine
    {
        /// <summary>
        /// Longer pauses between samples, e.g. while the controller was disconnected, interrupt the line.
        /// </summary>
        private static TimeSpan MaxGap { get; } = TimeSpan.FromMilliseconds(200);

        /// <summary>
        /// Builds the lines to draw. Of all samples that share a pixel column, only the first, lowest, highest
        /// and last are kept, so that even the shortest spike stays visible at any zoom level.
        /// </summary>
        /// <param name="samples">Samples to draw</param>
        /// <param name="axis">Index into <see cref="RawInputRecording.AnalogAxes"/></param>
        /// <param name="start">Time at the left edge</param>
        /// <param name="duration">Time from the left to the right edge</param>
        /// <param name="width">Width in pixels</param>
        /// <returns>
        /// Uninterrupted lines. X is in pixels from the left edge, Y is the axis value.
        /// The lines extend to the nearest samples outside of the edges, if any.
        /// </returns>
        public static List<List<PointF>> Build(RawInputSamples samples, int axis, TimeSpan start, TimeSpan duration, int width)
        {
            var lines = new List<List<PointF>>();
            if (samples.Count == 0 || width <= 0 || duration <= TimeSpan.Zero)
                return lines;

            double pixelsPerTick = width / (double)duration.Ticks;
            int first = Math.Max(0, samples.FindFirst(start) - 1);
            int last = Math.Min(samples.Count - 1, samples.FindFirst(start + duration));

            List<PointF> line = [];
            var column = new Column();
            int columnIndex = int.MinValue;
            var previousTime = samples[first].Time;
            for (int i = first; i <= last; i++)
            {
                ref readonly var sample = ref samples[i];
                var point = new PointF((float)((sample.Time - start).Ticks * pixelsPerTick), sample.Values[axis]);
                bool isGap = sample.Time - previousTime > MaxGap;
                int index = (int)MathF.Floor(point.X);
                if (i == first || isGap || index != columnIndex)
                {
                    if (i != first)
                        column.AddTo(line);
                    if (isGap)
                    {
                        lines.Add(line);
                        line = [];
                    }
                    column = new Column(point);
                    columnIndex = index;
                }
                else
                    column.Add(point);
                previousTime = sample.Time;
            }
            column.AddTo(line);
            lines.Add(line);
            return lines;
        }

        /// <summary>
        /// Relevant samples of one pixel column.
        /// </summary>
        private struct Column(PointF point)
        {
            private PointF First { get; } = point;
            private PointF Lowest { get; set; } = point;
            private PointF Highest { get; set; } = point;
            private PointF Last { get; set; } = point;

            public void Add(PointF point)
            {
                if (point.Y < Lowest.Y)
                    Lowest = point;
                if (point.Y > Highest.Y)
                    Highest = point;
                Last = point;
            }

            public readonly void AddTo(List<PointF> line)
            {
                bool lowestFirst = Lowest.X <= Highest.X;
                line.Add(First);
                AddIfNew(line, lowestFirst ? Lowest : Highest);
                AddIfNew(line, lowestFirst ? Highest : Lowest);
                AddIfNew(line, Last);
            }

            private static void AddIfNew(List<PointF> line, PointF point)
            {
                if (line[^1] != point)
                    line.Add(point);
            }
        }
    }
}
