using JoyMap.Config;
using JoyMap.ControllerTracking;
using JoyMap.Extensions;
using JoyMap.Forms;
using JoyMap.Profile;
using JoyMap.Undo;
using JoyMap.Undo.Action;
using JoyMap.Undo.Action.Binding;
using JoyMap.Undo.Action.EventAction;
using JoyMap.Undo.Action.GlobalStatusAction;
using JoyMap.Undo.Action.ModeGroupAction;
using JoyMap.Util;
using JoyMap.Windows;
using JoyMap.XBox;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace JoyMap
{
    public partial class MainForm : Form
    {
        private record ProfileSelection(Profile.Profile Profile)
        {
            public override string ToString() => Profile.Name;
        }


        internal UndoHistory GlobalHistory { get; } = new();

        internal InputMonitor InputMonitor { get; }


        public void RefreshProfileList(Guid? selectId = null)
        {
            var selectedProfileId = selectId ?? ActiveProfile?.Id;
            var allProfiles = Registry.GetAllProfiles().Select(x => new ProfileSelection(x)).ToArray();
            cbProfile.Items.Clear();
            cbProfile.Items.AddRange(allProfiles);
            var previousIndexInNewList = allProfiles.IndexOf(x => x.Profile.Id == selectedProfileId);
            if (previousIndexInNewList < 0)
            {
                if (cbProfile.Items.Count > 0)
                {
                    cbProfile.SelectedIndex = 0;
                    cbProfile_SelectedIndexChanged(this, EventArgs.Empty);
                }
                return;
            }

            cbProfile.SelectedIndex = previousIndexInNewList;
            cbProfile_SelectedIndexChanged(this, EventArgs.Empty);
        }

        public MainForm()
        {
            Instance = this;
            AppConfig.Load();
            InitializeComponent();
            try { Directory.CreateDirectory(Path.GetDirectoryName(LogFilePath)!); File.WriteAllText(LogFilePath, ""); } catch { }
            var families = Registry.LoadAll();
                InputMonitor = new InputMonitor(Handle, families);
                ApplyOptions();
                GlobalKeyboardHook.Install();
                RefreshProfileList();
#if !DEBUG
            saveDebugOnlyToolStripMenuItem.Enabled = false;
#endif
            Log("Ready");
            XBox.Emulator.EnsureStarted();
        }

        public bool SuppressIfGameIsNotFocused { get; private set; } = true;


        protected override void OnFormClosed(System.Windows.Forms.FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            HidHideService.RevealSessionBlocked();
            GlobalKeyboardHook.Uninstall();
            InputMonitor.Dispose();
        }

        private void newToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            using var form = new EventForm(null, BuildGlobalStatusRefs());
            var result = form.ShowDialog(this);
            if (result == DialogResult.OK && form.Result is not null)
            {
                ActiveProfile.History.ExecuteAction(new AddEventInstanceAction(this, ActiveProfile, form.Result));
            }
        }

        private void CreateProfile(WorkProfile p)
        {
            Registry.Persist(p);
            LoadProfile(p);
            RefreshProfileList();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new PickWindowForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var procName = form.Result?.ProcessName;
                if (procName is null)
                    return;
                WorkProfile p = new WorkProfile
                {
                    Name = procName,
                    ProcessNameRegex = Regex.Escape(procName),
                    WindowNameRegex = Regex.Escape(form.Result!.WindowTitle)
                };
                CreateProfile(p);
            }
        }


        private void newEmptyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateProfile(new WorkProfile
            {
                Name = "New Profile",
                ProcessNameRegex = "",
                WindowNameRegex = ""
            });
        }

        public WorkProfile? ActiveProfile { get; private set; }

        private void LoadProfile(WorkProfile? profile)
        {
            ProfileExecution.Stop();

            if (profile is null || profile == ActiveProfile)
                return;
            ActiveProfile = profile;
            WithNoEvent(() =>
            {
                textNotes.Text = profile.Notes;
                textNotes.Enabled = true;
                textProcessNameRegex.Text = profile.ProcessNameRegex;
                textProcessNameRegex.Enabled = true;
                textWindowNameRegex.Text = profile.WindowNameRegex;
                textWindowNameRegex.Enabled = true;
                textProfileName.Text = profile.Name;
                textProfileName.Enabled = true;
                btnAddPickWindow.Enabled = true;
                eventListView.ContextMenuStrip = eventContextMenu;
                btnDeleteCurrentProfile.Enabled = true;
                eventListView.Items.Clear();
                foreach (var ev in profile.Events)
                {
                    var row = eventListView.Items.Add(ev.Event.Name);
                    row.Tag = ev;
                    row.SubItems.Add(string.Join(", ", ev.TriggerInstances.Select(x => x.Trigger.InputId.AxisName)));
                    row.SubItems.Add(string.Join(", ", ev.Actions.Select(x => x.Action)));
                    row.SubItems.Add("");
                }
                globalStatusListView.Items.Clear();
                foreach (var gs in profile.GlobalStatuses)
                {
                    var row = globalStatusListView.Items.Add(gs.Status.Name);
                    row.SubItems.Add(gs.Id);
                    row.SubItems.Add(gs.Status.Mode.ToString());
                    row.SubItems.Add("");
                    row.Tag = gs;
                }
                modeGroupListView.Items.Clear();
                foreach (var mg in profile.ModeGroups)
                {
                    var row = modeGroupListView.Items.Add(mg.Group.Name);
                    row.SubItems.Add(mg.Id);
                    row.SubItems.Add(mg.ActiveModeName);
                    row.Tag = mg;
                }
                bindingListView.Items.Clear();
                foreach (var axis in Enum.GetValues<XBoxAxis>())
                {
                    profile.AxisBindings.TryGetValue(axis, out var bound);
                    var row = new AxisRowHandle(this, axis, bindingListView.Items.Add(axis.ToString()));
                    row.Row.SubItems.Add("");
                    row.Row.SubItems.Add("");
                    row.Row.SubItems.Add("");

                    row.Bind(bound, false);
                }
                chkHideControllers.Checked = profile.HideControllers;
                chkHideControllers.Enabled = true;
            });
            ApplyHidingForCurrentProfile();
        }

        private void btnAddPickWindow_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            using var form = new PickWindowForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                var procName = form.Result?.ProcessName;
                if (procName is null)
                    return;
                ActiveProfile.History.ExecuteAction(
                    new SetAllRegexAction(
                        this,
                        ActiveProfile,
                        processName: Regex.Escape(procName),
                        windowName: Regex.Escape(form.Result!.WindowTitle),
                        textProcessNameRegex,
                        textWindowNameRegex
                        )
                    );
                WithNoEvent(() =>
                {
                    textProcessNameRegex.Text = Regex.Escape(procName);
                    textWindowNameRegex.Text = Regex.Escape(form.Result!.WindowTitle);
                });
            }

        }

        public ListView EventListView => eventListView;
        public ListView BindingListView => bindingListView;
        public ListView GlobalStatusListView => globalStatusListView;
        public ListView ModeGroupListView => modeGroupListView;
        public AxisRowHandle RequireRowOf(XBoxAxis axis)
        {
            return new AxisRowHandle(this, axis, bindingListView.Items.ToEnumerable().First(x => AxisOf(x) == axis));
        }

        public record AxisRowHandle(MainForm Form, XBoxAxis Axis, ListViewItem Row)
        {
            public bool GetBound([NotNullWhen(true)] out XBoxAxisBindingInstance? bound)
            {
                bound = Row.Tag as XBoxAxisBindingInstance;
                return bound is not null;
            }

            public void Bind(XBoxAxisBindingInstance? b, bool updateCurrentProfile = true)
            {
                AxisUpdateItemTo(Row, Axis, b, Form.BuildGlobalStatusRefs());
                if (updateCurrentProfile && Form.ActiveProfile is not null)
                {
                    if (b is not null)
                        Form.ActiveProfile.AxisBindings[Axis] = b;
                    else
                        Form.ActiveProfile.AxisBindings.Remove(Axis);
                }
            }
        }

        internal void Flush()
        {
            if (ActiveProfile is not null)
                ProfileExecution.Stop();
            ActiveProfile = null;
            textNotes.Enabled = false;
            textNotes.Text = "";
            textProcessNameRegex.Text = "";
            textProcessNameRegex.Enabled = false;
            textProfileName.Text = "";
            textProfileName.Enabled = false;
            eventListView.Items.Clear();
            globalStatusListView.Items.Clear();
            modeGroupListView.Items.Clear();
            eventListView.ContextMenuStrip = null;
            btnUp.Enabled = false;
            btnDown.Enabled = false;
            btnDeleteCurrentProfile.Enabled = false;
            chkHideControllers.Checked = false;
            chkHideControllers.Enabled = false;
            HidHideService.RevealSessionBlocked();
        }

        private void eventListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnUp.Enabled = eventListView.SelectedItems.Count > 0 && eventListView.SelectedItems[0].Index > 0;
            btnDown.Enabled = eventListView.SelectedItems.Count > 0 && eventListView.SelectedItems[eventListView.SelectedItems.Count - 1].Index < eventListView.Items.Count - 1;
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
            {
                btnUp.Enabled = false;
                return;
            }

            if (eventListView.SelectedItems.Count == 0)
                return;
            ActiveProfile.History.ExecuteAction(new MoveEventInstanceUpAction(this, ActiveProfile, eventListView.SelectedIndices.ToArray()));
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
            {
                btnDown.Enabled = false;
                return;
            }
            if (eventListView.SelectedItems.Count == 0)
                return;
            ActiveProfile.History.ExecuteAction(new MoveEventInstanceDownAction(this, ActiveProfile, eventListView.SelectedIndices.ToArray()));

        }

        private void cbProfile_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cbProfile.SelectedItem as ProfileSelection;
            if (selected is null)
            {
                Flush();
                return;
            }
            if (selected.Profile.Id == ActiveProfile?.Id)
                return;

            var profile = Registry.Instantiate(InputMonitor, (cbProfile.SelectedItem as ProfileSelection)?.Profile);
            if (profile is not null)
            {
                LoadProfile(Registry.ToWorkProfile(profile));
            }
            else
                Flush();
        }

        private void eventListView_DoubleClick(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            if (eventListView.SelectedItems.Count == 0)
                return;
            var item = eventListView.SelectedItems[0];
            if (item.Tag is not EventInstance ev)
                return;
            using var form = new EventForm(ev, BuildGlobalStatusRefs());
            var result = form.ShowDialog(this);
            if (result == DialogResult.OK && form.Result is not null)
            {
                ActiveProfile.History.ExecuteAction(new EditEventInstanceAction(this, ActiveProfile, item.Index, ev, form.Result));
            }

        }

        private string _lastDiagnostic = "";

        private void statusTimer_Tick(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var focusedWindow = FocusPredicate.Get();
            var fgHwnd = focusedWindow.Focused?.WindowHandle ?? IntPtr.Zero;
            JoyMapIsFocused = WindowReference.AnyOwnedByProcess(fgHwnd, Environment.ProcessId);

            if (JoyMapIsFocused)
            {
                foreach (ListViewItem row in eventListView.Items)
                {
                    if (row.Tag is not EventInstance ev) continue;
                    row.SubItems[3].Text = ev.IsSuspended ? "Suspended" : ev.IsTriggered() ? "A" : "";
                }
                foreach (ListViewItem row in globalStatusListView.Items)
                {
                    if (row.Tag is not GlobalStatusInstance gs) continue;
                    row.SubItems[3].Text = gs.CurrentValue ? "True" : "False";
                }
                foreach (ListViewItem row in modeGroupListView.Items)
                {
                    if (row.Tag is not ModeGroupInstance mg) continue;
                    row.SubItems[2].Text = mg.ActiveModeName;
                }
                foreach (ListViewItem row in bindingListView.Items)
                {
                    if (row.Tag is not XBoxAxisBindingInstance map) continue;
                    row.SubItems[2].Text = GetGatedOutput(map, BuildGlobalStatusRefs());
                }
            }
            if (focusedWindow.Any)
            {

                var match = Registry.FindAndLoadForWindow(focusedWindow, InputMonitor);

                if (match != null && match.Profile.Id != ActiveProfile.Id)
                {
                    var switchProfile = Registry.ToWorkProfile(match);
                    if (switchProfile is not null)
                    {
                        cbProfile.SelectedIndex = cbProfile.Items.ToEnumerable().ToList().FindIndex(x => (x as ProfileSelection)?.Profile.Id == match.Profile.Id);
                        LoadProfile(switchProfile);
                    }
                }
                GameNotFocused =
                    SuppressIfGameIsNotFocused && (match is null || !match.Is(focusedWindow));

                var diag = $"JoyMapFocused={JoyMapIsFocused} GameNotFocused={GameNotFocused} " +
                           $"Focused={focusedWindow.Focused?.ProcessName ?? "null"} " +
                           $"TopMost={focusedWindow.TopMost?.ProcessName ?? "null"} " +
                           $"Match={match?.Profile.Name ?? "null"} " +
                           $"Active={ProfileExecution.IsActive}";
                if (diag != _lastDiagnostic)
                {
                    _lastDiagnostic = diag;
                    Log(diag);
                }
            }
            else
                GameNotFocused = SuppressIfGameIsNotFocused;

            if (!JoyMapIsFocused && !GameNotFocused)
            {
                //focusedWindow.TopMost?.Focus();
                ProfileExecution.Start(ActiveProfile);
            }
            else
                if (ProfileExecution.IsActive)
                    ProfileExecution.Stop();
        }

        private void copyAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActiveProfile?.Events.Select(ev => ev.Event).ToList().CopyToClipboard();
        }

        private void eventContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            copySelectedToolStripMenuItem.Enabled = deleteToolStripMenuItem.Enabled = eventListView.SelectedItems.Count > 0;
            var copied = ClipboardUtil.GetCopied<Event>();
            pasteOverToolStripMenuItem.Enabled = copied?.Count == eventListView.SelectedItems.Count;
            pasteInsertToolStripMenuItem.Enabled = copied is not null;
            moveSelectedUpToolStripMenuItem.Enabled = btnUp.Enabled;
            moveSelectedDownToolStripMenuItem.Enabled = btnDown.Enabled;
            selectAllToolStripMenuItem.Enabled = eventListView.Items.Count > 0;
            editSelectedToolStripMenuItem.Enabled = eventListView.SelectedItems.Count == 1;
        }

        private void copySelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var selectedEvents = eventListView.SelectedItems.ToEnumerable()
                .Select(item => item.Tag)
                .OfType<EventInstance>()
                .Select(ev => ev.Event)
                .ToList();
            selectedEvents.CopyToClipboard();
        }

        private void pasteOverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var copiedEvents = ClipboardUtil.GetCopied<Event>();
            if (copiedEvents is null)
                return;
            if (eventListView.SelectedItems.Count != copiedEvents.Count)
                return;

            ActiveProfile.History.ExecuteAction(new PasteOverEventInstancesAction(this, ActiveProfile, eventListView.SelectedItems.ToEnumerable().Select(item => item.Index).ToList(), copiedEvents));

        }

        private void pasteInsertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var copiedEvents = ClipboardUtil.GetCopied<Event>();
            if (copiedEvents is null)
                return;
            int insertIndex = eventListView.SelectedItems.Count > 0 ? eventListView.SelectedItems[0].Index : eventListView.Items.Count;
            ActiveProfile.History.ExecuteAction(new PasteInsertEventInstancesAction(this, ActiveProfile, insertIndex, copiedEvents));

        }

        private void editToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
            {
                undoToolStripMenuItem.Enabled = false;
                redoToolStripMenuItem.Enabled = false;
                return;
            }
            {
                undoToolStripMenuItem.Enabled = ActiveProfile.History.CanUndo;
                redoToolStripMenuItem.Enabled = ActiveProfile.History.CanRedo;
                undoToolStripMenuItem.Text = ActiveProfile.History.NextUndoName is not null ? $"Undo {ActiveProfile.History.NextUndoName}" : "Undo";
                redoToolStripMenuItem.Text = ActiveProfile.History.NextRedoName is not null ? $"Redo {ActiveProfile.History.NextRedoName}" : "Redo";
            }
        }

        private bool NoEventFlag { get; set; } = false;
        public bool JoyMapIsFocused { get; private set; }
        public bool GameNotFocused { get; private set; }
        public static MainForm? Instance { get; private set; }

        private void textWindowRegex_TextChanged(object sender, EventArgs e)
        {
            if (NoEventFlag)
                return;
            if (ActiveProfile is null)
            {
                textWindowNameRegex.Enabled = false;
                return;
            }

            var lastUndo = ActiveProfile.History.NextUndoAction;
            if (lastUndo is SetWindowNameRegexAction swra)
            {
                swra.UpdateNewValue(textWindowNameRegex.Text);
            }
            else
            {
                ActiveProfile.History.ExecuteAction(new SetWindowNameRegexAction(this, ActiveProfile, textWindowNameRegex));
            }
        }

        private void textProcessNameRegex_TextChanged(object sender, EventArgs e)
        {
            if (NoEventFlag)
                return;
            if (ActiveProfile is null)
            {
                textProcessNameRegex.Enabled = false;
                return;
            }

            var lastUndo = ActiveProfile.History.NextUndoAction;
            if (lastUndo is SetProcessNameRegexAction swra)
            {
                swra.UpdateNewValue(textProcessNameRegex.Text);
            }
            else
            {
                ActiveProfile.History.ExecuteAction(new SetProcessNameRegexAction(this, ActiveProfile, textProcessNameRegex));
            }
        }


        internal void WithNoEvent(Action update)
        {
            if (ActiveProfile is null)
                return;
            NoEventFlag = true;
            try
            {
                update();
            }
            finally
            {
                NoEventFlag = false;
            }
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            ActiveProfile.History.Undo();

        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            ActiveProfile.History.Redo();
        }

        private void shouldBeSuppressToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SuppressIfGameIsNotFocused = !SuppressIfGameIsNotFocused;
        }

        private void GlobalShortcuts(object sender, KeyEventArgs e)
        {
            if (e.Control && !e.Shift && e.KeyCode == Keys.Z)
            {
                undoToolStripMenuItem_Click(this, EventArgs.Empty);
                e.Handled = true;
                return;
            }

            if (e.Control && ((e.KeyCode == Keys.Y) || (e.Shift && e.KeyCode == Keys.Z)))
            {
                redoToolStripMenuItem_Click(this, EventArgs.Empty);
                e.Handled = true;
                return;
            }


            if (tabControl.SelectedTab == tabXBox)
            {

                if (e.Control && e.KeyCode == Keys.C)
                {
                    tsmCopyBinding_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.V)
                {

                    tsmPasteBinding_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.KeyCode == Keys.Delete)
                {
                    tsmUnbind_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }


                if (e.Control && e.KeyCode == Keys.A)
                {
                    tsmSelectAllBindings_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

            }
            else if (tabControl.SelectedTab == tabGlobalStatuses)
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    gsCopySelectedMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.V)
                {
                    gsPasteInsertMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.KeyCode == Keys.Delete)
                {
                    gsDeleteMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.N)
                {
                    gsNewMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }
            }
            else if (tabControl.SelectedTab == tabEvents)
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    copySelectedToolStripMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.V)
                {
                    pasteInsertToolStripMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.KeyCode == Keys.Delete)
                {
                    deleteToolStripMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.N)
                {
                    newToolStripMenuItem1_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.Up)
                {
                    btnUp_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.Down)
                {
                    btnDown_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }

                if (e.Control && e.KeyCode == Keys.A)
                {
                    selectAllToolStripMenuItem_Click(this, EventArgs.Empty);
                    e.Handled = true;
                    return;
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var selectedIndexes = eventListView.SelectedItems.ToEnumerable().Select(item => item.Index).ToList();
            if (selectedIndexes.Count == 0)
                return;
            ActiveProfile.History.ExecuteAction(new DeleteEventInstancesAction(this, ActiveProfile, selectedIndexes));

        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < eventListView.Items.Count; i++)
                eventListView.SelectedIndices.Add(i);
        }

        private void btnDeleteCurrentProfile_Click(object sender, EventArgs e)
        {
            deleteCurrentProfileMenuItem_Click(sender, e);
        }

        private void deleteCurrentProfileMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            if (MessageBox.Show(this, $"Are you sure you want to delete profile '{ActiveProfile.Name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                GlobalHistory.ExecuteAction(new DeleteProfileAction(this, ActiveProfile));
            }
        }

        private void profilesToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            deleteCurrentProfileMenuItem.Enabled = ActiveProfile is not null;
            profileUndoMenuItem.Enabled = GlobalHistory.CanUndo;
            profileRedoMenuItem.Enabled = GlobalHistory.CanRedo;
            profileUndoMenuItem.Text = GlobalHistory.NextUndoName is not null ? $"Undo {GlobalHistory.NextUndoName}" : "Undo Profile Deletion";
            profileRedoMenuItem.Text = GlobalHistory.NextRedoName is not null ? $"Redo {GlobalHistory.NextRedoName}" : "Redo Profile Deletion";
        }

        private void profileUndoMenuItem_Click(object sender, EventArgs e)
        {
            GlobalHistory.Undo();
        }

        private void profileRedoMenuItem_Click(object sender, EventArgs e)
        {
            GlobalHistory.Redo();
        }


        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void runOnlyWhenGameIsFocusedToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            if (ActiveProfile is null) return;
            SuppressIfGameIsNotFocused = runOnlyWhenGameIsFocusedToolStripMenuItem.Checked;
        }

        private void saveDebugOnlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
