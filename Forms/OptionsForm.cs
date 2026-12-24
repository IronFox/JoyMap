using JoyMap.ControllerTracking;
using JoyMap.Extensions;

namespace JoyMap.Forms
{
    public partial class OptionsForm : Form
    {
        /// <summary>
        /// Methods in the order in which they are listed in the method combo box.
        /// </summary>
        private static IReadOnlyList<SpikeFilterMethod> Methods { get; } =
            [SpikeFilterMethod.HoldOnJump, SpikeFilterMethod.Median];

        public OptionsForm(SpikeFilterSettings spikeFilter, bool recordRawInput)
        {
            InitializeComponent();

            // Must come first: the change handlers of the other controls read the selected method.
            cbMethod.SelectedIndex = Math.Max(0, Methods.IndexOf(x => x == spikeFilter.Method));
            chkSpikeFilter.Checked = spikeFilter.Enabled;
            numThreshold.Value = Math.Clamp((decimal)spikeFilter.JumpThreshold * 100, numThreshold.Minimum, numThreshold.Maximum);
            numDuration.Value = Math.Clamp(spikeFilter.SpikeDurationMs, numDuration.Minimum, numDuration.Maximum);
            chkIncludeButtons.Checked = spikeFilter.IncludeButtons;
            chkRecordRawInput.Checked = recordRawInput;
            UpdateControls();
        }

        /// <summary>
        /// The spike filter settings as currently entered.
        /// </summary>
        internal SpikeFilterSettings SpikeFilter => new()
        {
            Enabled = chkSpikeFilter.Checked,
            Method = SelectedMethod,
            JumpThreshold = (float)(numThreshold.Value / 100),
            SpikeDurationMs = (int)numDuration.Value,
            IncludeButtons = chkIncludeButtons.Checked
        };

        /// <summary>
        /// Whether raw input should be recorded, as currently entered.
        /// </summary>
        internal bool RecordRawInput => chkRecordRawInput.Checked;

        private SpikeFilterMethod SelectedMethod => Methods[cbMethod.SelectedIndex];

        private void SpikeFilterControl_Changed(object sender, EventArgs e)
        {
            UpdateControls();
        }

        private void UpdateControls()
        {
            bool enabled = chkSpikeFilter.Checked;
            cbMethod.Enabled = enabled;
            numThreshold.Enabled = enabled && SelectedMethod == SpikeFilterMethod.HoldOnJump;
            numDuration.Enabled = enabled;
            chkIncludeButtons.Enabled = enabled;

            labelMethodHelp.Text = SelectedMethod switch
            {
                SpikeFilterMethod.Median =>
                    "Reports the median of the recent past. Also catches spikes that build up gradually, but quick movement is delayed by up to the spike duration.",
                _ =>
                    "Keeps the last good value when an axis suddenly jumps, until it proves to be a real movement or outlasts the spike duration. Only very quick movement is delayed."
            };
        }
    }
}
