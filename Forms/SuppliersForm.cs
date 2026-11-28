using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public enum SupplierFormMode
    {
        Add,
        View,
        Update,
        FullAccess
    }

    public partial class SuppliersForm : Form
    {
        // ---- Palette ----
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);
        private static readonly Color Accent = Color.FromArgb(220, 38, 38);

        private const string PhonePrefix = "63";
        private const int FieldWidth = 356;

        private readonly int _userId;
        private readonly SupplierFormMode _mode;
        private readonly bool _canAddEff;
        private readonly bool _canViewEff;
        private readonly bool _canUpdateEff;
        private readonly bool _canEdit;
        private readonly bool _canLoad;

        private int? _selectedSupplierId;
        private readonly List<ProductItem> _productItems = new List<ProductItem>();
        private readonly List<ProductRow> _rows = new List<ProductRow>();

        private FlowLayoutPanel pnlForm;
        private FlowLayoutPanel flpRows;
        private Panel pnlRight;
        private Label lblFormTitle;
        private Label lblFormHint;
        private Label lblCount;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtSearch;
        private DateTimePicker dtpDeliveryDate;
        private DateTimePicker dtpDeliveryTime;
        private Button btnAddProduct;
        private Button btnSave;
        private Button btnClear;
        private Button btnDelete;
        private Button btnSearch;
        private DataGridView dgvSuppliers;

        public SuppliersForm(int userId, SupplierFormMode mode = SupplierFormMode.Add)
            : this(userId, mode, true, true, true)
        {
        }

        public SuppliersForm(int userId, SupplierFormMode mode, bool canAdd, bool canView, bool canUpdate)
        {
            _userId = userId;
            _mode = mode;

            bool full = _mode == SupplierFormMode.FullAccess;
            _canAddEff = full ? canAdd : _mode == SupplierFormMode.Add;
            _canViewEff = full ? canView : _mode == SupplierFormMode.View;
            _canUpdateEff = full ? canUpdate : _mode == SupplierFormMode.Update;
            _canEdit = _canAddEff || _canUpdateEff;
            _canLoad = _canViewEff || _canUpdateEff;

            DatabaseHelper.EnsureSupplierProductColumns();
            InitializeComponent();
            BuildUi();
            Load += SuppliersForm_Load;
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

            // ---------- Right side: search + supplier list ----------
            pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = PageColor, Padding = new Padding(16, 14, 16, 14) };

            dgvSuppliers = new DataGridView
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
            dgvSuppliers.RowTemplate.Height = 34;
            dgvSuppliers.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvSuppliers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSuppliers.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.Black;
            dgvSuppliers.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvSuppliers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSuppliers.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvSuppliers.DefaultCellStyle.BackColor = Color.White;
            dgvSuppliers.DefaultCellStyle.ForeColor = Ink;
            dgvSuppliers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgvSuppliers.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSuppliers.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgvSuppliers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvSuppliers.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dgvSuppliers.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;

            var searchBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.Transparent };
            txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(0, 10),
                Width = 300
            };
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadGrid(txtSearch.Text);
                }
            };

            btnSearch = MakeButton("Search", Color.Black, Color.White, 9.5F);
            btnSearch.SetBounds(310, 8, 84, 32);
            btnSearch.Click += (s, e) => LoadGrid(txtSearch.Text);

            lblCount = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Muted,
                Location = new Point(406, 17),
                UseMnemonic = false
            };

            searchBar.Controls.Add(txtSearch);
            searchBar.Controls.Add(btnSearch);
            searchBar.Controls.Add(lblCount);

            pnlRight.Controls.Add(dgvSuppliers);   // Fill first,
            pnlRight.Controls.Add(searchBar);      // then Top

            // ---------- Left side: form card ----------
            pnlForm = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 424,
                BackColor = Color.White,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(20, 16, 20, 20)
            };
            pnlForm.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawLine(pen, pnlForm.Width - 1, 0, pnlForm.Width - 1, pnlForm.Height);
            };
            pnlForm.Resize += (s, e) => pnlForm.Invalidate();

            lblFormTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Ink,
                Margin = new Padding(0, 0, 0, 0),
                UseMnemonic = false
            };
            lblFormHint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Muted,
                Margin = new Padding(2, 2, 0, 6),
                UseMnemonic = false
            };
            pnlForm.Controls.Add(lblFormTitle);
            pnlForm.Controls.Add(lblFormHint);

            txtName = MakeTextBox(false, 0);
            pnlForm.Controls.Add(MakeLabel("Supplier Name", true));
            pnlForm.Controls.Add(txtName);

            txtPhone = MakeTextBox(false, 0);
            txtPhone.MaxLength = 12;
            txtPhone.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
            txtPhone.Enter += (s, e) =>
            {
                if (!txtPhone.ReadOnly && string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    txtPhone.Text = PhonePrefix;
                    txtPhone.SelectionStart = txtPhone.TextLength;
                }
            };
            pnlForm.Controls.Add(MakeLabel("Phone (63XXXXXXXXXX)", true));
            pnlForm.Controls.Add(txtPhone);

            txtEmail = MakeTextBox(false, 0);
            pnlForm.Controls.Add(MakeLabel("Email", true));
            pnlForm.Controls.Add(txtEmail);

            txtAddress = MakeTextBox(true, 56);
            pnlForm.Controls.Add(MakeLabel("Address", true));
            pnlForm.Controls.Add(txtAddress);

            // ---- Products & quantities (dynamic rows) ----
            var divider = new Panel { Width = FieldWidth, Height = 1, BackColor = LineColor, Margin = new Padding(0, 18, 0, 0) };
            pnlForm.Controls.Add(divider);

            var productsTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Ink,
                Text = "Products & Quantities",
                Margin = new Padding(0, 12, 0, 0),
                UseMnemonic = false
            };
            pnlForm.Controls.Add(productsTitle);

            var headerRow = new Panel { Width = FieldWidth, Height = 22, Margin = new Padding(0, 6, 0, 0) };
            headerRow.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Product",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Muted,
                Location = new Point(0, 2),
                UseMnemonic = false
            });
            headerRow.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Qty",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Muted,
                Location = new Point(220, 2),
                UseMnemonic = false
            });
            pnlForm.Controls.Add(headerRow);

            flpRows = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 2, 0, 0),
                Padding = Padding.Empty
            };
            pnlForm.Controls.Add(flpRows);

            btnAddProduct = MakeButton("+  Add Product", Color.White, Color.Black, 9.5F);
            btnAddProduct.FlatAppearance.BorderSize = 1;
            btnAddProduct.FlatAppearance.BorderColor = Color.Black;
            btnAddProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnAddProduct.Size = new Size(FieldWidth, 34);
            btnAddProduct.Margin = new Padding(0, 4, 0, 0);
            btnAddProduct.Click += (s, e) =>
            {
                var row = AddProductRow(null, 1, null);
                pnlForm.ScrollControlIntoView(row);
                row.Combo.Focus();
            };
            pnlForm.Controls.Add(btnAddProduct);

            // ---- Delivery ----
            var deliveryPanel = new Panel { Width = FieldWidth, Height = 58, Margin = new Padding(0, 14, 0, 0) };
            deliveryPanel.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Delivery Date",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Ink,
                Location = new Point(0, 0),
                UseMnemonic = false
            });
            deliveryPanel.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Delivery Time",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Ink,
                Location = new Point(186, 0),
                UseMnemonic = false
            });

            dtpDeliveryDate = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(0, 22),
                Width = 170,
                Value = DateTime.Today
            };
            dtpDeliveryTime = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "h:mm tt",
                ShowUpDown = true,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(186, 22),
                Width = 170,
                Value = DateTime.Today.AddHours(9)
            };
            deliveryPanel.Controls.Add(dtpDeliveryDate);
            deliveryPanel.Controls.Add(dtpDeliveryTime);
            pnlForm.Controls.Add(deliveryPanel);

            // ---- Action buttons ----
            var actions = new FlowLayoutPanel
            {
                Width = FieldWidth,
                Height = 46,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 16, 0, 0),
                Padding = Padding.Empty
            };

            btnSave = MakeButton("SAVE SUPPLIER", Color.Black, Color.White, 10F);
            btnSave.Size = new Size(168, 42);
            btnSave.Margin = new Padding(0, 0, 8, 0);
            btnSave.Click += btnSave_Click;

            btnClear = MakeButton("CLEAR", Color.FromArgb(229, 231, 235), Color.FromArgb(31, 41, 55), 10F);
            btnClear.Size = new Size(84, 42);
            btnClear.Margin = new Padding(0, 0, 8, 0);
            btnClear.Click += (s, e) => ClearForm();

            btnDelete = MakeButton("DELETE", Accent, Color.White, 10F);
            btnDelete.Size = new Size(88, 42);
            btnDelete.Margin = new Padding(0);
            btnDelete.Click += btnDelete_Click;

            actions.Controls.Add(btnSave);
            actions.Controls.Add(btnClear);
            actions.Controls.Add(btnDelete);
            pnlForm.Controls.Add(actions);

            Controls.Add(pnlRight);   // Fill first,
            Controls.Add(pnlForm);    // then Left

            CueBanner.Set(txtName, "Enter supplier name");
            CueBanner.Set(txtPhone, "63XXXXXXXXXX");
            CueBanner.Set(txtEmail, "name@example.com");
            CueBanner.Set(txtAddress, "Enter complete address");
            CueBanner.Set(txtSearch, "Search by supplier or phone...");

            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            txtName.ReadOnly = !_canEdit;
            txtPhone.ReadOnly = !_canEdit;
            txtEmail.ReadOnly = !_canEdit;
            txtAddress.ReadOnly = !_canEdit;
            dtpDeliveryDate.Enabled = _canEdit;
            dtpDeliveryTime.Enabled = _canEdit;
            btnAddProduct.Visible = _canEdit;
            btnSave.Visible = _canEdit;
            btnClear.Visible = _canEdit;
            btnDelete.Visible = _canUpdateEff;
            UpdateFormHeader();
        }

        private void UpdateFormHeader()
        {
            bool editing = _selectedSupplierId.HasValue;

            if (!_canEdit)
            {
                lblFormTitle.Text = "Supplier Details";
                lblFormHint.Text = "View only - select a supplier to see its products.";
            }
            else if (editing)
            {
                lblFormTitle.Text = "Edit Supplier";
                lblFormHint.Text = "Change the details, then press Update.";
            }
            else if (_canAddEff)
            {
                lblFormTitle.Text = "New Supplier";
                lblFormHint.Text = "Fill in the details and add the products they deliver.";
            }
            else
            {
                lblFormTitle.Text = "Update Supplier";
                lblFormHint.Text = "Select a supplier from the list to edit it.";
            }

            bool updateLook = editing || (!_canAddEff && _canUpdateEff);
            btnSave.Text = updateLook ? "UPDATE SUPPLIER" : "SAVE SUPPLIER";
            btnSave.BackColor = updateLook ? Accent : Color.Black;
            btnSave.FlatAppearance.MouseOverBackColor = updateLook ? Color.FromArgb(185, 28, 28) : Color.FromArgb(55, 55, 55);
            btnDelete.Enabled = editing && _canUpdateEff;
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

        private static Control MakeLabel(string text, bool required)
        {
            var flow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 12, 0, 4),
                Padding = Padding.Empty,
                BackColor = Color.Transparent
            };
            flow.Controls.Add(new Label
            {
                AutoSize = true,
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Margin = Padding.Empty,
                UseMnemonic = false
            });

            if (required)
            {
                flow.Controls.Add(new Label
                {
                    AutoSize = true,
                    Text = "*",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Accent,
                    Margin = new Padding(3, 0, 0, 0),
                    UseMnemonic = false
                });
            }

            return flow;
        }

        private static TextBox MakeTextBox(bool multiline, int height)
        {
            var t = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Width = FieldWidth,
                Margin = new Padding(0),
                BackColor = Color.White,
                ForeColor = Ink
            };

            if (multiline)
            {
                t.Multiline = true;
                t.Height = height;
                t.ScrollBars = ScrollBars.Vertical;
            }

            return t;
        }

        // =====================================================================
        //  Load
        // =====================================================================
        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Suppliers"))
                return;

            LoadProducts();
            ResetRows();
            LoadGrid();
            ClearForm();
        }

        private void LoadProducts()
        {
            try
            {
                _productItems.Clear();
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT id, name FROM products WHERE is_active=1 ORDER BY name");
                foreach (DataRow r in dt.Rows)
                    _productItems.Add(new ProductItem(Convert.ToInt32(r["id"]), Convert.ToString(r["name"])));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void LoadGrid(string filter = "")
        {
            try
            {
                string sql = @"SELECT s.id,
                              s.name AS 'Supplier',
                              s.phone AS 'Phone',
                              s.email AS 'Email',
                              s.address AS 'Address',
                              COALESCE(GROUP_CONCAT(CONCAT(p.name, ' x', sp.quantity) ORDER BY p.name SEPARATOR ', '), '') AS 'Products',
                              COALESCE(DATE_FORMAT(MAX(sp.delivery_date), '%Y-%m-%d'), '') AS 'Delivery Date',
                              COALESCE(TIME_FORMAT(MAX(sp.delivery_time), '%h:%i %p'), '') AS 'Delivery Time'
                        FROM suppliers s
                        LEFT JOIN supplier_products sp ON sp.supplier_id = s.id
                        LEFT JOIN products p ON p.id = sp.product_id
                        WHERE s.is_active=1";

                DataTable table;
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    sql += " AND (s.name LIKE @f OR s.phone LIKE @f)";
                    sql += " GROUP BY s.id, s.name, s.phone, s.email, s.address ORDER BY s.name";
                    table = DatabaseHelper.ExecuteQuery(sql,
                        new[] { DatabaseHelper.CreateParam("@f", "%" + filter.Trim() + "%") });
                }
                else
                {
                    sql += " GROUP BY s.id, s.name, s.phone, s.email, s.address ORDER BY s.name";
                    table = DatabaseHelper.ExecuteQuery(sql);
                }

                dgvSuppliers.DataSource = table;
                if (dgvSuppliers.Columns.Contains("id"))
                    dgvSuppliers.Columns["id"].Visible = false;

                if (dgvSuppliers.Columns.Contains("Products"))
                    dgvSuppliers.Columns["Products"].FillWeight = 160;
                if (dgvSuppliers.Columns.Contains("Address"))
                    dgvSuppliers.Columns["Address"].FillWeight = 110;

                lblCount.Text = table.Rows.Count == 1 ? "1 supplier" : table.Rows.Count + " suppliers";
                dgvSuppliers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message);
            }
        }

        // =====================================================================
        //  Dynamic product rows
        // =====================================================================
        private ProductRow AddProductRow(int? productId, int quantity, string fallbackName)
        {
            var row = new ProductRow(_productItems, !_canEdit);
            row.RemoveClicked += (s, e) => RemoveRow(row);

            if (productId.HasValue)
                row.SelectProduct(productId.Value, fallbackName);

            row.Qty.Value = Math.Max(row.Qty.Minimum, Math.Min(row.Qty.Maximum, quantity));

            _rows.Add(row);
            flpRows.Controls.Add(row);
            return row;
        }

        private void RemoveRow(ProductRow row)
        {
            if (_rows.Count <= 1)
            {
                // Always keep one row on screen - just empty it.
                row.Combo.SelectedIndex = -1;
                row.Qty.Value = 1;
                return;
            }

            _rows.Remove(row);
            flpRows.Controls.Remove(row);
            row.Dispose();
        }

        private void ResetRows()
        {
            foreach (ProductRow row in _rows)
            {
                flpRows.Controls.Remove(row);
                row.Dispose();
            }

            _rows.Clear();
            AddProductRow(null, 1, null);
        }

        // Returns null (after showing a message) when the rows are not valid.
        private List<KeyValuePair<int, int>> CollectProducts()
        {
            var result = new List<KeyValuePair<int, int>>();
            var seen = new HashSet<int>();

            foreach (ProductRow row in _rows)
            {
                ProductItem item = row.Combo.SelectedItem as ProductItem;
                if (item == null)
                    continue;   // empty dropdowns are ignored

                int qty = (int)row.Qty.Value;
                if (qty <= 0)
                {
                    MessageBox.Show("Quantity for '" + item.Name + "' must be greater than 0.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    row.Qty.Focus();
                    return null;
                }

                if (!seen.Add(item.Id))
                {
                    MessageBox.Show("'" + item.Name + "' is selected more than once. Please use one row per product.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    row.Combo.Focus();
                    return null;
                }

                result.Add(new KeyValuePair<int, int>(item.Id, qty));
            }

            return result;
        }

        // =====================================================================
        //  Select a supplier from the list
        // =====================================================================
        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !_canLoad)
                return;

            object idValue = dgvSuppliers.Rows[e.RowIndex].Cells["id"].Value;
            if (idValue == null || idValue == DBNull.Value)
                return;

            LoadSupplierIntoForm(Convert.ToInt32(idValue));
        }

        private void LoadSupplierIntoForm(int supplierId)
        {
            try
            {
                DataTable supplier = DatabaseHelper.ExecuteQuery(
                    "SELECT name, phone, email, address FROM suppliers WHERE id=@id",
                    new[] { DatabaseHelper.CreateParam("@id", supplierId) });

                if (supplier.Rows.Count == 0)
                    return;

                DataRow s = supplier.Rows[0];
                txtName.Text = Convert.ToString(s["name"]);
                txtPhone.Text = s["phone"] == DBNull.Value ? PhonePrefix : Convert.ToString(s["phone"]);
                txtEmail.Text = s["email"] == DBNull.Value ? string.Empty : Convert.ToString(s["email"]);
                txtAddress.Text = s["address"] == DBNull.Value ? string.Empty : Convert.ToString(s["address"]);

                DataTable products = DatabaseHelper.ExecuteQuery(
                    @"SELECT sp.product_id, p.name, sp.quantity,
                             DATE_FORMAT(sp.delivery_date, '%Y-%m-%d') AS d,
                             TIME_FORMAT(sp.delivery_time, '%H:%i:%s') AS t
                      FROM supplier_products sp
                      INNER JOIN products p ON p.id = sp.product_id
                      WHERE sp.supplier_id = @id
                      ORDER BY sp.id",
                    new[] { DatabaseHelper.CreateParam("@id", supplierId) });

                ResetRows();
                bool firstRow = true;

                foreach (DataRow r in products.Rows)
                {
                    int productId = Convert.ToInt32(r["product_id"]);
                    int qty = r["quantity"] == DBNull.Value ? 1 : Convert.ToInt32(r["quantity"]);
                    string name = Convert.ToString(r["name"]);

                    if (firstRow)
                    {
                        // Re-use the empty row that ResetRows created.
                        _rows[0].SelectProduct(productId, name);
                        _rows[0].Qty.Value = Math.Max(_rows[0].Qty.Minimum, Math.Min(_rows[0].Qty.Maximum, qty));
                        firstRow = false;

                        DateTime parsedDate;
                        if (r["d"] != DBNull.Value && DateTime.TryParseExact(Convert.ToString(r["d"]), "yyyy-MM-dd",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                            dtpDeliveryDate.Value = parsedDate;

                        DateTime parsedTime;
                        if (r["t"] != DBNull.Value && DateTime.TryParseExact(Convert.ToString(r["t"]), "HH:mm:ss",
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedTime))
                            dtpDeliveryTime.Value = DateTime.Today.Add(parsedTime.TimeOfDay);
                    }
                    else
                    {
                        AddProductRow(productId, qty, name);
                    }
                }

                _selectedSupplierId = supplierId;
                UpdateFormHeader();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  Save / Delete / Clear
        // =====================================================================
        private static bool IsValidMobileNumber(string digits)
        {
            return digits.Length == 12 && digits.StartsWith(PhonePrefix, StringComparison.Ordinal);
        }

        private static long Run(MySqlConnection conn, MySqlTransaction tx, string sql, params object[] nameValuePairs)
        {
            using (var cmd = new MySqlCommand(sql, conn, tx))
            {
                for (int i = 0; i + 1 < nameValuePairs.Length; i += 2)
                    cmd.Parameters.AddWithValue((string)nameValuePairs[i], nameValuePairs[i + 1]);

                cmd.ExecuteNonQuery();
                return cmd.LastInsertedId;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Suppliers"))
                return;

            if (!_canEdit)
                return;

            bool isUpdate = _selectedSupplierId.HasValue;
            if (!isUpdate && !_canAddEff)
            {
                MessageBox.Show("Please select a supplier from the list to update.", "Update Supplier",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isUpdate && !_canUpdateEff)
            {
                MessageBox.Show("You do not have permission to update suppliers.", "Restricted Access",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = new string(txtPhone.Text.Where(char.IsDigit).ToArray());

            if (name.Length == 0)
            {
                MessageBox.Show("Supplier name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (phone.Length == 0 || phone == PhonePrefix)
            {
                MessageBox.Show("Phone number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (!phone.StartsWith(PhonePrefix, StringComparison.Ordinal))
                phone = PhonePrefix + phone.TrimStart('0');

            if (!IsValidMobileNumber(phone))
            {
                MessageBox.Show("Phone number must be 12 digits total and start with 63.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (email.Length == 0)
            {
                MessageBox.Show("Email is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            int at = email.IndexOf('@');
            if (at < 1 || email.IndexOf('.', at) < 0 || email.EndsWith(".", StringComparison.Ordinal))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (address.Length == 0)
            {
                MessageBox.Show("Address is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return;
            }

            List<KeyValuePair<int, int>> items = CollectProducts();
            if (items == null)
                return;

            string deliveryDate = dtpDeliveryDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string deliveryTime = dtpDeliveryTime.Value.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            int supplierId;

                            if (isUpdate)
                            {
                                supplierId = _selectedSupplierId.Value;
                                Run(conn, tx,
                                    "UPDATE suppliers SET name=@name, phone=@phone, email=@email, address=@address WHERE id=@id",
                                    "@name", name, "@phone", phone, "@email", email, "@address", address, "@id", supplierId);

                                // Replace the product list with what is on screen.
                                Run(conn, tx, "DELETE FROM supplier_products WHERE supplier_id=@id", "@id", supplierId);
                            }
                            else
                            {
                                supplierId = Convert.ToInt32(Run(conn, tx,
                                    "INSERT INTO suppliers (name, phone, email, address) VALUES (@name, @phone, @email, @address)",
                                    "@name", name, "@phone", phone, "@email", email, "@address", address));
                            }

                            foreach (KeyValuePair<int, int> item in items)
                            {
                                Run(conn, tx,
                                    @"INSERT INTO supplier_products (supplier_id, product_id, quantity, delivery_note, delivery_date, delivery_time)
                                      VALUES (@sid, @pid, @qty, '', @dd, @dt)",
                                    "@sid", supplierId, "@pid", item.Key, "@qty", item.Value,
                                    "@dd", deliveryDate, "@dt", deliveryTime);
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                DatabaseHelper.LogUserActivity(_userId,
                    isUpdate ? "Updated Supplier" : "Added Supplier",
                    (isUpdate ? "Updated" : "Created") + " supplier '" + name + "' with " + items.Count + " product(s).");

                ClearForm();
                LoadGrid(txtSearch.Text);
                MessageBox.Show("Supplier and products saved successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Suppliers"))
                return;

            if (!_canUpdateEff)
                return;

            if (!_selectedSupplierId.HasValue)
            {
                MessageBox.Show("Please select a supplier to delete.", "Delete Supplier",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int supplierId = _selectedSupplierId.Value;
            string name = txtName.Text.Trim();
            if (name.Length == 0)
                name = "this supplier";

            if (MessageBox.Show("Delete supplier '" + name + "'?\n\nThis also removes its product list and cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        try
                        {
                            Run(conn, tx, "DELETE FROM supplier_products WHERE supplier_id=@id", "@id", supplierId);
                            Run(conn, tx, "DELETE FROM suppliers WHERE id=@id", "@id", supplierId);
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                DatabaseHelper.LogUserActivity(_userId, "Deleted Supplier", "Deleted supplier '" + name + "'.");

                ClearForm();
                LoadGrid(txtSearch.Text);
                MessageBox.Show("Supplier deleted successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedSupplierId = null;
            txtName.Clear();
            txtPhone.Text = PhonePrefix;
            txtEmail.Clear();
            txtAddress.Clear();
            dtpDeliveryDate.Value = DateTime.Today;
            dtpDeliveryTime.Value = DateTime.Today.AddHours(9);
            ResetRows();
            dgvSuppliers.ClearSelection();
            UpdateFormHeader();
        }

        // =====================================================================
        //  Helper types
        // =====================================================================
        private sealed class ProductItem
        {
            public int Id { get; private set; }
            public string Name { get; private set; }

            public ProductItem(int id, string name)
            {
                Id = id;
                Name = name ?? string.Empty;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        // One "product dropdown + quantity + remove" line.
        private sealed class ProductRow : Panel
        {
            public ComboBox Combo { get; private set; }
            public NumericUpDown Qty { get; private set; }
            public event EventHandler RemoveClicked;

            public ProductRow(IList<ProductItem> items, bool readOnly)
            {
                Size = new Size(FieldWidth, 38);
                Margin = new Padding(0, 0, 0, 6);
                BackColor = Color.Transparent;

                Combo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F),
                    Location = new Point(0, 3),
                    Width = 212,
                    BackColor = Color.White,
                    Enabled = !readOnly
                };
                foreach (ProductItem item in items)
                    Combo.Items.Add(item);

                Qty = new NumericUpDown
                {
                    Minimum = 1,
                    Maximum = 100000,
                    Value = 1,
                    DecimalPlaces = 0,
                    Font = new Font("Segoe UI", 10F),
                    TextAlign = HorizontalAlignment.Right,
                    Location = new Point(220, 3),
                    Width = 78,
                    Enabled = !readOnly
                };

                var remove = new Button
                {
                    Text = "\u2715",
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(254, 226, 226),
                    ForeColor = Color.FromArgb(185, 28, 28),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false,
                    Location = new Point(306, 2),
                    Size = new Size(34, 30),
                    Visible = !readOnly
                };
                remove.FlatAppearance.BorderSize = 0;
                remove.Click += (s, e) =>
                {
                    EventHandler handler = RemoveClicked;
                    if (handler != null)
                        handler(this, EventArgs.Empty);
                };

                Controls.Add(Combo);
                Controls.Add(Qty);
                Controls.Add(remove);
            }

            public void SelectProduct(int id, string fallbackName)
            {
                foreach (object o in Combo.Items)
                {
                    ProductItem item = o as ProductItem;
                    if (item != null && item.Id == id)
                    {
                        Combo.SelectedItem = item;
                        return;
                    }
                }

                // Product is archived / no longer in the active list: keep it so it is not lost on update.
                var extra = new ProductItem(id, (string.IsNullOrWhiteSpace(fallbackName) ? "Product #" + id : fallbackName) + " (archived)");
                Combo.Items.Add(extra);
                Combo.SelectedItem = extra;
            }
        }
    }

    public partial class SuppliersNavigationForm : Form
    {
        private readonly int _userId;
        private readonly HashSet<string> _permissions;
        private readonly Panel _contentPanel;
        private readonly Panel _menuPanel;
        private readonly Button _backButton;

        public SuppliersNavigationForm(int userId, IEnumerable<string> permissions = null)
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

            Text = "Supplier";
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(248, 249, 252);
            Padding = new Padding(16);
            Width = 980;
            Height = 680;
            Resize += (s, e) => LayoutMainMenu();

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = ThemePalette.Black
            };

            var title = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = ThemePalette.White,
                Location = new Point(18, 19),
                Text = "Supplier"
            };

            _backButton = new Button
            {
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemePalette.White,
                ForeColor = ThemePalette.Black,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(190, 36),
                Text = "← Back to Supplier Menu",
                Cursor = Cursors.Hand,
                Visible = false
            };
            _backButton.FlatAppearance.BorderSize = 0;
            _backButton.Click += (sender, args) => ShowMainMenu();

            header.Controls.Add(_backButton);
            header.Controls.Add(title);

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 252)
            };

            _menuPanel = new Panel
            {
                AutoScroll = false,
                BackColor = Color.FromArgb(248, 249, 252),
                Width = 820,
                Height = 520,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                AutoSize = false
            };

            Controls.Add(_contentPanel);
            Controls.Add(header);
            ShowMainMenu();
        }

        private bool HasAssignedPermission(string permissionKey)
        {
            if (_permissions.Any(p => p.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            return DatabaseHelper.HasAnyPermission(_permissions, permissionKey);
        }

        private void ShowMainMenu()
        {
            _backButton.Visible = false;
            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(_menuPanel);
            _menuPanel.Controls.Clear();

            var supplierActions = new List<MenuAction>();
            if (HasAssignedPermission(DatabaseHelper.SuppliersAddPermission))
                supplierActions.Add(new MenuAction("Add Supplier", "Create and save a new supplier.", () => OpenManagementForm(new SuppliersForm(_userId, SupplierFormMode.Add))));
            if (HasAssignedPermission(DatabaseHelper.SuppliersViewPermission))
                supplierActions.Add(new MenuAction("View Supplier", "Review supplier information in read-only mode.", () => OpenManagementForm(new SuppliersForm(_userId, SupplierFormMode.View))));
            if (HasAssignedPermission(DatabaseHelper.SuppliersUpdatePermission))
                supplierActions.Add(new MenuAction("Update Supplier", "Edit supplier details or delete them.", () => OpenManagementForm(new SuppliersForm(_userId, SupplierFormMode.Update))));

            if (supplierActions.Count > 0)
                AddSection("Supplier", supplierActions.ToArray());

            LayoutMainMenu();
        }

        private void LayoutMainMenu()
        {
            if (_menuPanel == null || _contentPanel == null || _contentPanel.Width <= 0)
                return;

            const int cardWidth = 240;
            const int cardHeight = 150;
            const int gap = 18;
            const int sectionSpacing = 24;

            _menuPanel.Width = Math.Min(_contentPanel.Width - 24, 820);
            _menuPanel.Height = 520;
            _menuPanel.Left = 10;
            _menuPanel.Top = 18;

            int currentY = 8;
            for (int sectionIndex = 0; sectionIndex < _menuPanel.Controls.Count; sectionIndex++)
            {
                var section = _menuPanel.Controls[sectionIndex] as Panel;
                if (section == null)
                    continue;

                section.Left = 12;
                section.Top = currentY;
                section.Width = _menuPanel.Width - 24;

                var titleLabel = section.Controls[0] as Label;
                if (titleLabel != null)
                {
                    titleLabel.Left = 8;
                    titleLabel.Top = 4;
                }

                var cardPanel = section.Controls[1] as Panel;
                if (cardPanel != null)
                {
                    cardPanel.Left = 8;
                    cardPanel.Top = 36;
                    cardPanel.Width = section.Width - 16;
                    cardPanel.Height = 170;

                    for (int cardIndex = 0; cardIndex < cardPanel.Controls.Count; cardIndex++)
                    {
                        var card = cardPanel.Controls[cardIndex] as Button;
                        if (card == null)
                            continue;

                        card.Width = cardWidth;
                        card.Height = cardHeight;
                        card.Left = (cardIndex % 3) * (cardWidth + gap);
                        card.Top = (cardIndex / 3) * (cardHeight + 8);
                    }
                }

                currentY += section.Height + sectionSpacing;
            }

            _backButton.Location = new Point(_contentPanel.Width - _backButton.Width - 20, 18);
        }

        private void AddSection(string title, MenuAction[] actions)
        {
            const int cardWidth = 240;
            const int gap = 18;

            var section = new Panel
            {
                Width = _menuPanel.Width - 24,
                Height = 210,
                BackColor = Color.FromArgb(248, 249, 252),
                BorderStyle = BorderStyle.None,
                Margin = new Padding(0, 0, 0, 14)
            };

            var titleLabel = new Label
            {
                Text = title,
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 28, 28),
                Location = new Point(8, 4)
            };
            section.Controls.Add(titleLabel);

            var cardPanel = new Panel
            {
                Width = section.Width - 16,
                Height = 170,
                BackColor = Color.FromArgb(248, 249, 252),
                Location = new Point(8, 36),
                BorderStyle = BorderStyle.None
            };

            for (int i = 0; i < actions.Length; i++)
            {
                var action = actions[i];
                var card = new ModuleCardButton(action.Title, action.Description)
                {
                    Width = cardWidth,
                    Height = 150,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    UseVisualStyleBackColor = false,
                    Text = string.Empty
                };

                card.FlatAppearance.BorderColor = Color.FromArgb(222, 226, 230);
                card.FlatAppearance.BorderSize = 1;

                card.Click += (sender, args) => action.Action();
                card.MouseEnter += (sender, args) =>
                {
                    card.BackColor = Color.FromArgb(247, 248, 250);
                    card.FlatAppearance.BorderColor = Color.FromArgb(186, 196, 218);
                };
                card.MouseLeave += (sender, args) =>
                {
                    card.BackColor = Color.White;
                    card.FlatAppearance.BorderColor = Color.FromArgb(222, 226, 230);
                };

                card.Left = (i % 3) * (cardWidth + gap);
                card.Top = (i / 3) * (150 + 8);
                cardPanel.Controls.Add(card);
            }

            section.Controls.Add(cardPanel);
            _menuPanel.Controls.Add(section);
        }

        private void OpenManagementForm(Form form)
        {
            _contentPanel.Controls.Clear();
            _backButton.Visible = true;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Show();
            _contentPanel.Controls.Add(form);
        }

        private sealed class ModuleCardButton : Button
        {
            private readonly string _title;
            private readonly string _description;

            public ModuleCardButton(string title, string description)
            {
                _title = title;
                _description = description;
                Text = string.Empty;
                Padding = new Padding(14, 12, 14, 12);
                FlatStyle = FlatStyle.Flat;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                var g = e.Graphics;
                using (var titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                using (var descFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (var titleBrush = new SolidBrush(Color.FromArgb(28, 28, 28)))
                using (var descBrush = new SolidBrush(Color.FromArgb(88, 99, 116)))
                {
                    var titleRect = new Rectangle(14, 14, Width - 28, 28);
                    var descRect = new Rectangle(14, 46, Width - 28, 70);

                    g.DrawString(_title, titleFont, titleBrush, titleRect, new StringFormat
                    {
                        Alignment = StringAlignment.Near,
                        LineAlignment = StringAlignment.Near,
                        Trimming = StringTrimming.EllipsisCharacter,
                        FormatFlags = StringFormatFlags.NoWrap
                    });

                    g.DrawString(_description, descFont, descBrush, descRect, new StringFormat
                    {
                        Alignment = StringAlignment.Near,
                        LineAlignment = StringAlignment.Near,
                        Trimming = StringTrimming.EllipsisCharacter,
                        FormatFlags = StringFormatFlags.NoClip
                    });
                }
            }
        }

        private sealed class MenuAction
        {
            public MenuAction(string title, string description, Action action)
            {
                Title = title;
                Description = description;
                Action = action;
            }

            public string Title { get; }
            public string Description { get; }
            public Action Action { get; }
        }
    }
}
