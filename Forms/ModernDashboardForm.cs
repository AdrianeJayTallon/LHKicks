using L_HApparel.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace L_HApparel.Forms
{
    public partial class ModernDashboardForm : Form
    {
        private readonly int _userId;
        private readonly string _role;
        private readonly HashSet<string> _assignedPermissions;
        private readonly string[] _shortcutOrder =
        {
            DatabaseHelper.AttendancePermission
        };

        // Product ranking panels (Best 1st-3rd, Lowest last & 2nd to last)
        private Panel pnlBestProducts;
        private Panel pnlLowestProducts;
        private readonly Label[] _bestNameLabels = new Label[3];
        private readonly Label[] _bestAmountLabels = new Label[3];
        private readonly Label[] _lowNameLabels = new Label[2];
        private readonly Label[] _lowAmountLabels = new Label[2];

        private enum StockAlertState
        {
            Good,
            AlmostLow,
            Low
        }

        public Action<string> ModuleShortcutAction { get; set; }

        public ModernDashboardForm(int userId, IEnumerable<string> permissions = null, string role = "")
        {
            _userId = userId;
            _role = role ?? string.Empty;
            _assignedPermissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (permissions != null)
            {
                foreach (var permission in permissions)
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        _assignedPermissions.Add(permission.Trim());
                }
            }

            if (_assignedPermissions.Count == 0)
            {
                var resolvedRole = _role;
                if (string.IsNullOrWhiteSpace(resolvedRole))
                {
                    try
                    {
                        var roleRow = DatabaseHelper.ExecuteQuery(
                            "SELECT role FROM users WHERE id=@userId LIMIT 1",
                            new[] { DatabaseHelper.CreateParam("@userId", userId) });
                        if (roleRow.Rows.Count > 0)
                            resolvedRole = roleRow.Rows[0]["role"]?.ToString() ?? string.Empty;
                    }
                    catch
                    {
                        resolvedRole = string.Empty;
                    }
                }

                foreach (var permission in DatabaseHelper.GetUserPermissions(userId, resolvedRole))
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        _assignedPermissions.Add(permission.Trim());
                }
            }

            InitializeComponent();
            BuildProductRankingPanels();
            WireDashboardCardNavigation();
            Resize += ModernDashboardForm_Resize;
            Load += ModernDashboardForm_Load;
        }

        private bool HasAssignedPermission(params string[] permissionKeys)
        {
            if (permissionKeys == null || permissionKeys.Length == 0)
                return false;

            bool isAdminOrOwner = _role.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                _role.Equals("owner", StringComparison.OrdinalIgnoreCase);

            if (isAdminOrOwner)
                return true;

            foreach (var key in permissionKeys)
            {
                if (string.IsNullOrWhiteSpace(key))
                    continue;

                if (_assignedPermissions.Contains(key))
                    return true;
            }

            return false;
        }

        private bool CanViewSalesDashboard()
        {
            return HasAssignedPermission(
                DatabaseHelper.PosPermission,
                DatabaseHelper.ReportsPermission,
                DatabaseHelper.ReportsViewPermission,
                DatabaseHelper.ReportsDownloadPermission);
        }

        private bool CanViewLowStockDashboard()
        {
            return HasAssignedPermission(
                DatabaseHelper.InventoryPermission,
                DatabaseHelper.InventoryAddPermission,
                DatabaseHelper.InventoryViewPermission,
                DatabaseHelper.InventoryUpdatePermission);
        }

        private void ApplyDashboardPermissionVisibility()
        {
            var showSales = CanViewSalesDashboard();
            var showLowStock = CanViewLowStockDashboard();

            cardTotalSales.Visible = showSales;
            cardSalesToday.Visible = showSales;
            cardSalesMonth.Visible = showSales;
            salesChart.Visible = showSales;
            salesTrendTitle.Visible = showSales;
            cboSalesPeriod.Visible = showSales;
            pnlBestProducts.Visible = showSales;
            pnlLowestProducts.Visible = showSales;

            cardLowStock.Visible = showLowStock;
        }

        private void ModernDashboardForm_Load(object sender, EventArgs e)
        {
            ApplyDashboardPermissionVisibility();
            ApplyDashboardLayout();
            LoadQuickAccess();
            LoadSummaryStats();
            if (CanViewSalesDashboard())
                LoadSalesChart();
            LoadMyAttendance();
        }

        private void ModernDashboardForm_Resize(object sender, EventArgs e)
        {
            ApplyDashboardLayout();
        }

        // ------------------------------------------------------------------
        // Product ranking panels
        // ------------------------------------------------------------------
        private void BuildProductRankingPanels()
        {
            // hide the old single-line labels from the designer
            lblBestProductTitle.Visible = false;
            lblBestProductValue.Visible = false;
            lblLowestProductTitle.Visible = false;
            lblLowestProductValue.Visible = false;

            pnlBestProducts = CreateRankingPanel(
                "Best Selling Products", Color.FromArgb(22, 163, 74), 3,
                new[] { "1st", "2nd", "3rd" }, _bestNameLabels, _bestAmountLabels);

            // 3 rows high so both panels have the same height
            pnlLowestProducts = CreateRankingPanel(
                "Lowest Selling Products", Color.FromArgb(220, 38, 38), 3,
                new[] { "Lowest", "2nd Lowest" }, _lowNameLabels, _lowAmountLabels);

            pnlMain.Controls.Add(pnlBestProducts);
            pnlMain.Controls.Add(pnlLowestProducts);
        }

        private Panel CreateRankingPanel(string title, Color accent, int panelRows,
            string[] rankTexts, Label[] nameLabels, Label[] amountLabels)
        {
            const int width = 400;
            const int headerHeight = 48;
            const int rowHeight = 40;

            var panel = new Panel
            {
                Size = new Size(width, headerHeight + (panelRows * rowHeight) + 12),
                BackColor = Color.White
            };

            panel.Paint += (sender, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };

            panel.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accent
            });

            panel.Controls.Add(new Label
            {
                AutoSize = true,
                Text = title,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(29, 45, 68),
                Location = new Point(16, 16)
            });

            for (int i = 0; i < rankTexts.Length; i++)
            {
                int top = headerHeight + (i * rowHeight);

                var badge = new Label
                {
                    Text = rankTexts[i],
                    AutoSize = false,
                    Size = new Size(84, 26),
                    Location = new Point(14, top + 4),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = accent
                };

                nameLabels[i] = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    Text = "No sales yet",
                    Size = new Size(170, 26),
                    Location = new Point(106, top + 4),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(29, 45, 68)
                };

                amountLabels[i] = new Label
                {
                    AutoSize = false,
                    Text = "—",
                    Size = new Size(100, 26),
                    Location = new Point(width - 114, top + 4),
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.FromArgb(71, 85, 105)
                };

                ConfigureRankingLabel(nameLabels[i], accent);

                panel.Controls.Add(badge);
                panel.Controls.Add(nameLabels[i]);
                panel.Controls.Add(amountLabels[i]);
            }

            return panel;
        }

        private void ConfigureRankingLabel(Label nameLabel, Color accent)
        {
            if (nameLabel == null)
                return;

            var defaultColor = Color.FromArgb(29, 45, 68);
            var hoverColor = accent;
            var defaultFont = new Font("Segoe UI", 10F, FontStyle.Bold);
            var hoverFont = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Underline);

            nameLabel.Cursor = Cursors.Hand;
            nameLabel.Tag = null;
            nameLabel.Enabled = false;
            nameLabel.ForeColor = defaultColor;
            nameLabel.Font = defaultFont;

            nameLabel.MouseEnter += (sender, args) =>
            {
                if (nameLabel.Enabled && !string.Equals(nameLabel.Text, "No sales yet", StringComparison.OrdinalIgnoreCase))
                {
                    nameLabel.ForeColor = hoverColor;
                    nameLabel.Font = hoverFont;
                }
            };

            nameLabel.MouseLeave += (sender, args) =>
            {
                if (nameLabel.Enabled)
                {
                    nameLabel.ForeColor = defaultColor;
                    nameLabel.Font = defaultFont;
                }
            };

            nameLabel.Click += (sender, args) =>
            {
                try
                {
                    if (!nameLabel.Enabled || string.IsNullOrWhiteSpace(nameLabel.Text) ||
                        string.Equals(nameLabel.Text, "No sales yet", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(nameLabel.Text, "Never bought", StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }

                    if (HasAssignedPermission(DatabaseHelper.ProductPermission, DatabaseHelper.ProductViewPermission,
                        DatabaseHelper.ProductCreatePermission, DatabaseHelper.ProductUpdatePermission))
                    {
                        ModuleShortcutAction?.Invoke(DatabaseHelper.ProductPermission);
                    }
                }
                catch
                {
                    // Intentionally swallow UI click failures so the dashboard stays responsive.
                }
            };
        }

        // ------------------------------------------------------------------
        // Clickable dashboard cards: Products / Low Stock / Expenses
        // ------------------------------------------------------------------
        private void WireDashboardCardNavigation()
        {
            // Products card -> Products module
            WireNavigableCard(cardProducts, DatabaseHelper.ProductPermission, "View products →",
                () => HasAssignedPermission(
                    DatabaseHelper.ProductPermission,
                    DatabaseHelper.ProductViewPermission,
                    DatabaseHelper.ProductCreatePermission,
                    DatabaseHelper.ProductUpdatePermission));

            // Low Stock card -> Inventory module
            WireNavigableCard(cardLowStock, DatabaseHelper.InventoryPermission, "View inventory →",
                CanViewLowStockDashboard);

            // Expenses card -> Expenses module
            WireNavigableCard(cardExpenses, DatabaseHelper.ExpensesPermission, "View expenses →",
                () => HasAssignedPermission(DatabaseHelper.ExpensesPermission));
        }

        private void WireNavigableCard(Panel card, string moduleKey, string hintText, Func<bool> canOpen)
        {
            // Only make the card clickable when the user has access to that module
            if (card == null || !canOpen())
                return;

            var hint = new Label
            {
                AutoSize = true,
                Text = hintText,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(16, 104)
            };
            card.Controls.Add(hint);

            var normalColor = card.BackColor;
            var hoverColor = Color.FromArgb(246, 248, 252);

            EventHandler onClick = (s, e) =>
            {
                if (ModuleShortcutAction != null)
                    ModuleShortcutAction(moduleKey);
            };
            EventHandler onEnter = (s, e) => card.BackColor = hoverColor;
            EventHandler onLeave = (s, e) =>
            {
                // ignore leave events caused by moving onto a child label
                if (!card.ClientRectangle.Contains(card.PointToClient(System.Windows.Forms.Cursor.Position)))
                    card.BackColor = normalColor;
            };

            AttachCardHandlers(card, onClick, onEnter, onLeave);
        }

        private static void AttachCardHandlers(Control control, EventHandler click, EventHandler enter, EventHandler leave)
        {
            control.Cursor = Cursors.Hand;
            control.Click += click;
            control.MouseEnter += enter;
            control.MouseLeave += leave;

            foreach (Control child in control.Controls)
                AttachCardHandlers(child, click, enter, leave);
        }

        private void ApplyDashboardLayout()
        {
            if (pnlMain == null || salesChart == null || cboSalesPeriod == null || pnlBestProducts == null)
                return;

            pnlMain.SuspendLayout();
            try
            {
                const int cardWidth = 240;
                const int cardHeight = 128;
                const int gap = 18;
                const int sidePadding = 24;
                const int topPadding = 120;

                var visibleCards = new List<Panel>
                {
                    cardTotalSales,
                    cardSalesToday,
                    cardSalesMonth,
                    cardProducts,
                    cardLowStock,
                    cardExpenses
                }.Where(card => card != null && card.Visible).ToList();

                var columns = visibleCards.Count == 0 ? 1 : Math.Min(6, Math.Max(1, (pnlMain.ClientSize.Width - (sidePadding * 2) + gap) / (cardWidth + gap)));
                var rows = (int)Math.Ceiling(visibleCards.Count / (double)columns);
                var totalCardsWidth = (cardWidth * columns) + (gap * (columns - 1));
                var leftOffset = Math.Max(sidePadding, (pnlMain.ClientSize.Width - totalCardsWidth) / 2);

                for (var index = 0; index < visibleCards.Count; index++)
                {
                    var card = visibleCards[index];
                    var rowIndex = index / columns;
                    var colIndex = index % columns;
                    card.Size = new Size(cardWidth, cardHeight);
                    card.Location = new Point(leftOffset + (colIndex * (cardWidth + gap)), topPadding + (rowIndex * (cardHeight + gap)));
                }

                var chartTop = topPadding + (rows * (cardHeight + gap)) + 26;
                salesChart.Location = new Point(sidePadding, chartTop);
                salesChart.Size = new Size(Math.Max(820, Math.Min(pnlMain.ClientSize.Width - (sidePadding * 2), 1280)), 300);
                salesTrendTitle.Location = new Point(sidePadding, chartTop - 26);
                cboSalesPeriod.Location = new Point(Math.Max(sidePadding, pnlMain.ClientSize.Width - 210), 92);
                lblDate.Location = new Point(Math.Max(sidePadding, pnlMain.ClientSize.Width - lblDate.Width - 28), 36);

                // Ranking panels: side by side under the chart
                var rankingTop = salesChart.Bottom + 20;
                pnlBestProducts.Location = new Point(sidePadding, rankingTop);
                pnlLowestProducts.Location = new Point(pnlBestProducts.Right + 24, rankingTop);

                var attendanceTop = pnlBestProducts.Bottom + 24;

                // Attendance button sits above-left of the "My Attendance" heading
                pnlShortcuts.Location = new Point(sidePadding, attendanceTop);
                var titleTop = pnlShortcuts.Visible ? pnlShortcuts.Bottom + 8 : attendanceTop;

                lblAttendanceTitle.Location = new Point(sidePadding, titleTop);
                dgvAttendance.Location = new Point(sidePadding, lblAttendanceTitle.Bottom + 10);
                dgvAttendance.Size = new Size(Math.Max(820, pnlMain.ClientSize.Width - (sidePadding * 2)), 260);
            }
            finally
            {
                pnlMain.ResumeLayout();
            }
        }

        private Panel CreateStatCard(string title, string value, Color accent, Color softBackground)
        {
            // Child order matters: [0] value, [1] title, [2] badge (with dot inside), [3] accent bar.
            var card = new Panel
            {
                Size = new Size(240, 128),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(16),
            };

            card.Paint += (sender, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var accentBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accent,
                Margin = new Padding(0, 0, 0, 12)
            };

            var titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9.5F),
                ForeColor = ThemePalette.MutedText,
                Text = title,
                Location = new Point(18, 24)
            };

            var valueLabel = new Label
            {
                AutoEllipsis = true,
                AutoSize = true,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = ThemePalette.Black,
                MaximumSize = new Size(200, 44),
                Text = value,
                Location = new Point(16, 58)
            };

            var badge = new Panel
            {
                Size = new Size(36, 36),
                BackColor = softBackground,
                Location = new Point(188, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BorderStyle = BorderStyle.None
            };

            var innerDot = new Label
            {
                AutoSize = false,
                Size = new Size(12, 12),
                BackColor = accent,
                Margin = new Padding(0),
                Location = new Point(12, 12),
                Text = string.Empty
            };
            badge.Controls.Add(innerDot);

            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(badge);
            card.Controls.Add(accentBar);

            return card;
        }

        private void LoadQuickAccess()
        {
            pnlShortcuts.Controls.Clear();

            var shortcuts = _shortcutOrder
                .Where(permission => _assignedPermissions.Contains(permission))
                .ToList();

            foreach (var permissionKey in shortcuts)
            {
                pnlShortcuts.Controls.Add(CreateShortcutButton(permissionKey));
            }

            pnlShortcuts.Visible = shortcuts.Count > 0;
            lblSubtitle.Text = shortcuts.Count > 0
                ? "Quick access to your assigned work"
                : "No shortcuts assigned to this user yet";
        }

        private Button CreateShortcutButton(string permissionKey)
        {
            var button = new Button
            {
                AutoSize = true,
                BackColor = ThemePalette.Black,
                ForeColor = ThemePalette.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(18, 10, 18, 10),
                Margin = new Padding(0, 0, 10, 0),
                Text = GetShortcutDisplayText(permissionKey),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, args) =>
            {
                if (ModuleShortcutAction != null)
                    ModuleShortcutAction(permissionKey);
            };
            return button;
        }

        private string GetShortcutDisplayText(string permissionKey)
        {
            switch (permissionKey)
            {
                case DatabaseHelper.ProductPermission: return "Products";
                case DatabaseHelper.InventoryPermission: return "Inventory";
                case DatabaseHelper.PosPermission: return "Sales / POS";
                case DatabaseHelper.CategoriesPermission: return "Categories";
                case DatabaseHelper.SuppliersPermission: return "Suppliers";
                case DatabaseHelper.ExpensesPermission: return "Expenses";
                case DatabaseHelper.ReportsPermission: return "Reports";
                case DatabaseHelper.UsersPermission: return "Users";
                case DatabaseHelper.AttendancePermission: return "Attendance";
                default: return permissionKey;
            }
        }

        private void LoadSummaryStats()
        {
            try
            {
                if (CanViewSalesDashboard())
                {
                    var totalSales = DatabaseHelper.ExecuteScalar(
                        "SELECT COALESCE(SUM(total_amount),0) FROM sales");
                    lblTotalSalesValue = (Label)cardTotalSales.Controls[0];
                    lblTotalSalesValue.Text = $"₱ {Convert.ToDouble(totalSales):N2}";

                    var todaySales = DatabaseHelper.ExecuteScalar(
                        "SELECT COALESCE(SUM(total_amount),0) FROM sales WHERE DATE(created_at)=CURDATE()");
                    lblTodayValue = (Label)cardSalesToday.Controls[0];
                    lblTodayValue.Text = $"₱ {Convert.ToDouble(todaySales):N2}";

                    UpdatePeriodSalesCard(cboSalesPeriod?.SelectedItem?.ToString() ?? "This Month");
                }
                else
                {
                    cardSalesToday.Visible = false;
                    cardSalesMonth.Visible = false;
                }

                var totalProducts = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM products WHERE is_active=1");
                lblProductsValue = (Label)cardProducts.Controls[0];
                lblProductsValue.Text = totalProducts == null ? "0" : Convert.ToInt32(totalProducts).ToString();

                if (CanViewLowStockDashboard())
                {
                    var thresholds = DatabaseHelper.GetStockThresholdSettings();
                    var lowStock = DatabaseHelper.ExecuteScalar(
                        @"SELECT COUNT(*) FROM products p WHERE p.is_active=1 AND
                          COALESCE((SELECT SUM(CASE WHEN movement_type='in' THEN quantity
                                                WHEN movement_type='out' THEN -quantity ELSE 0 END)
                                FROM stock_movements sm WHERE sm.product_id=p.id),0) > 0 AND
                          COALESCE((SELECT SUM(CASE WHEN movement_type='in' THEN quantity
                                                WHEN movement_type='out' THEN -quantity ELSE 0 END)
                                FROM stock_movements sm WHERE sm.product_id=p.id),0) <= @lowStock",
                        new[] { DatabaseHelper.CreateParam("@lowStock", thresholds.LowStock) });
                    var almostLowStock = DatabaseHelper.ExecuteScalar(
                        @"SELECT COUNT(*) FROM products p WHERE p.is_active=1 AND
                          COALESCE((SELECT SUM(CASE WHEN movement_type='in' THEN quantity
                                                WHEN movement_type='out' THEN -quantity ELSE 0 END)
                                FROM stock_movements sm WHERE sm.product_id=p.id),0) > @lowStock AND
                          COALESCE((SELECT SUM(CASE WHEN movement_type='in' THEN quantity
                                                WHEN movement_type='out' THEN -quantity ELSE 0 END)
                                FROM stock_movements sm WHERE sm.product_id=p.id),0) < @goodStock",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@lowStock", thresholds.LowStock),
                            DatabaseHelper.CreateParam("@goodStock", thresholds.GoodStock)
                        });
                    lblLowStockValue = (Label)cardLowStock.Controls[0];
                    var lowStockCount = lowStock == null ? 0 : Convert.ToInt32(lowStock);
                    var almostLowStockCount = almostLowStock == null ? 0 : Convert.ToInt32(almostLowStock);
                    lblLowStockValue.Text = lowStockCount.ToString();
                    ApplyLowStockCardState(lowStockCount, almostLowStockCount);
                }
                else
                {
                    cardLowStock.Visible = false;
                }

                if (_assignedPermissions.Contains(DatabaseHelper.ExpensesPermission))
                {
                    var totalExpenses = DatabaseHelper.ExecuteScalar(
                        "SELECT COALESCE(SUM(amount),0) FROM expenses");
                    lblExpensesValue = (Label)cardExpenses.Controls[0];
                    lblExpensesValue.Text = $"₱ {Convert.ToDouble(totalExpenses):N2}";
                    cardExpenses.Visible = true;
                }
                else
                {
                    cardExpenses.Visible = false;
                }
            }
            catch
            {
                if (CanViewSalesDashboard())
                {
                    lblTodayValue = (Label)cardSalesToday.Controls[0];
                    lblTodayValue.Text = "₱ 0.00";
                    lblMonthValue = (Label)cardSalesMonth.Controls[0];
                    lblMonthValue.Text = "₱ 0.00";
                }
                lblProductsValue = (Label)cardProducts.Controls[0];
                lblProductsValue.Text = "0";
                if (CanViewLowStockDashboard() && cardLowStock != null)
                {
                    lblLowStockValue = (Label)cardLowStock.Controls[0];
                    lblLowStockValue.Text = "0";
                    ApplyLowStockCardState(0, 0);
                }
                if (cardExpenses != null)
                {
                    var expensesValue = (Label)cardExpenses.Controls[0];
                    expensesValue.Text = "₱ 0.00";
                    cardExpenses.Visible = _assignedPermissions.Contains(DatabaseHelper.ExpensesPermission);
                }
            }
        }

        private void UpdatePeriodSalesCard(string selectedPeriod)
        {
            var titleLabel = cardSalesMonth.Controls.Count > 1 ? cardSalesMonth.Controls[1] as Label : null;
            var valueLabel = cardSalesMonth.Controls.Count > 0 ? cardSalesMonth.Controls[0] as Label : null;
            if (titleLabel == null || valueLabel == null)
                return;

            titleLabel.Text = GetSalesPeriodTitle(selectedPeriod);

            var totalSales = DatabaseHelper.ExecuteScalar(BuildPeriodSalesQuery(selectedPeriod));
            var amount = totalSales == null ? 0d : Convert.ToDouble(totalSales);
            valueLabel.Text = $"₱ {amount:N2}";
            lblMonthValue = valueLabel;
        }

        private string GetSalesPeriodTitle(string selectedPeriod)
        {
            if (string.Equals(selectedPeriod, "This Week", StringComparison.OrdinalIgnoreCase))
                return "This Week";
            if (string.Equals(selectedPeriod, "Last Week", StringComparison.OrdinalIgnoreCase))
                return "Last Week";
            if (string.Equals(selectedPeriod, "This Year", StringComparison.OrdinalIgnoreCase))
                return "This Year";
            if (string.Equals(selectedPeriod, "Last Year", StringComparison.OrdinalIgnoreCase))
                return "Last Year";
            if (string.Equals(selectedPeriod, "Last Month", StringComparison.OrdinalIgnoreCase))
                return "Last Month";
            return "This Month";
        }

        private string BuildPeriodSalesQuery(string selectedPeriod)
        {
            if (string.Equals(selectedPeriod, "This Week", StringComparison.OrdinalIgnoreCase))
            {
                return @"SELECT COALESCE(SUM(total_amount), 0)
                          FROM sales
                          WHERE created_at >= DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)
                            AND created_at < DATE_ADD(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)";
            }

            if (string.Equals(selectedPeriod, "Last Week", StringComparison.OrdinalIgnoreCase))
            {
                return @"SELECT COALESCE(SUM(total_amount), 0)
                          FROM sales
                          WHERE created_at >= DATE_SUB(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)
                            AND created_at < DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)";
            }

            if (string.Equals(selectedPeriod, "This Year", StringComparison.OrdinalIgnoreCase))
            {
                return @"SELECT COALESCE(SUM(total_amount), 0)
                          FROM sales
                          WHERE YEAR(created_at) = YEAR(CURDATE())";
            }

            if (string.Equals(selectedPeriod, "Last Year", StringComparison.OrdinalIgnoreCase))
            {
                return @"SELECT COALESCE(SUM(total_amount), 0)
                          FROM sales
                          WHERE YEAR(created_at) = YEAR(CURDATE()) - 1";
            }

            if (string.Equals(selectedPeriod, "Last Month", StringComparison.OrdinalIgnoreCase))
            {
                return @"SELECT COALESCE(SUM(total_amount), 0)
                          FROM sales
                          WHERE created_at >= DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL -1 MONTH)
                            AND created_at < DATE_FORMAT(CURDATE(), '%Y-%m-01')";
            }

            return @"SELECT COALESCE(SUM(total_amount), 0)
                      FROM sales
                      WHERE created_at >= DATE_FORMAT(CURDATE(), '%Y-%m-01')
                        AND created_at < DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL 1 MONTH)";
        }

        private void LoadSalesChart()
        {
            if (!CanViewSalesDashboard())
            {
                salesChart.Visible = false;
                salesTrendTitle.Visible = false;
                cboSalesPeriod.Visible = false;
                pnlBestProducts.Visible = false;
                pnlLowestProducts.Visible = false;
                return;
            }

            try
            {
                var period = cboSalesPeriod?.SelectedItem?.ToString() ?? "This Month";
                UpdatePeriodSalesCard(period);

                var currentSalesData = DatabaseHelper.ExecuteQuery(BuildSalesChartQuery(period, false));
                var previousSalesData = DatabaseHelper.ExecuteQuery(BuildSalesChartQuery(period, true));

                var previousSeries = salesChart.Series["Previous Sales"];
                var currentSeries = salesChart.Series["Current Sales"];
                previousSeries.Points.Clear();
                currentSeries.Points.Clear();

                var currentMap = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                var previousMap = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                var displayLabels = new List<string>();

                if (currentSalesData != null)
                {
                    foreach (DataRow row in currentSalesData.Rows)
                    {
                        var label = row["period_label"]?.ToString() ?? string.Empty;
                        var value = row["total_sales"] == DBNull.Value ? 0d : Convert.ToDouble(row["total_sales"]);
                        if (string.IsNullOrWhiteSpace(label))
                            continue;

                        if (!currentMap.ContainsKey(label))
                            displayLabels.Add(label);

                        currentMap[label] = value;
                    }
                }

                if (previousSalesData != null)
                {
                    foreach (DataRow row in previousSalesData.Rows)
                    {
                        var label = row["period_label"]?.ToString() ?? string.Empty;
                        var value = row["total_sales"] == DBNull.Value ? 0d : Convert.ToDouble(row["total_sales"]);
                        if (string.IsNullOrWhiteSpace(label))
                            continue;

                        if (!previousMap.ContainsKey(label) && !displayLabels.Contains(label))
                            displayLabels.Add(label);

                        previousMap[label] = value;
                    }
                }

                if (displayLabels.Count == 0)
                {
                    previousSeries.Points.AddXY("No sales", 0d);
                    currentSeries.Points.AddXY("No sales", 0d);
                    salesChart.ChartAreas[0].AxisY.Minimum = 0;
                    LoadProductHighlights(period);
                    return;
                }

                foreach (var label in displayLabels)
                {
                    previousSeries.Points.AddXY(label, previousMap.ContainsKey(label) ? previousMap[label] : 0d);
                    currentSeries.Points.AddXY(label, currentMap.ContainsKey(label) ? currentMap[label] : 0d);
                }

                salesChart.ChartAreas[0].AxisY.Minimum = 0;
                salesChart.Legends[0].Enabled = true;
                LoadProductHighlights(period);
            }
            catch
            {
                var previousSeries = salesChart.Series["Previous Sales"];
                var currentSeries = salesChart.Series["Current Sales"];
                previousSeries.Points.Clear();
                currentSeries.Points.Clear();
                previousSeries.Points.AddXY("No sales", 0d);
                currentSeries.Points.AddXY("No sales", 0d);
                salesChart.ChartAreas[0].AxisY.Minimum = 0;
                ResetRankingLabels();
            }
        }

        private void LoadProductHighlights(string selectedPeriod)
        {
            try
            {
                // LEFT JOIN so active products with NO sales in the period are included (total = 0)
                var highlightQuery = $@"SELECT p.name AS product_name,
                                            COALESCE(SUM(sold.line_total), 0) AS total_sales
                                     FROM products p
                                     LEFT JOIN (SELECT si.product_id, si.line_total
                                                FROM sale_items si
                                                INNER JOIN sales s ON s.id = si.sale_id
                                                WHERE {BuildSalesDateFilter(selectedPeriod)}) sold
                                            ON sold.product_id = p.id
                                     WHERE p.is_active = 1
                                     GROUP BY p.id, p.name
                                     ORDER BY total_sales DESC, p.name ASC";

                var all = DatabaseHelper.ExecuteQuery(highlightQuery);
                ResetRankingLabels();

                if (all == null || all.Rows.Count == 0)
                    return;

                var rows = all.Rows.Cast<DataRow>().ToList();

                // Best selling: only products that actually have sales (1st, 2nd, 3rd)
                int bestShown = 0;
                for (int i = 0; i < _bestNameLabels.Length && i < rows.Count; i++)
                {
                    var total = rows[i]["total_sales"] == DBNull.Value ? 0d : Convert.ToDouble(rows[i]["total_sales"]);
                    if (total <= 0)
                        break;

                    FillRank(_bestNameLabels[i], _bestAmountLabels[i], rows[i]);
                    bestShown++;
                }

                // Lowest: Lowest, then 2nd Lowest (skip products already shown as best sellers)
                for (int i = 0; i < _lowNameLabels.Length; i++)
                {
                    int index = rows.Count - 1 - i;
                    if (index >= bestShown)
                        FillRank(_lowNameLabels[i], _lowAmountLabels[i], rows[index]);
                }
            }
            catch
            {
                ResetRankingLabels();
            }
        }

        private static void FillRank(Label nameLabel, Label amountLabel, DataRow row)
        {
            if (nameLabel == null || amountLabel == null || row == null)
                return;

            nameLabel.Text = row["product_name"]?.ToString() ?? "Unknown";
            nameLabel.Tag = row["product_name"]?.ToString();
            nameLabel.Enabled = !string.IsNullOrWhiteSpace(nameLabel.Text) &&
                !string.Equals(nameLabel.Text, "No sales yet", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(nameLabel.Text, "Unknown", StringComparison.OrdinalIgnoreCase);

            var total = row["total_sales"] == DBNull.Value ? 0d : Convert.ToDouble(row["total_sales"]);
            amountLabel.Text = total <= 0 ? "Never bought" : $"₱ {total:N2}";
        }

        private void ResetRankingLabels()
        {
            foreach (var l in _bestNameLabels.Concat(_lowNameLabels))
                if (l != null)
                {
                    l.Text = "No sales yet";
                    l.Tag = null;
                    l.Enabled = false;
                    l.ForeColor = Color.FromArgb(29, 45, 68);
                    l.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            foreach (var l in _bestAmountLabels.Concat(_lowAmountLabels))
                if (l != null) l.Text = "—";
        }

        private string BuildSalesDateFilter(string selectedPeriod)
        {
            if (string.Equals(selectedPeriod, "This Week", StringComparison.OrdinalIgnoreCase))
            {
                return @"s.created_at >= DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)
                          AND s.created_at < DATE_ADD(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)";
            }

            if (string.Equals(selectedPeriod, "Last Week", StringComparison.OrdinalIgnoreCase))
            {
                return @"s.created_at >= DATE_SUB(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)
                          AND s.created_at < DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)";
            }

            if (string.Equals(selectedPeriod, "This Year", StringComparison.OrdinalIgnoreCase))
            {
                return "YEAR(s.created_at) = YEAR(CURDATE())";
            }

            if (string.Equals(selectedPeriod, "Last Year", StringComparison.OrdinalIgnoreCase))
            {
                return "YEAR(s.created_at) = YEAR(CURDATE()) - 1";
            }

            if (string.Equals(selectedPeriod, "Last Month", StringComparison.OrdinalIgnoreCase))
            {
                return @"s.created_at >= DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL -1 MONTH)
                          AND s.created_at < DATE_FORMAT(CURDATE(), '%Y-%m-01')";
            }

            return @"s.created_at >= DATE_FORMAT(CURDATE(), '%Y-%m-01')
                      AND s.created_at < DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL 1 MONTH)";
        }

        private string BuildSalesChartQuery(string selectedPeriod, bool previousPeriod)
        {
            if (string.Equals(selectedPeriod, "This Week", StringComparison.OrdinalIgnoreCase))
            {
                var start = previousPeriod ? "DATE_SUB(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)" : "DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)";
                var end = previousPeriod ? "DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)" : "DATE_ADD(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)";

                return $@"SELECT DATE_FORMAT(s.created_at, '%a') AS period_label,
                               COALESCE(SUM(s.total_amount), 0) AS total_sales
                        FROM sales s
                        WHERE s.created_at >= {start}
                          AND s.created_at < {end}
                        GROUP BY DATE(s.created_at)
                        ORDER BY DATE(s.created_at)";
            }

            if (string.Equals(selectedPeriod, "Last Week", StringComparison.OrdinalIgnoreCase))
            {
                var start = previousPeriod ? "DATE_SUB(DATE_SUB(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY), INTERVAL 7 DAY)" : "DATE_SUB(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)";
                var end = previousPeriod ? "DATE_SUB(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)" : "DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)";

                return $@"SELECT DATE_FORMAT(s.created_at, '%a') AS period_label,
                               COALESCE(SUM(s.total_amount), 0) AS total_sales
                        FROM sales s
                        WHERE s.created_at >= {start}
                          AND s.created_at < {end}
                        GROUP BY DATE(s.created_at)
                        ORDER BY DATE(s.created_at)";
            }

            if (string.Equals(selectedPeriod, "This Year", StringComparison.OrdinalIgnoreCase))
            {
                var year = previousPeriod ? "YEAR(CURDATE()) - 1" : "YEAR(CURDATE())";
                return $@"SELECT DATE_FORMAT(s.created_at, '%b') AS period_label,
                               COALESCE(SUM(s.total_amount), 0) AS total_sales
                        FROM sales s
                        WHERE YEAR(s.created_at) = {year}
                        GROUP BY MONTH(s.created_at), DATE_FORMAT(s.created_at, '%b')
                        ORDER BY MONTH(s.created_at)";
            }

            if (string.Equals(selectedPeriod, "Last Year", StringComparison.OrdinalIgnoreCase))
            {
                var year = previousPeriod ? "YEAR(CURDATE()) - 2" : "YEAR(CURDATE()) - 1";
                return $@"SELECT DATE_FORMAT(s.created_at, '%b') AS period_label,
                               COALESCE(SUM(s.total_amount), 0) AS total_sales
                        FROM sales s
                        WHERE YEAR(s.created_at) = {year}
                        GROUP BY MONTH(s.created_at), DATE_FORMAT(s.created_at, '%b')
                        ORDER BY MONTH(s.created_at)";
            }

            if (string.Equals(selectedPeriod, "This Month", StringComparison.OrdinalIgnoreCase) || string.Equals(selectedPeriod, "Last Month", StringComparison.OrdinalIgnoreCase))
            {
                var start = "DATE_FORMAT(CURDATE(), '%Y-%m-01')";
                var end = "DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL 1 MONTH)";

                if (string.Equals(selectedPeriod, "This Month", StringComparison.OrdinalIgnoreCase) && previousPeriod)
                {
                    start = "DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL -1 MONTH)";
                    end = "DATE_FORMAT(CURDATE(), '%Y-%m-01')";
                }

                if (string.Equals(selectedPeriod, "Last Month", StringComparison.OrdinalIgnoreCase) && !previousPeriod)
                {
                    start = "DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL -1 MONTH)";
                    end = "DATE_FORMAT(CURDATE(), '%Y-%m-01')";
                }

                if (string.Equals(selectedPeriod, "Last Month", StringComparison.OrdinalIgnoreCase) && previousPeriod)
                {
                    start = "DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL -2 MONTH)";
                    end = "DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL -1 MONTH)";
                }

                return $@"SELECT DATE_FORMAT(s.created_at, '%d') AS period_label,
                               COALESCE(SUM(s.total_amount), 0) AS total_sales
                        FROM sales s
                        WHERE s.created_at >= {start}
                          AND s.created_at < {end}
                        GROUP BY DATE(s.created_at)
                        ORDER BY DATE(s.created_at)";
            }

            return @"SELECT DATE_FORMAT(s.created_at, '%d') AS period_label,
                            COALESCE(SUM(s.total_amount), 0) AS total_sales
                     FROM sales s
                     WHERE s.created_at >= DATE_FORMAT(CURDATE(), '%Y-%m-01')
                       AND s.created_at < DATE_ADD(DATE_FORMAT(CURDATE(), '%Y-%m-01'), INTERVAL 1 MONTH)
                     GROUP BY DATE(s.created_at)
                     ORDER BY DATE(s.created_at)";
        }

        private void ApplyLowStockCardState(int lowStockCount, int almostLowStockCount)
        {
            var state = lowStockCount > 0 ? StockAlertState.Low :
                (almostLowStockCount > 0 ? StockAlertState.AlmostLow : StockAlertState.Good);

            Color accentColor;
            Color softColor;
            Color textColor;

            switch (state)
            {
                case StockAlertState.Low:
                    accentColor = Color.FromArgb(239, 68, 68);
                    softColor = Color.FromArgb(255, 235, 235);
                    textColor = Color.FromArgb(153, 27, 27);
                    break;
                case StockAlertState.AlmostLow:
                    accentColor = Color.FromArgb(245, 158, 11);
                    softColor = Color.FromArgb(255, 247, 214);
                    textColor = Color.FromArgb(146, 64, 14);
                    break;
                default:
                    accentColor = Color.FromArgb(34, 197, 94);
                    softColor = Color.FromArgb(220, 252, 231);
                    textColor = Color.FromArgb(21, 128, 61);
                    break;
            }

            var accentBar = (Panel)cardLowStock.Controls[3];
            var badge = (Panel)cardLowStock.Controls[2];
            var innerDot = (Label)badge.Controls[0];

            accentBar.BackColor = accentColor;
            badge.BackColor = softColor;
            innerDot.BackColor = accentColor;
            lblLowStockValue.ForeColor = textColor;
            ((Label)cardLowStock.Controls[1]).ForeColor = textColor;
        }

        private void LoadMyAttendance()
        {
            try
            {
                var attendanceRows = DatabaseHelper.ExecuteQuery(
                    @"SELECT DATE_FORMAT(time_in, '%Y-%m-%d %H:%i:%s') AS 'Time In',
                              DATE_FORMAT(time_out, '%Y-%m-%d %H:%i:%s') AS 'Time Out',
                              DATE_FORMAT(created_at, '%Y-%m-%d %H:%i:%s') AS 'Recorded On'
                       FROM attendance_logs
                       WHERE user_id = @userId
                       ORDER BY created_at DESC
                       LIMIT 10",
                    new[] { DatabaseHelper.CreateParam("@userId", _userId) });

                dgvAttendance.DataSource = attendanceRows;

                if (attendanceRows.Rows.Count == 0)
                {
                    var emptyRow = attendanceRows.NewRow();
                    emptyRow["Time In"] = "No record";
                    emptyRow["Time Out"] = "No record";
                    emptyRow["Recorded On"] = "--";
                    attendanceRows.Rows.Add(emptyRow);
                }
            }
            catch
            {
                var emptyAttendance = new DataTable();
                emptyAttendance.Columns.Add("Time In", typeof(string));
                emptyAttendance.Columns.Add("Time Out", typeof(string));
                emptyAttendance.Columns.Add("Recorded On", typeof(string));
                emptyAttendance.Rows.Add("No record", "No record", "--");
                dgvAttendance.DataSource = emptyAttendance;
            }
        }
    }
}