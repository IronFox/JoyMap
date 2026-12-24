namespace JoyMap.Forms
{
    partial class OptionsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            chkSpikeFilter = new CheckBox();
            labelMethod = new Label();
            cbMethod = new ComboBox();
            labelMethodHelp = new Label();
            labelThreshold = new Label();
            numThreshold = new NumericUpDown();
            labelDuration = new Label();
            numDuration = new NumericUpDown();
            chkIncludeButtons = new CheckBox();
            chkRecordRawInput = new CheckBox();
            labelRecordHelp = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numThreshold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            SuspendLayout();
            // 
            // chkSpikeFilter
            // 
            chkSpikeFilter.AutoSize = true;
            chkSpikeFilter.Location = new Point(12, 12);
            chkSpikeFilter.Name = "chkSpikeFilter";
            chkSpikeFilter.Size = new Size(654, 29);
            chkSpikeFilter.TabIndex = 0;
            chkSpikeFilter.Text = "Filter out short input spikes (for worn controllers)";
            chkSpikeFilter.UseVisualStyleBackColor = true;
            chkSpikeFilter.CheckedChanged += SpikeFilterControl_Changed;
            // 
            // labelMethod
            // 
            labelMethod.Location = new Point(36, 56);
            labelMethod.Name = "labelMethod";
            labelMethod.Size = new Size(290, 33);
            labelMethod.TabIndex = 1;
            labelMethod.Text = "Method:";
            labelMethod.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbMethod
            // 
            cbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMethod.FormattingEnabled = true;
            cbMethod.Items.AddRange(new object[] { "Hold on sudden jumps", "Median" });
            cbMethod.Location = new Point(332, 56);
            cbMethod.Name = "cbMethod";
            cbMethod.Size = new Size(334, 33);
            cbMethod.TabIndex = 2;
            cbMethod.SelectedIndexChanged += SpikeFilterControl_Changed;
            // 
            // labelMethodHelp
            // 
            labelMethodHelp.Location = new Point(36, 96);
            labelMethodHelp.Name = "labelMethodHelp";
            labelMethodHelp.Size = new Size(630, 82);
            labelMethodHelp.TabIndex = 3;
            // 
            // labelThreshold
            // 
            labelThreshold.Location = new Point(36, 188);
            labelThreshold.Name = "labelThreshold";
            labelThreshold.Size = new Size(290, 31);
            labelThreshold.TabIndex = 4;
            labelThreshold.Text = "Jump threshold (%):";
            labelThreshold.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numThreshold
            // 
            numThreshold.DecimalPlaces = 1;
            numThreshold.Location = new Point(332, 188);
            numThreshold.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numThreshold.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThreshold.Name = "numThreshold";
            numThreshold.Size = new Size(120, 31);
            numThreshold.TabIndex = 5;
            numThreshold.Value = new decimal(new int[] { 15, 0, 0, 0 });
            // 
            // labelDuration
            // 
            labelDuration.Location = new Point(36, 230);
            labelDuration.Name = "labelDuration";
            labelDuration.Size = new Size(290, 31);
            labelDuration.TabIndex = 6;
            labelDuration.Text = "Maximum spike duration (ms):";
            labelDuration.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numDuration
            // 
            numDuration.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numDuration.Location = new Point(332, 230);
            numDuration.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numDuration.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(120, 31);
            numDuration.TabIndex = 7;
            numDuration.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // chkIncludeButtons
            // 
            chkIncludeButtons.AutoSize = true;
            chkIncludeButtons.Location = new Point(36, 274);
            chkIncludeButtons.Name = "chkIncludeButtons";
            chkIncludeButtons.Size = new Size(630, 29);
            chkIncludeButtons.TabIndex = 8;
            chkIncludeButtons.Text = "Also filter buttons and POV hats (delays every press)";
            chkIncludeButtons.UseVisualStyleBackColor = true;
            // 
            // chkRecordRawInput
            // 
            chkRecordRawInput.AutoSize = true;
            chkRecordRawInput.Location = new Point(12, 330);
            chkRecordRawInput.Name = "chkRecordRawInput";
            chkRecordRawInput.Size = new Size(654, 29);
            chkRecordRawInput.TabIndex = 9;
            chkRecordRawInput.Text = "Record the last hour of raw axis input in memory";
            chkRecordRawInput.UseVisualStyleBackColor = true;
            // 
            // labelRecordHelp
            // 
            labelRecordHelp.Location = new Point(36, 364);
            labelRecordHelp.Name = "labelRecordHelp";
            labelRecordHelp.Size = new Size(630, 82);
            labelRecordHelp.TabIndex = 10;
            labelRecordHelp.Text = "Records every 10 ms, before the spike filter. Save it with File > Export Recorded Raw Input. Lost when JoyMap closes.";
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(332, 460);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(164, 34);
            btnOk.TabIndex = 11;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(502, 460);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(164, 34);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // OptionsForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(678, 506);
            Controls.Add(chkSpikeFilter);
            Controls.Add(labelMethod);
            Controls.Add(cbMethod);
            Controls.Add(labelMethodHelp);
            Controls.Add(labelThreshold);
            Controls.Add(numThreshold);
            Controls.Add(labelDuration);
            Controls.Add(numDuration);
            Controls.Add(chkIncludeButtons);
            Controls.Add(chkRecordRawInput);
            Controls.Add(labelRecordHelp);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OptionsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Options";
            ((System.ComponentModel.ISupportInitialize)numThreshold).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CheckBox chkSpikeFilter;
        private Label labelMethod;
        private ComboBox cbMethod;
        private Label labelMethodHelp;
        private Label labelThreshold;
        private NumericUpDown numThreshold;
        private Label labelDuration;
        private NumericUpDown numDuration;
        private CheckBox chkIncludeButtons;
        private CheckBox chkRecordRawInput;
        private Label labelRecordHelp;
        private Button btnOk;
        private Button btnCancel;
    }
}
