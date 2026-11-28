using L_HApparel.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public enum ReportsViewTab
    {
        Sales = 0,
        Expenses = 1,
        Inventory = 2,
        Attendance = 3,
        Suppliers = 4,
        UserCreation = 5,
        AuditLogs = 6
    }

    public partial class ReportsForm : Form
    {
        // ---- Palette ----
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Accent = Color.FromArgb(220, 38, 38);
        private static readonly Color Good = Color.FromArgb(22, 163, 74);

        private static readonly Font TabFont = new Font("Segoe UI", 10F);
        private static readonly Font TabFontActive = new Font("Segoe UI", 10F, FontStyle.Bold);

        private const string DateFormat = "yyyy-MM-dd";
        private const string DateTimeFormat = "yyyy-MM-dd hh:mm tt";

        private readonly int _userId;
        private readonly ReportsViewTab _startTab;
        private readonly bool _isReadOnlyMode;
        private bool _suppressRangeEvents = true;

        private Button _openSalesReceiptButton;
        private Button _openAuditReceiptButton;
        private Button _openInventoryReceiptButton;
        private TabPage tabAttendance;
        private DataGridView dgvAttendanceReport;
        private Panel pnlAttendanceBar;
        private Label lblAttendanceSummary;
        private Label lblAttendanceEmployee;
        private Label lblAttendanceFrom;
        private Label lblAttendanceTo;
        private TextBox txtAttendanceEmployee;
        private DateTimePicker dtpAttendanceFrom;
        private DateTimePicker dtpAttendanceTo;
        private Button btnApplyAttendanceFilters;
        private TabPage tabSuppliers;
        private DataGridView dgvSuppliersReport;
        private Panel pnlSuppliersBar;
        private Label lblSuppliersSummary;
        private TabPage tabUserCreation;
        private DataGridView dgvUserCreationReport;
        private Panel pnlUserCreationBar;
        private Label lblUserCreationSummary;
        private TabPage tabAuditLogs;
        private DataGridView dgvAuditLogsReport;
        private Panel pnlAuditLogsBar;
        private Label lblAuditLogsSummary;

        public ReportsForm(int userId, ReportsViewTab startTab = ReportsViewTab.Sales, bool isReadOnly = false)
        {
            _userId = userId;
            _startTab = startTab;
            _isReadOnlyMode = isReadOnly;
            DatabaseHelper.EnsureUserActivitySchema();
            InitializeComponent();
            InitializeAttendanceReportTab();
            InitializeSuppliersReportTab();
            InitializeUserCreationReportTab();
            InitializeAuditLogsReportTab();

            _openSalesReceiptButton = AddBarButton(pnlSalesBar, "Open Receipt", Color.Black);
            _openSalesReceiptButton.Click += (s, e) => OpenSelectedSalesReceipt();

            _openAuditReceiptButton = AddBarButton(pnlAuditLogsBar, "Open Receipt", Color.Black);
            _openAuditReceiptButton.Click += (s, e) => OpenSelectedAuditLogReceipt();

            _openInventoryReceiptButton = AddBarButton(pnlInvBar, "Return Receipts", Color.Black);
            _openInventoryReceiptButton.Click += (s, e) => OpenInventoryReturnReceipts();

            ApplyModernStyle();

            dgvSalesReport.DoubleClick += (s, e) => OpenSelectedSalesReceipt();
            dgvAuditLogsReport.DoubleClick += (s, e) => OpenSelectedAuditLogReceipt();
            dgvInventoryReport.DoubleClick += (s, e) => OpenInventoryReturnReceipts();
            Load += ReportsForm_Load;
        }

        // =====================================================================
        //  Modern look
        // =====================================================================
        private void ApplyModernStyle()
        {
            BackColor = PageColor;

            pnlTop.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawLine(pen, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            };

            foreach (TabPage page in tabReports.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = PageColor;
                page.Padding = new Padding(0, 12, 0, 0);
            }

            StyleBar(pnlSalesBar, lblSalesSummary, Accent);
            StyleBar(pnlExpBar, lblExpenseSummary, Color.FromArgb(202, 138, 4));
            StyleBar(pnlInvBar, lblInventorySummary, Good);
            StyleBar(pnlAttendanceBar, lblAttendanceSummary, Color.Black);
            StyleBar(pnlSuppliersBar, lblSuppliersSummary, Accent);
            StyleBar(pnlUserCreationBar, lblUserCreationSummary, Color.Black);
            StyleBar(pnlAuditLogsBar, lblAuditLogsSummary, Good);

            foreach (DataGridView grid in new[]
            {
                dgvSalesReport, dgvExpensesReport, dgvInventoryReport, dgvAttendanceReport,
                dgvSuppliersReport, dgvUserCreationReport, dgvAuditLogsReport
            })
            {
                StyleGrid(grid);
            }

            dgvUserCreationReport.CellFormatting += dgvUserCreationReport_CellFormatting;
        }

        private static void StyleBar(Panel bar, Label summary, Color accent)
        {
            bar.BackColor = Color.White;
            bar.Height = 56;
            bar.Padding = new Padding(1);
            bar.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, bar.Width - 1, bar.Height - 1);
                using (var brush = new SolidBrush(accent))
                    e.Graphics.FillRectangle(brush, 0, 0, 4, bar.Height);
            };

            summary.AutoSize = true;
            summary.UseMnemonic = false;
            summary.BackColor = Color.Transparent;
            summary.ForeColor = Ink;
            summary.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            summary.Location = new Point(18, 17);
        }

        private static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = LineColor;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowHeadersVisible = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;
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
            cells.Padding = new Padding(8, 0, 8, 0);

            DataGridViewCellStyle alt = g.AlternatingRowsDefaultCellStyle;
            alt.BackColor = Color.FromArgb(249, 250, 251);
            alt.ForeColor = Ink;
            alt.SelectionBackColor = Color.FromArgb(254, 226, 226);
            alt.SelectionForeColor = Color.Black;
        }

        private static void FormatColumn(DataGridView grid, string name, string format, bool alignRight, float fillWeight = 0f)
        {
            if (grid == null || !grid.Columns.Contains(name))
                return;

            DataGridViewColumn col = grid.Columns[name];
            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;

            if (alignRight)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (fillWeight > 0f)
                col.FillWeight = fillWeight;
        }

        private static Button AddBarButton(Panel bar, string text, Color back)
        {
            var host = new Panel
            {
                Dock = DockStyle.Right,
                Width = 168,
                BackColor = Color.White,
                Padding = new Padding(0, 11, 16, 11)
            };

            var button = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;

            host.Controls.Add(button);
            bar.Controls.Add(host);
            return button;
        }

        private static Label MakeFilterLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Muted,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 20, 6, 0),
                UseMnemonic = false
            };
        }

        private static DateTimePicker MakeFilterDatePicker()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = DateFormat,
                Width = 112,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 15, 14, 0)
            };
        }

        private void tabReports_DrawItem(object sender, DrawItemEventArgs e)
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

        private void dgvUserCreationReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridView grid = (DataGridView)sender;
            if (!string.Equals(grid.Columns[e.ColumnIndex].Name, "Status", StringComparison.OrdinalIgnoreCase))
                return;

            string text = Convert.ToString(e.Value);
            if (string.Equals(text, "Active", StringComparison.OrdinalIgnoreCase))
                e.CellStyle.ForeColor = Good;
            else if (string.Equals(text, "Inactive", StringComparison.OrdinalIgnoreCase))
                e.CellStyle.ForeColor = Accent;
        }

        // =====================================================================
        //  Clock-in guard / permissions
        // =====================================================================
        private bool IsClockedIn()
        {
            try { return DatabaseHelper.IsUserClockedIn(_userId); }
            catch { return false; }
        }

        private void ShowClockInRequired(string featureName)
        {
            MessageBox.Show(
                $"You are currently timed out.\n\nPlease Time In first before using {featureName}.",
                "Time In Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private bool EnsureClockedIn(string featureName)
        {
            if (IsClockedIn())
                return true;

            ShowClockInRequired(featureName);
            Enabled = false;
            return false;
        }

        private bool UserCanDownload()
        {
            if (_isReadOnlyMode)
                return false;

            try
            {
                if (DatabaseHelper.IsUserAdmin(_userId))
                    return true;

                var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var permission in DatabaseHelper.GetUserPermissions(_userId))
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        permissions.Add(permission.Trim());
                }

                if (permissions.Any(p => p.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase)))
                    return true;

                return DatabaseHelper.HasAnyPermission(permissions, DatabaseHelper.ReportsDownloadPermission);
            }
            catch
            {
                return false;
            }
        }

        // =====================================================================
        //  Filters (date range + quick range)
        // =====================================================================
        private void ReportsForm_Load(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Reports"))
                return;

            btnExport.Visible = UserCanDownload();

            _suppressRangeEvents = true;
            cmbQuickRange.SelectedIndex = 3; // This Month
            ApplyQuickRange("This Month");
            SyncAttendanceDates();

            tabReports.SelectedIndex = (int)_startTab;
            ReloadAllReports();
            _suppressRangeEvents = false;
        }

        private void ApplyQuickRange(string name)
        {
            DateTime today = DateTime.Today;
            DateTime from = today;
            DateTime to = today;

            switch (name)
            {
                case "Today":
                    break;
                case "This Week":
                    from = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
                    break;
                case "This Month":
                    from = new DateTime(today.Year, today.Month, 1);
                    break;
                case "Last Month":
                    from = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
                    to = from.AddMonths(1).AddDays(-1);
                    break;
                case "This Year":
                    from = new DateTime(today.Year, 1, 1);
                    break;
                default:
                    return;
            }

            bool previous = _suppressRangeEvents;
            _suppressRangeEvents = true;
            dtpFrom.Value = from;
            dtpTo.Value = to;
            _suppressRangeEvents = previous;
        }

        private void SyncAttendanceDates()
        {
            if (dtpAttendanceFrom != null)
                dtpAttendanceFrom.Value = dtpFrom.Value;

            if (dtpAttendanceTo != null)
                dtpAttendanceTo.Value = dtpTo.Value;
        }

        private void ReloadAllReports()
        {
            LoadSalesReport();
            LoadExpensesReport();
            LoadInventoryReport();
            LoadAttendanceReport();
            LoadSuppliersReport();
            LoadUserCreationReport();
            LoadAuditLogsReport();
        }

        private void cmbQuickRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressRangeEvents)
                return;

            string selected = Convert.ToString(cmbQuickRange.SelectedItem);
            if (string.IsNullOrEmpty(selected) || selected == "Custom")
                return;

            ApplyQuickRange(selected);
            SyncAttendanceDates();
            ReloadAllReports();
        }

        private void dtpRange_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressRangeEvents)
                return;

            _suppressRangeEvents = true;
            cmbQuickRange.SelectedIndex = 0; // Custom
            _suppressRangeEvents = false;

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
                return;

            SyncAttendanceDates();
            ReloadAllReports();
        }

        private void btnApplyFilters_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("The 'From' date cannot be later than the 'To' date.", "Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SyncAttendanceDates();
            ReloadAllReports();
        }

        // =====================================================================
        //  Receipts
        // =====================================================================
        private void OpenSelectedSalesReceipt()
        {
            if (dgvSalesReport == null || dgvSalesReport.CurrentRow == null)
                return;

            var invoice = Convert.ToString(dgvSalesReport.CurrentRow.Cells["Invoice"].Value ?? dgvSalesReport.CurrentRow.Cells[1].Value ?? string.Empty);
            OpenReceiptByInvoice(invoice);
        }

        private void OpenSelectedAuditLogReceipt()
        {
            if (dgvAuditLogsReport == null || dgvAuditLogsReport.CurrentRow == null)
                return;

            var details = Convert.ToString(dgvAuditLogsReport.CurrentRow.Cells["Details"].Value ?? string.Empty);

            // Inventory returns: open the receipt picture saved with the return.
            var returnRef = ExtractReturnReference(details);
            if (!string.IsNullOrWhiteSpace(returnRef))
            {
                OpenReturnReceipts(returnRef, null);
                return;
            }

            var invoice = ExtractInvoiceNumber(details);
            if (string.IsNullOrWhiteSpace(invoice))
            {
                MessageBox.Show("This activity does not contain a sale invoice or a return receipt, so there is no receipt to open.",
                    "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenReceiptByInvoice(invoice);
        }

        // Inventory tab: shows the return receipts of the selected product (or all returns when nothing is selected).
        private void OpenInventoryReturnReceipts()
        {
            string product = null;

            if (dgvInventoryReport != null &&
                dgvInventoryReport.SelectedRows.Count > 0 &&
                dgvInventoryReport.Columns.Contains("Product"))
            {
                product = Convert.ToString(dgvInventoryReport.SelectedRows[0].Cells["Product"].Value);
            }

            OpenReturnReceipts(null, product);
        }

        private void OpenReturnReceipts(string referenceNo, string productName)
        {
            try
            {
                using (var form = new ReturnReceiptViewerForm(referenceNo, productName))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The return receipts could not be opened.\n\n" + ex.Message, "Receipt",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ExtractReturnReference(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            Match match = Regex.Match(text, @"REF-\d{14}-\d{4}");
            return match.Success ? match.Value : string.Empty;
        }

        private static string ExtractInvoiceNumber(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            Match match = Regex.Match(text, @"(INV-[A-Za-z0-9-]+)", RegexOptions.IgnoreCase);
            if (match.Success)
                return match.Groups[1].Value;

            match = Regex.Match(text, @"(?i)invoice\s*[:=]?\s*([A-Za-z0-9-]+)");
            return match.Success ? match.Groups[1].Value : string.Empty;
        }

        private void OpenReceiptByInvoice(string invoiceNo)
        {
            if (string.IsNullOrWhiteSpace(invoiceNo))
            {
                MessageBox.Show("No receipt is available for the selected item.", "Receipt",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var receipt = BuildReceiptFromInvoice(invoiceNo);
                if (receipt == null)
                {
                    MessageBox.Show("This receipt could not be found in the sales records.", "Receipt",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string savedPath = ReceiptRenderer.GetReceiptPath(invoiceNo);
                if (!File.Exists(savedPath))
                {
                    ReceiptRenderer.SaveReceiptFile(receipt);
                }

                using (var form = new ReceiptForm(receipt, "Saved receipt"))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The receipt could not be opened.\n\n" + ex.Message, "Receipt",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ReceiptData BuildReceiptFromInvoice(string invoiceNo)
        {
            var sale = DatabaseHelper.ExecuteQuery(
                @"SELECT s.id, s.invoice_no, s.created_at, s.customer_name, s.subtotal, s.tax_amount,
                         s.discount_amount, s.total_amount, s.amount_paid, s.change_amount,
                         s.payment_method, u.full_name AS cashier_name
                  FROM sales s
                  LEFT JOIN users u ON u.id = s.created_by
                  WHERE s.invoice_no = @invoiceNo
                  LIMIT 1",
                new[] { DatabaseHelper.CreateParam("@invoiceNo", invoiceNo) });

            if (sale == null || sale.Rows.Count == 0)
                return null;

            DataRow row = sale.Rows[0];
            var receipt = new ReceiptData
            {
                InvoiceNo = Convert.ToString(row["invoice_no"]),
                Date = row["created_at"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(row["created_at"]),
                Cashier = row["cashier_name"] == DBNull.Value ? "Cashier" : Convert.ToString(row["cashier_name"]),
                Customer = row["customer_name"] == DBNull.Value ? "Walk-in" : Convert.ToString(row["customer_name"]),
                PaymentMethod = row["payment_method"] == DBNull.Value ? "Cash" : Convert.ToString(row["payment_method"]),
                Subtotal = row["subtotal"] == DBNull.Value ? 0m : Convert.ToDecimal(row["subtotal"]),
                DiscountPercent = 0m,
                DiscountAmount = row["discount_amount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["discount_amount"]),
                Total = row["total_amount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["total_amount"]),
                AmountPaid = row["amount_paid"] == DBNull.Value ? 0m : Convert.ToDecimal(row["amount_paid"]),
                Change = row["change_amount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["change_amount"])
            };

            var items = DatabaseHelper.ExecuteQuery(
                @"SELECT product_name AS Name, size, quantity, unit_price, line_total
                  FROM sale_items
                  WHERE sale_id = @saleId
                  ORDER BY id",
                new[] { DatabaseHelper.CreateParam("@saleId", Convert.ToInt32(row["id"])) });

            foreach (DataRow itemRow in items.Rows)
            {
                receipt.Items.Add(new ReceiptItem
                {
                    Name = itemRow["Name"] == DBNull.Value ? string.Empty : Convert.ToString(itemRow["Name"]),
                    Size = itemRow["size"] == DBNull.Value ? string.Empty : Convert.ToString(itemRow["size"]),
                    Quantity = itemRow["quantity"] == DBNull.Value ? 0 : Convert.ToInt32(itemRow["quantity"]),
                    UnitPrice = itemRow["unit_price"] == DBNull.Value ? 0m : Convert.ToDecimal(itemRow["unit_price"]),
                    LineTotal = itemRow["line_total"] == DBNull.Value ? 0m : Convert.ToDecimal(itemRow["line_total"])
                });
            }

            return receipt;
        }

        // =====================================================================
        //  Extra report tabs (built in code)
        // =====================================================================
        private static DataGridView CreateReportGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
        }

        private static Panel CreateReportBar(out Label summary)
        {
            var bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.White
            };

            summary = new Label
            {
                Text = "No data loaded.",
                AutoSize = true,
                Location = new Point(18, 17)
            };
            bar.Controls.Add(summary);
            return bar;
        }

        private void InitializeAttendanceReportTab()
        {
            tabAttendance = new TabPage { Text = "Attendance" };
            pnlAttendanceBar = CreateReportBar(out lblAttendanceSummary);

            lblAttendanceEmployee = MakeFilterLabel("EMPLOYEE");
            txtAttendanceEmployee = new TextBox
            {
                Width = 170,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                Margin = new Padding(0, 15, 14, 0)
            };
            CueBanner.Set(txtAttendanceEmployee, "Employee name");
            txtAttendanceEmployee.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadAttendanceReport();
                }
            };

            lblAttendanceFrom = MakeFilterLabel("FROM");
            dtpAttendanceFrom = MakeFilterDatePicker();
            lblAttendanceTo = MakeFilterLabel("TO");
            dtpAttendanceTo = MakeFilterDatePicker();

            btnApplyAttendanceFilters = new Button
            {
                Text = "Apply",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Accent,
                ForeColor = Color.White,
                Size = new Size(84, 32),
                Margin = new Padding(0, 11, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btnApplyAttendanceFilters.FlatAppearance.BorderSize = 0;
            btnApplyAttendanceFilters.Click += btnLoadAttendance_Click;

            var filters = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 0, 16, 0)
            };
            filters.Controls.Add(lblAttendanceEmployee);
            filters.Controls.Add(txtAttendanceEmployee);
            filters.Controls.Add(lblAttendanceFrom);
            filters.Controls.Add(dtpAttendanceFrom);
            filters.Controls.Add(lblAttendanceTo);
            filters.Controls.Add(dtpAttendanceTo);
            filters.Controls.Add(btnApplyAttendanceFilters);
            pnlAttendanceBar.Controls.Add(filters);

            dgvAttendanceReport = CreateReportGrid();

            tabAttendance.Controls.Add(dgvAttendanceReport);
            tabAttendance.Controls.Add(pnlAttendanceBar);
            tabReports.TabPages.Add(tabAttendance);
        }

        private void InitializeSuppliersReportTab()
        {
            tabSuppliers = new TabPage { Text = "Suppliers" };
            pnlSuppliersBar = CreateReportBar(out lblSuppliersSummary);
            dgvSuppliersReport = CreateReportGrid();

            tabSuppliers.Controls.Add(dgvSuppliersReport);
            tabSuppliers.Controls.Add(pnlSuppliersBar);
            tabReports.TabPages.Add(tabSuppliers);
        }

        private void InitializeUserCreationReportTab()
        {
            tabUserCreation = new TabPage { Text = "User Creation" };
            pnlUserCreationBar = CreateReportBar(out lblUserCreationSummary);
            dgvUserCreationReport = CreateReportGrid();

            tabUserCreation.Controls.Add(dgvUserCreationReport);
            tabUserCreation.Controls.Add(pnlUserCreationBar);
            tabReports.TabPages.Add(tabUserCreation);
        }

        private void InitializeAuditLogsReportTab()
        {
            tabAuditLogs = new TabPage { Text = "Audit Logs" };
            pnlAuditLogsBar = CreateReportBar(out lblAuditLogsSummary);
            dgvAuditLogsReport = CreateReportGrid();

            tabAuditLogs.Controls.Add(dgvAuditLogsReport);
            tabAuditLogs.Controls.Add(pnlAuditLogsBar);
            tabReports.TabPages.Add(tabAuditLogs);
        }

        // =====================================================================
        //  Loaders
        // =====================================================================
        private void btnLoadSales_Click(object sender, EventArgs e) => LoadSalesReport();
        private void btnLoadAttendance_Click(object sender, EventArgs e) => LoadAttendanceReport();

        private void LoadSalesReport()
        {
            try
            {
                DatabaseHelper.EnsureProductSizeSchema(); // makes sure sale_items.size exists
                dgvSalesReport.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT DATE(created_at) AS 'Date', invoice_no AS 'Invoice',
                             customer_name AS 'Customer', (SELECT GROUP_CONCAT(
                                       CONCAT(si.product_name,
                                              CASE WHEN si.size IS NULL OR si.size = '' THEN '' ELSE CONCAT(' (', si.size, ')') END,
                                              ' x', si.quantity)
                                       ORDER BY si.id SEPARATOR ', ')
                                FROM sale_items si WHERE si.sale_id = sales.id) AS 'Items',
                               (SELECT COALESCE(SUM(si.quantity), 0)
                                FROM sale_items si WHERE si.sale_id = sales.id) AS 'Qty',
                               subtotal AS 'Subtotal',
                             discount_amount AS 'Discount', tax_amount AS 'Tax',
                             total_amount AS 'Total', payment_method AS 'Payment'
                      FROM sales
                      WHERE DATE(created_at) BETWEEN @from AND @to
                      ORDER BY created_at DESC",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@from", dtpFrom.Value.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@to", dtpTo.Value.ToString("yyyy-MM-dd"))
                    });

                FormatColumn(dgvSalesReport, "Date", DateFormat, false, 70f);
                FormatColumn(dgvSalesReport, "Items", null, false, 220f);
                FormatColumn(dgvSalesReport, "Qty", null, true, 35f);
                FormatColumn(dgvSalesReport, "Subtotal", "N2", true);
                FormatColumn(dgvSalesReport, "Discount", "N2", true);
                FormatColumn(dgvSalesReport, "Tax", "N2", true);
                FormatColumn(dgvSalesReport, "Total", "N2", true);

                var totals = DatabaseHelper.ExecuteQuery(
                    @"SELECT COALESCE(SUM(total_amount),0) AS total, COUNT(*) AS cnt
                      FROM sales WHERE DATE(created_at) BETWEEN @from AND @to",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@from", dtpFrom.Value.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@to", dtpTo.Value.ToString("yyyy-MM-dd"))
                    });

                if (totals.Rows.Count > 0)
                {
                    lblSalesSummary.Text = $"{Convert.ToInt32(totals.Rows[0]["cnt"])} sale(s)   |   Total Sales: ₱ {Convert.ToDouble(totals.Rows[0]["total"]):N2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales report: " + ex.Message);
            }
        }

        private void btnLoadExpenses_Click(object sender, EventArgs e) => LoadExpensesReport();

        private void LoadExpensesReport()
        {
            try
            {
                DataTable table = DatabaseHelper.ExecuteQuery(
                    @"SELECT expense_date AS 'Date', category AS 'Category', description AS 'Description',
                              amount AS 'Amount', payment_method AS 'Payment', receipt_no AS 'Receipt'
                       FROM expenses
                       WHERE expense_date BETWEEN @from AND @to
                       ORDER BY expense_date DESC",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@from", dtpFrom.Value.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@to", dtpTo.Value.ToString("yyyy-MM-dd"))
                    });

                dgvExpensesReport.DataSource = table;
                FormatColumn(dgvExpensesReport, "Date", DateFormat, false, 70f);
                FormatColumn(dgvExpensesReport, "Amount", "N2", true, 80f);
                FormatColumn(dgvExpensesReport, "Description", null, false, 170f);

                var total = DatabaseHelper.ExecuteScalar(
                    @"SELECT COALESCE(SUM(amount),0) FROM expenses WHERE expense_date BETWEEN @from AND @to",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@from", dtpFrom.Value.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@to", dtpTo.Value.ToString("yyyy-MM-dd"))
                    });

                lblExpenseSummary.Text = $"{table.Rows.Count} expense(s)   |   Total Expenses: ₱ {Convert.ToDouble(total):N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading expenses report: " + ex.Message);
            }
        }

        private void btnLoadInventory_Click(object sender, EventArgs e) => LoadInventoryReport();

        private void LoadInventoryReport()
        {
            try
            {
                // Returns are stored with is_return = 1; make sure that column exists before using it.
                string schemaError;
                bool hasReturnColumns = ReturnReceiptStore.EnsureSchema(out schemaError);

                string movementLabel = hasReturnColumns
                    ? @"CASE WHEN sm.is_return = 1 AND sm.movement_type = 'in' THEN 'RETURN-IN'
                             WHEN sm.is_return = 1 AND sm.movement_type = 'out' THEN 'RETURN-OUT'
                             WHEN LOWER(COALESCE(sm.notes,'')) LIKE '%dmg%' OR LOWER(COALESCE(sm.notes,'')) LIKE '%damaged%' THEN 'DMG'
                             ELSE UPPER(sm.movement_type) END"
                    : @"CASE WHEN LOWER(COALESCE(sm.notes,'')) LIKE '%dmg%' OR LOWER(COALESCE(sm.notes,'')) LIKE '%damaged%' THEN 'DMG'
                             ELSE UPPER(sm.movement_type) END";

                dgvInventoryReport.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT p.sku AS 'SKU',
                              p.name AS 'Product',
                              c.name AS 'Category',
                              p.cost_price AS 'Cost',
                              p.selling_price AS 'Price',
                              COALESCE((SELECT SUM(CASE WHEN sm.movement_type='in' THEN sm.quantity
                                                        WHEN sm.movement_type='out' THEN -sm.quantity
                                                        WHEN sm.movement_type='adjustment' THEN sm.quantity
                                                        ELSE 0 END)
                                          FROM stock_movements sm WHERE sm.product_id=p.id),0) AS 'Stock',
                              COALESCE((SELECT GROUP_CONCAT(
                                            CONCAT(DATE(sm.created_at), ' | ',
                                                   " + movementLabel + @",
                                                   ' | ', sm.quantity,
                                                   ' | ', COALESCE(sm.notes, 'No reason provided'))
                                            ORDER BY sm.created_at DESC SEPARATOR ' / ')
                                        FROM stock_movements sm WHERE sm.product_id=p.id), '') AS 'Movement Details'
                        FROM products p
                        LEFT JOIN categories c ON p.category_id=c.id
                        WHERE p.is_active=1
                        ORDER BY p.name");

                FormatColumn(dgvInventoryReport, "Cost", "N2", true, 70f);
                FormatColumn(dgvInventoryReport, "Price", "N2", true, 70f);
                FormatColumn(dgvInventoryReport, "Stock", "N0", true, 55f);
                FormatColumn(dgvInventoryReport, "Movement Details", null, false, 320f);

                var count = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM products WHERE is_active=1");
                lblInventorySummary.Text = $"{count} active product(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading inventory report: " + ex.Message);
            }
        }

        private void LoadAttendanceReport()
        {
            try
            {
                DateTime from = dtpAttendanceFrom != null ? dtpAttendanceFrom.Value : dtpFrom.Value;
                DateTime to = dtpAttendanceTo != null ? dtpAttendanceTo.Value : dtpTo.Value;
                string employeeName = txtAttendanceEmployee != null ? txtAttendanceEmployee.Text.Trim() : string.Empty;

                var attendanceQuery = @"SELECT u.full_name AS 'Staff',
                                              DATE(a.time_in) AS 'Date',
                                              a.time_in AS 'Time In',
                                              a.time_out AS 'Time Out',
                                              CASE WHEN a.time_in IS NOT NULL AND a.time_out IS NOT NULL
                                                     THEN TIMEDIFF(a.time_out, a.time_in)
                                                     ELSE 'Not yet timed out' END AS 'Hours Worked'
                                        FROM attendance_logs a
                                        INNER JOIN users u ON u.id = a.user_id
                                        WHERE a.time_in IS NOT NULL
                                          AND DATE(a.time_in) BETWEEN @from AND @to";

                var parameters = new[]
                {
                    DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                    DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd"))
                };

                if (!string.IsNullOrWhiteSpace(employeeName))
                {
                    attendanceQuery += " AND u.full_name LIKE @employee";
                    parameters = new[]
                    {
                        DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@employee", $"%{employeeName}%")
                    };
                }

                attendanceQuery += " ORDER BY a.time_in DESC";
                dgvAttendanceReport.DataSource = DatabaseHelper.ExecuteQuery(attendanceQuery, parameters);

                FormatColumn(dgvAttendanceReport, "Date", DateFormat, false, 70f);
                FormatColumn(dgvAttendanceReport, "Time In", DateTimeFormat, false);
                FormatColumn(dgvAttendanceReport, "Time Out", DateTimeFormat, false);
                if (dgvAttendanceReport.Columns.Contains("Time Out"))
                    dgvAttendanceReport.Columns["Time Out"].DefaultCellStyle.NullValue = "—";

                var totalQuery = @"SELECT COUNT(*)
                                     FROM attendance_logs a
                                     INNER JOIN users u ON u.id = a.user_id
                                     WHERE a.time_in IS NOT NULL
                                       AND DATE(a.time_in) BETWEEN @from AND @to";
                var totalParameters = new[]
                {
                    DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                    DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd"))
                };

                if (!string.IsNullOrWhiteSpace(employeeName))
                {
                    totalQuery += " AND u.full_name LIKE @employee";
                    totalParameters = new[]
                    {
                        DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd")),
                        DatabaseHelper.CreateParam("@employee", $"%{employeeName}%")
                    };
                }

                var total = DatabaseHelper.ExecuteScalar(totalQuery, totalParameters);
                lblAttendanceSummary.Text = $"{Convert.ToInt32(total)} attendance record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance report: " + ex.Message);
            }
        }

        private void LoadSuppliersReport()
        {
            try
            {
                dgvSuppliersReport.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT s.name AS 'Supplier',
                              s.phone AS 'Phone',
                              s.email AS 'Email',
                              s.address AS 'Address',
                              s.created_at AS 'Created At'
                        FROM suppliers s
                        WHERE s.is_active = 1
                        ORDER BY s.created_at DESC");

                FormatColumn(dgvSuppliersReport, "Created At", DateTimeFormat, false);
                FormatColumn(dgvSuppliersReport, "Address", null, false, 150f);

                var total = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM suppliers WHERE is_active = 1");
                lblSuppliersSummary.Text = $"{Convert.ToInt32(total)} supplier(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers report: " + ex.Message, "Suppliers report",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUserCreationReport()
        {
            try
            {
                dgvUserCreationReport.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT u.full_name AS 'Name',
                              u.username AS 'Username',
                              u.role AS 'Role',
                              u.created_at AS 'Created At',
                              CASE WHEN u.is_active = 1 THEN 'Active' ELSE 'Inactive' END AS 'Status'
                        FROM users u
                        ORDER BY u.created_at DESC");

                FormatColumn(dgvUserCreationReport, "Created At", DateTimeFormat, false);

                var total = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM users");
                lblUserCreationSummary.Text = $"{Convert.ToInt32(total)} user creation(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user creation report: " + ex.Message, "User creation report",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAuditLogsReport()
        {
            try
            {
                DateTime from = dtpFrom != null ? dtpFrom.Value : DateTime.Today.AddDays(-30);
                DateTime to = dtpTo != null ? dtpTo.Value : DateTime.Today;

                dgvAuditLogsReport.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT u.full_name AS 'User',
                              ua.action AS 'Action',
                              ua.details AS 'Details',
                              ua.created_at AS 'Date & Time'
                        FROM user_activities ua
                        LEFT JOIN users u ON u.id = ua.user_id
                        WHERE ua.created_at BETWEEN @from AND @to
                        ORDER BY ua.created_at DESC",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd") + " 00:00:00"),
                        DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd") + " 23:59:59")
                    });

                FormatColumn(dgvAuditLogsReport, "Date & Time", DateTimeFormat, false, 80f);
                FormatColumn(dgvAuditLogsReport, "Details", null, false, 220f);

                var total = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM user_activities WHERE created_at BETWEEN @from AND @to",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd") + " 00:00:00"),
                        DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd") + " 23:59:59")
                    });

                lblAuditLogsSummary.Text = $"{Convert.ToInt32(total)} audit record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading audit log report: " + ex.Message, "Audit log report",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  Export
        // =====================================================================
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!UserCanDownload())
            {
                MessageBox.Show("You do not have permission to download reports.", "Restricted Access",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var grid = GetCurrentReportGrid();
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("Nothing to export. Load a report first.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = $"{GetCurrentReportName()}_{DateTime.Now:yyyyMMdd}.csv";
                sfd.Title = "Export report to CSV";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var csv = BuildProfessionalCsv(grid);
                    File.WriteAllText(sfd.FileName, csv, new UTF8Encoding(true));
                    DatabaseHelper.LogUserActivity(_userId, "Downloaded Report", $"Exported {GetCurrentReportName()} to CSV.");
                    MessageBox.Show("Report exported successfully.", "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static bool ExportReportToCsv(ReportsViewTab reportType, string filePath, DateTime from, DateTime to)
        {
            DataTable data = null;

            switch (reportType)
            {
                case ReportsViewTab.Sales:
                    data = DatabaseHelper.ExecuteQuery(
                        @"SELECT DATE(created_at) AS 'Date', invoice_no AS 'Invoice',
                                customer_name AS 'Customer', (SELECT GROUP_CONCAT(
                                       CONCAT(si.product_name,
                                              CASE WHEN si.size IS NULL OR si.size = '' THEN '' ELSE CONCAT(' (', si.size, ')') END,
                                              ' x', si.quantity)
                                       ORDER BY si.id SEPARATOR ', ')
                                FROM sale_items si WHERE si.sale_id = sales.id) AS 'Items',
                               (SELECT COALESCE(SUM(si.quantity), 0)
                                FROM sale_items si WHERE si.sale_id = sales.id) AS 'Qty',
                               subtotal AS 'Subtotal',
                                discount_amount AS 'Discount', tax_amount AS 'Tax',
                                total_amount AS 'Total', payment_method AS 'Payment'
                          FROM sales
                          WHERE DATE(created_at) BETWEEN @from AND @to
                          ORDER BY created_at DESC",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                            DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd"))
                        });
                    break;

                case ReportsViewTab.Expenses:
                    data = DatabaseHelper.ExecuteQuery(
                        @"SELECT expense_date AS 'Date', category AS 'Category', description AS 'Description',
                                  amount AS 'Amount', payment_method AS 'Payment', receipt_no AS 'Receipt'
                           FROM expenses
                           WHERE expense_date BETWEEN @from AND @to
                           ORDER BY expense_date DESC",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                            DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd"))
                        });
                    break;

                case ReportsViewTab.Inventory:
                    data = DatabaseHelper.ExecuteQuery(
                        @"SELECT p.sku AS 'SKU', p.name AS 'Product', c.name AS 'Category',
                                  p.cost_price AS 'Cost', p.selling_price AS 'Price',
                                  COALESCE((SELECT SUM(CASE WHEN sm.movement_type='in' THEN sm.quantity
                                                        WHEN sm.movement_type='out' THEN -sm.quantity ELSE 0 END)
                                           FROM stock_movements sm WHERE sm.product_id=p.id),0) AS 'Stock'
                            FROM products p
                            LEFT JOIN categories c ON p.category_id=c.id
                            WHERE p.is_active=1
                            ORDER BY p.name",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                            DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd"))
                        });
                    break;

                case ReportsViewTab.Attendance:
                    data = DatabaseHelper.ExecuteQuery(
                        @"SELECT u.full_name AS 'Staff',
                                  DATE(a.time_in) AS 'Date',
                                  a.time_in AS 'Time In',
                                  a.time_out AS 'Time Out',
                                  CASE WHEN a.time_in IS NOT NULL AND a.time_out IS NOT NULL
                                        THEN TIMEDIFF(a.time_out, a.time_in)
                                        ELSE 'Not yet timed out' END AS 'Hours Worked'
                            FROM attendance_logs a
                            INNER JOIN users u ON u.id = a.user_id
                            WHERE a.time_in IS NOT NULL
                              AND DATE(a.time_in) BETWEEN @from AND @to
                            ORDER BY a.time_in DESC",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@from", from.ToString("yyyy-MM-dd")),
                            DatabaseHelper.CreateParam("@to", to.ToString("yyyy-MM-dd"))
                        });
                    break;

                case ReportsViewTab.Suppliers:
                    data = DatabaseHelper.ExecuteQuery(
                        @"SELECT s.name AS 'Supplier',
                                  s.phone AS 'Phone',
                                  s.email AS 'Email',
                                  s.address AS 'Address',
                                  s.created_at AS 'Created At'
                           FROM suppliers s
                           WHERE s.is_active = 1
                           ORDER BY s.created_at DESC");
                    break;

                case ReportsViewTab.UserCreation:
                    data = DatabaseHelper.ExecuteQuery(
                        @"SELECT u.full_name AS 'Name',
                                  u.username AS 'Username',
                                  u.role AS 'Role',
                                  u.created_at AS 'Created At',
                                  CASE WHEN u.is_active = 1 THEN 'Active' ELSE 'Inactive' END AS 'Status'
                           FROM users u
                           ORDER BY u.created_at DESC");
                    break;

                default:
                    return false;
            }

            if (data == null || data.Rows.Count == 0)
            {
                return false;
            }

            var csv = BuildDataTableCsv(data);
            File.WriteAllText(filePath, csv, new UTF8Encoding(true));
            return true;
        }

        private static string BuildDataTableCsv(DataTable table)
        {
            var sb = new StringBuilder();
            if (table.Columns.Count == 0)
            {
                return string.Empty;
            }

            sb.AppendLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(col => EscapeCsvValue(col.ColumnName))));

            foreach (DataRow row in table.Rows)
            {
                var cells = table.Columns.Cast<DataColumn>().Select(col => EscapeCsvValue(row[col])).ToList();
                sb.AppendLine(string.Join(",", cells));
            }

            return sb.ToString();
        }

        private DataGridView GetCurrentReportGrid()
        {
            if (tabReports.SelectedIndex == 0) return dgvSalesReport;
            if (tabReports.SelectedIndex == 1) return dgvExpensesReport;
            if (tabReports.SelectedIndex == 2) return dgvInventoryReport;
            if (tabReports.SelectedIndex == 3) return dgvAttendanceReport;
            if (tabReports.SelectedIndex == 4) return dgvSuppliersReport;
            if (tabReports.SelectedIndex == 5) return dgvUserCreationReport;
            if (tabReports.SelectedIndex == 6) return dgvAuditLogsReport;
            return dgvSalesReport;
        }

        private string GetCurrentReportName()
        {
            if (tabReports.SelectedIndex == 0) return "sales_report";
            if (tabReports.SelectedIndex == 1) return "expenses_report";
            if (tabReports.SelectedIndex == 2) return "inventory_report";
            if (tabReports.SelectedIndex == 3) return "attendance_report";
            if (tabReports.SelectedIndex == 4) return "suppliers_report";
            if (tabReports.SelectedIndex == 5) return "user_creation_report";
            if (tabReports.SelectedIndex == 6) return "audit_logs_report";
            return "sales_report";
        }

        private static string BuildProfessionalCsv(DataGridView grid)
        {
            var sb = new StringBuilder();
            var visibleColumns = grid.Columns.Cast<DataGridViewColumn>().Where(col => col.Visible).ToList();

            if (visibleColumns.Count == 0)
            {
                return string.Empty;
            }

            sb.AppendLine(string.Join(",", visibleColumns.Select(col => EscapeCsvValue(col.HeaderText))));

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;

                var cells = new List<string>();
                foreach (var column in visibleColumns)
                {
                    var cellValue = row.Cells[column.Index].Value;
                    cells.Add(EscapeCsvValue(cellValue));
                }

                sb.AppendLine(string.Join(",", cells));
            }

            return sb.ToString();
        }

        private static string EscapeCsvValue(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            var text = Convert.ToString(value, CultureInfo.InvariantCulture);
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            if (text.Contains(',') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
            {
                return $"\"{text.Replace("\"", "\"\"")}\"";
            }

            return text;
        }
    }
}
