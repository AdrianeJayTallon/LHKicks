using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using L_HApparel.Classes;
using L_HApparel.Forms.Admin;

namespace L_HApparel.Forms
{
    public partial class MainForm : Form
    {
        // Idle rules: warning after 30 s without activity, automatic logout 30 s after the warning.
        private const int IdleWarningSeconds = 30;
        private const int IdleTimeoutSeconds = 60;

        private readonly int _userId;
        private readonly string _fullName;
        private readonly string _role;
        private readonly HashSet<string> _permissions;
        private readonly IdleSessionGuard _idleGuard;

        private Form _currentForm;
        private Button _activeButton;
        private bool _logoutInProgress;
        private string _logoutDetails = "Closed the application session.";

        /// <summary>True when this window closed because the user logged out (LoginForm then shows itself again).</summary>
        public bool LogoutRequested { get; private set; }

        public MainForm(int userId, string fullName, string role, IEnumerable<string> permissions = null)
        {
            _userId = userId;
            _fullName = fullName;
            _role = role ?? "owner";
            _permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (permissions != null)
            {
                foreach (var permission in permissions)
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        _permissions.Add(permission.Trim());
                }
            }

            InitializeComponent();

            _idleGuard = new IdleSessionGuard(
                this,
                IdleWarningSeconds,
                IdleTimeoutSeconds,
                timedOut => LogoutToLogin(timedOut
                    ? "Automatically logged out after " + IdleTimeoutSeconds + " seconds of inactivity."
                    : "Logged out from the inactivity warning."),
                form => form is LoginForm);

            Load += MainForm_Load;
            FormClosed += MainForm_FormClosed;
        }

        // =====================================================================
        //  Permissions
        // =====================================================================
        private bool HasPermission(string permissionKey)
        {
            var effectivePermissions = new HashSet<string>(_permissions, StringComparer.OrdinalIgnoreCase);

            if (_userId > 0)
            {
                foreach (var permission in DatabaseHelper.GetUserPermissions(_userId, _role))
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        effectivePermissions.Add(permission.Trim());
                }
            }

            bool isAdminOrOwner = _role.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                _role.Equals("owner", StringComparison.OrdinalIgnoreCase) ||
                DatabaseHelper.IsUserAdmin(_userId);

            if (isAdminOrOwner || effectivePermissions.Any(p => p.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            if (effectivePermissions.Count == 0)
                return false;

            return DatabaseHelper.HasAnyPermission(effectivePermissions, permissionKey);
        }

        private bool HasAnyAssignedPermission(params string[] permissionKeys)
        {
            if (permissionKeys == null || permissionKeys.Length == 0)
                return false;

            foreach (var key in permissionKeys)
            {
                if (string.IsNullOrWhiteSpace(key))
                    continue;

                if (HasPermission(key))
                    return true;
            }

            return false;
        }

        // =====================================================================
        //  Load / close
        // =====================================================================
        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {_fullName}";
            lblRole.Text = _role.ToUpper();

            ConfigureUIByRole();

            SetActiveButton(btnDashboard);
            LoadForm(new ModernDashboardForm(_userId, _permissions, _role)
            {
                ModuleShortcutAction = OpenDashboardModule
            });

            _idleGuard.Start();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _idleGuard.Dispose();

            if (_userId > 0)
                DatabaseHelper.LogUserActivity(_userId, "Logged Out", _logoutDetails);
        }

        // Ends the session: stops the idle watcher, clocks the user out and CLOSES this window.
        // LoginForm (the original one) then shows itself again - no new login windows are created.
        private void LogoutToLogin(string details)
        {
            if (_logoutInProgress)
                return;

            _logoutInProgress = true;
            _logoutDetails = details;
            _idleGuard.Dispose();

            try
            {
                // Logout never resets Cash on Hand.
                // (Cash on Hand only resets from Settings -> Time Out, and only after store hours.)
                DatabaseHelper.ClockOutUser(_userId, resetCashOnHand: false);
            }
            catch
            {
            }

            LogoutRequested = true;
            Close();
        }

