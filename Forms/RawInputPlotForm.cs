using JoyMap.ControllerTracking;

namespace JoyMap.Forms
{
    /// <summary>
    /// Shows the recorded raw input and keeps it up to date while recording.
    /// </summary>
    public partial class RawInputPlotForm : Form
    {
        private RawInputRecorder Recorder { get; }

        public RawInputPlotForm(RawInputRecorder recorder)
        {
            Recorder = recorder;
            InitializeComponent();
            UpdateRecordings();
            updateTimer.Start();
        }

        private void UpdateRecordings()
        {
            plots.SetRecordings(Recorder.GetSnapshots());
            UpdatePlotHeight();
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

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            plots.ShowAll();
        }
    }
}
