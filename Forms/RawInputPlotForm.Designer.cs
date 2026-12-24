namespace JoyMap.Forms
{
    partial class RawInputPlotForm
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
            components = new System.ComponentModel.Container();
            panelTools = new FlowLayoutPanel();
            chkFollow = new CheckBox();
            chkFitValues = new CheckBox();
            btnShowAll = new Button();
            labelHelp = new Label();
            panelPlots = new Panel();
            plots = new RawInputPlotControl();
            updateTimer = new System.Windows.Forms.Timer(components);
            panelTools.SuspendLayout();
            panelPlots.SuspendLayout();
            SuspendLayout();
            // 
            // panelTools
            // 
            panelTools.AutoSize = true;
            panelTools.Controls.Add(chkFollow);
            panelTools.Controls.Add(chkFitValues);
            panelTools.Controls.Add(btnShowAll);
            panelTools.Controls.Add(labelHelp);
            panelTools.Dock = DockStyle.Top;
            panelTools.Location = new Point(0, 0);
            panelTools.Name = "panelTools";
            panelTools.Padding = new Padding(6);
            panelTools.Size = new Size(1178, 58);
            panelTools.TabIndex = 0;
            // 
            // chkFollow
            // 
            chkFollow.Anchor = AnchorStyles.Left;
            chkFollow.AutoSize = true;
            chkFollow.Checked = true;
            chkFollow.CheckState = CheckState.Checked;
            chkFollow.Location = new Point(9, 14);
            chkFollow.Name = "chkFollow";
            chkFollow.Size = new Size(175, 29);
            chkFollow.TabIndex = 0;
            chkFollow.Text = "Follow latest input";
            chkFollow.UseVisualStyleBackColor = true;
            chkFollow.CheckedChanged += chkFollow_CheckedChanged;
            // 
            // chkFitValues
            // 
            chkFitValues.Anchor = AnchorStyles.Left;
            chkFitValues.AutoSize = true;
            chkFitValues.Location = new Point(190, 14);
            chkFitValues.Name = "chkFitValues";
            chkFitValues.Size = new Size(200, 29);
            chkFitValues.TabIndex = 1;
            chkFitValues.Text = "Fit height to values";
            chkFitValues.UseVisualStyleBackColor = true;
            chkFitValues.CheckedChanged += chkFitValues_CheckedChanged;
            // 
            // btnShowAll
            // 
            btnShowAll.Anchor = AnchorStyles.Left;
            btnShowAll.Location = new Point(396, 9);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(150, 34);
            btnShowAll.TabIndex = 2;
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // labelHelp
            // 
            labelHelp.Anchor = AnchorStyles.Left;
            labelHelp.AutoSize = true;
            labelHelp.Location = new Point(552, 16);
            labelHelp.Name = "labelHelp";
            labelHelp.Size = new Size(400, 25);
            labelHelp.TabIndex = 3;
            labelHelp.Text = "Mouse wheel: zoom.  Drag: move through time.  Values are in percent.";
            // 
            // panelPlots
            // 
            panelPlots.AutoScroll = true;
            panelPlots.Controls.Add(plots);
            panelPlots.Dock = DockStyle.Fill;
            panelPlots.Location = new Point(0, 58);
            panelPlots.Name = "panelPlots";
            panelPlots.Size = new Size(1178, 686);
            panelPlots.TabIndex = 1;
            panelPlots.Resize += panelPlots_Resize;
            // 
            // plots
            // 
            plots.Dock = DockStyle.Top;
            plots.Location = new Point(0, 0);
            plots.Name = "plots";
            plots.Size = new Size(1178, 686);
            plots.TabIndex = 0;
            plots.FollowChanged += plots_FollowChanged;
            // 
            // updateTimer
            // 
            updateTimer.Interval = 100;
            updateTimer.Tick += updateTimer_Tick;
            // 
            // RawInputPlotForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 744);
            Controls.Add(panelPlots);
            Controls.Add(panelTools);
            MinimumSize = new Size(600, 400);
            Name = "RawInputPlotForm";
            Text = "Recorded Raw Input";
            panelTools.ResumeLayout(false);
            panelTools.PerformLayout();
            panelPlots.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel panelTools;
        private CheckBox chkFollow;
        private CheckBox chkFitValues;
        private Button btnShowAll;
        private Label labelHelp;
        private Panel panelPlots;
        private RawInputPlotControl plots;
        private System.Windows.Forms.Timer updateTimer;
    }
}
