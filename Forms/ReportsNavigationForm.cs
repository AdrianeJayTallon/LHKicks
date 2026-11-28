using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using L_HApparel.Classes;

namespace L_HApparel.Forms
{
    /// <summary>
    /// Reports screen host. The reports are shown immediately (no "View Reports" /
    /// "Download Reports" menu any more). CSV export lives inside the reports screen
    /// (Export CSV = current tab, Export All CSV = every report).
    /// </summary>
    public partial class ReportsNavigationForm : Form
    {
        private readonly int _userId;
        private readonly HashSet<string> _permissions;

        public ReportsNavigationForm(int userId, IEnumerable<string> permissions = null)
        {
            _userId = userId;
            _permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (permissions != null)
            {
                foreach (var permission in permissions)
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        _permissions.Add(permission.Trim());
                }
            }

            Text = "Reports";
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(244, 246, 248);
            Width = 1150;
            Height = 700;

            bool allowed = HasAssignedPermission(DatabaseHelper.ReportsViewPermission)
                        || HasAssignedPermission(DatabaseHelper.ReportsDownloadPermission);

            if (!allowed)
            {
                Controls.Add(new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Text = "You do not have access to Reports.",
                    UseMnemonic = false
                });
                return;
            }

            // Show the real reports straight away.
            var reports = new ReportsForm(_userId, ReportsViewTab.Sales);
            reports.TopLevel = false;
            reports.FormBorderStyle = FormBorderStyle.None;
            reports.Dock = DockStyle.Fill;
            Controls.Add(reports);
            reports.Show();
        }

        private bool HasAssignedPermission(string permissionKey)
        {
            var effective = new HashSet<string>(_permissions, StringComparer.OrdinalIgnoreCase);

            if (_userId > 0)
            {
                try
                {
                    if (DatabaseHelper.IsUserAdmin(_userId))
                        return true;

                    foreach (var permission in DatabaseHelper.GetUserPermissions(_userId))
                    {
                        if (!string.IsNullOrWhiteSpace(permission))
                            effective.Add(permission.Trim());
                    }
                }
                catch
                {
                    // fall back to the permissions passed in
                }
            }

            if (effective.Any(p => p.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            return DatabaseHelper.HasAnyPermission(effective, permissionKey);
        }
    }
}
