using JoyMap.Config;
using JoyMap.ControllerTracking;

namespace JoyMap.Forms
{
    /// <summary>
    /// Shows the recorded raw input and keeps it up to date while recording.
    /// </summary>
    public partial class RawInputPlotForm : Form
    {
        private RawInputRecorder Recorder { get; }
        private SpikeFilterReplay FilterReplay { get; } = new();
        private bool IsReplayingFilter { get; set; }

        public RawInputPlotForm(RawInputRecorder recorder)
        {
            Recorder = recorder;
            InitializeComponent();
            // The tools double as the legend.
            labelRawColor.ForeColor = RawInputPlotControl.RawColor;
            labelFilteredColor.ForeColor = RawInputPlotControl.FilteredColor;
            labelSpikeColor.ForeColor = RawInputPlotControl.SpikeColor;
            UpdateRecordings();
            updateTimer.Start();
        }

        private void UpdateRecordings()
        {
            var recordings = Recorder.GetSnapshots();
            plots.SetRecordings(recordings);
            UpdatePlotHeight();
            UpdateFilterResults(recordings);
        }

        private async void UpdateFilterResults(IReadOnlyList<RawInputSnapshot> recordings)
        {
            if (IsReplayingFilter || !(chkShowFiltered.Checked || chkHighlightSpikes.Checked))
                return;
            IsReplayingFilter = true;
            try
            {
                // Can take a moment for a long recording when the window opens or the settings change.
                var settings = AppConfig.Instance.SpikeFilter;
                var results = await Task.Run(() => FilterReplay.Update(recordings, settings));
                if (!IsDisposed)
                    plots.SetFilterResults(results);
            }
            finally
            {
                IsReplayingFilter = false;
            }
        }

        /// <summary>
        /// Fills the window with the plots, or lets it scroll if they would become too small.
        /// </summary>
        private void UpdatePlotHeight()
        {
            int height = Math.Max(panelPlots.ClientSize.Height, plots.PreferredPlotsHeight);
            if (plots.Height != height)
                plots.Height = height;
        }

        private void updateTimer_Tick(object sender, EventArgs e)
        {
            if (WindowState != FormWindowState.Minimized)
                UpdateRecordings();
        }

        private void panelPlots_Resize(object sender, EventArgs e)
        {
            UpdatePlotHeight();
        }

        private void chkFollow_CheckedChanged(object sender, EventArgs e)
        {
            plots.Follow = chkFollow.Checked;
        }

        private void plots_FollowChanged(object sender, EventArgs e)
        {
            chkFollow.Checked = plots.Follow;
        }

        private void chkFitValues_CheckedChanged(object sender, EventArgs e)
        {
            plots.FitValues = chkFitValues.Checked;
        }

        private void chkShowFiltered_CheckedChanged(object sender, EventArgs e)
        {
            plots.ShowFiltered = chkShowFiltered.Checked;
        }

        private void chkHighlightSpikes_CheckedChanged(object sender, EventArgs e)
        {
            plots.HighlightSpikes = chkHighlightSpikes.Checked;
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            plots.ShowAll();
        }
    }
}