#if DEBUG
            if (ActiveProfile is null)
                return;
            Registry.Persist(ActiveProfile, true);
#endif
        }

        private void editSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            eventListView_DoubleClick(this, EventArgs.Empty);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new AboutForm();
            form.ShowDialog(this);
        }

        private void textProfileName_TextChanged(object sender, EventArgs e)
        {
            if (NoEventFlag)
                return;
            if (ActiveProfile is null)
            {
                textProfileName.Enabled = false;
                return;
            }

            var lastUndo = ActiveProfile.History.NextUndoAction;
            if (lastUndo is SetProfileNameAction swra)
            {
                swra.UpdateNewValue(textProfileName.Text);
            }
            else
            {
                ActiveProfile.History.ExecuteAction(new SetProfileNameAction(this, ActiveProfile, textProfileName));
            }
        }

        private void suspendSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var selectedIndexes = eventListView.SelectedIndices;
            if (selectedIndexes.Count == 0)
                return;
            ActiveProfile.History.ExecuteAction(new ToggleSuspendEventInstancesAction(this, ActiveProfile, selectedIndexes.ToArray()));

        }

        private void editControllerFamiliesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new ControllerFamiliesForm(InputMonitor);
            form.ShowDialog(this);
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var form = new OptionsForm(AppConfig.Instance.SpikeFilter, AppConfig.Instance.RecordRawInput);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
            try
            {
                AppConfig.Instance.UpdateOptions(form.SpikeFilter, form.RecordRawInput);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Log("Failed to save options", ex);
                MessageBox.Show(this, $"The options are active, but could not be saved and will be lost on exit:\n{ex.Message}", "Options", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            ApplyOptions();
        }

        private void ApplyOptions()
        {
            var config = AppConfig.Instance;
            InputMonitor.RawInputRecorder.Enabled = config.RecordRawInput;
            // Filtering and recording both need input to be polled at the intended rate.
            TimerResolution.IsHigh = config.SpikeFilter.Enabled || config.RecordRawInput;
        }

        private void fileToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {
            bool hasData = InputMonitor.RawInputRecorder.HasData;
            plotRawInputToolStripMenuItem.Enabled = hasData;
            exportRawInputToolStripMenuItem.Enabled = hasData && !IsExportingRawInput;
        }

        private RawInputPlotForm? PlotForm { get; set; }

        private void plotRawInputToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (PlotForm is null)
            {
                PlotForm = new RawInputPlotForm(InputMonitor.RawInputRecorder);
                PlotForm.FormClosed += (_, _) => PlotForm = null;
                PlotForm.Show();
            }
            if (PlotForm.WindowState == FormWindowState.Minimized)
                PlotForm.WindowState = FormWindowState.Normal;
            PlotForm.Activate();
        }

        private bool IsExportingRawInput { get; set; }

        private async void exportRawInputToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Taken before asking for the file name, so that the export ends when it was requested.
            var recordings = InputMonitor.RawInputRecorder.GetSnapshots();
            if (recordings.Count == 0)
            {
                MessageBox.Show(this, "No axis has moved since the recording began.", "Export Recorded Raw Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var dialog = new SaveFileDialog
            {
                Title = "Export Recorded Raw Input",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"JoyMap raw input {DateTime.Now:yyyy-MM-dd HH-mm-ss}.xlsx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            var path = dialog.FileName;
            IsExportingRawInput = true;
            try
            {
                Log($"Exporting raw input to {path} ...");
                await Task.Run(() => RawInputExcelExport.Write(path, recordings));
                Log($"Raw input exported to {path}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Log("Failed to export raw input", ex);
                MessageBox.Show(this, $"The recorded input could not be exported:\n{ex.Message}", "Export Recorded Raw Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                IsExportingRawInput = false;
            }
        }

        internal void ApplyHidingForCurrentProfile()
        {
            if (ActiveProfile?.HideControllers == true)
            {
                HidHideService.RevealSessionBlocked();
                var guids = CollectProductGuids(ActiveProfile);
                HidHideService.HideForProfile(guids);
            }
            else
                HidHideService.RevealSessionBlocked();
        }

        private static IReadOnlyList<Guid> CollectProductGuids(IProfileInstance p)
        {
            var guids = new HashSet<Guid>();
            foreach (var b in p.XBoxAxisBindings)
                foreach (var i in b.InputInstances)
                {
                    var guid = i.Input.InputId.ControllerId.ProductGuid;
                    if (guid != Guid.Empty)
                        guids.Add(guid);
                }
            foreach (var ev in p.EventInstances)
                foreach (var t in ev.TriggerInstances)
                {
                    var guid = t.Trigger.InputId.ControllerId.ProductGuid;
                    if (guid != Guid.Empty)
                        guids.Add(guid);
                }
            return [.. guids];
        }

        private void chkHideControllers_CheckedChanged(object sender, EventArgs e)
        {
            if (NoEventFlag)
                return;
            if (ActiveProfile is null)
                return;
            ActiveProfile.History.ExecuteAction(
                new SetHideControllersAction(this, ActiveProfile, chkHideControllers, chkHideControllers.Checked));
        }

        private static string LogFilePath => AppConfig.Instance.GetLogFilePath();

        internal static void Log(string status, Exception? ex = null)
        {
            if (Instance is null)
                return;

            if (Instance.InvokeRequired)
            {
                Instance.Invoke(() => Log(status, ex));
                return;
            }

            var timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            string line;
            if (ex is not null)
            {
                line = $"[{timestamp}] {status}: {ex.Message}";
                Instance.toolStripStatusLabel1.Text = line;
            }
            else
            {
                line = $"[{timestamp}] {status}";
                Instance.toolStripStatusLabel1.Text = line;
            }
            try { File.AppendAllText(LogFilePath, line + Environment.NewLine); } catch { }
        }

        private void tsmEditBinding_Click(object sender, EventArgs e)
        {

            if (ActiveProfile is null)
                return;
            var axis = AxisOf(bindingListView.SelectedItems[0]);
            ActiveProfile.AxisBindings.TryGetValue(axis, out var binding);
            using var form = new XBoxAxisBindingForm(axis, binding, BuildGlobalStatusRefs());
            var result = form.ShowDialog(this);
            if (result == DialogResult.OK && form.Result is not null && ActiveProfile is not null)
            {
                ActiveProfile.History.ExecuteAction(new SetBindingInstanceAction(this, ActiveProfile, form.Result));
            }
        }

        private void tsmCopyBinding_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var selectedEvents = bindingListView.SelectedItems.ToEnumerable()
                .Select(item => item.Tag)
                .OfType<XBoxAxisBindingInstance>()
                .Select(ev => ev.Binding)
                .ToList();
            selectedEvents.CopyToClipboard();

        }

        private void tsmCopyAllBindings_Click(object sender, EventArgs e)
        {
            ActiveProfile?.AxisBindings.Values.Select(ev => ev.Binding).ToList().CopyToClipboard();
        }

        private void bindingContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            tsmCopyBinding.Enabled = tsmUnbind.Enabled = bindingListView.SelectedItems.Count > 0;
            var copied = ClipboardUtil.GetCopied<XBoxAxisBinding>();
            tsmPasteBinding.Enabled = copied is not null;

            tsmSuspendBinding.Enabled = tsmUnbind.Enabled = tsmSelectAllBindings.Enabled = bindingListView.Items.Count > 0;
            tsmEditBinding.Enabled = bindingListView.SelectedItems.Count == 1;

        }

        private void tsmSelectAllBindings_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < bindingListView.Items.Count; i++)
                bindingListView.SelectedIndices.Add(i);
        }

        private void tsmPasteBinding_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var copied = ClipboardUtil.GetCopied<XBoxAxisBinding>();
            if (copied is null)
                return;

            ActiveProfile.History.ExecuteAction(new PasteXBoxBindingsAction(
                this,
                ActiveProfile,
                copied));
        }

        private IReadOnlyList<XBoxAxis> GetSelectedAxes()
        {
            return bindingListView.SelectedItems.ToEnumerable().Select(AxisOf).ToList();
        }

        private void tsmUnbind_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var selectedIndexes = GetSelectedAxes();
            if (selectedIndexes.Count == 0)
                return;
            ActiveProfile.History.ExecuteAction(new UnbindXBoxBindingAction(this, ActiveProfile, selectedIndexes));
        }

        private void tsmSuspendBinding_Click(object sender, EventArgs e)
        {
            if (ActiveProfile is null)
                return;
            var selectedIndexes = bindingListView.SelectedIndices;
            if (selectedIndexes.Count == 0)
                return;
            ActiveProfile.History.ExecuteAction(new ToggleSuspendXBoxBindingInstancesAction(this, ActiveProfile, selectedIndexes.ToArray()));
        }

        public static XBoxAxis AxisOf(ListViewItem item)
        {
            var tag = item.Tag;
            if (tag is XBoxAxis axis)
                return axis;
            if (tag is XBoxAxisBindingInstance axisBindingInstance)
                return axisBindingInstance.Binding.OutAxis;
            throw new InvalidOperationException($"Row has neither axis nor binding as tag");
        }

        internal static void AxisUpdateItemTo(ListViewItem item, XBoxAxis outAxis, XBoxAxisBindingInstance? b, IReadOnlyList<GlobalStatusRef>? globalStatuses = null)
        {
            if (b is null)
            {
                item.Tag = outAxis;
                item.SubItems[1].Text = "";
                item.SubItems[2].Text = "";
                item.SubItems[3].Text = "";
            }
            else
            {
                item.SubItems[1].Text = string.Join(", ", b.InputInstances.Select(x => x.Input.InputId.ControllerAxisName));
                item.SubItems[2].Text = GetGatedOutput(b, globalStatuses);
                item.SubItems[3].Text = GetEnableStatusText(b.Binding.EnableStatusId, globalStatuses);
                item.Tag = b;
            }
        }

        private static string GetGatedOutput(XBoxAxisBindingInstance b, IReadOnlyList<GlobalStatusRef>? globalStatuses)
        {
            if (b.IsSuspended)
                return "Suspended";
            if (b.Binding.EnableStatusId is string sid)
            {
                var status = globalStatuses?.FirstOrDefault(g => g.Id == sid);
                if (status is not null && !status.IsActive())
                    return (0f).ToStr();
            }
            return b.GetValue().ToStr();
        }

        private static string GetEnableStatusText(string? enableStatusId, IReadOnlyList<GlobalStatusRef>? globalStatuses)
        {
            if (enableStatusId is null)
                return "";
            var status = globalStatuses?.FirstOrDefault(g => g.Id == enableStatusId);
            return status is not null ? $"{enableStatusId}: {status.Name}" : enableStatusId;
        }

        private void bindingListView_DoubleClick(object sender, EventArgs e)
        {
            tsmEditBinding_Click(sender, e);
        }

        private void textNotes_TextChanged(object sender, EventArgs e)
        {
            if (NoEventFlag)
                return;
            if (ActiveProfile is null)
            {
                textNotes.Enabled = false;
                return;
            }

            var lastUndo = ActiveProfile.History.NextUndoAction;
            if (lastUndo is SetProfileNotesAction swra)
            {
                swra.UpdateNewValue(textNotes.Text);
            }
            else
            {
                ActiveProfile.History.ExecuteAction(new SetProfileNotesAction(this, ActiveProfile, textNotes));
            }
        }
            private IReadOnlyList<JoyMap.Forms.GlobalStatusRef> BuildGlobalStatusRefs()
            {
                if (ActiveProfile is null)
                    return [];
                var gsRefs = ActiveProfile.GlobalStatuses
                    .Select(g => new JoyMap.Forms.GlobalStatusRef(g.Id, g.Status.Name, () => g.CurrentValue));
                var modeRefs = ActiveProfile.ModeGroups
                    .SelectMany(mg => mg.EntryInstances.Select(e =>
                    {
                        // Capture the shared state, not the instance: editing the group replaces the
                        // instance but keeps the state, so resolvers built from this stay live.
                        var state = mg.State;
                        var id = e.Id;
                        return new JoyMap.Forms.GlobalStatusRef(id, $"{mg.Group.Name}: {e.Entry.Name}", () => state.IsModeActive(id));
                    }));
                return [.. gsRefs, .. modeRefs];
            }

            private void gsNewMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var id = ActiveProfile.AllocateNextGlobalStatusId();
                using var form = new GlobalStatusForm(id, null, BuildGlobalStatusRefs());
                if (form.ShowDialog(this) == DialogResult.OK && form.Result is not null)
                {
                    ActiveProfile.CommitNextGlobalStatusId();
                    ActiveProfile.History.ExecuteAction(new AddGlobalStatusAction(this, ActiveProfile, form.Result));
                }
            }

            private void gsEditMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null || globalStatusListView.SelectedItems.Count != 1)
                    return;
                var item = globalStatusListView.SelectedItems[0];
                if (item.Tag is not GlobalStatusInstance gs)
                    return;
                using var form = new GlobalStatusForm(gs.Id, gs, BuildGlobalStatusRefs());
                if (form.ShowDialog(this) == DialogResult.OK && form.Result is not null)
                {
                    ActiveProfile.History.ExecuteAction(new EditGlobalStatusAction(this, ActiveProfile, item.Index, gs, form.Result));
                }
            }

            private void gsDeleteMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var selected = globalStatusListView.SelectedItems.ToEnumerable().Select(x => x.Index).ToList();
                if (selected.Count == 0)
                    return;
                ActiveProfile.History.ExecuteAction(new DeleteGlobalStatusAction(this, ActiveProfile, selected));
            }

            private void gsResetCounterMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                ActiveProfile.NextGlobalStatusId = 0;
                Registry.Persist(ActiveProfile);
            }

            private void gsCopySelectedMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                globalStatusListView.SelectedItems.ToEnumerable()
                    .Select(item => item.Tag)
                    .OfType<GlobalStatusInstance>()
                    .Select(inst => inst.Status)
                    .ToList()
                    .CopyToClipboard();
            }

            private void gsCopyAllMenuItem_Click(object sender, EventArgs e)
            {
                ActiveProfile?.GlobalStatuses.Select(inst => inst.Status).ToList().CopyToClipboard();
            }

            private void gsPasteOverMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var copied = ClipboardUtil.GetCopied<GlobalStatus>();
                if (copied is null)
                    return;
                if (globalStatusListView.SelectedItems.Count != copied.Count)
                    return;
                ActiveProfile.History.ExecuteAction(new PasteOverGlobalStatusAction(
                    this, ActiveProfile,
                    globalStatusListView.SelectedItems.ToEnumerable().Select(item => item.Index).ToList(),
                    copied));
            }

            private void gsPasteInsertMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var copied = ClipboardUtil.GetCopied<GlobalStatus>();
                if (copied is null)
                    return;
                var insertIndex = globalStatusListView.SelectedItems.Count > 0
                    ? globalStatusListView.SelectedItems[globalStatusListView.SelectedItems.Count - 1].Index + 1
                    : globalStatusListView.Items.Count;
                ActiveProfile.History.ExecuteAction(new PasteInsertGlobalStatusAction(
                    this, ActiveProfile, insertIndex, copied));
            }

            private void mgCopySelectedMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                modeGroupListView.SelectedItems.ToEnumerable()
                    .Select(item => item.Tag)
                    .OfType<ModeGroupInstance>()
                    .Select(mg => mg.Group)
                    .ToList()
                    .CopyToClipboard();
            }

            private void mgPasteOverMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var copied = ClipboardUtil.GetCopied<ModeGroup>();
                if (copied is null || copied.Count != modeGroupListView.SelectedItems.Count)
                    return;
                ActiveProfile.History.ExecuteAction(new PasteOverModeGroupAction(
                    this, ActiveProfile,
                    modeGroupListView.SelectedItems.ToEnumerable().Select(item => item.Index).ToList(),
                    copied));
            }

            private void mgPasteInsertMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var copied = ClipboardUtil.GetCopied<ModeGroup>();
                if (copied is null)
                    return;
                int insertIndex = modeGroupListView.SelectedItems.Count > 0
                    ? modeGroupListView.SelectedItems[modeGroupListView.SelectedItems.Count - 1].Index + 1
                    : modeGroupListView.Items.Count;
                ActiveProfile.History.ExecuteAction(new PasteInsertModeGroupAction(
                    this, ActiveProfile, insertIndex, copied));
            }

            private void mgNewMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var groupId = ActiveProfile.AllocateNextModeGroupId();
                using var form = new ModeGroupForm(
                    groupId,
                    allocateEntryId: () =>
                    {
                        var id = ActiveProfile.AllocateNextModeEntryId();
                        ActiveProfile.CommitNextModeEntryId();
                        return id;
                    },
                    null,
                    BuildGlobalStatusRefs());
                if (form.ShowDialog(this) == DialogResult.OK && form.Result is not null)
                {
                    ActiveProfile.CommitNextModeGroupId();
                    ActiveProfile.History.ExecuteAction(new AddModeGroupAction(this, ActiveProfile, form.Result));
                }
            }

            private void mgEditMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null || modeGroupListView.SelectedItems.Count != 1)
                    return;
                var item = modeGroupListView.SelectedItems[0];
                if (item.Tag is not ModeGroupInstance mg)
                    return;
                using var form = new ModeGroupForm(
                    mg.Id,
                    allocateEntryId: () =>
                    {
                        var id = ActiveProfile.AllocateNextModeEntryId();
                        ActiveProfile.CommitNextModeEntryId();
                        return id;
                    },
                    mg,
                    BuildGlobalStatusRefs());
                if (form.ShowDialog(this) == DialogResult.OK && form.Result is not null)
                    ActiveProfile.History.ExecuteAction(new EditModeGroupAction(this, ActiveProfile, item.Index, mg, form.Result));
            }

            private void mgDeleteMenuItem_Click(object sender, EventArgs e)
            {
                if (ActiveProfile is null)
                    return;
                var selected = modeGroupListView.SelectedItems.ToEnumerable().Select(x => x.Index).ToList();
                if (selected.Count == 0)
                    return;
                ActiveProfile.History.ExecuteAction(new DeleteModeGroupAction(this, ActiveProfile, selected));
            }

            private void modeGroupListView_DoubleClick(object sender, EventArgs e) => mgEditMenuItem_Click(sender, e);

            private void mgContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
            {
                mgEditMenuItem.Enabled = modeGroupListView.SelectedItems.Count == 1;
                mgDeleteMenuItem.Enabled = modeGroupListView.SelectedItems.Count > 0;
                mgCopySelectedMenuItem.Enabled = modeGroupListView.SelectedItems.Count > 0;
                var copied = ClipboardUtil.GetCopied<ModeGroup>();
                mgPasteOverMenuItem.Enabled = copied?.Count == modeGroupListView.SelectedItems.Count && copied.Count > 0;
                mgPasteInsertMenuItem.Enabled = copied is not null;
            }

            private void gsContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
            {
                gsEditMenuItem.Enabled = globalStatusListView.SelectedItems.Count == 1;
                gsDeleteMenuItem.Enabled = globalStatusListView.SelectedItems.Count > 0;
                gsCopySelectedMenuItem.Enabled = globalStatusListView.SelectedItems.Count > 0;
                gsCopyAllMenuItem.Enabled = globalStatusListView.Items.Count > 0;
                var copied = ClipboardUtil.GetCopied<GlobalStatus>();
                gsPasteOverMenuItem.Enabled = copied?.Count == globalStatusListView.SelectedItems.Count && copied.Count > 0;
                gsPasteInsertMenuItem.Enabled = copied is not null;
            }

            private void globalStatusListView_DoubleClick(object sender, EventArgs e)
            {
                gsEditMenuItem_Click(sender, e);
            }
        }
    }
