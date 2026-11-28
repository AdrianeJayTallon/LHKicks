using L_HApparel.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public partial class ExpensesForm : Form
    {
        // ---- Palette ----
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color TextLabel = Color.FromArgb(55, 65, 81);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Accent = Color.FromArgb(220, 38, 38);
        private static readonly Color Good = Color.FromArgb(22, 163, 74);

        private static readonly string[] DefaultCategories =
        {
            "Rent", "Utilities", "Salaries", "Supplies", "Transportation",
            "Maintenance", "Marketing", "Other"
        };

        private readonly int _userId;
        private int? _selectedExpenseId;

        private Panel pnlForm;
        private Panel pnlRight;
        private Label lblFormTitle;
        private Label lblFormHint;
        private Label lblCount;
        private ComboBox cmbCategory;
        private TextBox txtDesc;
        private NumericUpDown numAmount;
        private DateTimePicker dtpDate;
        private ComboBox cmbPayment;
        private TextBox txtReceipt;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private TextBox txtSearch;
        private Button btnSearch;
        private DateTimePicker dtpMonth;
        private CheckBox chkAllTime;
        private DataGridView dgvExpenses;
        private StatTile tileMonth;
        private StatTile tileYear;
        private StatTile tileEntries;
        private StatTile tileTop;

        public ExpensesForm(int userId)
        {
            _userId = userId;
            InitializeComponent();
            BuildUi();
            Load += ExpensesForm_Load;
        }

        // =====================================================================
        //  Clock-in guard
        // =====================================================================
        private bool IsClockedIn()
        {
            try { return DatabaseHelper.IsUserClockedIn(_userId); }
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

        // =====================================================================
        //  UI construction
        // =====================================================================
        private void BuildUi()
        {
            BackColor = PageColor;
            BuildRightPanel();
            BuildFormPanel();

            Controls.Add(pnlRight);   // Fill first,
            Controls.Add(pnlForm);    // then Left

            CueBanner.Set(txtSearch, "Search expenses...");
            CueBanner.Set(cmbCategory, "Select or type a category");
            CueBanner.Set(txtDesc, "Optional: what was this expense for?");
            CueBanner.Set(txtReceipt, "Optional receipt no.");
        }

        private void BuildRightPanel()
        {
            pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = PageColor, Padding = new Padding(16, 12, 16, 12) };

            dgvExpenses = new DataGridView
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
            dgvExpenses.RowTemplate.Height = 34;
            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvExpenses.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.Black;
            dgvExpenses.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvExpenses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvExpenses.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvExpenses.DefaultCellStyle.BackColor = Color.White;
            dgvExpenses.DefaultCellStyle.ForeColor = Ink;
            dgvExpenses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgvExpenses.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvExpenses.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvExpenses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvExpenses.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgvExpenses.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvExpenses.CellClick += dgvExpenses_CellClick;

            // ---- Search bar ----
            var searchBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.Transparent };

            txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(0, 11),
                Width = 250
            };
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadGrid();
                }
            };

            btnSearch = MakeButton("Search", Color.Black, Color.White, 9.5F);
            btnSearch.SetBounds(260, 9, 84, 32);
            btnSearch.Click += (s, e) => LoadGrid();

            dtpMonth = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMMM yyyy",
                ShowUpDown = true,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(358, 11),
                Width = 150,
                Value = DateTime.Today
            };
            dtpMonth.ValueChanged += (s, e) => { LoadGrid(); };

            chkAllTime = new CheckBox
            {
                Text = "All time",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                Location = new Point(520, 14),
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            chkAllTime.CheckedChanged += (s, e) =>
            {
                dtpMonth.Enabled = !chkAllTime.Checked;
                LoadGrid();
            };

            lblCount = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Muted,
                Location = new Point(606, 17),
                UseMnemonic = false
            };

            searchBar.Controls.Add(txtSearch);
            searchBar.Controls.Add(btnSearch);
            searchBar.Controls.Add(dtpMonth);
            searchBar.Controls.Add(chkAllTime);
            searchBar.Controls.Add(lblCount);

            // ---- Summary tiles ----
            tileMonth = new StatTile("This month", Accent);
            tileYear = new StatTile("This year", Color.Black);
            tileEntries = new StatTile("Entries shown", Good);
            tileTop = new StatTile("Top category", Color.FromArgb(202, 138, 4));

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
            stats.Controls.Add(tileMonth);
            stats.Controls.Add(tileYear);
            stats.Controls.Add(tileEntries);
            stats.Controls.Add(tileTop);

            pnlRight.Controls.Add(dgvExpenses);   // Fill first,
            pnlRight.Controls.Add(searchBar);     // then Top,
            pnlRight.Controls.Add(stats);         // stats ends up on top
        }

        private void BuildFormPanel()
        {
            pnlForm = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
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

            // Category
            AddLabel("Category", 20, 84, true);
            cmbCategory = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.White,
                ForeColor = Ink,
                Location = new Point(20, 106),
                Width = 360,
                MaxLength = 100
            };
            pnlForm.Controls.Add(cmbCategory);

            // Description
            AddLabel("Description", 20, 148, false);
            txtDesc = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                ForeColor = Ink,
                Location = new Point(20, 170),
                Size = new Size(360, 64)
            };
            pnlForm.Controls.Add(txtDesc);

            // Amount + Date
            AddLabel("Amount (₱)", 20, 248, true);
            numAmount = new NumericUpDown
            {
                DecimalPlaces = 2,
                Minimum = 0m,
                Maximum = 100000000m,
                Increment = 50m,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 10.5F),
                TextAlign = HorizontalAlignment.Right,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(20, 270),
                Width = 170
            };
            pnlForm.Controls.Add(numAmount);

            AddLabel("Date", 206, 248, true);
            dtpDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(206, 270),
                Width = 174,
                Value = DateTime.Today
            };
            pnlForm.Controls.Add(dtpDate);

            // Payment + Receipt
            AddLabel("Payment Method", 20, 314, true);
            cmbPayment = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.White,
                Location = new Point(20, 336),
                Width = 170
            };
            cmbPayment.Items.AddRange(new object[] { "Cash", "E-wallet", "Other" });
            cmbPayment.SelectedIndex = 0;
            pnlForm.Controls.Add(cmbPayment);

            AddLabel("Receipt No.", 206, 314, false);
            txtReceipt = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                BackColor = Color.White,
                ForeColor = Ink,
                Location = new Point(206, 336),
                Width = 174,
                MaxLength = 50
            };
            pnlForm.Controls.Add(txtReceipt);

            // Action buttons
            btnSave = MakeButton("RECORD EXPENSE", Color.Black, Color.White, 10F);
            btnSave.SetBounds(20, 396, 176, 42);
            btnSave.Click += btnSave_Click;

            btnClear = MakeButton("CLEAR", Color.FromArgb(229, 231, 235), Color.FromArgb(31, 41, 55), 10F);
            btnClear.SetBounds(204, 396, 80, 42);
            btnClear.Click += (s, e) => ClearForm();

            btnDelete = MakeButton("DELETE", Accent, Color.White, 10F);
            btnDelete.SetBounds(292, 396, 88, 42);
            btnDelete.Click += btnDelete_Click;

            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnDelete);

            pnlForm.AutoScrollMinSize = new Size(0, 470);
            UpdateFormHeader();
        }

        private void AddLabel(string text, int x, int y, bool required)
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

        private void UpdateFormHeader()
        {
            bool editing = _selectedExpenseId.HasValue;

            lblFormTitle.Text = editing ? "Edit Expense" : "New Expense";
            lblFormHint.Text = editing
                ? "Change the details, then press Update."
                : "Fields marked * are required.";

            btnSave.Text = editing ? "UPDATE EXPENSE" : "RECORD EXPENSE";
            btnSave.BackColor = editing ? Accent : Color.Black;
            btnSave.FlatAppearance.MouseOverBackColor = editing ? Color.FromArgb(185, 28, 28) : Color.FromArgb(55, 55, 55);
            btnDelete.Enabled = editing;
        }

        // =====================================================================
        //  Load
        // =====================================================================
        private void ExpensesForm_Load(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Expenses"))
                return;

            LoadCategories();
            ClearForm();
            LoadGrid();
        }

        private void LoadCategories()
        {
            try
            {
                string current = cmbCategory.Text;
                var names = new List<string>(DefaultCategories);

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT DISTINCT category FROM expenses WHERE category IS NOT NULL AND category <> '' ORDER BY category");
                foreach (DataRow row in dt.Rows)
                {
                    string name = Convert.ToString(row["category"]);
                    if (!string.IsNullOrWhiteSpace(name) &&
                        !names.Any(n => string.Equals(n, name.Trim(), StringComparison.OrdinalIgnoreCase)))
                        names.Add(name.Trim());
                }

                cmbCategory.Items.Clear();
                cmbCategory.Items.AddRange(names.OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).Cast<object>().ToArray());
                cmbCategory.Text = current;
            }
            catch
            {
                // The default list is enough if the lookup fails.
                if (cmbCategory.Items.Count == 0)
                    cmbCategory.Items.AddRange(DefaultCategories.Cast<object>().ToArray());
            }
        }

        private static string Sql(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private void LoadGrid()
        {
            try
            {
                DateTime monthStart = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
                DateTime monthEnd = monthStart.AddMonths(1);
                string search = (txtSearch.Text ?? string.Empty).Trim();

                DataTable table = DatabaseHelper.ExecuteQuery(
                    @"SELECT e.id,
                             e.expense_date AS 'Date',
                             e.category AS 'Category',
                             e.description AS 'Description',
                             e.amount AS 'Amount',
                             e.payment_method AS 'Payment',
                             e.receipt_no AS 'Receipt',
                             COALESCE(NULLIF(u.full_name, ''), u.username, 'System') AS 'Encoded By'
                      FROM expenses e
                      LEFT JOIN users u ON u.id = e.created_by
                      WHERE (@all = 1 OR (e.expense_date >= @start AND e.expense_date < @end))
                        AND (@hasSearch = 0 OR e.category LIKE @f OR e.description LIKE @f OR e.receipt_no LIKE @f)
                      ORDER BY e.expense_date DESC, e.id DESC
                      LIMIT 500",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@all", chkAllTime.Checked ? 1 : 0),
                        DatabaseHelper.CreateParam("@start", Sql(monthStart)),
                        DatabaseHelper.CreateParam("@end", Sql(monthEnd)),
                        DatabaseHelper.CreateParam("@hasSearch", search.Length > 0 ? 1 : 0),
                        DatabaseHelper.CreateParam("@f", "%" + search + "%")
                    });

                dgvExpenses.DataSource = table;
                FormatGrid();
                dgvExpenses.ClearSelection();

                lblCount.Text = table.Rows.Count == 1 ? "1 expense" : table.Rows.Count + " expenses";
                UpdateTiles(table, monthStart, monthEnd);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading expenses: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvExpenses.Columns.Contains("id"))
                dgvExpenses.Columns["id"].Visible = false;

            if (dgvExpenses.Columns.Contains("Date"))
            {
                dgvExpenses.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
                dgvExpenses.Columns["Date"].FillWeight = 70;
            }

            if (dgvExpenses.Columns.Contains("Amount"))
            {
                var col = dgvExpenses.Columns["Amount"];
                col.DefaultCellStyle.Format = "N2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.FillWeight = 75;
            }

            if (dgvExpenses.Columns.Contains("Description"))
                dgvExpenses.Columns["Description"].FillWeight = 160;
            if (dgvExpenses.Columns.Contains("Payment"))
                dgvExpenses.Columns["Payment"].FillWeight = 60;
            if (dgvExpenses.Columns.Contains("Receipt"))
                dgvExpenses.Columns["Receipt"].FillWeight = 70;
        }

        private void UpdateTiles(DataTable table, DateTime monthStart, DateTime monthEnd)
        {
            try
            {
                DateTime yearStart = new DateTime(monthStart.Year, 1, 1);
                DateTime yearEnd = yearStart.AddYears(1);

                object month = DatabaseHelper.ExecuteScalar(
                    "SELECT COALESCE(SUM(amount),0) FROM expenses WHERE expense_date >= @start AND expense_date < @end",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@start", Sql(monthStart)),
                        DatabaseHelper.CreateParam("@end", Sql(monthEnd))
                    });

                object year = DatabaseHelper.ExecuteScalar(
                    "SELECT COALESCE(SUM(amount),0) FROM expenses WHERE expense_date >= @start AND expense_date < @end",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@start", Sql(yearStart)),
                        DatabaseHelper.CreateParam("@end", Sql(yearEnd))
                    });

                tileMonth.SetTitle(monthStart.ToString("MMMM yyyy", CultureInfo.CurrentCulture));
                tileMonth.SetValue("₱ " + ToDecimal(month).ToString("N2", CultureInfo.CurrentCulture));
                tileYear.SetTitle(monthStart.Year + " total");
                tileYear.SetValue("₱ " + ToDecimal(year).ToString("N2", CultureInfo.CurrentCulture));
                tileEntries.SetValue(table.Rows.Count.ToString("N0", CultureInfo.CurrentCulture));

                var top = table.Rows.Cast<DataRow>()
                    .GroupBy(r => Convert.ToString(r["Category"]) ?? string.Empty, StringComparer.CurrentCultureIgnoreCase)
                    .Select(g => new { Name = g.Key, Total = g.Sum(r => ToDecimal(r["Amount"])) })
                    .OrderByDescending(x => x.Total)
                    .FirstOrDefault();

                tileTop.SetValue(top == null || string.IsNullOrWhiteSpace(top.Name) ? "—" : top.Name);
            }
            catch
            {
                tileMonth.SetValue("₱ 0.00");
                tileYear.SetValue("₱ 0.00");
                tileEntries.SetValue("0");
                tileTop.SetValue("—");
            }
        }

        private static decimal ToDecimal(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0m;

            decimal parsed;
            return decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture),
                NumberStyles.Any, CultureInfo.InvariantCulture, out parsed) ? parsed : 0m;
        }

        // =====================================================================
        //  Select an expense from the list
        // =====================================================================
        private void dgvExpenses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvExpenses.Rows[e.RowIndex];
                object idValue = row.Cells["id"].Value;
                if (idValue == null || idValue == DBNull.Value)
                    return;

                _selectedExpenseId = Convert.ToInt32(idValue);
                cmbCategory.Text = Convert.ToString(row.Cells["Category"].Value) ?? string.Empty;
                txtDesc.Text = Convert.ToString(row.Cells["Description"].Value) ?? string.Empty;
                txtReceipt.Text = Convert.ToString(row.Cells["Receipt"].Value) ?? string.Empty;

                decimal amount = ToDecimal(row.Cells["Amount"].Value);
                numAmount.Value = Math.Max(numAmount.Minimum, Math.Min(numAmount.Maximum, amount));

                object dateValue = row.Cells["Date"].Value;
                if (dateValue != null && dateValue != DBNull.Value)
                {
                    DateTime date = Convert.ToDateTime(dateValue);
                    if (date >= dtpDate.MinDate && date <= dtpDate.MaxDate)
                        dtpDate.Value = date;
                }

                string payment = Convert.ToString(row.Cells["Payment"].Value) ?? string.Empty;
                int paymentIndex = -1;
                for (int i = 0; i < cmbPayment.Items.Count; i++)
                {
                    if (string.Equals(Convert.ToString(cmbPayment.Items[i]), payment.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        paymentIndex = i;
                        break;
                    }
                }
                cmbPayment.SelectedIndex = paymentIndex >= 0 ? paymentIndex : 0;

                UpdateFormHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading expense: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  Save / Delete / Clear
        // =====================================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Expenses"))
                return;

            string category = (cmbCategory.Text ?? string.Empty).Trim();
            string description = (txtDesc.Text ?? string.Empty).Trim();
            string receipt = (txtReceipt.Text ?? string.Empty).Trim();
            decimal amount = numAmount.Value;
            string payment = cmbPayment.SelectedItem != null ? cmbPayment.SelectedItem.ToString() : "Cash";

            if (category.Length == 0)
            {
                MessageBox.Show("Expense category is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            if (amount <= 0m)
            {
                MessageBox.Show("Enter a valid amount greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numAmount.Focus();
                return;
            }

            bool isUpdate = _selectedExpenseId.HasValue;

            try
            {
                object descValue = description.Length == 0 ? (object)DBNull.Value : description;
                object receiptValue = receipt.Length == 0 ? (object)DBNull.Value : receipt;

                if (isUpdate)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        @"UPDATE expenses
                          SET category=@cat, description=@desc, amount=@amt, expense_date=@date,
                              payment_method=@pay, receipt_no=@receipt
                          WHERE id=@id",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@cat", category),
                            DatabaseHelper.CreateParam("@desc", descValue),
                            DatabaseHelper.CreateParam("@amt", amount),
                            DatabaseHelper.CreateParam("@date", Sql(dtpDate.Value)),
                            DatabaseHelper.CreateParam("@pay", payment),
                            DatabaseHelper.CreateParam("@receipt", receiptValue),
                            DatabaseHelper.CreateParam("@id", _selectedExpenseId.Value)
                        });

                    DatabaseHelper.LogUserActivity(_userId, "Updated Expense",
                        "Updated expense '" + category + "' to ₱ " + amount.ToString("N2", CultureInfo.CurrentCulture) + " (" + payment + ").");
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        @"INSERT INTO expenses (category, description, amount, expense_date, payment_method, receipt_no, created_by)
                          VALUES (@cat, @desc, @amt, @date, @pay, @receipt, @user)",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@cat", category),
                            DatabaseHelper.CreateParam("@desc", descValue),
                            DatabaseHelper.CreateParam("@amt", amount),
                            DatabaseHelper.CreateParam("@date", Sql(dtpDate.Value)),
                            DatabaseHelper.CreateParam("@pay", payment),
                            DatabaseHelper.CreateParam("@receipt", receiptValue),
                            DatabaseHelper.CreateParam("@user", _userId)
                        });

                    DatabaseHelper.LogUserActivity(_userId, "Added Expense",
                        "Recorded expense '" + category + "' for ₱ " + amount.ToString("N2", CultureInfo.CurrentCulture) + " (" + payment + ").");
                }

                // Show the month that was just saved so the entry is visible in the list.
                if (!chkAllTime.Checked &&
                    (dtpDate.Value.Year != dtpMonth.Value.Year || dtpDate.Value.Month != dtpMonth.Value.Month))
                {
                    dtpMonth.Value = dtpDate.Value;
                }

                ClearForm();
                LoadCategories();
                LoadGrid();
                MessageBox.Show(isUpdate ? "Expense updated." : "Expense recorded.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving expense: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Expenses"))
                return;

            if (!_selectedExpenseId.HasValue)
            {
                MessageBox.Show("Please select an expense from the list to delete.", "Delete Expense",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string category = (cmbCategory.Text ?? string.Empty).Trim();
            if (category.Length == 0)
                category = "this expense";

            if (MessageBox.Show("Delete expense '" + category + "'?\n\nThis cannot be undone.", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM expenses WHERE id=@id",
                    new[] { DatabaseHelper.CreateParam("@id", _selectedExpenseId.Value) });

                DatabaseHelper.LogUserActivity(_userId, "Deleted Expense",
                    "Deleted expense '" + category + "' for ₱ " + numAmount.Value.ToString("N2", CultureInfo.CurrentCulture) + ".");

                ClearForm();
                LoadCategories();
                LoadGrid();
                MessageBox.Show("Expense deleted.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting expense: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedExpenseId = null;
            cmbCategory.Text = string.Empty;
            txtDesc.Clear();
            txtReceipt.Clear();
            numAmount.Value = 0m;
            dtpDate.Value = DateTime.Today;
            cmbPayment.SelectedIndex = 0;
            dgvExpenses.ClearSelection();
            UpdateFormHeader();
        }

        // =====================================================================
        //  Summary tile (title, big value, colored accent bar)
        // =====================================================================
        private sealed class StatTile : Panel
        {
            private readonly Label _title;
            private readonly Label _value;
            private readonly Color _accent;

            public StatTile(string title, Color accent)
            {
                _accent = accent;
                DoubleBuffered = true;
                Size = new Size(210, 78);
                Margin = new Padding(0, 0, 12, 0);
                BackColor = Color.White;

                _title = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Muted,
                    BackColor = Color.Transparent,
                    Location = new Point(16, 11),
                    Size = new Size(185, 18),
                    Text = title.ToUpperInvariant(),
                    UseMnemonic = false
                };

                _value = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                    ForeColor = Ink,
                    BackColor = Color.Transparent,
                    Location = new Point(14, 31),
                    Size = new Size(190, 38),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = "0",
                    UseMnemonic = false
                };

                Controls.Add(_title);
                Controls.Add(_value);
            }

            public void SetTitle(string text)
            {
                _title.Text = (text ?? string.Empty).ToUpperInvariant();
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
