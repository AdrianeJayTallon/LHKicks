using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public partial class SettingsForm : Form
    {
        // ---- Palette (same black / red / white theme as the other screens) ----
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color TextLabel = Color.FromArgb(55, 65, 81);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Accent = Color.FromArgb(220, 38, 38);
        private static readonly Color Good = Color.FromArgb(22, 163, 74);
        private static readonly Color DisabledBack = Color.FromArgb(203, 213, 225);

        private static readonly Font TabFont = new Font("Segoe UI", 10F);
        private static readonly Font TabFontActive = new Font("Segoe UI", 10F, FontStyle.Bold);

        private readonly int _userId;
        private readonly int _selectedTabIndex;
        private readonly Timer _activitySearchTimer;
        private DataTable _allActivityRows;
        private MonthCalendar calendarActivity;
        private TabPage tabStockThresholds;
        private Label lblStockThresholdTitle;
        private Label lblCriticalStock;
        private TextBox txtCriticalStock;
        private Label lblLowStock;
        private TextBox txtLowStock;
        private Label lblGoodStock;
        private TextBox txtGoodStock;
        private Label lblStockThresholdError;
        private Button btnSaveStockThresholds;
        private readonly ErrorProvider stockThresholdErrorProvider = new ErrorProvider();

        public SettingsForm(int userId, int selectedTabIndex = 0)
        {
            _userId = userId;
            _selectedTabIndex = selectedTabIndex;
            DatabaseHelper.EnsureUserActivitySchema();
            DatabaseHelper.EnsureStockThresholdSettingsSchema();
            InitializeComponent();
            _activitySearchTimer = new Timer { Interval = 300 };
            _activitySearchTimer.Tick += (sender, args) =>
            {
                _activitySearchTimer.Stop();
                ApplyActivitySearchFilter();
            };
            InitializeActivityCalendar();
            InitializeStockThresholdControls();
            ApplyPlaceholders();
            ApplyModernStyle();
            PositionActivityLayout();
            Load += SettingsForm_Load;
            Resize += (sender, args) => PositionActivityLayout();
            FormClosed += (sender, args) =>
            {
                _activitySearchTimer.Stop();
                _activitySearchTimer.Dispose();
                stockThresholdErrorProvider.Dispose();
            };
        }

        // =====================================================================
        //  Modern look
        // =====================================================================
        private void ApplyPlaceholders()
        {
            CueBanner.Set(txtFullName, "Full name");
            CueBanner.Set(txtBackupDatabase, "Backup file name (e.g. backup.sql)");
            CueBanner.Set(txtCurrentPassword, "Enter current password");
            CueBanner.Set(txtNewPassword, "Enter new password");
            CueBanner.Set(txtConfirmPassword, "Re-enter new password");
            CueBanner.Set(txtActivitySearch, "Search action, details or date...");
            CueBanner.Set(txtCriticalStock, "e.g. 5");
            CueBanner.Set(txtLowStock, "e.g. 10");
            CueBanner.Set(txtGoodStock, "e.g. 20");
        }

        private void ApplyModernStyle()
        {
            BackColor = PageColor;

            foreach (TabPage page in tabSettings.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = Color.White;
            }

            StyleButton(btnTimeIn, Good, Color.White, 10F);
            StyleButton(btnTimeOut, Accent, Color.White, 10F);
            StyleButton(btnBackupDatabase, Color.Black, Color.White, 10F);
            StyleButton(btnChangePassword, Color.Black, Color.White, 10F);
            StyleButton(btnSaveStockThresholds, Color.Black, Color.White, 10F);

            // Thin dividers between the sections of the Account tab
            tabAccount.Paint += (sender, e) =>
            {
                using (var pen = new Pen(LineColor))
                {
                    int right = Math.Max(60, tabAccount.ClientSize.Width - 25);
                    e.Graphics.DrawLine(pen, 25, 162, right, 162);
                    if (btnBackupDatabase.Visible)
                        e.Graphics.DrawLine(pen, 25, 304, right, 304);
                }
            };

            StyleActivityGrid();
        }

        private static void StyleButton(Button button, Color back, Color fore, float fontSize)
        {
            if (button == null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.ForeColor = fore;
            button.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);

            Action apply = () =>
            {
                button.BackColor = button.Enabled ? back : DisabledBack;
                button.Cursor = button.Enabled ? Cursors.Hand : Cursors.Default;
                button.FlatAppearance.MouseOverBackColor = button.Enabled
                    ? Color.FromArgb(back.R * 85 / 100, back.G * 85 / 100, back.B * 85 / 100)
                    : DisabledBack;
            };

            button.EnabledChanged += (sender, args) => apply();
            apply();
        }

        private void StyleActivityGrid()
        {
            var g = dgvMyActivities;
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = LineColor;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.RowTemplate.Height = 34;
            g.Font = new Font("Segoe UI", 9.5F);

            DataGridViewCellStyle head = g.ColumnHeadersDefaultCellStyle;
            head.BackColor = Color.Black;
            head.ForeColor = Color.White;
            head.SelectionBackColor = Color.Black;
            head.SelectionForeColor = Color.White;
            head.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            head.Alignment = DataGridViewContentAlignment.MiddleLeft;
            head.Padding = new Padding(8, 0, 8, 0);

            DataGridViewCellStyle cells = g.DefaultCellStyle;
            cells.BackColor = Color.White;
            cells.ForeColor = Ink;
            cells.SelectionBackColor = Color.FromArgb(254, 226, 226);
            cells.SelectionForeColor = Color.Black;
            cells.Padding = new Padding(8, 4, 8, 4);
            cells.Font = new Font("Segoe UI", 9.5F);

            DataGridViewCellStyle alt = g.AlternatingRowsDefaultCellStyle;
            alt.BackColor = Color.FromArgb(249, 250, 251);
            alt.ForeColor = Ink;
            alt.SelectionBackColor = Color.FromArgb(254, 226, 226);
            alt.SelectionForeColor = Color.Black;
        }

        private void tabSettings_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tabs = (TabControl)sender;
            if (e.Index < 0 || e.Index >= tabs.TabPages.Count)
                return;

            Rectangle rect = tabs.GetTabRect(e.Index);
            bool selected = e.Index == tabs.SelectedIndex;

            using (var back = new SolidBrush(selected ? Color.White : PageColor))
                e.Graphics.FillRectangle(back, rect);

            if (selected)
            {
                using (var bar = new SolidBrush(Accent))
                    e.Graphics.FillRectangle(bar, rect.X, rect.Bottom - 3, rect.Width, 3);
            }

            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text,
                selected ? TabFontActive : TabFont, rect,
                selected ? Ink : Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        // =====================================================================
        //  Load
        // =====================================================================
        private void SettingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                bool isAdmin = DatabaseHelper.IsUserAdmin(_userId);

                // Only admins get the Stock Thresholds tab; for everyone else it is removed completely.
                if (!isAdmin && tabStockThresholds != null && tabSettings.TabPages.Contains(tabStockThresholds))
                    tabSettings.TabPages.Remove(tabStockThresholds);

                if (tabSettings.TabCount > 0)
                {
                    var safeIndex = Math.Max(0, Math.Min(_selectedTabIndex, tabSettings.TabCount - 1));
                    tabSettings.SelectedIndex = safeIndex;
                }

                PositionActivityLayout();
                LoadUserProfile();
                LoadAttendanceStatus();
                LoadMyActivities();
                UpdateBackupVisibility();

                if (isAdmin)
                    LoadStockThresholdSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load Settings right now. Please check the database connection and try again.\n\n" + ex.Message,
                    "Settings Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                SetAttendanceStatus("Current status: unavailable.", Muted);

                if (btnTimeIn != null)
                    btnTimeIn.Enabled = false;

                if (btnTimeOut != null)
                    btnTimeOut.Enabled = false;
            }
        }

        private void UpdateBackupVisibility()
        {
            bool isAdmin = DatabaseHelper.IsUserAdmin(_userId);
            lblBackupDatabase.Visible = isAdmin;
            txtBackupDatabase.Visible = isAdmin;
            btnBackupDatabase.Visible = isAdmin;
            btnBackupDatabase.Enabled = isAdmin;

            if (isAdmin && string.IsNullOrWhiteSpace(txtBackupDatabase.Text))
            {
                txtBackupDatabase.Text = "lh_apparel_backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql";
            }

            tabAccount.Invalidate();
        }

        private void LoadUserProfile()
        {
            try
            {
                var rows = DatabaseHelper.ExecuteQuery(
                    "SELECT full_name, username FROM users WHERE id=@id",
                    new[] { DatabaseHelper.CreateParam("@id", _userId) });

                if (rows.Rows.Count == 0)
                    return;

                var row = rows.Rows[0];
                txtFullName.Text = row["full_name"]?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading account information: " + ex.Message, "Account Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasAssignedPosAccess()
        {
            return DatabaseHelper.UserHasAssignedPosAccess(_userId);
        }

        private void SetAttendanceStatus(string text, Color color)
        {
            if (lblAttendanceStatus == null)
                return;

            lblAttendanceStatus.Text = text;
            lblAttendanceStatus.ForeColor = color;
        }

        private void LoadAttendanceStatus()
        {
            try
            {
                bool isClockedIn = DatabaseHelper.IsUserClockedIn(_userId);
                DateTime? lastClockIn = DatabaseHelper.GetLastClockInTime(_userId);

                if (isClockedIn && lastClockIn.HasValue)
                {
                    SetAttendanceStatus($"Current status: Clocked in at {lastClockIn.Value:MMM dd, yyyy h:mm tt}.", Good);
                    if (btnTimeIn != null) btnTimeIn.Enabled = false;
                    if (btnTimeOut != null) btnTimeOut.Enabled = true;
                }
                else
                {
                    SetAttendanceStatus("Current status: Clocked out. Please time in when you start work.", Accent);
                    if (btnTimeIn != null) btnTimeIn.Enabled = true;
                    if (btnTimeOut != null) btnTimeOut.Enabled = false;
                }
            }
            catch
            {
                SetAttendanceStatus("Current status: unavailable.", Muted);
                if (btnTimeIn != null) btnTimeIn.Enabled = false;
                if (btnTimeOut != null) btnTimeOut.Enabled = false;
            }
        }

        private void btnTimeIn_Click(object sender, EventArgs e)
        {
            if (DatabaseHelper.IsUserClockedIn(_userId))
            {
                MessageBox.Show("You are already timed in. Please time out first before time in again.", "Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseHelper.ClockInUser(_userId))
            {
                DatabaseHelper.LogUserActivity(_userId, "Time In", "Clocked in successfully.");
                LoadMyActivities();
                MessageBox.Show("Time-in recorded successfully.", "Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceStatus();
            }
            else
            {
                MessageBox.Show("Unable to record time-in. Please try again.", "Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ConfirmExactCashCountBeforeTimeout()
        {
            decimal currentCashOnHand = DatabaseHelper.GetCashOnHand();

            using (var dialog = new Form())
            {
                dialog.Text = "Cash Count Before Timeout";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.Width = 440;
                dialog.Height = 260;
                dialog.MinimumSize = new Size(440, 260);
                dialog.BackColor = Color.White;

                var title = new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Ink,
                    Height = 34,
                    Text = "Cash on Hand Check",
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var currentCashLabel = new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Good,
                    Height = 28,
                    Text = $"Current cash on hand: ₱ {currentCashOnHand:N2}",
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var amountInput = new NumericUpDown
                {
                    DecimalPlaces = 2,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Increment = 1m,
                    Minimum = 0m,
                    Maximum = 100000000m,
                    Value = Math.Max(0m, Math.Min(100000000m, currentCashOnHand)),
                    TextAlign = HorizontalAlignment.Right,
                    Width = 220,
                    Margin = new Padding(0, 8, 0, 8)
                };

                var instruction = new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Top,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Muted,
                    Height = 36,
                    Text = "Enter the exact remaining cash amount. It must match the current cash on hand exactly.",
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var footer = new FlowLayoutPanel
                {
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(10),
                    WrapContents = false,
                    Anchor = AnchorStyles.Right | AnchorStyles.Bottom
                };

                var confirmButton = new Button
                {
                    AutoSize = true,
                    BackColor = Color.Black,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Margin = new Padding(6),
                    Padding = new Padding(14, 8, 14, 8),
                    Text = "Confirm & Time Out",
                    UseVisualStyleBackColor = false,
                    Cursor = Cursors.Hand
                };
                confirmButton.FlatAppearance.BorderSize = 0;

                var cancelButton = new Button
                {
                    AutoSize = true,
                    BackColor = Color.FromArgb(229, 231, 235),
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(31, 41, 55),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Margin = new Padding(6),
                    Padding = new Padding(12, 8, 12, 8),
                    Text = "Cancel",
                    UseVisualStyleBackColor = false,
                    Cursor = Cursors.Hand
                };
                cancelButton.FlatAppearance.BorderSize = 0;

                confirmButton.Click += (sender, args) =>
                {
                    decimal enteredCash = amountInput.Value;
                    if (enteredCash != currentCashOnHand)
                    {
                        MessageBox.Show($"Remaining cash must match the current cash on hand exactly. Required amount: ₱ {currentCashOnHand:N2}",
                            "Cash Count Mismatch",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        dialog.DialogResult = DialogResult.None;
                        return;
                    }

                    dialog.DialogResult = DialogResult.OK;
                };

                cancelButton.Click += (sender, args) => dialog.DialogResult = DialogResult.Cancel;

                footer.Controls.Add(confirmButton);
                footer.Controls.Add(cancelButton);

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Padding = new Padding(12),
                    ColumnCount = 1,
                    RowCount = 5
                };
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                layout.Controls.Add(title, 0, 0);
                layout.Controls.Add(currentCashLabel, 0, 1);
                layout.Controls.Add(instruction, 0, 2);
                layout.Controls.Add(amountInput, 0, 3);
                layout.Controls.Add(footer, 0, 4);

                dialog.Controls.Add(layout);
                dialog.AcceptButton = confirmButton;
                dialog.CancelButton = cancelButton;

                return dialog.ShowDialog(this) == DialogResult.OK;
            }
        }

        private void btnTimeOut_Click(object sender, EventArgs e)
        {
            if (!DatabaseHelper.IsUserClockedIn(_userId))
            {
                MessageBox.Show("You are not currently timed in. Please time in first.", "Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (HasAssignedPosAccess() && !ConfirmExactCashCountBeforeTimeout())
                return;

            decimal cashBefore = DatabaseHelper.GetCashOnHand();
            bool storeClosed = DatabaseHelper.IsAfterStoreHours(DateTime.Now);

            if (DatabaseHelper.ClockOutUser(_userId, resetCashOnHand: true))
            {
                DatabaseHelper.LogUserActivity(_userId, "Time Out", "Clocked out successfully with exact cash count confirmation.");
                LoadMyActivities();

                string cashNote = string.Empty;
                if (HasAssignedPosAccess())
                {
                    string closing = DateTime.Today.Add(DatabaseHelper.StoreCloseTime).ToString("h:mm tt");
                    cashNote = storeClosed
                        ? $"\n\nStore is closed, so cash on hand (₱ {cashBefore:N2}) was reset to ₱ 0.00 and saved in the cash log."
                        : $"\n\nCash on hand (₱ {cashBefore:N2}) was kept for the next shift. It resets on a time-out after {closing}.";
                }

                MessageBox.Show("Time-out recorded successfully." + cashNote, "Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAttendanceStatus();
            }
            else
            {
                MessageBox.Show("Unable to record time-out. Please try again.", "Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                MessageBox.Show("Please enter your current password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please enter a new password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Password confirmation does not match the new password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            string currentHash = DatabaseHelper.HashPassword(currentPassword);
            var storedHashRow = DatabaseHelper.ExecuteQuery(
                "SELECT password_hash FROM users WHERE id=@id",
                new[] { DatabaseHelper.CreateParam("@id", _userId) });

            if (storedHashRow.Rows.Count == 0)
            {
                MessageBox.Show("Unable to verify the current user account.", "Security Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string storedHash = storedHashRow.Rows[0]["password_hash"]?.ToString() ?? string.Empty;
            if (!string.Equals(currentHash, storedHash, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Current password is incorrect.", "Authentication Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCurrentPassword.Focus();
                return;
            }

            if (string.Equals(currentHash, DatabaseHelper.HashPassword(newPassword), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("New password cannot be the same as the current password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (DatabaseHelper.UpdateUserPassword(_userId, DatabaseHelper.HashPassword(newPassword)))
            {
                DatabaseHelper.LogUserActivity(_userId, "Password Updated", "Changed password successfully.");
                LoadMyActivities();
                MessageBox.Show("Password updated successfully.", "Security",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
            else
            {
                MessageBox.Show("Unable to update the password. Please try again.", "Security Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  Stock thresholds tab (admin only, built in code)
        // =====================================================================
        private void InitializeStockThresholdControls()
        {
            stockThresholdErrorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            stockThresholdErrorProvider.ContainerControl = this;

            tabStockThresholds = new TabPage
            {
                BackColor = Color.White,
                Padding = new Padding(18),
                Text = "Stock Thresholds",
                UseVisualStyleBackColor = false
            };
            tabSettings.TabPages.Add(tabStockThresholds);

            lblStockThresholdTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Ink,
                Location = new Point(25, 18),
                Text = "Stock Alert Thresholds",
                UseMnemonic = false
            };

            var lblHint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Muted,
                Location = new Point(28, 56),
                Text = "Whole numbers only. Critical must be lower than Low, and Low lower than Good.",
                UseMnemonic = false
            };

            lblCriticalStock = MakeThresholdLabel("Critical Stock", 92);
            txtCriticalStock = MakeThresholdBox("5", 114);

            lblLowStock = MakeThresholdLabel("Low Stock", 160);
            txtLowStock = MakeThresholdBox("10", 182);

            lblGoodStock = MakeThresholdLabel("Good Stock", 228);
            txtGoodStock = MakeThresholdBox("20", 250);

            lblStockThresholdError = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(153, 27, 27),
                Location = new Point(25, 296),
                Visible = false,
                UseMnemonic = false
            };

            btnSaveStockThresholds = new Button
            {
                Text = "SAVE THRESHOLDS",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.Black,
                ForeColor = Color.White,
                Location = new Point(25, 334),
                Size = new Size(200, 40),
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnSaveStockThresholds.FlatAppearance.BorderSize = 0;
            btnSaveStockThresholds.Click += btnSaveStockThresholds_Click;

            txtCriticalStock.KeyPress += OnStockThresholdKeyPress;
            txtLowStock.KeyPress += OnStockThresholdKeyPress;
            txtGoodStock.KeyPress += OnStockThresholdKeyPress;
            txtCriticalStock.KeyDown += OnStockThresholdKeyDown;
            txtLowStock.KeyDown += OnStockThresholdKeyDown;
            txtGoodStock.KeyDown += OnStockThresholdKeyDown;
            txtCriticalStock.TextChanged += OnStockThresholdTextChanged;
            txtLowStock.TextChanged += OnStockThresholdTextChanged;
            txtGoodStock.TextChanged += OnStockThresholdTextChanged;

            tabStockThresholds.Controls.Add(lblStockThresholdTitle);
            tabStockThresholds.Controls.Add(lblHint);
            tabStockThresholds.Controls.Add(lblCriticalStock);
            tabStockThresholds.Controls.Add(txtCriticalStock);
            tabStockThresholds.Controls.Add(lblLowStock);
            tabStockThresholds.Controls.Add(txtLowStock);
            tabStockThresholds.Controls.Add(lblGoodStock);
            tabStockThresholds.Controls.Add(txtGoodStock);
            tabStockThresholds.Controls.Add(lblStockThresholdError);
            tabStockThresholds.Controls.Add(btnSaveStockThresholds);
        }

        private static Label MakeThresholdLabel(string text, int y)
        {
            return new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                Location = new Point(25, y),
                Text = text,
                UseMnemonic = false
            };
        }

        private static TextBox MakeThresholdBox(string text, int y)
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(25, y),
                Size = new Size(200, 27),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Ink,
                Text = text
            };
        }

        private void LoadStockThresholdSettings()
        {
            try
            {
                var thresholds = DatabaseHelper.GetStockThresholdSettings();
                if (txtCriticalStock != null) txtCriticalStock.Text = thresholds.CriticalStock.ToString();
                if (txtLowStock != null) txtLowStock.Text = thresholds.LowStock.ToString();
                if (txtGoodStock != null) txtGoodStock.Text = thresholds.GoodStock.ToString();
                RefreshThresholdValidationState();
            }
            catch
            {
                if (txtCriticalStock != null) txtCriticalStock.Text = "5";
                if (txtLowStock != null) txtLowStock.Text = "10";
                if (txtGoodStock != null) txtGoodStock.Text = "20";
                RefreshThresholdValidationState();
            }
        }

        private void OnStockThresholdKeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            e.Handled = true;
        }

        private void OnStockThresholdKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V)
            {
                var pastedText = Clipboard.GetText();
                if (!string.IsNullOrWhiteSpace(pastedText) && pastedText.Any(ch => !char.IsDigit(ch)))
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    lblStockThresholdError.Text = "Only whole numbers are allowed in stock thresholds.";
                    lblStockThresholdError.Visible = true;
                    SetThresholdErrorHighlight((TextBox)sender, lblStockThresholdError.Text);
                }
            }
        }

        private void OnStockThresholdTextChanged(object sender, EventArgs e)
        {
            RefreshThresholdValidationState();
        }

        private void RefreshThresholdValidationState()
        {
            var criticalText = txtCriticalStock.Text.Trim();
            var lowText = txtLowStock.Text.Trim();
            var goodText = txtGoodStock.Text.Trim();

            string validationMessage = string.Empty;
            int critical = 0;
            int low = 0;
            int good = 0;

            if (string.IsNullOrWhiteSpace(criticalText))
            {
                validationMessage = "Critical Stock must be a whole number.";
            }
            else if (!int.TryParse(criticalText, out critical))
            {
                validationMessage = "Critical Stock must be a whole number.";
            }
            else if (critical < 0)
            {
                validationMessage = "Critical Stock cannot be negative.";
            }
            else if (string.IsNullOrWhiteSpace(lowText))
            {
                validationMessage = "Low Stock must be a whole number.";
            }
            else if (!int.TryParse(lowText, out low))
            {
                validationMessage = "Low Stock must be a whole number.";
            }
            else if (low < 0)
            {
                validationMessage = "Low Stock cannot be negative.";
            }
            else if (string.IsNullOrWhiteSpace(goodText))
            {
                validationMessage = "Good Stock must be a whole number.";
            }
            else if (!int.TryParse(goodText, out good))
            {
                validationMessage = "Good Stock must be a whole number.";
            }
            else if (good < 0)
            {
                validationMessage = "Good Stock cannot be negative.";
            }
            else
            {
                validationMessage = DatabaseHelper.ValidateStockThresholdValues(critical, low, good);
            }

            bool hasValidationError = !string.IsNullOrWhiteSpace(validationMessage);
            btnSaveStockThresholds.Enabled = !hasValidationError;

            if (hasValidationError)
            {
                if (validationMessage.Contains("Critical Stock"))
                    SetThresholdErrorHighlight(txtCriticalStock, validationMessage);
                else if (validationMessage.Contains("Low Stock"))
                    SetThresholdErrorHighlight(txtLowStock, validationMessage);
                else if (validationMessage.Contains("Good Stock"))
                    SetThresholdErrorHighlight(txtGoodStock, validationMessage);
                else
                    SetThresholdErrorHighlight(txtCriticalStock, validationMessage);

                lblStockThresholdError.Text = validationMessage;
                lblStockThresholdError.Visible = true;
                return;
            }

            ClearThresholdErrors();
            lblStockThresholdError.Visible = false;
            lblStockThresholdError.Text = string.Empty;
        }

        private void SetThresholdErrorHighlight(TextBox target, string message)
        {
            ClearThresholdErrors();
            stockThresholdErrorProvider.SetError(target, message);
            target.BackColor = Color.FromArgb(255, 240, 240);
            target.ForeColor = Color.FromArgb(153, 27, 27);
            target.BorderStyle = BorderStyle.FixedSingle;
        }

        private void ClearThresholdErrors()
        {
            stockThresholdErrorProvider.SetError(txtCriticalStock, string.Empty);
            stockThresholdErrorProvider.SetError(txtLowStock, string.Empty);
            stockThresholdErrorProvider.SetError(txtGoodStock, string.Empty);
            txtCriticalStock.BackColor = Color.White;
            txtLowStock.BackColor = Color.White;
            txtGoodStock.BackColor = Color.White;
            txtCriticalStock.ForeColor = Ink;
            txtLowStock.ForeColor = Ink;
            txtGoodStock.ForeColor = Ink;
        }

        private void btnSaveStockThresholds_Click(object sender, EventArgs e)
        {
            var criticalText = txtCriticalStock.Text.Trim();
            var lowText = txtLowStock.Text.Trim();
            var goodText = txtGoodStock.Text.Trim();

            if (!int.TryParse(criticalText, out int critical) ||
                !int.TryParse(lowText, out int low) ||
                !int.TryParse(goodText, out int good))
            {
                RefreshThresholdValidationState();
                return;
            }

            string validationError = DatabaseHelper.ValidateStockThresholdValues(critical, low, good);
            if (!string.IsNullOrWhiteSpace(validationError))
            {
                SetThresholdErrorHighlight(critical >= low ? txtCriticalStock : txtLowStock, validationError);
                lblStockThresholdError.Text = validationError;
                lblStockThresholdError.Visible = true;
                btnSaveStockThresholds.Enabled = false;
                return;
            }

            bool saved = DatabaseHelper.SaveStockThresholdSettings(critical, low, good, _userId);
            if (!saved)
            {
                lblStockThresholdError.Text = "Unable to save stock threshold settings. Please verify the entries and try again.";
                lblStockThresholdError.Visible = true;
                return;
            }

            lblStockThresholdError.Visible = false;
            lblStockThresholdError.Text = string.Empty;
            MessageBox.Show("Stock thresholds saved successfully.", "Stock Thresholds", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStockThresholdSettings();
        }

        // =====================================================================
        //  My Activities tab
        // =====================================================================
        private void InitializeActivityCalendar()
        {
            if (calendarActivity != null || tabMyActivities == null)
                return;

            calendarActivity = new MonthCalendar
            {
                Name = "calendarActivity",
                Location = new Point(25, 120),
                Size = new Size(250, 205),
                MaxSelectionCount = 1,
                ShowTodayCircle = true,
                TodayDate = DateTime.Today,
                Font = new Font("Segoe UI", 10F),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                TitleBackColor = Color.Black,
                TitleForeColor = Color.White,
                TrailingForeColor = Color.FromArgb(148, 163, 184)
            };
            calendarActivity.SetDate(DateTime.Today);

            calendarActivity.DateSelected += (sender, args) => LoadMyActivities(calendarActivity.SelectionStart.Date);
            calendarActivity.DateChanged += (sender, args) => LoadMyActivities(calendarActivity.SelectionStart.Date);

            tabMyActivities.Controls.Add(calendarActivity);
            PositionActivityLayout();
        }

        private void PositionActivityLayout()
        {
            if (tabMyActivities == null)
                return;

            int leftPadding = 25;
            int topPadding = 80;
            int gap = 18;
            int minSearchWidth = 220;
            int maxSearchWidth = Math.Min(260, Math.Max(minSearchWidth, tabMyActivities.ClientSize.Width - 470));
            int searchWidth = Math.Max(minSearchWidth, maxSearchWidth);

            if (txtActivitySearch != null)
            {
                txtActivitySearch.Location = new Point(leftPadding, topPadding);
                txtActivitySearch.Width = searchWidth;
                txtActivitySearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            if (calendarActivity != null)
            {
                calendarActivity.Location = new Point(leftPadding, topPadding + 40);
                calendarActivity.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            if (dgvMyActivities != null)
            {
                int gridLeft = Math.Max(300, leftPadding + searchWidth + gap);
                int gridTop = 60;
                int gridWidth = Math.Max(420, tabMyActivities.ClientSize.Width - gridLeft - 25);
                int gridHeight = Math.Max(300, tabMyActivities.ClientSize.Height - gridTop - 25);

                dgvMyActivities.Location = new Point(gridLeft, gridTop);
                dgvMyActivities.Size = new Size(gridWidth, gridHeight);
                dgvMyActivities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        private void txtActivitySearch_TextChanged(object sender, EventArgs e)
        {
            if (_activitySearchTimer == null)
                return;

            _activitySearchTimer.Stop();
            _activitySearchTimer.Start();
        }

        private DataTable CreateEmptyActivityTable()
        {
            var emptyTable = new DataTable();
            emptyTable.Columns.Add("action", typeof(string));
            emptyTable.Columns.Add("details", typeof(string));
            emptyTable.Columns.Add("created_at", typeof(DateTime));
            return emptyTable;
        }

        private void ApplyActivitySearchFilter()
        {
            if (dgvMyActivities == null)
                return;

            var source = _allActivityRows ?? CreateEmptyActivityTable();
            if (source.Columns.Count == 0)
                source = CreateEmptyActivityTable();

            var searchText = txtActivitySearch?.Text?.Trim() ?? string.Empty;
            var filteredRows = source.Clone();

            dgvMyActivities.SuspendLayout();
            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    foreach (DataRow row in source.Rows)
                        filteredRows.ImportRow(row);
                }
                else
                {
                    foreach (DataRow row in source.Rows)
                    {
                        var action = row["action"]?.ToString() ?? string.Empty;
                        var details = row["details"]?.ToString() ?? string.Empty;
                        var createdAt = row["created_at"]?.ToString() ?? string.Empty;

                        if (action.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            details.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            createdAt.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            filteredRows.ImportRow(row);
                        }
                    }
                }

                dgvMyActivities.DataSource = filteredRows;
                dgvMyActivities.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dgvMyActivities.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                if (dgvMyActivities.Columns.Contains("action"))
                    dgvMyActivities.Columns["action"].HeaderText = "Action";
                if (dgvMyActivities.Columns.Contains("details"))
                    dgvMyActivities.Columns["details"].HeaderText = "Details";
                if (dgvMyActivities.Columns.Contains("created_at"))
                {
                    dgvMyActivities.Columns["created_at"].HeaderText = "Date & Time";
                    dgvMyActivities.Columns["created_at"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";
                }

                foreach (DataGridViewColumn col in dgvMyActivities.Columns)
                {
                    if (!string.Equals(col.Name, "details", StringComparison.OrdinalIgnoreCase))
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    else
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                dgvMyActivities.ClearSelection();
            }
            finally
            {
                dgvMyActivities.ResumeLayout(true);
            }
        }

        private void LoadMyActivities(DateTime? selectedDate = null)
        {
            try
            {
                DatabaseHelper.EnsureUserActivitySchema();

                var parameters = new[] { DatabaseHelper.CreateParam("@userId", _userId) };
                var sql = "SELECT action, details, created_at FROM user_activities WHERE user_id=@userId ORDER BY created_at DESC";

                if (selectedDate.HasValue)
                {
                    sql = "SELECT action, details, created_at FROM user_activities WHERE user_id=@userId AND DATE(created_at) = @activityDate ORDER BY created_at DESC";
                    parameters = new[]
                    {
                        DatabaseHelper.CreateParam("@userId", _userId),
                        DatabaseHelper.CreateParam("@activityDate", selectedDate.Value.ToString("yyyy-MM-dd"))
                    };
                }

                _allActivityRows = DatabaseHelper.ExecuteQuery(sql, parameters);
                if (_allActivityRows == null || _allActivityRows.Columns.Count == 0)
                    _allActivityRows = CreateEmptyActivityTable();

                ApplyActivitySearchFilter();
            }
            catch
            {
                _allActivityRows = CreateEmptyActivityTable();
                ApplyActivitySearchFilter();
            }
        }

        private void chkShowPasswords_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPasswords.Checked;
            txtCurrentPassword.UseSystemPasswordChar = !show;
            txtNewPassword.UseSystemPasswordChar = !show;
            txtConfirmPassword.UseSystemPasswordChar = !show;
        }

        // =====================================================================
        //  Database backup (admin only)
        // =====================================================================
        private void btnBackupDatabase_Click(object sender, EventArgs e)
        {
            if (!DatabaseHelper.IsUserAdmin(_userId))
            {
                MessageBox.Show("Backup database is only available to admin accounts.", "Restricted Access",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.ValidateXamppDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Backup Not Available",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to download a backup of the database?",
                "Backup Database",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "SQL files (*.sql)|*.sql|Text files (*.txt)|*.txt|All files (*.*)|*.*";
                saveFileDialog.DefaultExt = "sql";
                saveFileDialog.AddExtension = true;

                var backupName = txtBackupDatabase.Text?.Trim();
                if (string.IsNullOrWhiteSpace(backupName))
                    backupName = $"lh_apparel_backup_{DateTime.Now:yyyyMMdd_HHmmss}.sql";
                if (!backupName.EndsWith(".sql", StringComparison.OrdinalIgnoreCase) &&
                    !backupName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    backupName += ".sql";

                saveFileDialog.FileName = backupName;
                saveFileDialog.Title = "Save database backup";

                if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    DatabaseHelper.EnsureUserActivitySchema();
                    DatabaseHelper.EnsureStockThresholdSettingsSchema();

                    var backupSql = CreateDatabaseBackupSql();
                    if (string.IsNullOrWhiteSpace(backupSql))
                        throw new InvalidOperationException("No database backup content was generated.");

                    File.WriteAllText(saveFileDialog.FileName, backupSql, Encoding.UTF8);
                    txtBackupDatabase.Text = Path.GetFileName(saveFileDialog.FileName);

                    MessageBox.Show("Database backup saved successfully. Import it into the existing 'lh_apparel' database in XAMPP without creating a new database.", "Backup Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to create the database backup: " + ex.Message, "Backup Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string CreateDatabaseBackupSql()
        {
            var builder = new StringBuilder();
            builder.AppendLine("-- L&H Apparel database backup");
            builder.AppendLine("-- Import this file into the existing 'lh_apparel' database in XAMPP/phpMyAdmin.");
            builder.AppendLine("-- Do not create a new database.");
            builder.AppendLine();
            builder.AppendLine("SET FOREIGN_KEY_CHECKS = 0;");
            builder.AppendLine();

            var tableNames = GetBackupTableNames();
            if (tableNames.Count == 0)
            {
                builder.AppendLine("-- No tables found in the database.");
                return builder.ToString();
            }

            foreach (var tableName in tableNames)
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (var schemaCmd = new MySqlCommand($"SHOW CREATE TABLE `{tableName}`", conn))
                    using (var schemaReader = schemaCmd.ExecuteReader())
                    {
                        if (schemaReader.Read())
                        {
                            string createStatement = schemaReader.GetString(1);
                            if (!string.IsNullOrWhiteSpace(createStatement))
                            {
                                var createSql = createStatement.Trim();
                                if (createSql.EndsWith(";", StringComparison.OrdinalIgnoreCase))
                                    createSql = createSql.Substring(0, createSql.Length - 1);

                                if (createSql.StartsWith("CREATE TABLE ", StringComparison.OrdinalIgnoreCase))
                                    createSql = createSql.Replace("CREATE TABLE `", "CREATE TABLE IF NOT EXISTS `");

                                builder.AppendLine($"-- Table: {tableName}");
                                builder.AppendLine(createSql + ";");
                                builder.AppendLine();
                            }
                        }
                    }

                    using (var dataCmd = new MySqlCommand($"SELECT * FROM `{tableName}`", conn))
                    using (var dataReader = dataCmd.ExecuteReader())
                    {
                        var columnNames = new List<string>();
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            columnNames.Add($"`{dataReader.GetName(i)}`");
                        }

                        while (dataReader.Read())
                        {
                            var values = new List<string>();
                            for (int i = 0; i < dataReader.FieldCount; i++)
                            {
                                values.Add(FormatSqlLiteralSafe(dataReader, i));
                            }

                            builder.AppendLine($"INSERT IGNORE INTO `{tableName}` ({string.Join(", ", columnNames)}) VALUES ({string.Join(", ", values)});");
                        }
                    }
                }

                builder.AppendLine();
            }

            builder.AppendLine("SET FOREIGN_KEY_CHECKS = 1;");
            return builder.ToString();
        }

        private static List<string> GetBackupTableNames()
        {
            var preferredOrder = new[]
            {
                "users",
                "categories",
                "suppliers",
                "settings",
                "stock_threshold_settings",
                "products",
                "sales",
                "expenses",
                "supplier_products",
                "attendance_logs",
                "user_activities",
                "stock_movements",
                "sale_items"
            };

            var orderLookup = preferredOrder
                .Select((tableName, index) => new { tableName, index })
                .ToDictionary(x => x.tableName, x => x.index, StringComparer.OrdinalIgnoreCase);

            var tableRows = DatabaseHelper.ExecuteQuery("SHOW TABLES");
            return tableRows.Rows
                .Cast<DataRow>()
                .Select(row => row[0]?.ToString())
                .Where(tableName => !string.IsNullOrWhiteSpace(tableName))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(tableName => orderLookup.ContainsKey(tableName) ? orderLookup[tableName] : int.MaxValue)
                .ThenBy(tableName => tableName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string FormatSqlLiteral(object value)
        {
            if (value == null || value == DBNull.Value)
                return "NULL";

            if (value is DateTime dateTimeValue)
            {
                if (dateTimeValue == DateTime.MinValue || dateTimeValue == DateTime.MinValue.Date)
                    return "NULL";

                return "'" + dateTimeValue.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }

            if (value is DateTimeOffset dateTimeOffsetValue)
            {
                if (dateTimeOffsetValue == default(DateTimeOffset))
                    return "NULL";

                return "'" + dateTimeOffsetValue.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }

            if (value is TimeSpan timeSpanValue)
                return "'" + timeSpanValue.ToString("hh\\:mm\\:ss") + "'";

            if (value is bool boolValue)
                return boolValue ? "1" : "0";

            string stringValue = value.ToString();
            if (string.IsNullOrWhiteSpace(stringValue))
                return "NULL";

            var cleaned = stringValue.Trim();
            if (cleaned == "0000-00-00" || cleaned == "0000-00-00 00:00:00" || cleaned == "00:00:00" ||
                cleaned == "0001-01-01" || cleaned == "0001-01-01 00:00:00" ||
                cleaned == "0000-00-00 00:00:00.000" || cleaned == "0001-01-01 00:00:00.000")
                return "NULL";

            if (DateTime.TryParse(cleaned, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var parsedDate))
            {
                if (parsedDate.Year == 1 && parsedDate.Month == 1 && parsedDate.Day == 1)
                    return "NULL";

                return "'" + parsedDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            }

            if (cleaned.Contains("/") && cleaned.Contains(":"))
            {
                if (DateTime.TryParseExact(cleaned, new[]
                {
                    "M/d/yyyy h:mm:ss tt",
                    "MM/dd/yyyy HH:mm:ss",
                    "M/d/yyyy HH:mm:ss",
                    "MM/dd/yyyy h:mm:ss tt",
                    "yyyy-MM-dd HH:mm:ss",
                    "yyyy-MM-dd"
                }, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var parsedExact))
                {
                    return "'" + parsedExact.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                }
            }

            string escaped = cleaned.Replace("\\", "\\\\").Replace("'", "''");
            return "'" + escaped + "'";
        }

        private static string FormatSqlLiteralSafe(MySqlDataReader reader, int index)
        {
            try
            {
                if (reader.IsDBNull(index))
                    return "NULL";

                object value = reader.GetValue(index);
                return FormatSqlLiteral(value);
            }
            catch
            {
                try
                {
                    string rawValue = reader.GetString(index);
                    if (string.IsNullOrWhiteSpace(rawValue))
                        return "NULL";
                    return FormatSqlLiteral(rawValue);
                }
                catch
                {
                    return "NULL";
                }
            }
        }
    }
}
