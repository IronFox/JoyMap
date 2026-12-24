using JoyMap.ControllerTracking;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace JoyMap.Forms
{
    /// <summary>
    /// Shows one plot per recorded axis, stacked vertically over a common time range.
    /// The mouse wheel zooms and dragging moves through time.
    /// </summary>
    internal class RawInputPlotControl : Control
    {
        private static TimeSpan MinDuration { get; } = TimeSpan.FromMilliseconds(100);
        private static TimeSpan MaxDuration => RawInputRecorder.Retention;

        private static Color SurfaceColor { get; } = Color.FromArgb(26, 26, 25);
        private static Color GridColor { get; } = Color.FromArgb(44, 44, 42);
        private static Color ZeroLineColor { get; } = Color.FromArgb(90, 90, 86);
        private static Color CursorColor { get; } = Color.FromArgb(137, 135, 129);
        private static Color TextColor { get; } = Color.White;
        private static Color SecondaryTextColor { get; } = Color.FromArgb(195, 194, 183);
        internal static Color RawColor { get; } = Color.FromArgb(51, 140, 237);
        internal static Color FilteredColor { get; } = Color.FromArgb(210, 142, 5);
        internal static Color SpikeColor { get; } = Color.FromArgb(220, 60, 61);

        /// <summary>
        /// Spikes are drawn behind the lines, which must stay readable.
        /// </summary>
        private const int SpikeOpacity = 120;

        /// <summary>
        /// Distances between vertical grid lines to choose from.
        /// </summary>
        private static IReadOnlyList<TimeSpan> TimeSteps { get; } =
        [
            .. new[] { 10, 20, 50, 100, 200, 500 }.Select(x => TimeSpan.FromMilliseconds(x)),
            .. new[] { 1, 2, 5, 10, 15, 30 }.Select(x => TimeSpan.FromSeconds(x)),
            .. new[] { 1, 2, 5, 10, 15, 30 }.Select(x => TimeSpan.FromMinutes(x))
        ];

        private readonly record struct Plot(RawInputSnapshot Recording, int Axis);

        private IReadOnlyList<Plot> Plots { get; set; } = [];

        /// <summary>
        /// Results of the spike filter by controller instance. Can lag behind the recordings.
        /// </summary>
        private IReadOnlyDictionary<Guid, FilteredRecording> FilterResults { get; set; } = new Dictionary<Guid, FilteredRecording>();
        private TimeSpan OldestTime { get; set; }
        private TimeSpan LatestTime { get; set; }

        private TimeSpan ViewStart { get; set; }
        private TimeSpan ViewDuration { get; set; } = TimeSpan.FromSeconds(30);

        /// <summary>
        /// Rendered plots without the cursor, so that moving the mouse does not render them again.
        /// Null if they have to be rendered.
        /// </summary>
        private BufferedGraphics? RenderedPlots { get; set; }
        private BufferedGraphicsContext RenderContext { get; } = new();

        private int? CursorX { get; set; }
        private (int X, TimeSpan ViewStart)? Drag { get; set; }

        public RawInputPlotControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = SurfaceColor;
            ForeColor = TextColor;
        }

        /// <summary>
        /// Raised when <see cref="Follow"/> changes.
        /// </summary>
        public event EventHandler? FollowChanged;

        /// <summary>
        /// Whether the plots keep showing the latest input.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Follow
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
                if (value)
                    SetView(LatestTime - ViewDuration, ViewDuration);
                FollowChanged?.Invoke(this, EventArgs.Empty);
            }
        } = true;

        /// <summary>
        /// Whether each plot is scaled to the values it currently shows, instead of to the full axis range.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool FitValues
        {
            get;
            set
            {
                field = value;
                InvalidatePlots();
            }
        }

        /// <summary>
        /// Whether the output of the spike filter is shown.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowFiltered
        {
            get;
            set
            {
                field = value;
                InvalidatePlots();
            }
        } = true;

        /// <summary>
        /// Whether detected spikes are highlighted.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HighlightSpikes
        {
            get;
            set
            {
                field = value;
                InvalidatePlots();
            }
        } = true;

        /// <summary>
        /// Smallest height at which all plots are readable.
        /// </summary>
        public int PreferredPlotsHeight => Plots.Count * Font.Height * 8;

        private int PlotLeft => Font.Height * 3;
        private int PlotWidth => Math.Max(1, ClientSize.Width - PlotLeft - Font.Height);

        /// <summary>
        /// Updates the shown data.
        /// </summary>
        public void SetRecordings(IReadOnlyList<RawInputSnapshot> recordings)
        {
            int previousCount = Plots.Count;
            Plots = [.. recordings.SelectMany(r => r.Axes.Select(axis => new Plot(r, axis)))];
            if (Plots.Count > 0)
            {
                OldestTime = recordings.Min(x => x.Samples[0].Time);
                LatestTime = recordings.Max(x => x.Samples[^1].Time);
            }
            if (Plots.Count != previousCount)
                InvalidatePlots();

            // Moving by less than a pixel would not be visible.
            var start = LatestTime - ViewDuration;
            if (Follow && (start - ViewStart).Duration() >= ViewDuration / PlotWidth)
                SetView(start, ViewDuration);
        }

        /// <summary>
        /// Updates the shown output of the spike filter.
        /// </summary>
        internal void SetFilterResults(IReadOnlyDictionary<Guid, FilteredRecording> results)
        {
            var viewEnd = ViewStart + ViewDuration;
            bool isVisible = results.Any(x =>
                !FilterResults.TryGetValue(x.Key, out var previous)
                || previous.Settings != x.Value.Settings
                // Results so far did not cover the whole view. Spikes can be detected with a delay.
                || GetEnd(previous) < viewEnd + TimeSpan.FromMilliseconds(previous.Settings.SpikeDurationMs) && GetEnd(x.Value) - GetEnd(previous) >= ViewDuration / PlotWidth);
            if (!isVisible)
                return;
            FilterResults = results;
            InvalidatePlots();
        }

        private static TimeSpan GetEnd(FilteredRecording recording) =>
            recording.Filtered.Count > 0 ? recording.Filtered[^1].Time : TimeSpan.MinValue;

        /// <summary>
        /// Shows everything that is recorded.
        /// </summary>
        public void ShowAll()
        {
            Follow = false;
            SetView(OldestTime, LatestTime - OldestTime);
        }

        private void SetView(TimeSpan start, TimeSpan duration)
        {
            ViewStart = start;
            ViewDuration = TimeSpan.FromTicks(Math.Clamp(duration.Ticks, MinDuration.Ticks, MaxDuration.Ticks));
            InvalidatePlots();
        }

        private void InvalidatePlots()
        {
            RenderedPlots?.Dispose();
            RenderedPlots = null;
            Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            InvalidatePlots();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            InvalidatePlots();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                RenderedPlots?.Dispose();
                RenderContext.Dispose();
            }
            base.Dispose(disposing);
        }

        private TimeSpan TimeAt(int x) => ViewStart + ViewDuration * ((x - PlotLeft) / (double)PlotWidth);

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            // Do not also scroll the panel that contains this control.
            if (e is HandledMouseEventArgs handled)
                handled.Handled = true;

            double factor = Math.Pow(0.8, e.Delta / (double)SystemInformation.MouseWheelScrollDelta);
            var duration = TimeSpan.FromTicks(Math.Clamp((long)(ViewDuration.Ticks * factor), MinDuration.Ticks, MaxDuration.Ticks));
            if (Follow)
            {
                SetView(LatestTime - duration, duration);
                return;
            }
            // Keep the time under the mouse in place.
            var anchor = TimeAt(e.X);
            SetView(anchor - (anchor - ViewStart) * (duration / ViewDuration), duration);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
                Drag = (e.X, ViewStart);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
                Drag = null;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.X == CursorX)
                return;
            CursorX = e.X;
            if (Drag is { } drag)
            {
                Follow = false;
                SetView(drag.ViewStart - ViewDuration * ((e.X - drag.X) / (double)PlotWidth), ViewDuration);
            }
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            CursorX = null;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Plots.Count == 0)
            {
                TextRenderer.DrawText(e.Graphics, "No axis has moved since the recording began.", Font, ClientRectangle, SecondaryTextColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            if (RenderedPlots is null)
            {
                RenderContext.MaximumBuffer = ClientSize + new Size(1, 1);
                RenderedPlots = RenderContext.Allocate(e.Graphics, ClientRectangle);
                var g = RenderedPlots.Graphics;
                g.Clear(BackColor);
                for (int i = 0; i < Plots.Count; i++)
                    PaintPlot(g, Plots[i], GetPlotBounds(i));
            }
            RenderedPlots.Render(e.Graphics);

            if (CursorX is int x && x >= PlotLeft && x <= PlotLeft + PlotWidth)
                for (int i = 0; i < Plots.Count; i++)
                    PaintCursor(e.Graphics, Plots[i], GetPlotBounds(i), x);
        }

        private Rectangle GetPlotBounds(int index)
        {
            int top = ClientSize.Height * index / Plots.Count;
            int bottom = ClientSize.Height * (index + 1) / Plots.Count;
            return Rectangle.FromLTRB(0, top, ClientSize.Width, bottom);
        }

        /// <summary>
        /// Gets the area of the lines. The title is above it, the time labels are below.
        /// </summary>
        private Rectangle GetLineArea(Rectangle bounds) =>
            Rectangle.FromLTRB(PlotLeft, bounds.Top + Font.Height * 3 / 2, PlotLeft + PlotWidth, bounds.Bottom - Font.Height * 3 / 2);

        private Rectangle GetTitleBounds(Rectangle bounds) =>
            new(PlotLeft, bounds.Top + Font.Height / 4, PlotWidth, Font.Height);

        private void PaintPlot(Graphics g, Plot plot, Rectangle bounds)
        {
            var area = GetLineArea(bounds);
            if (area.Height <= 0)
                return;

            var lines = RawInputPlotLine.Build(plot.Recording.Samples, plot.Axis, ViewStart, ViewDuration, area.Width);
            var filteredLines = ShowFiltered && FilterResults.TryGetValue(plot.Recording.InstanceId, out var result)
                ? RawInputPlotLine.Build(result.Filtered, plot.Axis, ViewStart, ViewDuration, area.Width)
                : [];
            var (min, max) = GetValueRange([.. lines, .. filteredLines]);
            float ToY(float value) => area.Bottom - (value - min) / (max - min) * area.Height;

            Spike[] spikes = [.. GetSpikes(plot).Where(x => x.End >= ViewStart && x.Start <= ViewStart + ViewDuration)];

            PaintTitle(g, plot, bounds, spikes.Length);
            PaintValueGrid(g, area, min, max, ToY);
            PaintTimeGrid(g, area, plot.Recording.StartTime);

            var clip = g.Clip;
            g.SetClip(area, CombineMode.Intersect);
            PaintSpikes(g, area, spikes);
            // The filtered line is thinner, so that the raw line stays visible where they are equal.
            float width = Math.Max(1, Font.Height / 16f);
            PaintLines(g, area, lines, RawColor, width * 2.5f, ToY);
            PaintLines(g, area, filteredLines, FilteredColor, width, ToY);
            g.Clip = clip;
        }

        private static void PaintLines(Graphics g, Rectangle area, List<List<PointF>> lines, Color color, float width, Func<float, float> toY)
        {
            // Smooth, thick lines are slow to draw and only blur the plot where values change with every pixel.
            bool isDense = lines.Sum(x => x.Count) > area.Width * 2;
            g.SmoothingMode = isDense ? SmoothingMode.None : SmoothingMode.AntiAlias;
            using (var pen = new Pen(color, isDense ? 1 : width) { LineJoin = LineJoin.Round })
                foreach (var line in lines)
                {
                    PointF[] points = [.. line.Select(p => new PointF(area.Left + p.X, toY(p.Y)))];
                    if (points.Length > 1)
                        g.DrawLines(pen, points);
                }
            g.SmoothingMode = SmoothingMode.Default;
        }

        private IReadOnlyList<Spike> GetSpikes(Plot plot) =>
            HighlightSpikes && FilterResults.TryGetValue(plot.Recording.InstanceId, out var result) ? result.Spikes[plot.Axis] : [];

        private void PaintSpikes(Graphics g, Rectangle area, IReadOnlyList<Spike> spikes)
        {
            float minWidth = Math.Max(3, Font.Height / 6f);
            using var brush = new SolidBrush(Color.FromArgb(SpikeOpacity, SpikeColor));
            float ToX(TimeSpan time) => area.Left + (float)((time - ViewStart) / ViewDuration * area.Width);

            float previousRight = area.Left;
            foreach (var spike in spikes)
            {
                float left = ToX(spike.Start);
                float right = ToX(spike.End);
                float missingWidth = Math.Max(0, minWidth - (right - left));
                // Overlapping highlights would add up to a different color.
                left = Math.Max(left - missingWidth / 2, previousRight);
                right += missingWidth / 2;
                if (right <= left)
                    continue;
                g.FillRectangle(brush, left, area.Top, right - left, area.Height);
                previousRight = right;
            }
        }

        private (float Min, float Max) GetValueRange(List<List<PointF>> lines)
        {
            const float smallestRange = 0.01f;

            var values = lines.SelectMany(x => x).Select(x => x.Y);
            if (!FitValues || !values.Any())
                return (-1.05f, 1.05f);
            float min = values.Min();
            float max = values.Max();
            float padding = Math.Max((max - min) * 0.05f, (smallestRange - (max - min)) / 2);
            return (min - padding, max + padding);
        }

        private void PaintTitle(Graphics g, Plot plot, Rectangle bounds, int spikeCount)
        {
            var titleBounds = GetTitleBounds(bounds);
            // Leave space for the reading at the cursor.
            titleBounds.Width = Math.Max(0, titleBounds.Width - TextRenderer.MeasureText(g, "Spike of 1000 ms   00:00:00.000   raw -100.00 %   filtered -100.00 %", Font).Width);
            var title = $"{plot.Recording.ControllerName}: {RawInputRecording.AnalogAxes[plot.Axis]}";
            if (spikeCount > 0)
                title += spikeCount == 1 ? "   (1 spike)" : $"   ({spikeCount} spikes)";
            TextRenderer.DrawText(g, title, Font, titleBounds, TextColor,
                TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        /// <summary>
        /// Marks the cursor position and shows the last sample at or before it.
        /// </summary>
        private void PaintCursor(Graphics g, Plot plot, Rectangle bounds, int x)
        {
            var area = GetLineArea(bounds);
            using (var pen = new Pen(CursorColor))
                g.DrawLine(pen, x, area.Top, x, area.Bottom);

            var samples = plot.Recording.Samples;
            int index = samples.FindFirst(TimeAt(x + 1)) - 1;
            if (index < 0)
                return;
            var sample = samples[index];
            var reading = string.Create(CultureInfo.InvariantCulture,
                $"{plot.Recording.StartTime + sample.Time:HH:mm:ss.fff}   raw {sample.Values[plot.Axis] * 100:0.00} %");
            if (ShowFiltered && FilterResults.TryGetValue(plot.Recording.InstanceId, out var result))
            {
                int filteredIndex = result.Filtered.FindFirst(sample.Time);
                if (filteredIndex < result.Filtered.Count)
                    reading += string.Create(CultureInfo.InvariantCulture, $"   filtered {result.Filtered[filteredIndex].Values[plot.Axis] * 100:0.00} %");
            }
            var spike = GetSpikes(plot).FirstOrDefault(x => x.Start <= sample.Time && x.End > sample.Time);
            if (spike != default)
                reading = $"Spike of {spike.Duration.TotalMilliseconds:0} ms   {reading}";
            TextRenderer.DrawText(g, reading, Font, GetTitleBounds(bounds), TextColor, TextFormatFlags.Right);
        }

        private void PaintValueGrid(Graphics g, Rectangle area, float min, float max, Func<float, float> toY)
        {
            int maxCount = Math.Clamp(area.Height / Font.Height, 1, 5);
            double step = GetNiceStep((max - min) * 100 / maxCount);
            using var gridPen = new Pen(GridColor);
            using var zeroPen = new Pen(ZeroLineColor);
            for (double i = Math.Ceiling(min * 100 / step); i * step <= max * 100; i++)
            {
                double percent = i == 0 ? 0 : i * step; // Avoids negative zero
                float y = toY((float)(percent / 100));
                g.DrawLine(i == 0 ? zeroPen : gridPen, area.Left, y, area.Right, y);
                TextRenderer.DrawText(g, percent.ToString("0.###", CultureInfo.InvariantCulture), Font,
                    new Rectangle(0, (int)y - Font.Height / 2, area.Left, Font.Height), SecondaryTextColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        /// <summary>
        /// Rounds up to 1, 2 or 5 times a power of ten.
        /// </summary>
        private static double GetNiceStep(double minStep)
        {
            double power = Math.Pow(10, Math.Floor(Math.Log10(minStep)));
            double factor = minStep / power;
            return power * (factor <= 1 ? 1 : factor <= 2 ? 2 : factor <= 5 ? 5 : 10);
        }

        private void PaintTimeGrid(Graphics g, Rectangle area, DateTime startTime)
        {
            int labelWidth = TextRenderer.MeasureText(g, "00:00:00.00", Font).Width;
            var minStep = ViewDuration * (labelWidth * 1.25 / area.Width);
            var step = TimeSteps.FirstOrDefault(x => x >= minStep, TimeSteps[^1]);
            var format = step < TimeSpan.FromSeconds(1) ? "HH:mm:ss.ff" : "HH:mm:ss";

            using var pen = new Pen(GridColor);
            var viewStart = startTime + ViewStart;
            long first = (viewStart.Ticks + step.Ticks - 1) / step.Ticks;
            for (long i = first; ; i++)
            {
                var time = new DateTime(i * step.Ticks);
                float x = area.Left + (float)((time - viewStart) / ViewDuration * area.Width);
                if (x > area.Right)
                    break;
                g.DrawLine(pen, x, area.Top, x, area.Bottom);
                // Labels at the edges would be cut off.
                if (x - labelWidth / 2 >= 0 && x + labelWidth / 2 <= ClientSize.Width)
                    TextRenderer.DrawText(g, time.ToString(format, CultureInfo.InvariantCulture), Font,
                        new Rectangle((int)x - labelWidth / 2, area.Bottom + 2, labelWidth, Font.Height), SecondaryTextColor,
                        TextFormatFlags.HorizontalCenter);
            }
        }
    }
}