        // =====================================================================
        //  Role based menu
        // =====================================================================
        private void ConfigureUIByRole()
        {
            bool isAdminOrOwner = _role.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                _role.Equals("owner", StringComparison.OrdinalIgnoreCase) ||
                DatabaseHelper.IsUserAdmin(_userId);

            bool noExplicitPermissions = _permissions.Count == 0 &&
                (!(_userId > 0) || DatabaseHelper.GetUserPermissions(_userId, _role).Count == 0);

            btnProducts.Visible = true;
            btnProducts.Enabled = true;

            btnInventory.Visible = HasAnyAssignedPermission(
                DatabaseHelper.InventoryPermission,
                DatabaseHelper.InventoryAddPermission,
                DatabaseHelper.InventoryViewPermission,
                DatabaseHelper.InventoryUpdatePermission) || (isAdminOrOwner && noExplicitPermissions);

            btnSales.Visible = HasPermission(DatabaseHelper.PosPermission) || (isAdminOrOwner && noExplicitPermissions);

            btnSuppliers.Visible = HasAnyAssignedPermission(
                DatabaseHelper.SuppliersPermission,
                DatabaseHelper.SuppliersAddPermission,
                DatabaseHelper.SuppliersViewPermission,
                DatabaseHelper.SuppliersUpdatePermission) || (isAdminOrOwner && noExplicitPermissions);

            btnExpenses.Visible = HasPermission(DatabaseHelper.ExpensesPermission) || (isAdminOrOwner && noExplicitPermissions);

            btnReports.Visible = HasAnyAssignedPermission(
                DatabaseHelper.ReportsPermission,
                DatabaseHelper.ReportsViewPermission,
                DatabaseHelper.ReportsDownloadPermission) || (isAdminOrOwner && noExplicitPermissions);

            btnUsers.Visible = HasPermission(DatabaseHelper.UsersPermission) || (isAdminOrOwner && noExplicitPermissions);

            btnDashboard.Visible = true;
            btnSettings.Visible = true;
            btnSettings.Enabled = true;
        }

        public void LoadForm(Form form)
        {
            if (_currentForm != null)
                _currentForm.Dispose();

            _currentForm = form;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(form);
            form.BringToFront();
            form.Show();
        }

