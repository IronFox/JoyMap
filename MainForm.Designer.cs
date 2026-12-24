namespace JoyMap
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ListViewItem listViewItem1 = new ListViewItem("Move Horizontal");
            ListViewItem listViewItem2 = new ListViewItem("Move Vertical");
            ListViewItem listViewItem3 = new ListViewItem("Look Horizontal");
            ListViewItem listViewItem4 = new ListViewItem("Look Vertical");
            ListViewItem listViewItem5 = new ListViewItem("Trigger Left");
            ListViewItem listViewItem6 = new ListViewItem("Trigger Right");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            mainMenu = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            saveDebugOnlyToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripSeparator();
            editControllerFamiliesToolStripMenuItem = new ToolStripMenuItem();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            plotRawInputToolStripMenuItem = new ToolStripMenuItem();
            exportRawInputToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripSeparator();
            quitToolStripMenuItem = new ToolStripMenuItem();
            profilesToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            newEmptyToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItemDeleteProfileSep = new ToolStripSeparator();
            deleteCurrentProfileMenuItem = new ToolStripMenuItem();
            toolStripMenuItemProfileUndoSep = new ToolStripSeparator();
            profileUndoMenuItem = new ToolStripMenuItem();
            profileRedoMenuItem = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripSeparator();
            runOnlyWhenGameIsFocusedToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            undoToolStripMenuItem = new ToolStripMenuItem();
            redoToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            cbProfile = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            textProfileName = new TextBox();
            label3 = new Label();
            textProcessNameRegex = new TextBox();
            btnAddPickWindow = new Button();
            eventListView = new ListView();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            eventContextMenu = new ContextMenuStrip(components);
            newToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripSeparator();
            selectAllToolStripMenuItem = new ToolStripMenuItem();
            moveSelectedDownToolStripMenuItem = new ToolStripMenuItem();
            moveSelectedUpToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            editSelectedToolStripMenuItem = new ToolStripMenuItem();
            suspendSelectedToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripSeparator();
            copySelectedToolStripMenuItem = new ToolStripMenuItem();
            copyAllToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            pasteOverToolStripMenuItem = new ToolStripMenuItem();
            pasteInsertToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            label4 = new Label();
            btnUp = new Button();
            btnDown = new Button();
            notifyIcon1 = new NotifyIcon(components);
            statusTimer = new System.Windows.Forms.Timer(components);
            btnDeleteCurrentProfile = new Button();
            textWindowNameRegex = new TextBox();
            label5 = new Label();
            tabControl = new TabControl();
            tabEvents = new TabPage();
            tabGlobalStatuses = new TabPage();
            labelGlobalStatuses = new Label();
            globalStatusListView = new ListView();
            columnHeaderGsName = new ColumnHeader();
            columnHeaderGsId = new ColumnHeader();
            columnHeaderGsMode = new ColumnHeader();
            columnHeaderGsActive = new ColumnHeader();
            gsContextMenu = new ContextMenuStrip(components);
            gsNewMenuItem = new ToolStripMenuItem();
            toolStripMenuItem13 = new ToolStripSeparator();
            gsEditMenuItem = new ToolStripMenuItem();
            toolStripMenuItem14 = new ToolStripSeparator();
            gsDeleteMenuItem = new ToolStripMenuItem();
            toolStripMenuItem15 = new ToolStripSeparator();
            gsResetCounterMenuItem = new ToolStripMenuItem();
            toolStripMenuItem17 = new ToolStripSeparator();
            gsCopySelectedMenuItem = new ToolStripMenuItem();
            gsCopyAllMenuItem = new ToolStripMenuItem();
            toolStripMenuItem18 = new ToolStripSeparator();
            gsPasteOverMenuItem = new ToolStripMenuItem();
            gsPasteInsertMenuItem = new ToolStripMenuItem();
            tabModes = new TabPage();
            labelModeGroups = new Label();
            modeGroupListView = new ListView();
            columnHeaderMgName = new ColumnHeader();
            columnHeaderMgId = new ColumnHeader();
            columnHeaderMgActive = new ColumnHeader();
            mgContextMenu = new ContextMenuStrip(components);
            mgNewMenuItem = new ToolStripMenuItem();
            toolStripMgSep1 = new ToolStripSeparator();
            mgEditMenuItem = new ToolStripMenuItem();
            toolStripMgSep2 = new ToolStripSeparator();
            mgDeleteMenuItem = new ToolStripMenuItem();
            toolStripMgSep3 = new ToolStripSeparator();
            mgCopySelectedMenuItem = new ToolStripMenuItem();
            toolStripMgSep4 = new ToolStripSeparator();
            mgPasteOverMenuItem = new ToolStripMenuItem();
            mgPasteInsertMenuItem = new ToolStripMenuItem();
            tabXBox = new TabPage();
            bindingListView = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            bindingContextMenu = new ContextMenuStrip(components);
            tsmEditBinding = new ToolStripMenuItem();
            toolStripMenuItem12 = new ToolStripSeparator();
            tsmSelectAllBindings = new ToolStripMenuItem();
            toolStripMenuItem9 = new ToolStripSeparator();
            tsmCopyAllBindings = new ToolStripMenuItem();
            tsmCopyBinding = new ToolStripMenuItem();
            toolStripMenuItem16 = new ToolStripSeparator();
            tsmPasteBinding = new ToolStripMenuItem();
            toolStripMenuItem11 = new ToolStripSeparator();
            tsmUnbind = new ToolStripMenuItem();
            tsmSuspendBinding = new ToolStripMenuItem();
            label6 = new Label();
            tabNotes = new TabPage();
            textNotes = new TextBox();
            tabSettings = new TabPage();
            chkHideControllers = new CheckBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            mainMenu.SuspendLayout();
            eventContextMenu.SuspendLayout();
            tabControl.SuspendLayout();
            tabEvents.SuspendLayout();
            tabGlobalStatuses.SuspendLayout();
            gsContextMenu.SuspendLayout();
            tabModes.SuspendLayout();
            mgContextMenu.SuspendLayout();
            tabXBox.SuspendLayout();
            bindingContextMenu.SuspendLayout();
            tabNotes.SuspendLayout();
            tabSettings.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenu
            // 
            mainMenu.ImageScalingSize = new Size(24, 24);
            mainMenu.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, profilesToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem });
            mainMenu.Location = new Point(0, 0);
            mainMenu.Name = "mainMenu";
            mainMenu.Size = new Size(1223, 33);
            mainMenu.TabIndex = 2;
            mainMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saveDebugOnlyToolStripMenuItem, toolStripMenuItem6, editControllerFamiliesToolStripMenuItem, optionsToolStripMenuItem, plotRawInputToolStripMenuItem, exportRawInputToolStripMenuItem, toolStripMenuItem8, quitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(54, 29);
            fileToolStripMenuItem.Text = "File";
            fileToolStripMenuItem.DropDownOpening += fileToolStripMenuItem_DropDownOpening;
            // 
            // saveDebugOnlyToolStripMenuItem
            // 
            saveDebugOnlyToolStripMenuItem.Name = "saveDebugOnlyToolStripMenuItem";
            saveDebugOnlyToolStripMenuItem.Size = new Size(311, 34);
            saveDebugOnlyToolStripMenuItem.Text = "Save (Debug Only)";
            saveDebugOnlyToolStripMenuItem.Click += saveDebugOnlyToolStripMenuItem_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(308, 6);
            // 
            // editControllerFamiliesToolStripMenuItem
            // 
            editControllerFamiliesToolStripMenuItem.Name = "editControllerFamiliesToolStripMenuItem";
            editControllerFamiliesToolStripMenuItem.Size = new Size(311, 34);
            editControllerFamiliesToolStripMenuItem.Text = "Edit Controller Families ...";
            editControllerFamiliesToolStripMenuItem.Click += editControllerFamiliesToolStripMenuItem_Click;
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(311, 34);
            optionsToolStripMenuItem.Text = "Options ...";
            optionsToolStripMenuItem.Click += optionsToolStripMenuItem_Click;
            // 
            // plotRawInputToolStripMenuItem
            // 
            plotRawInputToolStripMenuItem.Name = "plotRawInputToolStripMenuItem";
            plotRawInputToolStripMenuItem.Size = new Size(311, 34);
            plotRawInputToolStripMenuItem.Text = "Plot Recorded Raw Input ...";
            plotRawInputToolStripMenuItem.Click += plotRawInputToolStripMenuItem_Click;
            // 
            // exportRawInputToolStripMenuItem
            // 
            exportRawInputToolStripMenuItem.Name = "exportRawInputToolStripMenuItem";
            exportRawInputToolStripMenuItem.Size = new Size(311, 34);
            exportRawInputToolStripMenuItem.Text = "Export Recorded Raw Input ...";
            exportRawInputToolStripMenuItem.Click += exportRawInputToolStripMenuItem_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(308, 6);
            // 
            // quitToolStripMenuItem
            // 
            quitToolStripMenuItem.Name = "quitToolStripMenuItem";
            quitToolStripMenuItem.Size = new Size(311, 34);
            quitToolStripMenuItem.Text = "Quit";
            quitToolStripMenuItem.Click += quitToolStripMenuItem_Click;
            // 
            // profilesToolStripMenuItem
            // 
            profilesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, newEmptyToolStripMenuItem, toolStripMenuItemDeleteProfileSep, deleteCurrentProfileMenuItem, toolStripMenuItemProfileUndoSep, profileUndoMenuItem, profileRedoMenuItem, toolStripMenuItem5, runOnlyWhenGameIsFocusedToolStripMenuItem });
            profilesToolStripMenuItem.Name = "profilesToolStripMenuItem";
            profilesToolStripMenuItem.Size = new Size(86, 29);
            profilesToolStripMenuItem.Text = "Profiles";
            profilesToolStripMenuItem.DropDownOpening += profilesToolStripMenuItem_DropDownOpening;
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(373, 34);
            newToolStripMenuItem.Text = "New from Window ...";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // newEmptyToolStripMenuItem
            // 
            newEmptyToolStripMenuItem.Name = "newEmptyToolStripMenuItem";
            newEmptyToolStripMenuItem.Size = new Size(373, 34);
            newEmptyToolStripMenuItem.Text = "New Empty";
            newEmptyToolStripMenuItem.Click += newEmptyToolStripMenuItem_Click;
            // 
            // toolStripMenuItemDeleteProfileSep
            // 
            toolStripMenuItemDeleteProfileSep.Name = "toolStripMenuItemDeleteProfileSep";
            toolStripMenuItemDeleteProfileSep.Size = new Size(370, 6);
            // 
            // deleteCurrentProfileMenuItem
            // 
            deleteCurrentProfileMenuItem.Name = "deleteCurrentProfileMenuItem";
            deleteCurrentProfileMenuItem.Size = new Size(373, 34);
            deleteCurrentProfileMenuItem.Text = "Delete Current Profile ...";
            deleteCurrentProfileMenuItem.Click += deleteCurrentProfileMenuItem_Click;
            // 
            // toolStripMenuItemProfileUndoSep
            // 
            toolStripMenuItemProfileUndoSep.Name = "toolStripMenuItemProfileUndoSep";
            toolStripMenuItemProfileUndoSep.Size = new Size(370, 6);
            // 
            // profileUndoMenuItem
            // 
            profileUndoMenuItem.Name = "profileUndoMenuItem";
            profileUndoMenuItem.Size = new Size(373, 34);
            profileUndoMenuItem.Text = "Undo";
            profileUndoMenuItem.Click += profileUndoMenuItem_Click;
            // 
            // profileRedoMenuItem
            // 
            profileRedoMenuItem.Name = "profileRedoMenuItem";
            profileRedoMenuItem.Size = new Size(373, 34);
            profileRedoMenuItem.Text = "Redo";
            profileRedoMenuItem.Click += profileRedoMenuItem_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(370, 6);
            // 
            // runOnlyWhenGameIsFocusedToolStripMenuItem
            // 
            runOnlyWhenGameIsFocusedToolStripMenuItem.Checked = true;
            runOnlyWhenGameIsFocusedToolStripMenuItem.CheckOnClick = true;
            runOnlyWhenGameIsFocusedToolStripMenuItem.CheckState = CheckState.Checked;
            runOnlyWhenGameIsFocusedToolStripMenuItem.Name = "runOnlyWhenGameIsFocusedToolStripMenuItem";
            runOnlyWhenGameIsFocusedToolStripMenuItem.Size = new Size(373, 34);
            runOnlyWhenGameIsFocusedToolStripMenuItem.Text = "Run Only when Game is Focused";
            runOnlyWhenGameIsFocusedToolStripMenuItem.CheckedChanged += runOnlyWhenGameIsFocusedToolStripMenuItem_CheckedChanged;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { undoToolStripMenuItem, redoToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(58, 29);
            editToolStripMenuItem.Text = "Edit";
            editToolStripMenuItem.DropDownOpening += editToolStripMenuItem_DropDownOpening;
            // 
            // undoToolStripMenuItem
            // 
            undoToolStripMenuItem.Name = "undoToolStripMenuItem";
            undoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Z;
            undoToolStripMenuItem.Size = new Size(219, 34);
            undoToolStripMenuItem.Text = "Undo";
            undoToolStripMenuItem.Click += undoToolStripMenuItem_Click;
            // 
            // redoToolStripMenuItem
            // 
            redoToolStripMenuItem.Name = "redoToolStripMenuItem";
            redoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Y;
            redoToolStripMenuItem.Size = new Size(219, 34);
            redoToolStripMenuItem.Text = "Redo";
            redoToolStripMenuItem.Click += redoToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(65, 29);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(181, 34);
            aboutToolStripMenuItem.Text = "About ...";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // cbProfile
            // 
            cbProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProfile.FormattingEnabled = true;
            cbProfile.Location = new Point(84, 36);
            cbProfile.Name = "cbProfile";
            cbProfile.Size = new Size(1127, 33);
            cbProfile.TabIndex = 3;
            cbProfile.SelectedIndexChanged += cbProfile_SelectedIndexChanged;
            cbProfile.KeyDown += GlobalShortcuts;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 4;
            label1.Text = "Profile:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 95);
            label2.Name = "label2";
            label2.Size = new Size(63, 25);
            label2.TabIndex = 5;
            label2.Text = "Name:";
            // 
            // textProfileName
            // 
            textProfileName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textProfileName.Enabled = false;
            textProfileName.Location = new Point(81, 92);
            textProfileName.Name = "textProfileName";
            textProfileName.Size = new Size(1012, 31);
            textProfileName.TabIndex = 6;
            textProfileName.TextChanged += textProfileName_TextChanged;
            textProfileName.KeyDown += GlobalShortcuts;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 131);
            label3.Name = "label3";
            label3.Size = new Size(173, 25);
            label3.TabIndex = 7;
            label3.Text = "Process name regex:";
            // 
            // textProcessNameRegex
            // 
            textProcessNameRegex.Enabled = false;
            textProcessNameRegex.Location = new Point(191, 128);
            textProcessNameRegex.Name = "textProcessNameRegex";
            textProcessNameRegex.Size = new Size(377, 31);
            textProcessNameRegex.TabIndex = 8;
            textProcessNameRegex.TextChanged += textProcessNameRegex_TextChanged;
            textProcessNameRegex.KeyDown += GlobalShortcuts;
            // 
            // btnAddPickWindow
            // 
            btnAddPickWindow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddPickWindow.Enabled = false;
            btnAddPickWindow.Location = new Point(1099, 126);
            btnAddPickWindow.Name = "btnAddPickWindow";
            btnAddPickWindow.Size = new Size(112, 34);
            btnAddPickWindow.TabIndex = 9;
            btnAddPickWindow.Text = "Pick ...";
            btnAddPickWindow.UseVisualStyleBackColor = true;
            btnAddPickWindow.Click += btnAddPickWindow_Click;
            btnAddPickWindow.KeyDown += GlobalShortcuts;
            // 
            // eventListView
            // 
            eventListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            eventListView.Columns.AddRange(new ColumnHeader[] { columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            eventListView.FullRowSelect = true;
            eventListView.Location = new Point(6, 33);
            eventListView.Name = "eventListView";
            eventListView.Size = new Size(1127, 559);
            eventListView.TabIndex = 10;
            eventListView.UseCompatibleStateImageBehavior = false;
            eventListView.View = View.Details;
            eventListView.SelectedIndexChanged += eventListView_SelectedIndexChanged;
            eventListView.DoubleClick += eventListView_DoubleClick;
            eventListView.KeyDown += GlobalShortcuts;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Name";
            columnHeader2.Width = 400;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Trigger(s)";
            columnHeader3.Width = 300;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Action(s)";
            columnHeader4.Width = 300;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Active";
            columnHeader5.Width = 110;
            // 
            // eventContextMenu
            // 
            eventContextMenu.ImageScalingSize = new Size(24, 24);
            eventContextMenu.Items.AddRange(new ToolStripItem[] { newToolStripMenuItem1, toolStripMenuItem4, selectAllToolStripMenuItem, moveSelectedDownToolStripMenuItem, moveSelectedUpToolStripMenuItem, toolStripMenuItem2, editSelectedToolStripMenuItem, suspendSelectedToolStripMenuItem, toolStripMenuItem7, copySelectedToolStripMenuItem, copyAllToolStripMenuItem, toolStripMenuItem1, pasteOverToolStripMenuItem, pasteInsertToolStripMenuItem, toolStripMenuItem3, deleteToolStripMenuItem });
            eventContextMenu.Name = "eventContextMenu";
            eventContextMenu.Size = new Size(351, 386);
            eventContextMenu.Opening += eventContextMenu_Opening;
            // 
            // newToolStripMenuItem1
            // 
            newToolStripMenuItem1.Name = "newToolStripMenuItem1";
            newToolStripMenuItem1.Size = new Size(350, 32);
            newToolStripMenuItem1.Text = "New ...";
            newToolStripMenuItem1.Click += newToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(347, 6);
            // 
            // selectAllToolStripMenuItem
            // 
            selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            selectAllToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            selectAllToolStripMenuItem.Size = new Size(350, 32);
            selectAllToolStripMenuItem.Text = "Select All";
            selectAllToolStripMenuItem.Click += selectAllToolStripMenuItem_Click;
            // 
            // moveSelectedDownToolStripMenuItem
            // 
            moveSelectedDownToolStripMenuItem.Name = "moveSelectedDownToolStripMenuItem";
            moveSelectedDownToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Down;
            moveSelectedDownToolStripMenuItem.Size = new Size(350, 32);
            moveSelectedDownToolStripMenuItem.Text = "Move Selected Down";
            moveSelectedDownToolStripMenuItem.Click += btnDown_Click;
            // 
            // moveSelectedUpToolStripMenuItem
            // 
            moveSelectedUpToolStripMenuItem.Name = "moveSelectedUpToolStripMenuItem";
            moveSelectedUpToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Up;
            moveSelectedUpToolStripMenuItem.Size = new Size(350, 32);
            moveSelectedUpToolStripMenuItem.Text = "Move Selected Up";
            moveSelectedUpToolStripMenuItem.Click += btnUp_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(347, 6);
            // 
            // editSelectedToolStripMenuItem
            // 
            editSelectedToolStripMenuItem.Name = "editSelectedToolStripMenuItem";
            editSelectedToolStripMenuItem.Size = new Size(350, 32);
            editSelectedToolStripMenuItem.Text = "Edit Selected (double click) ...";
            editSelectedToolStripMenuItem.Click += editSelectedToolStripMenuItem_Click;
            // 
            // suspendSelectedToolStripMenuItem
            // 
            suspendSelectedToolStripMenuItem.Name = "suspendSelectedToolStripMenuItem";
            suspendSelectedToolStripMenuItem.Size = new Size(350, 32);
            suspendSelectedToolStripMenuItem.Text = "(Un)Suspend Selected";
            suspendSelectedToolStripMenuItem.Click += suspendSelectedToolStripMenuItem_Click;
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(347, 6);
            // 
            // copySelectedToolStripMenuItem
            // 
            copySelectedToolStripMenuItem.Name = "copySelectedToolStripMenuItem";
            copySelectedToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            copySelectedToolStripMenuItem.Size = new Size(350, 32);
            copySelectedToolStripMenuItem.Text = "Copy Selected";
            copySelectedToolStripMenuItem.Click += copySelectedToolStripMenuItem_Click;
            // 
            // copyAllToolStripMenuItem
            // 
            copyAllToolStripMenuItem.Name = "copyAllToolStripMenuItem";
            copyAllToolStripMenuItem.Size = new Size(350, 32);
            copyAllToolStripMenuItem.Text = "Copy All";
            copyAllToolStripMenuItem.Click += copyAllToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(347, 6);
            // 
            // pasteOverToolStripMenuItem
            // 
            pasteOverToolStripMenuItem.Name = "pasteOverToolStripMenuItem";
            pasteOverToolStripMenuItem.Size = new Size(350, 32);
            pasteOverToolStripMenuItem.Text = "Paste Over";
            pasteOverToolStripMenuItem.Click += pasteOverToolStripMenuItem_Click;
            // 
            // pasteInsertToolStripMenuItem
            // 
            pasteInsertToolStripMenuItem.Name = "pasteInsertToolStripMenuItem";
            pasteInsertToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            pasteInsertToolStripMenuItem.Size = new Size(350, 32);
            pasteInsertToolStripMenuItem.Text = "Paste Insert";
            pasteInsertToolStripMenuItem.Click += pasteInsertToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(347, 6);
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.ShortcutKeys = Keys.Delete;
            deleteToolStripMenuItem.Size = new Size(350, 32);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 5);
            label4.Name = "label4";
            label4.Size = new Size(67, 25);
            label4.TabIndex = 11;
            label4.Text = "Events:";
            // 
            // btnUp
            // 
            btnUp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUp.Enabled = false;
            btnUp.Font = new Font("Segoe UI", 30F);
            btnUp.Location = new Point(1139, 33);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(70, 264);
            btnUp.TabIndex = 12;
            btnUp.Text = "↑";
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            btnUp.KeyDown += GlobalShortcuts;
            // 
            // btnDown
            // 
            btnDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDown.Enabled = false;
            btnDown.Font = new Font("Segoe UI", 30F);
            btnDown.Location = new Point(1139, 328);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(70, 264);
            btnDown.TabIndex = 13;
            btnDown.Text = "↓";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            btnDown.KeyDown += GlobalShortcuts;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // statusTimer
            // 
            statusTimer.Enabled = true;
            statusTimer.Interval = 200;
            statusTimer.Tick += statusTimer_Tick;
            // 
            // btnDeleteCurrentProfile
            // 
            btnDeleteCurrentProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteCurrentProfile.Enabled = false;
            btnDeleteCurrentProfile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDeleteCurrentProfile.Location = new Point(1099, 92);
            btnDeleteCurrentProfile.Name = "btnDeleteCurrentProfile";
            btnDeleteCurrentProfile.Size = new Size(112, 34);
            btnDeleteCurrentProfile.TabIndex = 14;
            btnDeleteCurrentProfile.Text = "Delete";
            btnDeleteCurrentProfile.UseVisualStyleBackColor = true;
            btnDeleteCurrentProfile.Click += btnDeleteCurrentProfile_Click;
            // 
            // textWindowNameRegex
            // 
            textWindowNameRegex.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textWindowNameRegex.Enabled = false;
            textWindowNameRegex.Location = new Point(753, 128);
            textWindowNameRegex.Name = "textWindowNameRegex";
            textWindowNameRegex.Size = new Size(340, 31);
            textWindowNameRegex.TabIndex = 16;
            textWindowNameRegex.TextChanged += textWindowRegex_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(574, 131);
            label5.Name = "label5";
            label5.Size = new Size(179, 25);
            label5.TabIndex = 15;
            label5.Text = "Window name regex:";
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabEvents);
            tabControl.Controls.Add(tabGlobalStatuses);
            tabControl.Controls.Add(tabModes);
            tabControl.Controls.Add(tabXBox);
            tabControl.Controls.Add(tabNotes);
            tabControl.Controls.Add(tabSettings);
            tabControl.Location = new Point(0, 179);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1223, 636);
            tabControl.TabIndex = 17;
            tabControl.KeyDown += GlobalShortcuts;
            // 
            // tabEvents
            // 
            tabEvents.Controls.Add(label4);
            tabEvents.Controls.Add(eventListView);
            tabEvents.Controls.Add(btnUp);
            tabEvents.Controls.Add(btnDown);
            tabEvents.Location = new Point(4, 34);
            tabEvents.Name = "tabEvents";
            tabEvents.Padding = new Padding(3);
            tabEvents.Size = new Size(1215, 598);
            tabEvents.TabIndex = 0;
            tabEvents.Text = "Events";
            // 
            // tabGlobalStatuses
            // 
            tabGlobalStatuses.Controls.Add(labelGlobalStatuses);
            tabGlobalStatuses.Controls.Add(globalStatusListView);
            tabGlobalStatuses.Location = new Point(4, 34);
            tabGlobalStatuses.Name = "tabGlobalStatuses";
            tabGlobalStatuses.Padding = new Padding(3);
            tabGlobalStatuses.Size = new Size(1215, 598);
            tabGlobalStatuses.TabIndex = 3;
            tabGlobalStatuses.Text = "Global Statuses";
            // 
            // labelGlobalStatuses
            // 
            labelGlobalStatuses.AutoSize = true;
            labelGlobalStatuses.Location = new Point(6, 5);
            labelGlobalStatuses.Name = "labelGlobalStatuses";
            labelGlobalStatuses.Size = new Size(137, 25);
            labelGlobalStatuses.TabIndex = 1;
            labelGlobalStatuses.Text = "Global Statuses:";
            // 
            // globalStatusListView
            // 
            globalStatusListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            globalStatusListView.Columns.AddRange(new ColumnHeader[] { columnHeaderGsName, columnHeaderGsId, columnHeaderGsMode, columnHeaderGsActive });
            globalStatusListView.ContextMenuStrip = gsContextMenu;
            globalStatusListView.FullRowSelect = true;
            globalStatusListView.Location = new Point(6, 33);
            globalStatusListView.Name = "globalStatusListView";
            globalStatusListView.Size = new Size(1199, 559);
            globalStatusListView.TabIndex = 0;
            globalStatusListView.UseCompatibleStateImageBehavior = false;
            globalStatusListView.View = View.Details;
            globalStatusListView.DoubleClick += globalStatusListView_DoubleClick;
            globalStatusListView.KeyDown += GlobalShortcuts;
            // 
            // columnHeaderGsName
            // 
            columnHeaderGsName.Text = "Name";
            columnHeaderGsName.Width = 400;
            // 
            // columnHeaderGsId
            // 
            columnHeaderGsId.Text = "ID";
            columnHeaderGsId.Width = 80;
            // 
            // columnHeaderGsMode
            // 
            columnHeaderGsMode.Text = "Mode";
            columnHeaderGsMode.Width = 300;
            // 
            // columnHeaderGsActive
            // 
            columnHeaderGsActive.Text = "Active";
            columnHeaderGsActive.Width = 100;
            // 
            // gsContextMenu
            // 
            gsContextMenu.ImageScalingSize = new Size(24, 24);
            gsContextMenu.Items.AddRange(new ToolStripItem[] { gsNewMenuItem, toolStripMenuItem13, gsEditMenuItem, toolStripMenuItem14, gsDeleteMenuItem, toolStripMenuItem15, gsResetCounterMenuItem, toolStripMenuItem17, gsCopySelectedMenuItem, gsCopyAllMenuItem, toolStripMenuItem18, gsPasteOverMenuItem, gsPasteInsertMenuItem });
            gsContextMenu.Name = "gsContextMenu";
            gsContextMenu.Size = new Size(312, 290);
            gsContextMenu.Opening += gsContextMenu_Opening;
            // 
            // gsNewMenuItem
            // 
            gsNewMenuItem.Name = "gsNewMenuItem";
            gsNewMenuItem.Size = new Size(311, 32);
            gsNewMenuItem.Text = "New ...";
            gsNewMenuItem.Click += gsNewMenuItem_Click;
            // 
            // toolStripMenuItem13
            // 
            toolStripMenuItem13.Name = "toolStripMenuItem13";
            toolStripMenuItem13.Size = new Size(308, 6);
            // 
            // gsEditMenuItem
            // 
            gsEditMenuItem.Name = "gsEditMenuItem";
            gsEditMenuItem.Size = new Size(311, 32);
            gsEditMenuItem.Text = "Edit Selected (double click) ...";
            gsEditMenuItem.Click += gsEditMenuItem_Click;
            // 
            // toolStripMenuItem14
            // 
            toolStripMenuItem14.Name = "toolStripMenuItem14";
            toolStripMenuItem14.Size = new Size(308, 6);
            // 
            // gsDeleteMenuItem
            // 
            gsDeleteMenuItem.Name = "gsDeleteMenuItem";
            gsDeleteMenuItem.ShortcutKeys = Keys.Delete;
            gsDeleteMenuItem.Size = new Size(311, 32);
            gsDeleteMenuItem.Text = "Delete";
            gsDeleteMenuItem.Click += gsDeleteMenuItem_Click;
            // 
            // toolStripMenuItem15
            // 
            toolStripMenuItem15.Name = "toolStripMenuItem15";
            toolStripMenuItem15.Size = new Size(308, 6);
            // 
            // gsResetCounterMenuItem
            // 
            gsResetCounterMenuItem.Name = "gsResetCounterMenuItem";
            gsResetCounterMenuItem.Size = new Size(311, 32);
            gsResetCounterMenuItem.Text = "Reset ID Counter";
            gsResetCounterMenuItem.Click += gsResetCounterMenuItem_Click;
            // 
            // toolStripMenuItem17
            // 
            toolStripMenuItem17.Name = "toolStripMenuItem17";
            toolStripMenuItem17.Size = new Size(308, 6);
            // 
            // gsCopySelectedMenuItem
            // 
            gsCopySelectedMenuItem.Name = "gsCopySelectedMenuItem";
            gsCopySelectedMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            gsCopySelectedMenuItem.Size = new Size(311, 32);
            gsCopySelectedMenuItem.Text = "Copy Selected";
            gsCopySelectedMenuItem.Click += gsCopySelectedMenuItem_Click;
            // 
            // gsCopyAllMenuItem
            // 
            gsCopyAllMenuItem.Name = "gsCopyAllMenuItem";
            gsCopyAllMenuItem.Size = new Size(311, 32);
            gsCopyAllMenuItem.Text = "Copy All";
            gsCopyAllMenuItem.Click += gsCopyAllMenuItem_Click;
            // 
            // toolStripMenuItem18
            // 
            toolStripMenuItem18.Name = "toolStripMenuItem18";
            toolStripMenuItem18.Size = new Size(308, 6);
            // 
            // gsPasteOverMenuItem
            // 
            gsPasteOverMenuItem.Name = "gsPasteOverMenuItem";
            gsPasteOverMenuItem.Size = new Size(311, 32);
            gsPasteOverMenuItem.Text = "Paste Over";
            gsPasteOverMenuItem.Click += gsPasteOverMenuItem_Click;
            // 
            // gsPasteInsertMenuItem
            // 
            gsPasteInsertMenuItem.Name = "gsPasteInsertMenuItem";
            gsPasteInsertMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            gsPasteInsertMenuItem.Size = new Size(311, 32);
            gsPasteInsertMenuItem.Text = "Paste Insert";
            gsPasteInsertMenuItem.Click += gsPasteInsertMenuItem_Click;
            // 
            // tabModes
            // 
            tabModes.Controls.Add(labelModeGroups);
            tabModes.Controls.Add(modeGroupListView);
            tabModes.Location = new Point(4, 34);
            tabModes.Name = "tabModes";
            tabModes.Padding = new Padding(3);
            tabModes.Size = new Size(1215, 598);
            tabModes.TabIndex = 4;
            tabModes.Text = "Modes";
            // 
            // labelModeGroups
            // 
            labelModeGroups.AutoSize = true;
            labelModeGroups.Location = new Point(6, 5);
            labelModeGroups.Name = "labelModeGroups";
            labelModeGroups.Size = new Size(126, 25);
            labelModeGroups.TabIndex = 1;
            labelModeGroups.Text = "Mode Groups:";
            // 
            // modeGroupListView
            // 
            modeGroupListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            modeGroupListView.Columns.AddRange(new ColumnHeader[] { columnHeaderMgName, columnHeaderMgId, columnHeaderMgActive });
            modeGroupListView.ContextMenuStrip = mgContextMenu;
            modeGroupListView.FullRowSelect = true;
            modeGroupListView.Location = new Point(6, 33);
            modeGroupListView.Name = "modeGroupListView";
            modeGroupListView.Size = new Size(1199, 559);
            modeGroupListView.TabIndex = 0;
            modeGroupListView.UseCompatibleStateImageBehavior = false;
            modeGroupListView.View = View.Details;
            modeGroupListView.DoubleClick += modeGroupListView_DoubleClick;
            modeGroupListView.KeyDown += GlobalShortcuts;
            // 
            // columnHeaderMgName
            // 
            columnHeaderMgName.Text = "Name";
            columnHeaderMgName.Width = 400;
            // 
            // columnHeaderMgId
            // 
            columnHeaderMgId.Text = "ID";
            columnHeaderMgId.Width = 80;
            // 
            // columnHeaderMgActive
            // 
            columnHeaderMgActive.Text = "Active Mode";
            columnHeaderMgActive.Width = 300;
            // 
            // mgContextMenu
            // 
            mgContextMenu.ImageScalingSize = new Size(24, 24);
            mgContextMenu.Items.AddRange(new ToolStripItem[] { mgNewMenuItem, toolStripMgSep1, mgEditMenuItem, toolStripMgSep2, mgDeleteMenuItem, toolStripMgSep3, mgCopySelectedMenuItem, toolStripMgSep4, mgPasteOverMenuItem, mgPasteInsertMenuItem });
            mgContextMenu.Name = "mgContextMenu";
            mgContextMenu.Size = new Size(312, 112);
            mgContextMenu.Opening += mgContextMenu_Opening;
            // 
            // mgNewMenuItem
            // 
            mgNewMenuItem.Name = "mgNewMenuItem";
            mgNewMenuItem.Size = new Size(311, 32);
            mgNewMenuItem.Text = "New ...";
            mgNewMenuItem.Click += mgNewMenuItem_Click;
            // 
            // toolStripMgSep1
            // 
            toolStripMgSep1.Name = "toolStripMgSep1";
            toolStripMgSep1.Size = new Size(308, 6);
            // 
            // mgEditMenuItem
            // 
            mgEditMenuItem.Name = "mgEditMenuItem";
            mgEditMenuItem.Size = new Size(311, 32);
            mgEditMenuItem.Text = "Edit Selected (double click) ...";
            mgEditMenuItem.Click += mgEditMenuItem_Click;
            // 
            // toolStripMgSep2
            // 
            toolStripMgSep2.Name = "toolStripMgSep2";
            toolStripMgSep2.Size = new Size(308, 6);
            // 
            // mgDeleteMenuItem
            // 
            mgDeleteMenuItem.Name = "mgDeleteMenuItem";
            mgDeleteMenuItem.ShortcutKeys = Keys.Delete;
            mgDeleteMenuItem.Size = new Size(311, 32);
            mgDeleteMenuItem.Text = "Delete";
            mgDeleteMenuItem.Click += mgDeleteMenuItem_Click;
            // 
            // toolStripMgSep3
            // 
            toolStripMgSep3.Name = "toolStripMgSep3";
            toolStripMgSep3.Size = new Size(308, 6);
            // 
            // mgCopySelectedMenuItem
            // 
            mgCopySelectedMenuItem.Name = "mgCopySelectedMenuItem";
            mgCopySelectedMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            mgCopySelectedMenuItem.Size = new Size(311, 32);
            mgCopySelectedMenuItem.Text = "Copy Selected";
            mgCopySelectedMenuItem.Click += mgCopySelectedMenuItem_Click;
            // 
            // toolStripMgSep4
            // 
            toolStripMgSep4.Name = "toolStripMgSep4";
            toolStripMgSep4.Size = new Size(308, 6);
            // 
            // mgPasteOverMenuItem
            // 
            mgPasteOverMenuItem.Name = "mgPasteOverMenuItem";
            mgPasteOverMenuItem.Size = new Size(311, 32);
            mgPasteOverMenuItem.Text = "Paste Over";
            mgPasteOverMenuItem.Click += mgPasteOverMenuItem_Click;
            // 
            // mgPasteInsertMenuItem
            // 
            mgPasteInsertMenuItem.Name = "mgPasteInsertMenuItem";
            mgPasteInsertMenuItem.ShortcutKeys = Keys.Control | Keys.V;
            mgPasteInsertMenuItem.Size = new Size(311, 32);
            mgPasteInsertMenuItem.Text = "Paste Insert";
            mgPasteInsertMenuItem.Click += mgPasteInsertMenuItem_Click;
            // 
            // tabXBox
            // 
            tabXBox.Controls.Add(bindingListView);
            tabXBox.Controls.Add(label6);
            tabXBox.Location = new Point(4, 34);
            tabXBox.Name = "tabXBox";
            tabXBox.Padding = new Padding(3);
            tabXBox.Size = new Size(1215, 598);
            tabXBox.TabIndex = 1;
            tabXBox.Text = "XBox Axis Binding";
            // 
            // bindingListView
            // 
            bindingListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bindingListView.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader7, columnHeader6, columnHeader8 });
            bindingListView.ContextMenuStrip = bindingContextMenu;
            bindingListView.FullRowSelect = true;
            listViewItem1.Tag = "0";
            listViewItem2.Tag = "1";
            listViewItem3.Tag = "2";
            listViewItem4.Tag = "3";
            listViewItem5.Tag = "4";
            listViewItem6.Tag = "5";
            bindingListView.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3, listViewItem4, listViewItem5, listViewItem6 });
            bindingListView.Location = new Point(6, 33);
            bindingListView.Name = "bindingListView";
            bindingListView.Size = new Size(1199, 559);
            bindingListView.TabIndex = 14;
            bindingListView.UseCompatibleStateImageBehavior = false;
            bindingListView.View = View.Details;
            bindingListView.DoubleClick += bindingListView_DoubleClick;
            bindingListView.KeyDown += GlobalShortcuts;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "XBox Axis";
            columnHeader1.Width = 400;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Input";
            columnHeader7.Width = 300;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Output";
            columnHeader6.Width = 300;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "Enable Status";
            columnHeader8.Width = 200;
            // 
            // bindingContextMenu
            // 
            bindingContextMenu.ImageScalingSize = new Size(24, 24);
            bindingContextMenu.Items.AddRange(new ToolStripItem[] { tsmEditBinding, toolStripMenuItem12, tsmSelectAllBindings, toolStripMenuItem9, tsmCopyAllBindings, tsmCopyBinding, toolStripMenuItem16, tsmPasteBinding, toolStripMenuItem11, tsmUnbind, tsmSuspendBinding });
            bindingContextMenu.Name = "bindingContextMenu";
            bindingContextMenu.Size = new Size(312, 252);
            bindingContextMenu.Opening += bindingContextMenu_Opening;
            // 
            // tsmEditBinding
            // 
            tsmEditBinding.Name = "tsmEditBinding";
            tsmEditBinding.Size = new Size(311, 32);
            tsmEditBinding.Text = "Edit Selected (double click) ...";
            tsmEditBinding.Click += tsmEditBinding_Click;
            // 
            // toolStripMenuItem12
            // 
            toolStripMenuItem12.Name = "toolStripMenuItem12";
            toolStripMenuItem12.Size = new Size(308, 6);
            // 
            // tsmSelectAllBindings
            // 
            tsmSelectAllBindings.Name = "tsmSelectAllBindings";
            tsmSelectAllBindings.ShortcutKeys = Keys.Control | Keys.A;
            tsmSelectAllBindings.Size = new Size(311, 32);
            tsmSelectAllBindings.Text = "Select All";
            tsmSelectAllBindings.Click += tsmSelectAllBindings_Click;
            // 
            // toolStripMenuItem9
            // 
            toolStripMenuItem9.Name = "toolStripMenuItem9";
            toolStripMenuItem9.Size = new Size(308, 6);
            // 
            // tsmCopyAllBindings
            // 
            tsmCopyAllBindings.Name = "tsmCopyAllBindings";
            tsmCopyAllBindings.Size = new Size(311, 32);
            tsmCopyAllBindings.Text = "Copy All";
            tsmCopyAllBindings.Click += tsmCopyAllBindings_Click;
            // 
            // tsmCopyBinding
            // 
            tsmCopyBinding.Name = "tsmCopyBinding";
            tsmCopyBinding.ShortcutKeys = Keys.Control | Keys.C;
            tsmCopyBinding.Size = new Size(311, 32);
            tsmCopyBinding.Text = "Copy Selected";
            tsmCopyBinding.Click += tsmCopyBinding_Click;
            // 
            // toolStripMenuItem16
            // 
            toolStripMenuItem16.Name = "toolStripMenuItem16";
            toolStripMenuItem16.Size = new Size(308, 6);
            // 
            // tsmPasteBinding
            // 
            tsmPasteBinding.Name = "tsmPasteBinding";
            tsmPasteBinding.ShortcutKeys = Keys.Control | Keys.V;
            tsmPasteBinding.Size = new Size(311, 32);
            tsmPasteBinding.Text = "Paste Over";
            tsmPasteBinding.Click += tsmPasteBinding_Click;
            // 
            // toolStripMenuItem11
            // 
            toolStripMenuItem11.Name = "toolStripMenuItem11";
            toolStripMenuItem11.Size = new Size(308, 6);
            // 
            // tsmUnbind
            // 
            tsmUnbind.Name = "tsmUnbind";
            tsmUnbind.ShortcutKeys = Keys.Delete;
            tsmUnbind.Size = new Size(311, 32);
            tsmUnbind.Text = "Unbind Selected";
            tsmUnbind.Click += tsmUnbind_Click;
            // 
            // tsmSuspendBinding
            // 
            tsmSuspendBinding.Name = "tsmSuspendBinding";
            tsmSuspendBinding.Size = new Size(311, 32);
            tsmSuspendBinding.Text = "(Un)Suspend Selected";
            tsmSuspendBinding.Click += tsmSuspendBinding_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 5);
            label6.Name = "label6";
            label6.Size = new Size(113, 25);
            label6.TabIndex = 12;
            label6.Text = "Axis Binding:";
            // 
            // tabNotes
            // 
            tabNotes.Controls.Add(textNotes);
            tabNotes.Location = new Point(4, 34);
            tabNotes.Name = "tabNotes";
            tabNotes.Padding = new Padding(3);
            tabNotes.Size = new Size(1215, 598);
            tabNotes.TabIndex = 2;
            tabNotes.Text = "Notes";
            tabNotes.UseVisualStyleBackColor = true;
            // 
            // textNotes
            // 
            textNotes.Dock = DockStyle.Fill;
            textNotes.Enabled = false;
            textNotes.Location = new Point(3, 3);
            textNotes.Multiline = true;
            textNotes.Name = "textNotes";
            textNotes.Size = new Size(1209, 592);
            textNotes.TabIndex = 0;
            textNotes.TextChanged += textNotes_TextChanged;
            // 
            // tabSettings
            // 
            tabSettings.BackColor = SystemColors.Control;
            tabSettings.Controls.Add(chkHideControllers);
            tabSettings.Location = new Point(4, 34);
            tabSettings.Name = "tabSettings";
            tabSettings.Padding = new Padding(3);
            tabSettings.Size = new Size(1215, 598);
            tabSettings.TabIndex = 5;
            tabSettings.Text = "Settings";
            // 
            // chkHideControllers
            // 
            chkHideControllers.AutoSize = true;
            chkHideControllers.Enabled = false;
            chkHideControllers.Location = new Point(10, 10);
            chkHideControllers.Name = "chkHideControllers";
            chkHideControllers.Size = new Size(362, 29);
            chkHideControllers.TabIndex = 0;
            chkHideControllers.Text = "Hide controllers from games when active";
            chkHideControllers.UseVisualStyleBackColor = true;
            chkHideControllers.CheckedChanged += chkHideControllers_CheckedChanged;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 805);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1223, 32);
            statusStrip1.TabIndex = 18;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(59, 25);
            toolStripStatusLabel1.Text = "status";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1223, 837);
            Controls.Add(tabControl);
            Controls.Add(textWindowNameRegex);
            Controls.Add(label5);
            Controls.Add(btnDeleteCurrentProfile);
            Controls.Add(btnAddPickWindow);
            Controls.Add(textProcessNameRegex);
            Controls.Add(label3);
            Controls.Add(textProfileName);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbProfile);
            Controls.Add(mainMenu);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = mainMenu;
            MinimumSize = new Size(1245, 893);
            Name = "MainForm";
            Text = "JoyMap";
            KeyDown += GlobalShortcuts;
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            eventContextMenu.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tabEvents.ResumeLayout(false);
            tabEvents.PerformLayout();
            tabGlobalStatuses.ResumeLayout(false);
            tabGlobalStatuses.PerformLayout();
            gsContextMenu.ResumeLayout(false);
            tabModes.ResumeLayout(false);
            tabModes.PerformLayout();
            mgContextMenu.ResumeLayout(false);
            tabXBox.ResumeLayout(false);
            tabXBox.PerformLayout();
            bindingContextMenu.ResumeLayout(false);
            tabNotes.ResumeLayout(false);
            tabNotes.PerformLayout();
            tabSettings.ResumeLayout(false);
            tabSettings.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenu;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem quitToolStripMenuItem;
        private ToolStripMenuItem profilesToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ComboBox cbProfile;
        private Label label1;
        private Label label2;
        private TextBox textProfileName;
        private Label label3;
        private TextBox textProcessNameRegex;
        private Button btnAddPickWindow;
        private ListView eventListView;
        private Label label4;
        private ContextMenuStrip eventContextMenu;
        private ToolStripMenuItem newToolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Button btnUp;
        private Button btnDown;
        private NotifyIcon notifyIcon1;
        private System.Windows.Forms.Timer statusTimer;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem copySelectedToolStripMenuItem;
        private ToolStripMenuItem copyAllToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem pasteOverToolStripMenuItem;
        private ToolStripMenuItem pasteInsertToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem undoToolStripMenuItem;
        private ToolStripMenuItem redoToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem selectAllToolStripMenuItem;
        private ToolStripMenuItem moveSelectedDownToolStripMenuItem;
        private ToolStripMenuItem moveSelectedUpToolStripMenuItem;
        private Button btnDeleteCurrentProfile;
        private TextBox textWindowNameRegex;
        private Label label5;
        private ToolStripSeparator toolStripMenuItem5;
        private ToolStripMenuItem runOnlyWhenGameIsFocusedToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItemDeleteProfileSep;
        private ToolStripMenuItem deleteCurrentProfileMenuItem;
        private ToolStripSeparator toolStripMenuItemProfileUndoSep;
        private ToolStripMenuItem profileUndoMenuItem;
        private ToolStripMenuItem profileRedoMenuItem;
        private ToolStripMenuItem saveDebugOnlyToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem6;
        private ToolStripMenuItem editSelectedToolStripMenuItem;
        private ToolStripMenuItem newEmptyToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem suspendSelectedToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem7;
        private ToolStripMenuItem editControllerFamiliesToolStripMenuItem;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem plotRawInputToolStripMenuItem;
        private ToolStripMenuItem exportRawInputToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem8;
        private TabControl tabControl;
        private TabPage tabEvents;
        private TabPage tabGlobalStatuses;
        private TabPage tabModes;
        private ListView modeGroupListView;
        private ColumnHeader columnHeaderMgName;
        private ColumnHeader columnHeaderMgId;
        private ColumnHeader columnHeaderMgActive;
        private ContextMenuStrip mgContextMenu;
        private ToolStripMenuItem mgNewMenuItem;
        private ToolStripSeparator toolStripMgSep1;
        private ToolStripMenuItem mgEditMenuItem;
        private ToolStripSeparator toolStripMgSep2;
        private ToolStripMenuItem mgDeleteMenuItem;
        private ToolStripSeparator toolStripMgSep3;
        private ToolStripMenuItem mgCopySelectedMenuItem;
        private ToolStripSeparator toolStripMgSep4;
        private ToolStripMenuItem mgPasteOverMenuItem;
        private ToolStripMenuItem mgPasteInsertMenuItem;
        private Label labelModeGroups;
        private ListView globalStatusListView;
        private ColumnHeader columnHeaderGsName;
        private ColumnHeader columnHeaderGsId;
        private ColumnHeader columnHeaderGsMode;
        private ColumnHeader columnHeaderGsActive;
        private ContextMenuStrip gsContextMenu;
        private ToolStripMenuItem gsNewMenuItem;
        private ToolStripSeparator toolStripMenuItem13;
        private ToolStripMenuItem gsEditMenuItem;
        private ToolStripSeparator toolStripMenuItem14;
        private ToolStripMenuItem gsDeleteMenuItem;
        private ToolStripSeparator toolStripMenuItem15;
        private ToolStripMenuItem gsResetCounterMenuItem;
        private ToolStripSeparator toolStripMenuItem17;
        private ToolStripMenuItem gsCopySelectedMenuItem;
        private ToolStripMenuItem gsCopyAllMenuItem;
        private ToolStripSeparator toolStripMenuItem18;
        private ToolStripMenuItem gsPasteOverMenuItem;
        private ToolStripMenuItem gsPasteInsertMenuItem;
        private Label labelGlobalStatuses;
        private TabPage tabXBox;
        private StatusStrip statusStrip1;
        private ListView bindingListView;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader6;
        private Label label6;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ContextMenuStrip bindingContextMenu;
        private ToolStripMenuItem tsmEditBinding;
        private ToolStripMenuItem tsmSuspendBinding;
        private ToolStripSeparator toolStripMenuItem11;
        private ToolStripMenuItem tsmUnbind;
        private ToolStripSeparator toolStripMenuItem12;
        private ToolStripMenuItem tsmCopyBinding;
        private ToolStripMenuItem tsmCopyAllBindings;
        private ToolStripSeparator toolStripMenuItem16;
        private ToolStripMenuItem tsmPasteBinding;
        private ToolStripMenuItem tsmSelectAllBindings;
        private ToolStripSeparator toolStripMenuItem9;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private TabPage tabNotes;
        private TextBox textNotes;
        private TabPage tabSettings;
        private CheckBox chkHideControllers;
    }
}
