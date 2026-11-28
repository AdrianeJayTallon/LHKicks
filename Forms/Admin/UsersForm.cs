using L_HApparel.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace L_HApparel.Forms.Admin
{
    public partial class UsersForm : Form
    {
        // ---- Palette ----
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color TextLabel = Color.FromArgb(55, 65, 81);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Accent = Color.FromArgb(220, 38, 38);
        private static readonly Color Good = Color.FromArgb(22, 163, 74);
        private static readonly Color ChipOnBack = Color.FromArgb(254, 226, 226);
        private static readonly Color ChipOnText = Color.FromArgb(185, 28, 28);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private const int FormPanelWidth = 420;
        private const int FieldWidth = 360;

        private static readonly string[] AllowedSuffixes = { "Jr.", "Sr." };
        private static readonly string[] ModuleNames =
        {
            "Products", "Inventory", "Categories", "POS", "Suppliers", "Expenses", "Reports", "Users"
        };

        // Parent task -> its child tasks. POS, Expenses and Users have no children, so they are not listed.
        private static readonly Dictionary<string, string[]> TaskGroups =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { DatabaseHelper.ProductPermission, new[] { DatabaseHelper.ProductCreatePermission, DatabaseHelper.ProductViewPermission, DatabaseHelper.ProductUpdatePermission } },
            { DatabaseHelper.CategoriesPermission, new[] { DatabaseHelper.CategoriesCreatePermission, DatabaseHelper.CategoriesViewPermission, DatabaseHelper.CategoriesUpdatePermission } },
            { DatabaseHelper.InventoryPermission, new[] { DatabaseHelper.InventoryAddPermission, DatabaseHelper.InventoryViewPermission, DatabaseHelper.InventoryUpdatePermission } },
            { DatabaseHelper.SuppliersPermission, new[] { DatabaseHelper.SuppliersAddPermission, DatabaseHelper.SuppliersViewPermission, DatabaseHelper.SuppliersUpdatePermission } },
            { DatabaseHelper.ReportsPermission, new[] { DatabaseHelper.ReportsViewPermission, DatabaseHelper.ReportsDownloadPermission } }
        };

        private readonly int _currentUserId;
        private readonly List<TaskPermissionOption> _taskOptions;
        private readonly List<CheckBox> _moduleChips = new List<CheckBox>();
        private CheckBox _chipAll;

        private DataTable _userTable;
        private int? _currentEditingUserId;
        private bool _suppressTaskEvents;   // true while the form itself changes checkboxes / roles
        private bool _syncingAllTasks;      // true while the "All Tasks" box is updated from the list
        private bool _updatingChips;
        private bool _showAdminRole;
        private bool _showOwnerRole;
        private bool _showStaffRole;
        private PasswordEyeToggle passwordEye;

        private Panel pnlForm;
        private Label lblFormTitle;
        private Label lblFormHint;
        private Label lblPasswordHint;
        private Label lblCount;
        private Label lblTaskCount;
        private TextBox txtUsername;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtPassword;
        private TextBox txtSearch;
        private ComboBox cmbSuffix;
        private CheckBox chkAllTasks;
        private CheckedListBox chkTaskAssignments;
        private RadioButton chkIsAdmin;
        private RadioButton chkIsOwner;
        private RadioButton chkIsStaff;
        private Button btnSave;
        private Button btnClear;
        private Button btnToggleStatus;
        private DataGridView dgvUsers;
        private StatTile tileTotal;
        private StatTile tileActive;
        private StatTile tileInactive;

        private sealed class TaskPermissionOption
        {
            public string Key { get; private set; }
            public string DisplayText { get; private set; }

            public TaskPermissionOption(string key, string displayText)
            {
                Key = key;
                DisplayText = displayText;
            }
        }

        public UsersForm(int currentUserId)
        {
            _currentUserId = currentUserId;
            _taskOptions = new List<TaskPermissionOption>
            {
                new TaskPermissionOption(DatabaseHelper.ProductPermission, "Products"),
                new TaskPermissionOption(DatabaseHelper.ProductCreatePermission, "Add Products"),
                new TaskPermissionOption(DatabaseHelper.ProductViewPermission, "View Products"),
                new TaskPermissionOption(DatabaseHelper.ProductUpdatePermission, "Update Products"),
                new TaskPermissionOption(DatabaseHelper.CategoriesPermission, "Categories"),
                new TaskPermissionOption(DatabaseHelper.CategoriesCreatePermission, "Add Categories"),
                new TaskPermissionOption(DatabaseHelper.CategoriesViewPermission, "View Categories"),
                new TaskPermissionOption(DatabaseHelper.CategoriesUpdatePermission, "Update Categories"),
                new TaskPermissionOption(DatabaseHelper.InventoryPermission, "Inventory"),
                new TaskPermissionOption(DatabaseHelper.InventoryAddPermission, "Add Quantity"),
                new TaskPermissionOption(DatabaseHelper.InventoryViewPermission, "View Inventory"),
                new TaskPermissionOption(DatabaseHelper.InventoryUpdatePermission, "Update Inventory"),
                new TaskPermissionOption(DatabaseHelper.PosPermission, "POS"),
                new TaskPermissionOption(DatabaseHelper.SuppliersPermission, "Suppliers"),
                new TaskPermissionOption(DatabaseHelper.SuppliersAddPermission, "Add Suppliers"),
                new TaskPermissionOption(DatabaseHelper.SuppliersViewPermission, "View Suppliers"),
                new TaskPermissionOption(DatabaseHelper.SuppliersUpdatePermission, "Update Suppliers"),
                new TaskPermissionOption(DatabaseHelper.ExpensesPermission, "Expenses"),
                new TaskPermissionOption(DatabaseHelper.ReportsPermission, "Reports"),
                new TaskPermissionOption(DatabaseHelper.ReportsViewPermission, "View Reports"),
                new TaskPermissionOption(DatabaseHelper.ReportsDownloadPermission, "Download Reports"),
                new TaskPermissionOption(DatabaseHelper.UsersPermission, "Users")
            };

            InitializeComponent();
            BuildUi();
            Load += UsersForm_Load;
        }

        // =====================================================================
        //  Clock-in guard
        // =====================================================================
        private bool IsClockedIn()
        {
            try { return DatabaseHelper.IsUserClockedIn(_currentUserId); }
            catch { return false; }
        }

        private bool EnsureClockedIn(string featureName)
        {
            if (IsClockedIn())
                return true;

            MessageBox.Show(
                "You are currently timed out.\n\nPlease Time In first before using " + featureName + ".",
                "Time In Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Enabled = false;
            return false;
        }

        private static void Warn(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // =====================================================================
        //  UI construction
        // =====================================================================
        private void BuildUi()
        {
            BackColor = PageColor;

            Panel pnlRight = BuildRightPanel();
            BuildFormPanel();

            Controls.Add(pnlRight);   // Fill first,
            Controls.Add(pnlForm);    // then Left

            // The eye icon is attached once the password box lives inside the form.
            passwordEye = PasswordEyeToggle.Attach(txtPassword);

            CueBanner.Set(txtUsername, "Enter username");
            CueBanner.Set(txtLastName, "Last name");
            CueBanner.Set(txtFirstName, "First name");
            CueBanner.Set(txtMiddleName, "Middle name (optional)");
            CueBanner.Set(txtPassword, "Enter password");
        }

        private Panel BuildRightPanel()
        {
            var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = PageColor, Padding = new Padding(16, 12, 16, 12) };

            // ---- Grid ----
            dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = LineColor,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvUsers.RowTemplate.Height = 34;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.Black;
            dgvUsers.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvUsers.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = Ink;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvUsers.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvUsers.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgvUsers.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvUsers.CellClick += dgvUsers_CellClick;
            dgvUsers.CellFormatting += dgvUsers_CellFormatting;

            // ---- Module filter chips ----
            // The chips have a fixed size measured from their text and the row wraps,
            // so every module name is fully visible.
            var flowChips = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 8),
                Margin = Padding.Empty
            };
            flowChips.Controls.Add(new Label
            {
                AutoSize = false,
                Size = new Size(72, 32),
                Text = "MODULE",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 8, 8),
                UseMnemonic = false
            });

            _chipAll = CreateChip("Show All", true, null);
            _chipAll.CheckedChanged += (s, e) =>
            {
                if (_updatingChips)
                    return;

                _updatingChips = true;
                foreach (CheckBox chip in _moduleChips)
                    chip.Checked = _chipAll.Checked;
                _updatingChips = false;

                ApplySearchFilter();
            };
            flowChips.Controls.Add(_chipAll);

            foreach (string moduleName in ModuleNames)
            {
                CheckBox chip = CreateChip(moduleName, false, moduleName.ToLowerInvariant());
                chip.CheckedChanged += (s, e) =>
                {
                    if (_updatingChips)
                        return;

                    _updatingChips = true;
                    _chipAll.Checked = _moduleChips.All(c => c.Checked);
                    _updatingChips = false;

                    ApplySearchFilter();
                };
                _moduleChips.Add(chip);
                flowChips.Controls.Add(chip);
            }

            // ---- Search bar ----
            var searchBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.Transparent };
            txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(0, 11),
                Width = 300
            };
            txtSearch.HandleCreated += (s, e) =>
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 1, "Search by name, username or role...");
            txtSearch.TextChanged += (s, e) => ApplySearchFilter();

            lblCount = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Location = new Point(316, 17),
                UseMnemonic = false
            };
            searchBar.Controls.Add(txtSearch);
            searchBar.Controls.Add(lblCount);

            // ---- Summary tiles ----
            tileTotal = new StatTile("Total users", Color.Black);
            tileActive = new StatTile("Active", Good);
            tileInactive = new StatTile("Inactive", Accent);

            var stats = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 92,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 10),
                Margin = Padding.Empty
            };
            stats.Controls.Add(tileTotal);
            stats.Controls.Add(tileActive);
            stats.Controls.Add(tileInactive);

            pnlRight.Controls.Add(dgvUsers);   // Fill first,
            pnlRight.Controls.Add(flowChips);  // then Top ones: the last one added ends up on top
            pnlRight.Controls.Add(searchBar);
            pnlRight.Controls.Add(stats);
            return pnlRight;
        }

        // Fixed-size chip: width comes from the measured text, so nothing is clipped.
        private CheckBox CreateChip(string text, bool bold, string tag)
        {
            var font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular);
            Size textSize = TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            var chip = new CheckBox
            {
                Appearance = Appearance.Button,
                AutoSize = false,
                BackColor = Color.White,
                Checked = true,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = font,
                ForeColor = ChipOnText,
                Margin = new Padding(0, 0, 8, 8),
                Padding = Padding.Empty,
                Size = new Size(textSize.Width + 32, 32),
                Tag = tag,
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
                UseVisualStyleBackColor = false
            };
            chip.FlatAppearance.BorderSize = 1;
            chip.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            chip.FlatAppearance.CheckedBackColor = ChipOnBack;
            chip.CheckedChanged += (s, e) => chip.ForeColor = chip.Checked ? ChipOnText : TextLabel;
            return chip;
        }

        private void BuildFormPanel()
        {
            pnlForm = new Panel
            {
                Dock = DockStyle.Left,
                Width = FormPanelWidth,
                BackColor = Color.White,
                AutoScroll = true
            };
            pnlForm.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawLine(pen, pnlForm.ClientSize.Width - 1, 0, pnlForm.ClientSize.Width - 1, pnlForm.ClientSize.Height);
            };
            pnlForm.Resize += (s, e) => pnlForm.Invalidate();

            lblFormTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Ink,
                Location = new Point(20, 14),
                UseMnemonic = false
            };
            lblFormHint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Muted,
                Location = new Point(22, 46),
                UseMnemonic = false
            };
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Controls.Add(lblFormHint);

            // ---- Identity ----
            AddFieldLabel("Username", true, 20, 84);
            txtUsername = MakeTextBox(20, 106, FieldWidth, 50);

            AddFieldLabel("Last Name", true, 20, 146);
            txtLastName = MakeTextBox(20, 168, FieldWidth, 15);
            txtLastName.KeyPress += (s, e) => ValidateLetterInput(e);

            AddFieldLabel("First Name", true, 20, 208);
            txtFirstName = MakeTextBox(20, 230, FieldWidth, 50);
            txtFirstName.KeyPress += (s, e) => ValidateLetterInput(e);

            AddFieldLabel("Middle Name", false, 20, 270);
            txtMiddleName = MakeTextBox(20, 292, 170, 15);
            txtMiddleName.KeyPress += (s, e) => ValidateLetterInput(e);

            AddFieldLabel("Suffix", false, 206, 270);
            cmbSuffix = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.White,
                ForeColor = Ink,
                Location = new Point(206, 292),
                Width = 174
            };
            cmbSuffix.Items.Add("None");
            cmbSuffix.Items.Add("Jr.");
            cmbSuffix.Items.Add("Sr.");
            cmbSuffix.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbSuffix);

            AddFieldLabel("Password", true, 20, 332);
            txtPassword = MakeTextBox(20, 354, FieldWidth, 100);
            txtPassword.UseSystemPasswordChar = true;

            lblPasswordHint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Location = new Point(22, 384),
                UseMnemonic = false
            };
            pnlForm.Controls.Add(lblPasswordHint);

            // ---- Role (segmented buttons) ----
            AddFieldLabel("Role", true, 20, 412);
            var flowRoles = new FlowLayoutPanel
            {
                Location = new Point(20, 434),
                Size = new Size(FieldWidth, 36),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            chkIsAdmin = MakeSegment("Admin", Accent);
            chkIsOwner = MakeSegment("Owner", Color.Black);
            chkIsStaff = MakeSegment("Staff", Color.Black);
            flowRoles.Controls.Add(chkIsAdmin);
            flowRoles.Controls.Add(chkIsOwner);
            flowRoles.Controls.Add(chkIsStaff);
            pnlForm.Controls.Add(flowRoles);

            // ---- Assigned tasks ----
            AddFieldLabel("Assigned Tasks", false, 20, 486);

            chkAllTasks = new CheckBox
            {
                AutoSize = true,
                Text = "All Tasks",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Ink,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Location = new Point(20, 510),
                UseMnemonic = false
            };
            chkAllTasks.CheckedChanged += chkAllTasks_CheckedChanged;
            pnlForm.Controls.Add(chkAllTasks);

            lblTaskCount = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Location = new Point(200, 512),
                Size = new Size(180, 20),
                TextAlign = ContentAlignment.MiddleRight,
                UseMnemonic = false
            };
            pnlForm.Controls.Add(lblTaskCount);

            chkTaskAssignments = new CheckedListBox
            {
                CheckOnClick = true,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(20, 540),
                Size = new Size(FieldWidth, 200),
                BackColor = Color.White,
                ForeColor = Ink,
                IntegralHeight = false
            };
            foreach (TaskPermissionOption task in _taskOptions)
                chkTaskAssignments.Items.Add(task.DisplayText);
            chkTaskAssignments.ItemCheck += chkTaskAssignments_ItemCheck;
            pnlForm.Controls.Add(chkTaskAssignments);

            // ---- Actions ----
            btnSave = MakeButton("SAVE USER", Color.Black, Color.White, 10F);
            btnSave.SetBounds(20, 758, 176, 42);
            btnSave.Click += btnSave_Click;

            btnClear = MakeButton("CLEAR", Color.FromArgb(229, 231, 235), Color.FromArgb(31, 41, 55), 10F);
            btnClear.SetBounds(204, 758, 80, 42);
            btnClear.Click += btnClear_Click;

            btnToggleStatus = MakeButton("DEACTIVATE USER", Accent, Color.White, 10F);
            btnToggleStatus.SetBounds(20, 810, FieldWidth, 40);
            btnToggleStatus.Click += btnToggleStatus_Click;

            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnToggleStatus);

            pnlForm.AutoScrollMinSize = new Size(0, 872);
        }

        private void AddFieldLabel(string text, bool required, int x, int y)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                BackColor = Color.Transparent,
                Location = new Point(x, y),
                UseMnemonic = false
            };
            pnlForm.Controls.Add(label);

            if (required)
            {
                Size size = TextRenderer.MeasureText(text, label.Font);
                pnlForm.Controls.Add(new Label
                {
                    Text = "*",
                    AutoSize = true,
                    Font = label.Font,
                    ForeColor = Accent,
                    BackColor = Color.Transparent,
                    Location = new Point(x + size.Width - 4, y),
                    UseMnemonic = false
                });
            }
        }

        private TextBox MakeTextBox(int x, int y, int width, int maxLength)
        {
            var box = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.White,
                ForeColor = Ink,
                Location = new Point(x, y),
                Width = width,
                MaxLength = maxLength
            };
            pnlForm.Controls.Add(box);
            return box;
        }

        private static Button MakeButton(string text, Color back, Color fore, float fontSize)
        {
            var b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private RadioButton MakeSegment(string text, Color checkedBack)
        {
            var radio = new RadioButton
            {
                Text = text,
                Appearance = Appearance.Button,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(112, 34),
                Margin = new Padding(0, 0, 8, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.White,
                ForeColor = TextLabel,
                UseVisualStyleBackColor = false
            };
            radio.FlatAppearance.BorderSize = 1;
            radio.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            radio.FlatAppearance.CheckedBackColor = checkedBack;
            radio.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            radio.CheckedChanged += (s, e) => radio.ForeColor = radio.Checked ? Color.White : TextLabel;
            radio.CheckedChanged += chkRole_CheckedChanged;
            return radio;
        }

        private void UpdateFormHeader()
        {
            bool editing = _currentEditingUserId.HasValue;

            lblFormTitle.Text = editing ? "Edit User" : "New User";
            lblFormHint.Text = editing
                ? "Change the details, then press Update."
                : "Fields marked * are required.";
            lblPasswordHint.Text = editing
                ? "Leave blank to keep the current password."
                : "Temporary password - changed at first login.";

            btnSave.Text = editing ? "UPDATE USER" : "SAVE USER";
            btnSave.BackColor = editing ? Accent : Color.Black;
            btnSave.FlatAppearance.MouseOverBackColor = editing ? Color.FromArgb(185, 28, 28) : Color.FromArgb(55, 55, 55);
            btnToggleStatus.Visible = editing;
        }

        // =====================================================================
        //  Input helpers
        // =====================================================================
        private void ValidateLetterInput(KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false;
                return;
            }

            e.Handled = !(char.IsLetter(e.KeyChar) || char.IsWhiteSpace(e.KeyChar) || e.KeyChar == '-' || e.KeyChar == '\'');
        }

        private static bool IsLettersOnly(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.All(ch => char.IsLetter(ch) || char.IsWhiteSpace(ch) || ch == '-' || ch == '\'');
        }

        private string GetSelectedSuffix()
        {
            string suffixValue = cmbSuffix.SelectedItem == null ? string.Empty : cmbSuffix.SelectedItem.ToString();
            if (string.IsNullOrWhiteSpace(suffixValue) || suffixValue.Equals("None", StringComparison.OrdinalIgnoreCase))
                return string.Empty;

            return AllowedSuffixes.Any(s => s.Equals(suffixValue, StringComparison.OrdinalIgnoreCase)) ? suffixValue : string.Empty;
        }

        private static string BuildFullName(string lastName, string firstName, string middleName, string suffix)
        {
            var nameParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(lastName))
                nameParts.Add(lastName.Trim());

            var firstNameParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(firstName))
                firstNameParts.Add(firstName.Trim());
            if (!string.IsNullOrWhiteSpace(middleName))
                firstNameParts.Add(middleName.Trim());

            if (firstNameParts.Count > 0)
            {
                string combined = string.Join(" ", firstNameParts);
                if (!string.IsNullOrWhiteSpace(suffix))
                    combined += " " + suffix.Trim();
                nameParts.Add(combined);
            }
            else if (!string.IsNullOrWhiteSpace(suffix))
            {
                nameParts.Add(suffix.Trim());
            }

            return string.Join(", ", nameParts);
        }

        private static string Str(DataRow row, string column)
        {
            if (row == null || !row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return string.Empty;

            return (Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? string.Empty).Trim();
        }

        private static string Sha256Hash(string input)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private void ResetShowPassword()
        {
            // Always go back to hidden after saving, clearing, or selecting another user.
            if (passwordEye != null)
                passwordEye.Revealed = false;
        }

        // =====================================================================
        //  Load / grid
        // =====================================================================
        private void UsersForm_Load(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Users"))
                return;

            LoadGrid();
            ClearForm();
        }

        private void LoadGrid()
        {
            try
            {
                _userTable = DatabaseHelper.ExecuteQuery(
                    @"SELECT u.id,
                             u.username AS 'Username',
                             COALESCE(NULLIF(u.full_name, ''), u.username) AS 'Name',
                             u.role AS 'Role',
                             COALESCE((SELECT GROUP_CONCAT(permission_key ORDER BY permission_key SEPARATOR ', ')
                                       FROM user_permissions WHERE user_id = u.id), '') AS 'Assigned Tasks',
                             CASE u.is_active WHEN 1 THEN 'Active' ELSE 'Inactive' END AS 'Status',
                             u.created_at AS 'Created',
                             u.last_name, u.first_name, u.middle_name, u.suffix
                      FROM users u
                      ORDER BY u.created_at DESC");

                dgvUsers.DataSource = _userTable;

                foreach (string hidden in new[] { "id", "last_name", "first_name", "middle_name", "suffix" })
                {
                    if (dgvUsers.Columns.Contains(hidden))
                        dgvUsers.Columns[hidden].Visible = false;
                }

                if (dgvUsers.Columns.Contains("Name"))
                    dgvUsers.Columns["Name"].FillWeight = 120;
                if (dgvUsers.Columns.Contains("Role"))
                    dgvUsers.Columns["Role"].FillWeight = 60;
                if (dgvUsers.Columns.Contains("Assigned Tasks"))
                    dgvUsers.Columns["Assigned Tasks"].FillWeight = 220;
                if (dgvUsers.Columns.Contains("Status"))
                    dgvUsers.Columns["Status"].FillWeight = 60;
                if (dgvUsers.Columns.Contains("Created"))
                {
                    dgvUsers.Columns["Created"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";
                    dgvUsers.Columns["Created"].FillWeight = 90;
                }

                ApplySearchFilter();
                UpdateStats();
                dgvUsers.ClearSelection();

                if (_currentEditingUserId.HasValue)
                    RefreshToggleButton(_currentEditingUserId.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStats()
        {
            int total = 0;
            int active = 0;

            if (_userTable != null)
            {
                total = _userTable.Rows.Count;
                active = _userTable.Select("Status = 'Active'").Length;
            }

            tileTotal.SetValue(total.ToString("N0", CultureInfo.CurrentCulture));
            tileActive.SetValue(active.ToString("N0", CultureInfo.CurrentCulture));
            tileInactive.SetValue((total - active).ToString("N0", CultureInfo.CurrentCulture));
        }

        private void ApplySearchFilter()
        {
            if (_userTable == null)
                return;

            var filters = new List<string>();
            string filterText = txtSearch.Text.Trim();
            if (filterText.Length > 0)
            {
                string safe = filterText.Replace("'", "''").Replace("[", "[[]")
                    .Replace("%", "[%]").Replace("*", "[*]");
                filters.Add("([Username] LIKE '%" + safe + "%' OR [Name] LIKE '%" + safe +
                            "%' OR [Role] LIKE '%" + safe + "%' OR [Assigned Tasks] LIKE '%" + safe + "%')");
            }

            if (_moduleChips.Count > 0)
            {
                var selected = _moduleChips.Where(c => c.Checked).Select(c => Convert.ToString(c.Tag)).ToList();
                if (selected.Count == 0)
                {
                    filters.Add("1 = 0");
                }
                else if (selected.Count < _moduleChips.Count)
                {
                    filters.Add("(" + string.Join(" OR ", selected.Select(m => "[Assigned Tasks] LIKE '%" + m + "%'")) + ")");
                }
            }

            try
            {
                _userTable.DefaultView.RowFilter = string.Join(" AND ", filters);
            }
            catch (Exception)
            {
                _userTable.DefaultView.RowFilter = string.Empty;
            }

            int shown = _userTable.DefaultView.Count;
            lblCount.Text = shown == 1 ? "1 user" : shown + " users";
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (!string.Equals(dgvUsers.Columns[e.ColumnIndex].Name, "Status", StringComparison.OrdinalIgnoreCase))
                return;

            string text = Convert.ToString(e.Value);
            if (string.Equals(text, "Active", StringComparison.OrdinalIgnoreCase))
                e.CellStyle.ForeColor = Good;
            else if (string.Equals(text, "Inactive", StringComparison.OrdinalIgnoreCase))
                e.CellStyle.ForeColor = Accent;
        }

        // =====================================================================
        //  Tasks: "All Tasks" master checkbox
        // =====================================================================
        private void UpdateAllTasksState(int checkedCount)
        {
            int total = chkTaskAssignments.Items.Count;

            _syncingAllTasks = true;
            try
            {
                chkAllTasks.Checked = total > 0 && checkedCount == total;
            }
            finally
            {
                _syncingAllTasks = false;
            }

            lblTaskCount.Text = checkedCount + " of " + total + " selected";
        }

        // Checking "All Tasks" ticks every task; unchecking it clears every task.
        private void chkAllTasks_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncingAllTasks)
                return;

            bool check = chkAllTasks.Checked;

            bool previous = _suppressTaskEvents;
            _suppressTaskEvents = true;
            try
            {
                for (int index = 0; index < chkTaskAssignments.Items.Count; index++)
                    chkTaskAssignments.SetItemChecked(index, check);
            }
            finally
            {
                _suppressTaskEvents = previous;
            }

            UpdateAllTasksState(check ? chkTaskAssignments.Items.Count : 0);
            SaveTaskSelectionIfEditing();
        }

        // Keeps "All Tasks" and the parent/child groups in step with the list.
        private void chkTaskAssignments_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_suppressTaskEvents)
                return;

            bool previous = _suppressTaskEvents;
            _suppressTaskEvents = true;   // changes made below must not re-trigger this handler
            try
            {
                ApplyGroupRules(e.Index, e.NewValue == CheckState.Checked);
            }
            finally
            {
                _suppressTaskEvents = previous;
            }

            int count = 0;
            for (int i = 0; i < chkTaskAssignments.Items.Count; i++)
            {
                bool on = i == e.Index ? e.NewValue == CheckState.Checked : chkTaskAssignments.GetItemChecked(i);
                if (on)
                    count++;
            }

            UpdateAllTasksState(count);

            if (!_currentEditingUserId.HasValue || _currentEditingUserId.Value <= 0)
                return;

            int userId = _currentEditingUserId.Value;
            if (!DatabaseHelper.CanUserEditUser(_currentUserId, userId))
                return;

            try
            {
                DatabaseHelper.SaveUserPermissions(userId, BuildTaskKeys(e.Index, e.NewValue));
            }
            catch (Exception ex)
            {
                Warn("Unable to save the task assignment: " + ex.Message, "Users");
            }
        }

        private int FindTaskIndex(string key)
        {
            return _taskOptions.FindIndex(t => t.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        }

        // changedIndex = the item the user just clicked, isChecked = its new state.
        private void ApplyGroupRules(int changedIndex, bool isChecked)
        {
            string changedKey = _taskOptions[changedIndex].Key;

            // Parent clicked: all of its children follow it.
            string[] children;
            if (TaskGroups.TryGetValue(changedKey, out children))
            {
                foreach (string childKey in children)
                {
                    int childIndex = FindTaskIndex(childKey);
                    if (childIndex >= 0)
                        chkTaskAssignments.SetItemChecked(childIndex, isChecked);
                }
                return;
            }

            // Child clicked: the parent is checked only while every child is checked.
            foreach (KeyValuePair<string, string[]> group in TaskGroups)
            {
                if (!group.Value.Any(k => k.Equals(changedKey, StringComparison.OrdinalIgnoreCase)))
                    continue;

                int parentIndex = FindTaskIndex(group.Key);
                if (parentIndex < 0)
                    return;

                bool allChecked = isChecked;
                if (allChecked)
                {
                    foreach (string siblingKey in group.Value)
                    {
                        int siblingIndex = FindTaskIndex(siblingKey);
                        if (siblingIndex >= 0 && siblingIndex != changedIndex && !chkTaskAssignments.GetItemChecked(siblingIndex))
                        {
                            allChecked = false;
                            break;
                        }
                    }
                }

                chkTaskAssignments.SetItemChecked(parentIndex, allChecked);
                return;
            }
        }

        // Used when loading a user: parent on => all children on; all children on => parent on.
        private void NormalizeTaskGroups()
        {
            foreach (KeyValuePair<string, string[]> group in TaskGroups)
            {
                int parentIndex = FindTaskIndex(group.Key);
                if (parentIndex < 0)
                    continue;

                var childIndexes = group.Value.Select(FindTaskIndex).Where(i => i >= 0).ToList();
                bool allChildren = childIndexes.Count > 0 && childIndexes.All(i => chkTaskAssignments.GetItemChecked(i));

                if (chkTaskAssignments.GetItemChecked(parentIndex))
                {
                    foreach (int i in childIndexes)
                        chkTaskAssignments.SetItemChecked(i, true);
                }
                else if (allChildren)
                {
                    chkTaskAssignments.SetItemChecked(parentIndex, true);
                }
            }
        }

        private void SaveTaskSelectionIfEditing()
        {
            if (!_currentEditingUserId.HasValue || _currentEditingUserId.Value <= 0)
                return;

            int userId = _currentEditingUserId.Value;
            if (!DatabaseHelper.CanUserEditUser(_currentUserId, userId))
                return;

            try
            {
                DatabaseHelper.SaveUserPermissions(userId, GetSelectedTaskKeys());
            }
            catch (Exception ex)
            {
                Warn("Unable to save the task assignments: " + ex.Message, "Users");
            }
        }

        // changingIndex = item whose state is about to change (ItemCheck fires before the change); -1 for none.
        private List<string> BuildTaskKeys(int changingIndex, CheckState newValue)
        {
            var keys = new List<string>();
            for (int index = 0; index < chkTaskAssignments.Items.Count; index++)
            {
                bool on = index == changingIndex
                    ? newValue == CheckState.Checked
                    : chkTaskAssignments.GetItemChecked(index);

                if (on)
                    keys.Add(_taskOptions[index].Key);
            }

            if (_showAdminRole && chkIsAdmin.Checked)
                keys.Add(DatabaseHelper.AdminPermission);

            return keys;
        }

        private List<string> GetSelectedTaskKeys()
        {
            return BuildTaskKeys(-1, CheckState.Unchecked);
        }

        // =====================================================================
        //  Roles
        // =====================================================================
        private string GetSelectedRole()
        {
            if (_showAdminRole && chkIsAdmin.Checked)
                return DatabaseHelper.AdminPermission;
            if (_showOwnerRole && chkIsOwner.Checked)
                return DatabaseHelper.OwnerRole;
            if (_showStaffRole && chkIsStaff.Checked)
                return DatabaseHelper.StaffRole;

            return string.Empty;
        }

        private bool IsRoleAssignmentAllowed(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return false;

            string currentUserRole = DatabaseHelper.GetUserRole(_currentUserId);
            if (currentUserRole.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase))
                return true;

            if (currentUserRole.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase))
                return !role.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase);

            return role.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateRoleCheckboxVisibility()
        {
            string currentUserRole = DatabaseHelper.GetUserRole(_currentUserId);
            bool isAdmin = currentUserRole.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase);
            bool isOwner = currentUserRole.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase);

            _showAdminRole = isAdmin;
            _showOwnerRole = isAdmin || isOwner;
            _showStaffRole = true;

            chkIsAdmin.Visible = _showAdminRole;
            chkIsOwner.Visible = _showOwnerRole;
            chkIsStaff.Visible = _showStaffRole;
        }

        private void ApplySelectedRole(int userId)
        {
            string role = DatabaseHelper.GetUserRole(userId);
            UpdateRoleCheckboxVisibility();

            string currentUserRole = DatabaseHelper.GetUserRole(_currentUserId);
            bool isCurrentUserAdmin = currentUserRole.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase);
            bool isCurrentUserOwner = currentUserRole.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase);
            bool isCurrentUserStaff = currentUserRole.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase);

            if (isCurrentUserStaff)
            {
                chkIsAdmin.Checked = false;
                chkIsOwner.Checked = false;
                chkIsStaff.Checked = true;
                return;
            }

            if (isCurrentUserOwner)
            {
                chkIsAdmin.Checked = false;
                chkIsOwner.Checked = role.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase);
                chkIsStaff.Checked = role.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase);
                return;
            }

            if (!isCurrentUserAdmin)
            {
                chkIsAdmin.Checked = false;
                chkIsOwner.Checked = false;
                chkIsStaff.Checked = false;
                return;
            }

            chkIsAdmin.Checked = role.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase);
            chkIsOwner.Checked = role.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase);
            chkIsStaff.Checked = role.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase);
        }

        private void chkRole_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = sender as RadioButton;
            if (radio == null || !radio.Checked || _suppressTaskEvents)
                return;

            if (!_currentEditingUserId.HasValue || _currentEditingUserId.Value <= 0)
                return;

            int editingId = _currentEditingUserId.Value;
            string selectedRole = GetSelectedRole();

            if (!CanEditSelectedUser(editingId) ||
                !IsRoleAssignmentAllowed(selectedRole) ||
                !DatabaseHelper.CanUserManageRole(_currentUserId, selectedRole))
            {
                bool previous = _suppressTaskEvents;
                _suppressTaskEvents = true;
                try { ApplySelectedRole(editingId); }
                finally { _suppressTaskEvents = previous; }
                return;
            }

            try
            {
                List<string> permissions = GetSelectedTaskKeys();
                DatabaseHelper.SaveUserPermissions(editingId, permissions);
                DatabaseHelper.SyncUserRole(editingId, permissions, selectedRole);
            }
            catch (Exception ex)
            {
                Warn("Unable to save the role: " + ex.Message, "Users");
            }
        }

        // =====================================================================
        //  Editor state
        // =====================================================================
        private bool IsProtectedAdminAccount(int userId)
        {
            if (userId <= 0 || userId == _currentUserId)
                return false;

            return DatabaseHelper.IsUserAdmin(userId) && !DatabaseHelper.IsUserAdmin(_currentUserId);
        }

        private bool CanEditSelectedUser(int userId)
        {
            if (userId <= 0)
                return false;

            return DatabaseHelper.CanUserEditUser(_currentUserId, userId);
        }

        private void UpdateUserEditorAvailability(int userId)
        {
            bool previous = _suppressTaskEvents;
            _suppressTaskEvents = true;
            try
            {
                string currentUserRole = DatabaseHelper.GetUserRole(_currentUserId);
                bool isCurrentUserAdmin = currentUserRole.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase);
                bool isCurrentUserOwner = currentUserRole.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase);
                bool isCurrentUserStaff = currentUserRole.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase);
                bool canEdit = CanEditSelectedUser(userId);

                txtUsername.Enabled = canEdit;
                txtLastName.Enabled = canEdit;
                txtFirstName.Enabled = canEdit;
                txtMiddleName.Enabled = canEdit;
                txtPassword.Enabled = canEdit;
                cmbSuffix.Enabled = canEdit;
                chkTaskAssignments.Enabled = canEdit;
                chkAllTasks.Enabled = canEdit;

                UpdateRoleCheckboxVisibility();
                chkIsAdmin.Enabled = canEdit;
                chkIsOwner.Enabled = canEdit;
                chkIsStaff.Enabled = canEdit;

                if (isCurrentUserStaff)
                {
                    chkIsAdmin.Checked = false;
                    chkIsOwner.Checked = false;
                    chkIsStaff.Checked = true;
                }
                else if (!isCurrentUserAdmin && !isCurrentUserOwner)
                {
                    chkIsAdmin.Checked = false;
                    chkIsOwner.Checked = false;
                    chkIsStaff.Checked = false;
                }

                btnSave.Enabled = canEdit;
                btnClear.Enabled = canEdit;
                btnToggleStatus.Enabled = canEdit && _currentEditingUserId.HasValue;
            }
            finally
            {
                _suppressTaskEvents = previous;
            }
        }

        private void RefreshToggleButton(int userId)
        {
            bool active = false;
            if (_userTable != null)
            {
                DataRow[] rows = _userTable.Select("id = " + userId.ToString(CultureInfo.InvariantCulture));
                active = rows.Length > 0 && string.Equals(Str(rows[0], "Status"), "Active", StringComparison.OrdinalIgnoreCase);
            }

            btnToggleStatus.Text = active ? "DEACTIVATE USER" : "ACTIVATE USER";
            btnToggleStatus.BackColor = active ? Accent : Good;
        }

        // =====================================================================
        //  Select a user from the list
        // =====================================================================
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView view = dgvUsers.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
            int userId = Convert.ToInt32(row["id"], CultureInfo.InvariantCulture);

            txtUsername.Text = Str(row, "Username");
            txtLastName.Text = Str(row, "last_name");
            txtFirstName.Text = Str(row, "first_name");
            txtMiddleName.Text = Str(row, "middle_name");

            int suffixIndex = cmbSuffix.Items.IndexOf(Str(row, "suffix"));
            cmbSuffix.SelectedIndex = suffixIndex >= 0 ? suffixIndex : 0;

            txtPassword.Clear();
            ResetShowPassword();

            LoadSelectedTaskPermissions(userId);
            UpdateFormHeader();
            RefreshToggleButton(userId);
        }

        private void LoadSelectedTaskPermissions(int userId)
        {
            _currentEditingUserId = userId;
            ApplySelectedTaskKeys(DatabaseHelper.GetUserPermissions(userId), userId);
            UpdateUserEditorAvailability(userId);
        }

        private void ApplySelectedTaskKeys(IEnumerable<string> permissions, int userId)
        {
            var assigned = new HashSet<string>(permissions ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);

            bool previous = _suppressTaskEvents;
            _suppressTaskEvents = true;
            try
            {
                for (int index = 0; index < chkTaskAssignments.Items.Count; index++)
                    chkTaskAssignments.SetItemChecked(index, assigned.Contains(_taskOptions[index].Key));

                NormalizeTaskGroups();

                ApplySelectedRole(userId);
            }
            finally
            {
                _suppressTaskEvents = previous;
            }

            UpdateAllTasksState(chkTaskAssignments.CheckedItems.Count);
        }

        // =====================================================================
        //  Save / Clear / Activate
        // =====================================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Users"))
                return;

            string username = txtUsername.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            string suffix = GetSelectedSuffix();
            string role = GetSelectedRole();
            string password = txtPassword.Text.Trim();
            bool isUpdate = _currentEditingUserId.HasValue;

            if (string.IsNullOrWhiteSpace(role))
            {
                Warn("Role is required. Please select Admin, Owner, or Staff.", "Validation");
                return;
            }

            if (username.Length == 0 || lastName.Length == 0 || firstName.Length == 0)
            {
                Warn("Username, Last Name, and First Name are required.", "Validation");
                return;
            }

            if (lastName.Length > 15)
            {
                Warn("Last name cannot exceed 15 characters.", "Validation");
                return;
            }

            if (firstName.Length > 50)
            {
                Warn("First name cannot exceed 50 characters.", "Validation");
                return;
            }

            if (middleName.Length > 15)
            {
                Warn("Middle name cannot exceed 15 characters.", "Validation");
                return;
            }

            if (!IsLettersOnly(lastName) || !IsLettersOnly(firstName) || (middleName.Length > 0 && !IsLettersOnly(middleName)))
            {
                Warn("Last name, first name, and middle name should contain letters only.", "Validation");
                return;
            }

            string currentUserRole = DatabaseHelper.GetUserRole(_currentUserId);
            if (currentUserRole.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase) &&
                !role.Equals(DatabaseHelper.StaffRole, StringComparison.OrdinalIgnoreCase))
            {
                Warn("Staff users can only create or assign Staff accounts.", "Restricted Access");
                return;
            }

            if (currentUserRole.Equals(DatabaseHelper.OwnerRole, StringComparison.OrdinalIgnoreCase) &&
                role.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase))
            {
                Warn("Owners cannot create or assign Admin accounts.", "Restricted Access");
                return;
            }

            if (!IsRoleAssignmentAllowed(role))
            {
                Warn("You cannot create or assign a role higher than your own account.", "Restricted Access");
                return;
            }

            if (!DatabaseHelper.CanUserManageRole(_currentUserId, role))
            {
                Warn("You do not have permission to assign this role.", "Restricted Access");
                return;
            }

            if (isUpdate && !CanEditSelectedUser(_currentEditingUserId.Value))
            {
                Warn("This user record cannot be edited by your current account.", "Restricted Access");
                return;
            }

            if (!isUpdate && password.Length == 0)
            {
                Warn("Password is required for new users.", "Validation");
                txtPassword.Focus();
                return;
            }

            if (password.Length > 0)
            {
                var policyErrors = PasswordPolicy.Validate(password, username);
                if (policyErrors.Count > 0)
                {
                    Warn((isUpdate ? "The new password" : "The temporary password") +
                        " does not meet the requirements:\n\n" + PasswordPolicy.FormatErrors(policyErrors),
                        "Weak Password");
                    txtPassword.Focus();
                    return;
                }
            }

            try
            {
                object duplicate = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM users WHERE username=@user AND id<>@id",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@user", username),
                        DatabaseHelper.CreateParam("@id", isUpdate ? _currentEditingUserId.Value : 0)
                    });

                if (duplicate != null && duplicate != DBNull.Value && Convert.ToInt32(duplicate, CultureInfo.InvariantCulture) > 0)
                {
                    Warn("This username is already taken. Please choose another one.", "Validation");
                    txtUsername.Focus();
                    return;
                }

                int userId;
                string fullName = BuildFullName(lastName, firstName, middleName, suffix);

                if (!isUpdate)
                {
                    userId = DatabaseHelper.InsertAndGetId(
                        @"INSERT INTO users (username, password_hash, last_name, first_name, middle_name, suffix, full_name, role, force_password_change)
                          VALUES (@user, @hash, @lastName, @firstName, @middleName, @suffix, @fullName, @role, @forcePasswordChange)",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@user", username),
                            DatabaseHelper.CreateParam("@hash", Sha256Hash(password)),
                            DatabaseHelper.CreateParam("@lastName", lastName),
                            DatabaseHelper.CreateParam("@firstName", firstName),
                            DatabaseHelper.CreateParam("@middleName", middleName),
                            DatabaseHelper.CreateParam("@suffix", suffix),
                            DatabaseHelper.CreateParam("@fullName", fullName),
                            DatabaseHelper.CreateParam("@role", role),
                            DatabaseHelper.CreateParam("@forcePasswordChange", 1)
                        });

                    DatabaseHelper.LogUserActivity(_currentUserId, "Created User",
                        "Created user '" + username + "' with full name '" + fullName + "'.");
                }
                else
                {
                    userId = _currentEditingUserId.Value;

                    DatabaseHelper.ExecuteNonQuery(
                        @"UPDATE users SET username=@user, last_name=@lastName, first_name=@firstName, middle_name=@middleName,
                                           suffix=@suffix, full_name=@fullName, role=@role WHERE id=@id",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@user", username),
                            DatabaseHelper.CreateParam("@lastName", lastName),
                            DatabaseHelper.CreateParam("@firstName", firstName),
                            DatabaseHelper.CreateParam("@middleName", middleName),
                            DatabaseHelper.CreateParam("@suffix", suffix),
                            DatabaseHelper.CreateParam("@fullName", fullName),
                            DatabaseHelper.CreateParam("@role", role),
                            DatabaseHelper.CreateParam("@id", userId)
                        });

                    if (password.Length > 0)
                    {
                        DatabaseHelper.ExecuteNonQuery(
                            "UPDATE users SET password_hash=@hash WHERE id=@id",
                            new[]
                            {
                                DatabaseHelper.CreateParam("@hash", Sha256Hash(password)),
                                DatabaseHelper.CreateParam("@id", userId)
                            });
                    }

                    DatabaseHelper.LogUserActivity(_currentUserId, "Updated User",
                        "Updated user '" + username + "' (" + lastName + ", " + firstName + ").");
                }

                List<string> selectedPermissions = GetSelectedTaskKeys();
                DatabaseHelper.SaveUserPermissions(userId, selectedPermissions);
                DatabaseHelper.SyncUserRole(userId, selectedPermissions, role);

                ClearForm();
                LoadGrid();
                MessageBox.Show("User saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving user: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            bool previous = _suppressTaskEvents;
            _suppressTaskEvents = true;
            try
            {
                _currentEditingUserId = null;

                txtUsername.Clear();
                txtLastName.Clear();
                txtFirstName.Clear();
                txtMiddleName.Clear();
                txtPassword.Clear();
                ResetShowPassword();
                cmbSuffix.SelectedIndex = 0;

                chkIsAdmin.Checked = false;
                chkIsOwner.Checked = false;
                chkIsStaff.Checked = false;

                for (int index = 0; index < chkTaskAssignments.Items.Count; index++)
                    chkTaskAssignments.SetItemChecked(index, false);

                UpdateRoleCheckboxVisibility();
            }
            finally
            {
                _suppressTaskEvents = previous;
            }

            UpdateAllTasksState(0);
            UpdateUserEditorAvailability(_currentUserId);
            UpdateFormHeader();

            if (dgvUsers != null)
                dgvUsers.ClearSelection();
        }

        private void btnToggleStatus_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Users"))
                return;

            if (!_currentEditingUserId.HasValue)
            {
                Warn("Please select a user from the list first.", "Users");
                return;
            }

            int id = _currentEditingUserId.Value;
            if (id == _currentUserId)
            {
                Warn("You cannot deactivate your own account.", "Warning");
                return;
            }

            if (IsProtectedAdminAccount(id))
            {
                Warn("This admin account can only be edited by the account owner.", "Restricted Access");
                return;
            }

            DataRow[] rows = _userTable == null
                ? new DataRow[0]
                : _userTable.Select("id = " + id.ToString(CultureInfo.InvariantCulture));
            if (rows.Length == 0)
                return;

            bool isActive = string.Equals(Str(rows[0], "Status"), "Active", StringComparison.OrdinalIgnoreCase);
            string username = Str(rows[0], "Username");
            string verb = isActive ? "Deactivate" : "Activate";

            if (MessageBox.Show(verb + " user '" + username + "'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("UPDATE users SET is_active=@status WHERE id=@id",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@status", isActive ? 0 : 1),
                        DatabaseHelper.CreateParam("@id", id)
                    });

                DatabaseHelper.LogUserActivity(_currentUserId,
                    isActive ? "Deactivated User" : "Activated User",
                    (isActive ? "Deactivated" : "Activated") + " user '" + username + "'.");

                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  Summary tile (title, big value, colored accent bar)
        // =====================================================================
        private sealed class StatTile : Panel
        {
            private readonly Label _value;
            private readonly Color _accent;

            public StatTile(string title, Color accent)
            {
                _accent = accent;
                DoubleBuffered = true;
                Size = new Size(190, 78);
                Margin = new Padding(0, 0, 12, 0);
                BackColor = Color.White;

                var titleLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Muted,
                    BackColor = Color.Transparent,
                    Location = new Point(16, 11),
                    Size = new Size(165, 18),
                    Text = title.ToUpperInvariant(),
                    UseMnemonic = false
                };

                _value = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                    ForeColor = Ink,
                    BackColor = Color.Transparent,
                    Location = new Point(14, 31),
                    Size = new Size(165, 38),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = "0",
                    UseMnemonic = false
                };

                Controls.Add(titleLabel);
                Controls.Add(_value);
            }

            public void SetValue(string text)
            {
                _value.Text = text;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

                using (var brush = new SolidBrush(_accent))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, Height);
            }
        }
    }
}