        private void SetActiveButton(Button btn)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.Transparent;
                _activeButton.ForeColor = Color.FromArgb(180, 180, 200);
            }

            btn.BackColor = ThemePalette.Red;
            btn.ForeColor = ThemePalette.White;
            _activeButton = btn;
        }

        private void EnsureAccess(string permissionKey, string displayName)
        {
            if (!HasPermission(permissionKey))
            {
                MessageBox.Show($"You do not have access to {displayName}.", "Permission",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                throw new InvalidOperationException("Access denied.");
            }
        }

        private void OpenDashboardModule(string permissionKey)
        {
            switch (permissionKey)
            {
                case DatabaseHelper.ProductPermission:
                case DatabaseHelper.ProductCreatePermission:
                case DatabaseHelper.ProductViewPermission:
                case DatabaseHelper.ProductUpdatePermission:
                    btnProducts_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.InventoryPermission:
                case DatabaseHelper.InventoryAddPermission:
                case DatabaseHelper.InventoryViewPermission:
                case DatabaseHelper.InventoryUpdatePermission:
                    btnInventory_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.PosPermission:
                    btnSales_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.CategoriesPermission:
                case DatabaseHelper.CategoriesCreatePermission:
                case DatabaseHelper.CategoriesViewPermission:
                case DatabaseHelper.CategoriesUpdatePermission:
                    btnProducts_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.SuppliersPermission:
                case DatabaseHelper.SuppliersAddPermission:
                case DatabaseHelper.SuppliersViewPermission:
                case DatabaseHelper.SuppliersUpdatePermission:
                    btnSuppliers_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.ExpensesPermission:
                    btnExpenses_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.ReportsPermission:
                case DatabaseHelper.ReportsViewPermission:
                case DatabaseHelper.ReportsDownloadPermission:
                    btnReports_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.UsersPermission:
                    btnUsers_Click(null, EventArgs.Empty);
                    break;
                case DatabaseHelper.AttendancePermission:
                    SetActiveButton(btnSettings);
                    LoadForm(new SettingsForm(_userId, 0));
                    break;
                default:
                    btnDashboard_Click(null, EventArgs.Empty);
                    break;
            }
        }

        // =====================================================================
        //  Sidebar buttons
        // =====================================================================
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDashboard);
            LoadForm(new ModernDashboardForm(_userId, _permissions, _role)
            {
                ModuleShortcutAction = OpenDashboardModule
            });
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            try
            {
                if (!HasAnyAssignedPermission(
                    DatabaseHelper.ProductPermission,
                    DatabaseHelper.ProductCreatePermission,
                    DatabaseHelper.ProductViewPermission,
                    DatabaseHelper.ProductUpdatePermission,
                    DatabaseHelper.CategoriesPermission,
                    DatabaseHelper.CategoriesCreatePermission,
                    DatabaseHelper.CategoriesViewPermission,
                    DatabaseHelper.CategoriesUpdatePermission))
                {
                    EnsureAccess(DatabaseHelper.ProductPermission, "Products");
                }

                SetActiveButton(btnProducts);

                var canAddProducts = HasAnyAssignedPermission(DatabaseHelper.ProductCreatePermission, DatabaseHelper.CategoriesCreatePermission);
                var canViewProducts = HasAnyAssignedPermission(DatabaseHelper.ProductViewPermission, DatabaseHelper.CategoriesViewPermission);
                var canUpdateProducts = HasAnyAssignedPermission(DatabaseHelper.ProductUpdatePermission, DatabaseHelper.CategoriesUpdatePermission);

                if (HasAnyAssignedPermission(
                    DatabaseHelper.ProductPermission,
                    DatabaseHelper.ProductCreatePermission,
                    DatabaseHelper.ProductViewPermission,
                    DatabaseHelper.ProductUpdatePermission))
                {
                    LoadForm(new ProductsForm(_userId, ProductFormMode.FullAccess, canAddProducts, canViewProducts, canUpdateProducts));
                    return;
                }

                if (HasAnyAssignedPermission(
                    DatabaseHelper.CategoriesPermission,
                    DatabaseHelper.CategoriesCreatePermission,
                    DatabaseHelper.CategoriesViewPermission,
                    DatabaseHelper.CategoriesUpdatePermission))
                {
                    LoadForm(new CategoriesForm(_userId, CategoryFormMode.FullAccess, canAddProducts, canViewProducts, canUpdateProducts));
                    return;
                }

                EnsureAccess(DatabaseHelper.ProductPermission, "Products");
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureAccess(DatabaseHelper.InventoryPermission, "Inventory");
                SetActiveButton(btnInventory);

                var canAddInventory = HasAnyAssignedPermission(DatabaseHelper.InventoryAddPermission);
                var canViewInventory = HasAnyAssignedPermission(DatabaseHelper.InventoryViewPermission);
                var canUpdateInventory = HasAnyAssignedPermission(DatabaseHelper.InventoryUpdatePermission);

                LoadForm(new InventoryForm(_userId, InventoryFormMode.FullAccess, canAddInventory, canViewInventory, canUpdateInventory));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureAccess(DatabaseHelper.PosPermission, "POS");
                SetActiveButton(btnSales);
                LoadForm(new SalesForm(_userId));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            try
            {
                if (!HasAnyAssignedPermission(
                    DatabaseHelper.SuppliersPermission,
                    DatabaseHelper.SuppliersAddPermission,
                    DatabaseHelper.SuppliersViewPermission,
                    DatabaseHelper.SuppliersUpdatePermission))
                {
                    EnsureAccess(DatabaseHelper.SuppliersPermission, "Suppliers");
                }

                SetActiveButton(btnSuppliers);

                var canAddSuppliers = HasAnyAssignedPermission(DatabaseHelper.SuppliersAddPermission);
                var canViewSuppliers = HasAnyAssignedPermission(DatabaseHelper.SuppliersViewPermission);
                var canUpdateSuppliers = HasAnyAssignedPermission(DatabaseHelper.SuppliersUpdatePermission);

                LoadForm(new SuppliersForm(_userId, SupplierFormMode.FullAccess, canAddSuppliers, canViewSuppliers, canUpdateSuppliers));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnExpenses_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureAccess(DatabaseHelper.ExpensesPermission, "Expenses");
                SetActiveButton(btnExpenses);
                LoadForm(new ExpensesForm(_userId));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureAccess(DatabaseHelper.ReportsPermission, "Reports");
                SetActiveButton(btnReports);
                LoadForm(new ReportsNavigationForm(_userId, _permissions));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureAccess(DatabaseHelper.UsersPermission, "User Management");
                SetActiveButton(btnUsers);
                LoadForm(new UsersForm(_userId));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnSettings);
            LoadForm(new SettingsForm(_userId));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (_logoutInProgress)
                return;

            if (MessageBox.Show("Are you sure you want to logout?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LogoutToLogin("Logged out from the sidebar.");
            }
        }
    }
}