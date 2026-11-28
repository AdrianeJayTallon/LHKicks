using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace L_HApparel.Forms
{
    public partial class SalesForm : Form
    {
        private static readonly int[] DenominationValues = { 1, 5, 10, 20, 50, 100, 200, 500, 1000 };
        private int _userId;
        private DataTable _cart = new DataTable();
        private ProductCardControl _selectedProductCard;
        private DataTable _salesProducts;
        private DataTable _salesCategories;
        private string _currentProductFilter = string.Empty;
        private CashDrawerCard _drawerCard;

        public SalesForm(int userId)
        {
            _userId = userId;
            InitializeComponent();
            txtAddCash.Visible = false;
            dgvProducts.Visible = false;
            CueBanner.Set(txtSearch, "Search by product name or SKU...");
            RegisterNumericInputRestrictions();
            Load += SalesForm_Load;
        }

        private void RegisterNumericInputRestrictions()
        {
            if (txtDiscount != null)
            {
                txtDiscount.Minimum = 0m;
                txtDiscount.Maximum = 100m;
                txtDiscount.ValueChanged += txtDiscount_TextChanged;
            }

            if (txtPaid != null)
            {
                txtPaid.Minimum = 0m;
                txtPaid.Maximum = 1000000m;
                txtPaid.ValueChanged += txtPaid_ValueChanged;
            }

            if (txtAddCash != null)
            {
                txtAddCash.Minimum = 0m;
                txtAddCash.Maximum = 1000000m;
                txtAddCash.ValueChanged += txtAddCash_ValueChanged;
            }
        }

        private void ClampNumericValue(NumericUpDown control, decimal minValue, decimal maxValue)
        {
            if (control == null)
                return;

            if (control.Value < minValue)
                control.Value = minValue;
            else if (control.Value > maxValue)
                control.Value = maxValue;
        }

        private decimal GetDiscountPercent()
        {
            if (txtDiscount == null)
                return 0m;

            decimal value = txtDiscount.Value;
            return Math.Max(0m, Math.Min(100m, value));
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            SetupChangeAndExactControls();
            SetupCashEditButton();
            DatabaseHelper.EnsureProductSizeSchema();
            BuildCart();
            LoadProducts();
            UpdateTotals();
            LoadCashOnHand();
            ApplyModernSalesStyle();
            if (!IsClockedIn())
            {
                ShowClockInRequired();
                return;
            }

            if (DatabaseHelper.GetCashOnHand() <= 0m)   // only ask for the opening count when the drawer is empty
                PromptCashDenominationEntry();

            // NumericUpDown controls provide built-in up/down spinner behavior.
        }

        private void LoadCashOnHand()
        {
            try
            {
                decimal cashOnHand = DatabaseHelper.GetCashOnHand();
                lblCashOnHandValue.Text = $"₱ {cashOnHand:N2}";
                if (_drawerCard != null) _drawerCard.SetAmount(cashOnHand);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cash on hand: " + ex.Message);
                lblCashOnHandValue.Text = "₱ 0.00";
                if (_drawerCard != null) _drawerCard.SetAmount(0m);
            }
        }

        private void PromptCashDenominationEntry()
        {
            decimal currentCash = DatabaseHelper.GetCashOnHand();
            decimal? entered = CashCountDialog.Show(this, currentCash);
            if (!entered.HasValue)
                return;   // cancelled

            decimal addedCash = entered.Value;
            if (addedCash <= 0m)
            {
                MessageBox.Show("No cash was entered.", "Add Cash",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Read the drawer again right before saving, then ADD to it (never replace it).
            decimal cashBeforeCount = DatabaseHelper.GetCashOnHand();
            decimal totalCash = cashBeforeCount + addedCash;

            if (DatabaseHelper.UpdateCashOnHand(totalCash))
            {
                LogCashCount(cashBeforeCount, totalCash);
                LoadCashOnHand();
                MessageBox.Show($"Cash added successfully.\n\nAdded: ₱ {addedCash:N2}\nCash on Hand: ₱ {totalCash:N2}", "Cash Added",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Unable to save the cash count. Please try again.", "Save Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildCart()
        {
            _cart.Columns.Add("product_id", typeof(int));
            _cart.Columns.Add("name", typeof(string));
            _cart.Columns.Add("size", typeof(string));
            _cart.Columns.Add("quantity", typeof(int));
            _cart.Columns.Add("unit_price", typeof(decimal));
            _cart.Columns.Add("line_total", typeof(decimal));
            dgvCart.DataSource = _cart;
        }

        private void LoadProducts(string filter = "")
        {
            try
            {
                _currentProductFilter = filter ?? string.Empty;
                _salesCategories = DatabaseHelper.ExecuteQuery("SELECT id, name AS category_name FROM categories WHERE is_active=1 ORDER BY name");

                string sql = @"SELECT p.id, p.sku, p.name, COALESCE(sm.size, 'One Size') AS size, p.category_id, c.name AS category_name, p.image_path, p.selling_price,
                              COALESCE(SUM(CASE WHEN sm.movement_type='in' THEN sm.quantity
                                                WHEN sm.movement_type='out' THEN -sm.quantity ELSE 0 END),0) AS stock
                          FROM products p
                          LEFT JOIN categories c ON c.id = p.category_id
                          LEFT JOIN stock_movements sm ON sm.product_id = p.id
                          WHERE p.is_active=1";

                bool hasFilter = !string.IsNullOrWhiteSpace(_currentProductFilter);
                if (hasFilter)
                    sql += " AND (p.name LIKE @filter OR p.sku LIKE @filter)";

                sql += " GROUP BY p.id, p.sku, p.name, COALESCE(sm.size, 'One Size'), p.category_id, c.name, p.image_path, p.selling_price ORDER BY c.name, p.name, size";

                _salesProducts = hasFilter
                    ? DatabaseHelper.ExecuteQuery(sql, new[] { DatabaseHelper.CreateParam("@filter", "%" + _currentProductFilter.Trim() + "%") })
                    : DatabaseHelper.ExecuteQuery(sql);

                foreach (DataRow row in _salesProducts.Rows)
                {
                    if (row["stock"] == DBNull.Value)
                        row["stock"] = 0;
                    else
                        row["stock"] = DatabaseHelper.NormalizeStockQuantity(Convert.ToInt32(row["stock"]));
                }

                _selectedProductCard = null;
                RenderCategoryOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void RenderCategoryOverview()
        {
            flpProducts.Controls.Clear();

            if ((_salesCategories == null || _salesCategories.Rows.Count == 0) && (_salesProducts == null || _salesProducts.Rows.Count == 0))
            {
                var emptyLabel = new Label
                {
                    AutoSize = false,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.Gray,
                    Padding = new Padding(10),
                    Size = new Size(220, 90),
                    Text = "No products found",
                    TextAlign = ContentAlignment.MiddleCenter
                };
                flpProducts.Controls.Add(emptyLabel);
                return;
            }

            var categories = new List<CategorySummary>();

            if (_salesCategories != null && _salesCategories.Rows.Count > 0)
            {
                foreach (DataRow row in _salesCategories.Rows)
                {
                    int categoryId = row["id"] == DBNull.Value ? 0 : Convert.ToInt32(row["id"]);
                    string categoryName = row["category_name"]?.ToString().Trim();
                    int productCount = _salesProducts == null ? 0 : _salesProducts.Rows.Cast<DataRow>().Count(r =>
                    {
                        var value = r["category_id"];
                        return value != DBNull.Value && Convert.ToInt32(value) == categoryId;
                    });

                    categories.Add(new CategorySummary
                    {
                        CategoryId = categoryId,
                        CategoryName = string.IsNullOrWhiteSpace(categoryName) ? "Uncategorized" : categoryName,
                        ProductCount = productCount
                    });
                }
            }

            if (_salesProducts != null)
            {
                var uncategorizedCount = _salesProducts.Rows.Cast<DataRow>().Count(r => r["category_id"] == DBNull.Value || r["category_id"] == null);
                if (uncategorizedCount > 0 && !categories.Any(c => c.CategoryId == 0))
                {
                    categories.Add(new CategorySummary { CategoryId = 0, CategoryName = "Uncategorized", ProductCount = uncategorizedCount });
                }
            }

            if (categories.Count == 0 && _salesProducts != null)
            {
                categories = _salesProducts.Rows.Cast<DataRow>()
                    .Select(row => new CategorySummary
                    {
                        CategoryId = row["category_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["category_id"]),
                        CategoryName = row["category_name"]?.ToString().Trim(),
                        ProductCount = 1
                    })
                    .GroupBy(x => new { x.CategoryId, x.CategoryName })
                    .Select(g => new CategorySummary
                    {
                        CategoryId = g.Key.CategoryId,
                        CategoryName = string.IsNullOrWhiteSpace(g.Key.CategoryName) ? "Uncategorized" : g.Key.CategoryName,
                        ProductCount = g.Count()
                    })
                    .OrderBy(x => x.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();
            }

            foreach (var category in categories.OrderBy(x => x.CategoryName, StringComparer.CurrentCultureIgnoreCase))
            {
                var section = new CategorySectionPanel(category.CategoryName, category.ProductCount);
                section.CategorySelected += (sender, args) => RenderProductsForCategory(category.CategoryId, category.CategoryName);
                flpProducts.Controls.Add(section);
            }
        }

        private void RenderProductsForCategory(int categoryId, string categoryName)
        {
            flpProducts.Controls.Clear();

            var backButton = new Button
            {
                AutoSize = true,
                BackColor = Color.FromArgb(59, 71, 100),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(15, 8, 15, 8),
                Text = "Back to Categories"
            };
            backButton.Click += (sender, args) => RenderCategoryOverview();
            flpProducts.Controls.Add(backButton);

            var header = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 55, 77),
                Margin = new Padding(0, 0, 0, 10),
                Text = categoryName
            };
            flpProducts.Controls.Add(header);

            var products = _salesProducts.Rows.Cast<DataRow>()
                .Where(row =>
                {
                    var rowCategoryId = row["category_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["category_id"]);
                    return rowCategoryId == categoryId;
                })
                .OrderBy(row => row["name"]?.ToString() ?? string.Empty, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            if (products.Count == 0)
            {
                var empty = new Label
                {
                    AutoSize = false,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.Gray,
                    Padding = new Padding(10),
                    Size = new Size(260, 90),
                    Text = "No products in this category",
                    TextAlign = ContentAlignment.MiddleCenter
                };
                flpProducts.Controls.Add(empty);
                return;
            }

            var productPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(0, 4, 0, 0)
            };

            foreach (var row in products)
            {
                int productId = Convert.ToInt32(row["id"]);
                string sku = row["sku"]?.ToString() ?? "-";
                string name = row["name"]?.ToString() ?? "Unnamed";
                string size = row["size"] == DBNull.Value || string.IsNullOrWhiteSpace(row["size"]?.ToString()) ? "One Size" : row["size"].ToString();
                decimal price = Convert.ToDecimal(row["selling_price"]);
                int stock = row["stock"] == DBNull.Value ? 0 : Convert.ToInt32(row["stock"]);
                stock = DatabaseHelper.NormalizeStockQuantity(stock);
                string imagePath = row["image_path"] == DBNull.Value ? string.Empty : row["image_path"].ToString();

                var card = new ProductCardControl(productId, name, sku, price, stock, size, imagePath);
                card.ProductSelected += (sender, args) =>
                {
                    foreach (ProductCardControl otherCard in productPanel.Controls.OfType<ProductCardControl>())
                        otherCard.SetSelected(otherCard == card);

                    _selectedProductCard = card;
                };
                card.AddToCartRequested += (sender, args) => AddProductToCart(productId, name, size, price, stock, 1);
                productPanel.Controls.Add(card);
            }

            flpProducts.Controls.Add(productPanel);
        }

        private bool AddProductToCart(int productId, string name, string size, decimal price, int stock, int qty)
        {
            if (!EnsureClockedIn()) return false;

            stock = DatabaseHelper.NormalizeStockQuantity(stock);

            // The number in the quantity box decides how many are added: 1 adds 1, 2 adds 2, and so on.
            // The 'qty' argument is only a fallback when the box is empty or invalid.
            if (!int.TryParse(txtCartQty.Text, out int requestedQty) || requestedQty <= 0)
                requestedQty = qty > 0 ? qty : 1;

            qty = Math.Min(requestedQty, (int)txtCartQty.Maximum);

            if (stock <= 0)
            {
                MessageBox.Show($"{name} is out of stock and cannot be added to the cart.", "Out of Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            size = DatabaseHelper.NormalizeSizeValue(size);

            int existing = 0;
            foreach (DataRow r in _cart.Rows)
                if (Convert.ToInt32(r["product_id"]) == productId &&
                    DatabaseHelper.IsSameSize(Convert.ToString(r["size"]), size))
                    existing += Convert.ToInt32(r["quantity"]);

            if (existing + qty > stock)
            {
                int canAdd = Math.Max(0, stock - existing);
                string message = canAdd == 0
                    ? $"All {stock} in stock are already in the cart."
                    : $"Only {stock} in stock ({existing} already in the cart). You can add up to {canAdd} more, but you asked for {qty}.";
                MessageBox.Show(message, "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            DataRow existingRow = _cart.Rows.Cast<DataRow>().FirstOrDefault(r =>
                Convert.ToInt32(r["product_id"]) == productId &&
                DatabaseHelper.IsSameSize(Convert.ToString(r["size"]), size));
            if (existingRow != null)
            {
                int newQty = Convert.ToInt32(existingRow["quantity"]) + qty;
                existingRow["quantity"] = newQty;
                existingRow["line_total"] = price * newQty;
            }
            else
            {
                _cart.Rows.Add(productId, name, size, qty, price, price * qty);
            }

            txtCartQty.Value = txtCartQty.Minimum;   // back to 1 so the next add is not repeated by accident
            UpdateTotals();
            return true;
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (_selectedProductCard != null)
            {
                AddProductToCart(_selectedProductCard.ProductId, _selectedProductCard.ProductDisplayName, _selectedProductCard.ProductSize, _selectedProductCard.UnitPrice, _selectedProductCard.StockQuantity, 1);
                return;
            }

            if (dgvProducts.Visible && dgvProducts.CurrentRow != null)
            {
                int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["id"].Value);
                string name = dgvProducts.CurrentRow.Cells["name"].Value?.ToString() ?? "";
                string size = dgvProducts.CurrentRow.Cells["size"].Value?.ToString() ?? "One Size";
                decimal price = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["selling_price"].Value);
                int stock = Convert.ToInt32(dgvProducts.CurrentRow.Cells["stock"].Value);
                AddProductToCart(productId, name, size, price, stock, 1);
                return;
            }

            MessageBox.Show("Select a product first to add it to the cart.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateTotals()
        {
            decimal subtotal = 0m;
            foreach (DataRow r in _cart.Rows)
                subtotal += Convert.ToDecimal(r["line_total"]);

            decimal discountPercent = GetDiscountPercent();
            decimal discount = subtotal * (discountPercent / 100m);
            decimal total = Math.Max(0m, subtotal - discount);

            lblSubtotalValue.Text = $"₱ {subtotal:N2}";
            lblDiscountValue.Text = $"₱ {discount:N2}";
            lblTotalValue.Text = $"₱ {total:N2}";
            SyncExactAmount();
            UpdateChangeDisplay();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn()) return;

            if (dgvCart.CurrentRow != null)
            {
                _cart.Rows.RemoveAt(dgvCart.CurrentRow.Index);
                UpdateTotals();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn()) return;

            _cart.Clear();
            UpdateTotals();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn()) return;

            if (_cart.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal paid = Math.Max(0m, txtPaid.Value);
            if (paid <= 0m)
            {
                MessageBox.Show("Enter a valid amount paid.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = ParseMoney(lblTotalValue.Text);
            if (paid < total)
            {
                MessageBox.Show("Amount paid is less than the total.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = ParseMoney(lblSubtotalValue.Text);
            decimal discountAmt = ParseMoney(lblDiscountValue.Text);
            decimal taxAmt = 0m;

            string paymentMethod = (cmbPayment.SelectedItem?.ToString() ?? "cash").Trim();
            bool isCashPayment = paymentMethod.Equals("cash", StringComparison.OrdinalIgnoreCase);
            bool hasNoChange = paymentMethod.Equals("E-wallet", StringComparison.OrdinalIgnoreCase)
                || paymentMethod.Equals("e-wallet", StringComparison.OrdinalIgnoreCase)
                || paymentMethod.Equals("Other", StringComparison.OrdinalIgnoreCase)
                || paymentMethod.Equals("other", StringComparison.OrdinalIgnoreCase);
            decimal change = hasNoChange ? 0m : paid - total;

            if (isCashPayment)
            {
                decimal cashOnHand = DatabaseHelper.GetCashOnHand();
                if (change > cashOnHand)
                {
                    MessageBox.Show(
                        $"Insufficient cash on hand!\n\n" +
                        $"Change needed: ₱ {change:N2}\n" +
                        $"Cash available: ₱ {cashOnHand:N2}\n" +
                        $"Shortage: ₱ {change - cashOnHand:N2}\n\n" +
                        $"Please add more cash before completing this transaction.",
                        "Insufficient Cash",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    bool committed = false;
                    try
                    {
                        DateTime saleTime = DateTime.Now;
                        string invoiceNo = "INV-" + saleTime.ToString("yyyyMMddHHmmss");

                        using (var cmd = new MySqlCommand(
                            @"INSERT INTO sales (invoice_no, customer_name, subtotal, tax_amount, discount_amount,
                        total_amount, amount_paid, change_amount, payment_method, created_by)
                      VALUES (@inv, @cust, @sub, @tax, @disc, @total, @paid, @change, @pay, @user)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@inv", invoiceNo);
                            cmd.Parameters.AddWithValue("@cust", "Walk-in");
                            cmd.Parameters.AddWithValue("@sub", subtotal);
                            cmd.Parameters.AddWithValue("@tax", taxAmt);
                            cmd.Parameters.AddWithValue("@disc", discountAmt);
                            cmd.Parameters.AddWithValue("@total", total);
                            cmd.Parameters.AddWithValue("@paid", paid);
                            cmd.Parameters.AddWithValue("@change", change);
                            cmd.Parameters.AddWithValue("@pay", paymentMethod);
                            cmd.Parameters.AddWithValue("@user", _userId);
                            cmd.ExecuteNonQuery();
                        }

                        int saleId = 0;
                        using (var idCmd = new MySqlCommand("SELECT LAST_INSERT_ID()", conn, tx))
                        {
                            saleId = Convert.ToInt32(idCmd.ExecuteScalar());
                        }

                        foreach (DataRow r in _cart.Rows)
                        {
                            using (var item = new MySqlCommand(
                                @"INSERT INTO sale_items (sale_id, product_id, product_name, size, quantity, unit_price, line_total)
                          VALUES (@sale, @prod, @name, @size, @qty, @price, @line)", conn, tx))
                            {
                                item.Parameters.AddWithValue("@sale", saleId);
                                item.Parameters.AddWithValue("@prod", r["product_id"]);
                                item.Parameters.AddWithValue("@name", r["name"]);
                                item.Parameters.AddWithValue("@size", r["size"] ?? "One Size");
                                item.Parameters.AddWithValue("@qty", r["quantity"]);
                                item.Parameters.AddWithValue("@price", r["unit_price"]);
                                item.Parameters.AddWithValue("@line", r["line_total"]);
                                item.ExecuteNonQuery();
                            }

                            string productSize = r["size"] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(r["size"]))
                                ? "One Size"
                                : Convert.ToString(r["size"]);

                            using (var mov = new MySqlCommand(
                                @"INSERT INTO stock_movements (product_id, size, movement_type, quantity, reference_no, created_by)
                          VALUES (@prod, @size, 'out', @qty, @ref, @user)", conn, tx))
                            {
                                mov.Parameters.AddWithValue("@prod", r["product_id"]);
                                mov.Parameters.AddWithValue("@size", productSize);
                                mov.Parameters.AddWithValue("@qty", r["quantity"]);
                                mov.Parameters.AddWithValue("@ref", invoiceNo);
                                mov.Parameters.AddWithValue("@user", _userId);
                                mov.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        committed = true;

                        // Snapshot the receipt NOW (the cart and discount are cleared below).
                        ReceiptData receipt = BuildReceipt(invoiceNo, saleTime, paymentMethod,
                            subtotal, discountAmt, total, paid, change);

                        // Cash drawer: + cash received, - change given. Every movement is written to the
                        // Cash on Hand log together with this sale's amount and the running sales of the day.
                        DatabaseHelper.RecordSaleCashMovement(_userId, invoiceNo, total, paid, change, paymentMethod, isCashPayment);
                        LoadCashOnHand();

                        DatabaseHelper.LogUserActivity(_userId, "Completed POS Sale", $"Processed sale invoice {invoiceNo} for total ₱ {total:N2}.");

                        _cart.Clear();
                        if (chkExactAmount != null) chkExactAmount.Checked = false;
                        txtPaid.Value = 0m;
                        txtDiscount.Value = 0m;
                        UpdateTotals();
                        LoadProducts();

                        // Receipt pop-up (print / save as PDF or image)
                        ShowReceipt(receipt, change);
                    }
                    catch (Exception ex)
                    {
                        if (!committed)
                        {
                            try { tx.Rollback(); } catch { }
                            MessageBox.Show("Checkout failed: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            // The sale itself is already saved - only a step after it failed.
                            MessageBox.Show("The sale was saved, but a step after it failed:\n\n" + ex.Message, "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }

        // ---- Receipt (80 mm thermal) ----
        private ReceiptData BuildReceipt(string invoiceNo, DateTime saleTime, string paymentMethod,
            decimal subtotal, decimal discountAmt, decimal total, decimal paid, decimal change)
        {
            var receipt = new ReceiptData
            {
                InvoiceNo = invoiceNo,
                Date = saleTime,
                Cashier = GetCashierName(),
                Customer = "Walk-in",
                PaymentMethod = paymentMethod,
                Subtotal = subtotal,
                DiscountPercent = GetDiscountPercent(),
                DiscountAmount = discountAmt,
                Total = total,
                AmountPaid = paid,
                Change = change
            };

            foreach (DataRow r in _cart.Rows)
            {
                receipt.Items.Add(new ReceiptItem
                {
                    Name = Convert.ToString(r["name"]),
                    Size = r["size"] == DBNull.Value ? null : Convert.ToString(r["size"]),
                    Quantity = Convert.ToInt32(r["quantity"]),
                    UnitPrice = Convert.ToDecimal(r["unit_price"]),
                    LineTotal = Convert.ToDecimal(r["line_total"])
                });
            }

            return receipt;
        }

        private string GetCashierName()
        {
            try
            {
                object name = DatabaseHelper.ExecuteScalar(
                    "SELECT full_name FROM users WHERE id=@id",
                    new[] { DatabaseHelper.CreateParam("@id", _userId) });
                string text = (name == null || name == DBNull.Value) ? null : name.ToString();
                return string.IsNullOrWhiteSpace(text) ? "Cashier" : text.Trim();
            }
            catch
            {
                return "Cashier";
            }
        }

        private void ShowReceipt(ReceiptData receipt, decimal change)
        {
            try
            {
                string banner = "Sale completed!";
                if (change > 0m)
                    banner += "   Change: \u20B1 " + change.ToString("N2");

                try
                {
                    ReceiptRenderer.SaveReceiptFile(receipt);
                }
                catch
                {
                    // Keep the sale workflow stable even if the receipt file could not be persisted.
                }

                using (var form = new ReceiptForm(receipt, banner))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("The sale was saved, but the receipt could not be shown:\n\n" + ex.Message,
                    "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private decimal ParseMoney(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0m;
            }

            string cleaned = text.Trim();
            cleaned = cleaned.Replace("₱", "")
                             .Replace("PHP", "")
                             .Replace("Php", "")
                             .Replace("Peso", "")
                             .Replace("peso", "")
                             .Replace(",", "")
                             .Replace(" ", "");

            if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
            {
                return result;
            }

            return 0m;
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadProducts(txtSearch.Text);

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) LoadProducts(txtSearch.Text);
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            ClampNumericValue(txtDiscount, 0m, 100m);
            UpdateTotals();
        }

        private void txtPaid_ValueChanged(object sender, EventArgs e)
        {
            ClampNumericValue(txtPaid, 0m, 1000000m);
            UpdateChangeDisplay();
        }

        private void txtAddCash_ValueChanged(object sender, EventArgs e)
        {
            ClampNumericValue(txtAddCash, 0m, 1000000m);
        }

        // ---- Change display + "Exact amount" checkbox ----
        private CheckBox chkExactAmount;
        private Label lblChangeLabel;
        private Label lblChangeValue;

        private void SetupChangeAndExactControls()
        {
            const int shift = 40;

            // Make room: push everything below "Amount Paid" (Checkout, Cash on Hand...) down
            int anchor = txtPaid.Bottom;
            foreach (Control c in pnlRight.Controls)
                if (c.Top >= anchor) c.Top += shift;

            chkExactAmount = new CheckBox
            {
                Text = "Exact amount",
                AutoSize = true,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.Transparent
            };
            chkExactAmount.Location = new Point(txtPaid.Right - 110, lblPaid.Top - 2);
            chkExactAmount.CheckedChanged += chkExactAmount_CheckedChanged;

            lblChangeLabel = new Label
            {
                Text = "Change:",
                AutoSize = false,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(txtPaid.Left, txtPaid.Bottom + 8),
                Size = new Size(170, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblChangeValue = new Label
            {
                Text = "₱ 0.00",
                AutoSize = false,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 150, 136),
                Location = new Point(txtPaid.Right - 200, txtPaid.Bottom + 6),
                Size = new Size(200, 32),
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlRight.Controls.Add(chkExactAmount);
            pnlRight.Controls.Add(lblChangeLabel);
            pnlRight.Controls.Add(lblChangeValue);
            chkExactAmount.BringToFront();

            cmbPayment.SelectedIndexChanged += (s, e) => UpdateChangeDisplay();
            if (cmbPayment.SelectedIndex < 0) cmbPayment.SelectedIndex = 0;   // default: Cash (your box starts blank)
        }

        private void chkExactAmount_CheckedChanged(object sender, EventArgs e)
        {
            txtPaid.Enabled = !chkExactAmount.Checked;   // locked while "exact" is ticked
            if (chkExactAmount.Checked) SyncExactAmount();
            else txtPaid.Value = 0m;                     // unticked: cashier types the amount again
            UpdateChangeDisplay();
        }

        // When ticked, Amount Paid always equals the total (follows cart/discount changes)
        private void SyncExactAmount()
        {
            if (chkExactAmount == null || !chkExactAmount.Checked) return;
            decimal total = ParseMoney(lblTotalValue.Text);
            txtPaid.Value = Math.Min(total, txtPaid.Maximum);
        }

        private void UpdateChangeDisplay()
        {
            if (lblChangeValue == null) return;

            decimal total = ParseMoney(lblTotalValue.Text);
            decimal paid = txtPaid.Value;
            string method = (cmbPayment.SelectedItem?.ToString() ?? "cash").Trim();
            bool isCash = method.Equals("cash", StringComparison.OrdinalIgnoreCase);

            if (paid > 0m && paid < total)            // not enough yet
            {
                lblChangeLabel.Text = "Balance due:";
                lblChangeValue.Text = $"₱ {total - paid:N2}";
                lblChangeValue.ForeColor = Color.Red;
                return;
            }

            lblChangeLabel.Text = "Change:";
            lblChangeValue.ForeColor = Color.FromArgb(0, 150, 136);
            lblChangeValue.Text = $"₱ {(isCash ? Math.Max(0m, paid - total) : 0m):N2}";
        }

        private void btnRemove_Click(object sender, EventArgs e) => btnRemoveItem_Click(sender, e);

        private void TxtNumericInteger_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits and control characters (backspace, delete, etc.)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtNumericDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, decimal point (.), and control characters
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            // Prevent multiple decimal points
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void dgvCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCart == null || dgvCart.ReadOnly)
                return;

            // Handle quantity updates in the cart
            if (e.ColumnIndex == _cart.Columns["quantity"].Ordinal)
            {
                try
                {
                    DataGridViewCell cell = dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cell.Value == null)
                    {
                        cell.Value = 1;
                    }

                    if (!int.TryParse(cell.Value.ToString(), out int newQty))
                    {
                        newQty = 1;
                        cell.Value = newQty;
                    }

                    // Prevent negative quantities
                    if (newQty < 1)
                    {
                        newQty = 1;
                        cell.Value = newQty;
                        MessageBox.Show("Quantity cannot be less than 1.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    decimal unitPrice = Convert.ToDecimal(dgvCart.Rows[e.RowIndex].Cells["unit_price"].Value);

                    // Calculate new line total
                    decimal newLineTotal = unitPrice * newQty;
                    dgvCart.Rows[e.RowIndex].Cells["line_total"].Value = newLineTotal;

                    // Update the quantity in DataTable
                    _cart.Rows[e.RowIndex]["quantity"] = newQty;
                    _cart.Rows[e.RowIndex]["line_total"] = newLineTotal;

                    // Refresh totals
                    UpdateTotals();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating quantity: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---- Time In / Time Out guard: nothing can be done while timed out ----
        // Every account (Admin, Owner and Staff) must be timed in.
        private bool IsClockedIn()
        {
            try { return DatabaseHelper.IsUserClockedIn(_userId); }
            catch { return false; }
        }

        private void ShowClockInRequired()
        {
            MessageBox.Show(
                "You are currently timed out.\n\nPlease Time In first before using the POS (checkout, cart, cash on hand).",
                "Time In Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Checked fresh from the database every time, so a Time Out done elsewhere is honored immediately.
        private bool EnsureClockedIn()
        {
            if (IsClockedIn())
                return true;

            ShowClockInRequired();
            return false;
        }

        private void btnAddCash_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn()) return;
            PromptCashDenominationEntry();
        }

        // ---- Cash on Hand: "Log" button (the unused amount box under Cash on Hand is removed) ----
        private void SetupCashEditButton()
        {
            // Hide the unused amount box and pull the buttons up into its space
            int gap = btnAddCash.Top - txtAddCash.Top;
            txtAddCash.Visible = false;
            if (gap > 0) btnAddCash.Top -= gap;

            var btnCashLog = new Button
            {
                Text = "Log",
                Size = new Size(54, btnAddCash.Height),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCashLog.FlatAppearance.BorderSize = 0;
            btnCashLog.Location = new Point(btnAddCash.Left - btnCashLog.Width - 6, btnAddCash.Top);
            btnCashLog.Click += (s, ev) => ShowCashLog();
            pnlRight.Controls.Add(btnCashLog);
            btnCashLog.BringToFront();

            var btnCashReset = new Button
            {
                Text = "Reset",
                Size = new Size(60, btnAddCash.Height),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 40, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCashReset.FlatAppearance.BorderSize = 0;
            btnCashReset.Location = new Point(btnCashLog.Left - btnCashReset.Width - 6, btnAddCash.Top);
            btnCashReset.Click += (s, ev) => ResetCashOnHand();
            pnlRight.Controls.Add(btnCashReset);
            btnCashReset.BringToFront();
        }

        private void ResetCashOnHand()
        {
            if (!EnsureClockedIn()) return;

            decimal before = DatabaseHelper.GetCashOnHand();
            if (before <= 0m)
            {
                MessageBox.Show("Cash on hand is already ₱ 0.00.", "Reset Cash on Hand",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Reset Cash on Hand from ₱ {before:N2} to ₱ 0.00?\n\nThis will be recorded in the Cash on Hand log.",
                "Reset Cash on Hand", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;

            if (DatabaseHelper.ResetCashOnHandWithLog(_userId, "Manual Reset", "Cash on Hand reset to 0 by staff."))
            {
                DatabaseHelper.LogUserActivity(_userId, "Reset Cash on Hand",
                    $"Reset from ₱ {before:N2} to ₱ 0.00.");
                LoadCashOnHand();
                MessageBox.Show("Cash on Hand has been reset to ₱ 0.00.", "Reset Cash on Hand",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Unable to reset cash on hand.", "Reset Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Called after a cash count is saved: writes the trace record (no reason needed)
        private void LogCashCount(decimal before, decimal after)
        {
            if (before == after)
                return;

            string action = before <= 0m ? "Opening Count" : (after > before ? "Cash Added" : "Cash Deducted");
            DatabaseHelper.LogCashOnHandChange(_userId, action, before, after, "Saved from the Cash on Hand count window.");
            DatabaseHelper.LogUserActivity(_userId, "Updated Cash on Hand",
                $"Changed from ₱ {before:N2} to ₱ {after:N2}.");
        }

        private void ShowCashLog()
        {
            CashLogDialog.Show(this);
        }

        // =====================================================================
        //  Modern look (appearance only - no logic is changed)
        // =====================================================================
        private static readonly Color UiPage = Color.FromArgb(244, 246, 248);
        private static readonly Color UiSoft = Color.FromArgb(248, 250, 252);
        private static readonly Color UiLine = Color.FromArgb(226, 232, 240);
        private static readonly Color UiInk = Color.FromArgb(17, 24, 39);
        private static readonly Color UiMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color UiAccent = Color.FromArgb(220, 38, 38);
        private static readonly Color UiGood = Color.FromArgb(22, 163, 74);
        private static readonly Color UiSlate = Color.FromArgb(75, 85, 99);

        private static void UiButton(Button b, Color back, float size)
        {
            if (b == null) return;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.UseVisualStyleBackColor = false;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", size, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(back.R * 85 / 100, back.G * 85 / 100, back.B * 85 / 100);
        }

        private static void UiLabel(Label l, float size, bool bold, Color fore, ContentAlignment align, Color back)
        {
            if (l == null) return;
            l.AutoSize = false;
            l.UseMnemonic = false;
            l.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            l.ForeColor = fore;
            l.TextAlign = align;
            l.BackColor = back;
        }

        private static void UiGrid(DataGridView g, int rowHeight)
        {
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = UiLine;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowHeadersVisible = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.RowTemplate.Height = rowHeight;
            g.Font = new Font("Segoe UI", 9.5F);

            var h = g.ColumnHeadersDefaultCellStyle;
            h.BackColor = Color.Black;
            h.ForeColor = Color.White;
            h.SelectionBackColor = Color.Black;
            h.SelectionForeColor = Color.White;
            h.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            h.Alignment = DataGridViewContentAlignment.MiddleLeft;
            h.Padding = new Padding(8, 0, 8, 0);

            var c = g.DefaultCellStyle;
            c.BackColor = Color.White;
            c.ForeColor = UiInk;
            c.SelectionBackColor = Color.FromArgb(254, 226, 226);
            c.SelectionForeColor = Color.Black;
            c.Padding = new Padding(8, 0, 8, 0);

            var a = g.AlternatingRowsDefaultCellStyle;
            a.BackColor = Color.FromArgb(249, 250, 251);
            a.ForeColor = UiInk;
            a.SelectionBackColor = Color.FromArgb(254, 226, 226);
            a.SelectionForeColor = Color.Black;
        }

        private static void UiCol(DataGridView g, string name, string header, float weight, string format, bool right, bool readOnly)
        {
            if (!g.Columns.Contains(name)) return;
            var c = g.Columns[name];
            c.HeaderText = header;
            c.FillWeight = weight;
            c.ReadOnly = readOnly;
            if (format != null) c.DefaultCellStyle.Format = format;
            if (right)
            {
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void ApplyModernSalesStyle()
        {
            BackColor = UiPage;

            // ---- Left side ----
            pnlLeft.BackColor = UiPage;
            pnlLeft.Padding = new Padding(16, 16, 8, 16);
            flpProducts.BackColor = UiPage;

            pnlSearch.Height = 52;
            pnlSearch.BackColor = Color.Transparent;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            UiButton(btnSearch, Color.Black, 10F);
            btnSearch.Size = new Size(96, 32);
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Action placeSearch = () =>
            {
                btnSearch.Location = new Point(Math.Max(130, pnlSearch.ClientSize.Width - btnSearch.Width), 8);
                txtSearch.Location = new Point(0, 9);
                txtSearch.Width = Math.Max(100, btnSearch.Left - 10);
            };
            pnlSearch.Resize += (s, e) => placeSearch();
            placeSearch();

            // ---- Cart ----
            pnlCart.BackColor = Color.White;
            pnlCart.Padding = new Padding(12);
            pnlCart.Height = 290;
            pnlCart.Paint += (s, e) =>
            {
                using (var pen = new Pen(UiLine))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlCart.Width - 1, pnlCart.Height - 1);
            };
            pnlCartActions.Height = 46;
            pnlCartActions.BackColor = Color.White;
            txtCartQty.Font = new Font("Segoe UI", 10.5F);
            txtCartQty.Width = 64;
            txtCartQty.Location = new Point(0, 8);
            UiButton(btnAddToCart, Color.Black, 9.5F);
            btnAddToCart.Text = "Add to Cart";
            btnAddToCart.SetBounds(74, 4, 130, 36);
            UiButton(btnRemove, UiSlate, 9.5F);
            btnRemove.Text = "Remove";
            btnRemove.SetBounds(212, 4, 100, 36);
            UiButton(btnClearCart, UiAccent, 9.5F);
            btnClearCart.Text = "Clear Cart";
            btnClearCart.SetBounds(320, 4, 100, 36);

            UiGrid(dgvCart, 32);
            if (dgvCart.Columns.Contains("product_id")) dgvCart.Columns["product_id"].Visible = false;
            UiCol(dgvCart, "name", "Item", 40, null, false, true);
            UiCol(dgvCart, "size", "Size", 14, null, false, true);
            UiCol(dgvCart, "quantity", "Qty", 10, null, true, true);
            UiCol(dgvCart, "unit_price", "Price", 18, "N2", true, true);
            UiCol(dgvCart, "line_total", "Total", 18, "N2", true, true);

            // ---- Right side ----
            var p = pnlRight;
            p.BackColor = Color.White;
            p.Padding = Padding.Empty;
            p.AutoScroll = true;
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(UiLine))
                    e.Graphics.DrawLine(pen, 0, 0, 0, p.Height);
            };

            txtAddCash.Visible = false;
            Button btnLog = p.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Log");
            Button btnReset = p.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Reset");

            var title = new Label { Text = "Checkout" };
            UiLabel(title, 16F, true, UiInk, ContentAlignment.MiddleLeft, Color.Transparent);
            var drawerTitle = new Label { Text = "CASH DRAWER" };
            UiLabel(drawerTitle, 8.5F, true, UiMuted, ContentAlignment.MiddleLeft, Color.Transparent);
            var summary = new Panel { BackColor = UiSoft };
            summary.Paint += (s, e) =>
            {
                using (var pen = new Pen(UiLine))
                    e.Graphics.DrawRectangle(pen, 0, 0, summary.Width - 1, summary.Height - 1);
            };
            p.Controls.Add(title);
            p.Controls.Add(drawerTitle);
            p.Controls.Add(summary);
            summary.SendToBack();

            UiLabel(lblPayment, 9F, true, UiMuted, ContentAlignment.MiddleLeft, Color.Transparent);
            lblPayment.Text = "PAYMENT METHOD";
            UiLabel(lblDiscount, 9F, true, UiMuted, ContentAlignment.MiddleLeft, Color.Transparent);
            lblDiscount.Text = "DISCOUNT (%)";
            UiLabel(lblPaid, 9F, true, UiMuted, ContentAlignment.MiddleLeft, Color.Transparent);
            lblPaid.Text = "AMOUNT PAID";
            UiLabel(lblSubtotal, 10.5F, false, UiMuted, ContentAlignment.MiddleLeft, UiSoft);
            UiLabel(lblDiscountLabel, 10.5F, false, UiMuted, ContentAlignment.MiddleLeft, UiSoft);
            UiLabel(lblSubtotalValue, 10.5F, true, UiInk, ContentAlignment.MiddleRight, UiSoft);
            UiLabel(lblDiscountValue, 10.5F, true, UiGood, ContentAlignment.MiddleRight, UiSoft);
            UiLabel(lblTotal, 12F, true, UiInk, ContentAlignment.MiddleLeft, UiSoft);
            lblTotal.Text = "TOTAL";
            UiLabel(lblTotalValue, 20F, true, UiAccent, ContentAlignment.MiddleRight, UiSoft);
            UiLabel(lblChangeLabel, 12F, true, UiInk, ContentAlignment.MiddleLeft, Color.Transparent);
            lblChangeValue.AutoSize = false;
            lblChangeValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChangeValue.TextAlign = ContentAlignment.MiddleRight;
            lblChangeValue.BackColor = Color.Transparent;
            UiLabel(lblCashOnHand, 10.5F, false, UiMuted, ContentAlignment.MiddleLeft, Color.Transparent);
            UiLabel(lblCashOnHandValue, 13F, true, UiGood, ContentAlignment.MiddleRight, Color.Transparent);

            cmbPayment.Font = new Font("Segoe UI", 10.5F);
            foreach (var num in new[] { txtDiscount, txtPaid })
            {
                num.BorderStyle = BorderStyle.FixedSingle;
                num.TextAlign = HorizontalAlignment.Right;
            }
            txtDiscount.Font = new Font("Segoe UI", 11F);
            txtPaid.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            chkExactAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkExactAmount.BackColor = Color.Transparent;

            UiButton(btnCheckout, UiAccent, 13F);
            btnCheckout.Text = "COMPLETE SALE";
            UiButton(btnAddCash, UiGood, 9.5F);
            btnAddCash.Text = "+ Add Cash";
            UiButton(btnLog, UiSlate, 9.5F);
            UiButton(btnReset, UiAccent, 9.5F);

            // ---- Cash drawer card (replaces the old label + three small buttons) ----
            lblCashOnHand.Visible = false;
            lblCashOnHandValue.Visible = false;
            btnAddCash.Visible = false;
            if (btnLog != null) btnLog.Visible = false;
            if (btnReset != null) btnReset.Visible = false;

            _drawerCard = new CashDrawerCard();
            _drawerCard.AddCashClicked += (s, e) => btnAddCash_Click(s, e);
            _drawerCard.LogClicked += (s, e) => ShowCashLog();
            _drawerCard.ResetClicked += (s, e) => ResetCashOnHand();
            p.Controls.Add(_drawerCard);
            _drawerCard.SetAmount(DatabaseHelper.GetCashOnHand());

            Action layout = () =>
            {
                int x = 28;
                int w = Math.Max(300, p.ClientSize.Width - 56);
                int y = 20;

                title.SetBounds(x, y, w, 34); y += 52;

                lblPayment.SetBounds(x, y, w, 18);
                cmbPayment.Location = new Point(x, y + 22);
                cmbPayment.Width = w; y += 66;

                lblDiscount.SetBounds(x, y, w, 18);
                txtDiscount.Location = new Point(x, y + 22);
                txtDiscount.Width = 140; y += 66;

                int vw = (w / 2) - 16;
                int vx = x + w - 16 - vw;
                summary.SetBounds(x, y, w, 132);
                lblSubtotal.SetBounds(x + 16, y + 14, w / 2 - 16, 24);
                lblSubtotalValue.SetBounds(vx, y + 14, vw, 24);
                lblDiscountLabel.SetBounds(x + 16, y + 44, w / 2 - 16, 24);
                lblDiscountValue.SetBounds(vx, y + 44, vw, 24);
                lblTotal.SetBounds(x + 16, y + 84, w / 2 - 16, 36);
                lblTotalValue.SetBounds(vx - 40, y + 82, vw + 40, 40);
                y += 154;

                lblPaid.SetBounds(x, y, w / 2, 20);
                chkExactAmount.Location = new Point(x + w - chkExactAmount.Width, y - 2);
                txtPaid.Location = new Point(x, y + 24);
                txtPaid.Width = w;
                y += 24 + txtPaid.Height + 14;

                lblChangeLabel.SetBounds(x, y, w / 2, 34);
                lblChangeValue.SetBounds(x + w / 2, y, w / 2, 34);
                y += 50;

                btnCheckout.SetBounds(x, y, w, 56); y += 86;

                drawerTitle.SetBounds(x, y, w, 18); y += 24;
                _drawerCard.SetBounds(x, y, w, 214);
                y += 214 + 28;

                p.AutoScrollMinSize = new Size(0, y);
            };
            p.Resize += (s, e) => layout();
            layout();

            foreach (Control ctl in new Control[]
            {
                title, lblPayment, cmbPayment, lblDiscount, txtDiscount, lblSubtotal, lblSubtotalValue,
                lblDiscountLabel, lblDiscountValue, lblTotal, lblTotalValue, lblPaid, chkExactAmount, txtPaid,
                lblChangeLabel, lblChangeValue, btnCheckout, drawerTitle, lblCashOnHand, lblCashOnHandValue,
                btnReset, btnLog, btnAddCash, _drawerCard
            })
            {
                if (ctl != null) ctl.BringToFront();
            }
        }

        private sealed class CategorySummary
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public int ProductCount { get; set; }
        }

        private sealed class CategorySectionPanel : Panel
        {
            public event EventHandler CategorySelected;

            public CategorySectionPanel(string categoryName, int productCount)
            {
                Width = 220;
                Height = 150;
                Margin = new Padding(5);
                BorderStyle = BorderStyle.FixedSingle;
                BackColor = Color.White;
                Cursor = Cursors.Hand;
                Padding = new Padding(10);

                var header = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(26, 35, 50),
                    Location = new Point(10, 10),
                    Size = new Size(180, 42),
                    Text = categoryName,
                    TextAlign = ContentAlignment.TopLeft
                };

                var countLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(38, 166, 91),
                    Location = new Point(10, 60),
                    Size = new Size(180, 20),
                    Text = productCount == 1 ? "1 item" : $"{productCount} items",
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var statusLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    BackColor = productCount > 0 ? Color.FromArgb(224, 242, 241) : Color.FromArgb(255, 235, 238),
                    ForeColor = productCount > 0 ? Color.FromArgb(0, 150, 136) : Color.FromArgb(198, 40, 40),
                    Location = new Point(10, 89),
                    Size = new Size(96, 22),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = productCount > 0 ? "Available" : "Empty"
                };

                var viewLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(59, 71, 100),
                    Location = new Point(122, 116),
                    Size = new Size(78, 20),
                    Text = "View \u2192",
                    TextAlign = ContentAlignment.MiddleRight
                };

                Controls.Add(header);
                Controls.Add(countLabel);
                Controls.Add(statusLabel);
                Controls.Add(viewLabel);
                WireCardSelection();
            }

            private void WireCardSelection()
            {
                Click += (sender, args) => CategorySelected?.Invoke(this, EventArgs.Empty);
                WireChildrenClick(this);
            }

            private void WireChildrenClick(Control parent)
            {
                foreach (Control child in parent.Controls)
                {
                    child.Click += (sender, args) => CategorySelected?.Invoke(this, EventArgs.Empty);
                    if (child.Controls.Count > 0)
                        WireChildrenClick(child);
                }
            }
        }

        private sealed class ProductCardControl : Panel
        {
            public event EventHandler ProductSelected;
            public event EventHandler AddToCartRequested;

            public int ProductId { get; }
            public string ProductDisplayName { get; }
            public string ProductSize { get; }
            public decimal UnitPrice { get; }
            public int StockQuantity { get; }

            private readonly Label _nameLabel;
            private readonly Label _skuLabel;
            private readonly Label _stockLabel;
            private readonly Label _priceLabel;
            private readonly Label _statusLabel;
            private readonly Label _sizeLabel;
            private readonly Button _addButton;
            private readonly PictureBox _imageBox;

            public ProductCardControl(int productId, string name, string sku, decimal price, int stock, string size, string imagePath)
            {
                stock = DatabaseHelper.NormalizeStockQuantity(stock);

                ProductId = productId;
                ProductDisplayName = name;
                ProductSize = string.IsNullOrWhiteSpace(size) ? "One Size" : size;
                UnitPrice = price;
                StockQuantity = stock;

                Width = 210;
                Height = 180;
                Margin = new Padding(5);
                BackColor = Color.White;
                BorderStyle = BorderStyle.FixedSingle;
                Cursor = Cursors.Hand;

                _imageBox = new PictureBox
                {
                    Size = new Size(54, 54),
                    Location = new Point(142, 10),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(245, 245, 250),
                    Image = LoadCardImage(imagePath)
                };

                _nameLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    Location = new Point(10, 10),
                    Size = new Size(120, 28),
                    Text = name
                };

                _skuLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.Black,
                    Location = new Point(10, 38),
                    Size = new Size(120, 18),
                    Text = sku
                };

                _sizeLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(59, 71, 100),
                    Location = new Point(10, 58),
                    Size = new Size(120, 18),
                    Text = "Size: " + ProductSize
                };

                _priceLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    Location = new Point(10, 80),
                    Size = new Size(180, 22),
                    Text = $"₱ {price:N2}"
                };

                _stockLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.Black,
                    Location = new Point(10, 106),
                    Size = new Size(150, 20),
                    Text = $"Qty: {stock}"
                };

                var thresholds = DatabaseHelper.GetStockThresholdSettings();
                var statusText = DatabaseHelper.GetStockStatusText(stock, thresholds);
                var statusColors = GetStatusColors(statusText);
                var statusBackColor = statusColors.Item1;
                var statusForeColor = statusColors.Item2;

                _statusLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    BackColor = statusBackColor,
                    ForeColor = statusForeColor,
                    Location = new Point(10, 130),
                    Size = new Size(100, 22),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = statusText
                };

                _addButton = new Button
                {
                    FlatStyle = FlatStyle.Flat,
                    BackColor = stock > 0 ? Color.Black : Color.Gray,
                    Enabled = stock > 0,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Location = new Point(120, 126),
                    Size = new Size(76, 28),
                    Text = "Add"
                };
                _addButton.FlatAppearance.BorderSize = 0;
                _addButton.Cursor = Cursors.Hand;

                _addButton.Click += (sender, args) => AddToCartRequested?.Invoke(this, EventArgs.Empty);

                Controls.Add(_imageBox);
                Controls.Add(_nameLabel);
                Controls.Add(_skuLabel);
                Controls.Add(_sizeLabel);
                Controls.Add(_priceLabel);
                Controls.Add(_stockLabel);
                Controls.Add(_statusLabel);
                Controls.Add(_addButton);
                WireCardSelection();
                SetSelected(false);
            }

            private static Image LoadCardImage(string imagePath)
            {
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    try
                    {
                        // Copy into memory so the file is not locked by the picture box.
                        using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        using (var loaded = Image.FromStream(stream))
                        {
                            return new Bitmap(loaded);
                        }
                    }
                    catch
                    {
                        // fall back to the placeholder
                    }
                }

                return CreatePlaceholderImage();
            }

            private static Image CreatePlaceholderImage()
            {
                var image = new Bitmap(52, 52);
                using (var graphics = Graphics.FromImage(image))
                {
                    graphics.Clear(Color.FromArgb(240, 242, 245));
                    using (var pen = new Pen(Color.FromArgb(203, 213, 225)))
                    {
                        graphics.DrawRectangle(pen, 1, 1, image.Width - 3, image.Height - 3);
                    }

                    using (var font = new Font("Segoe UI", 10F, FontStyle.Bold))
                    {
                        graphics.DrawString("IMG", font, Brushes.Gray, 9, 14);
                    }
                }

                return image;
            }

            private static Tuple<Color, Color> GetStatusColors(string status)
            {
                switch (status)
                {
                    case "Out of Stock":
                    case "Critical Stock":
                    case "Low Stock":
                        return Tuple.Create(Color.FromArgb(255, 235, 238), Color.FromArgb(220, 38, 38));
                    case "Good Stock":
                        return Tuple.Create(Color.FromArgb(220, 252, 231), Color.FromArgb(34, 197, 94));
                    default:
                        return Tuple.Create(Color.FromArgb(254, 243, 199), Color.FromArgb(202, 138, 4));
                }
            }

            private void WireCardSelection()
            {
                Click += (sender, args) => ProductSelected?.Invoke(this, EventArgs.Empty);
                WireChildrenClick(this);
            }

            private void WireChildrenClick(Control parent)
            {
                foreach (Control child in parent.Controls)
                {
                    child.Click += (sender, args) => ProductSelected?.Invoke(this, EventArgs.Empty);
                    if (child.Controls.Count > 0)
                        WireChildrenClick(child);
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && _imageBox != null && _imageBox.Image != null)
                {
                    var image = _imageBox.Image;
                    _imageBox.Image = null;
                    image.Dispose();
                }

                base.Dispose(disposing);
            }

            public void SetSelected(bool selected)
            {
                BorderStyle = BorderStyle.FixedSingle;
                BackColor = selected ? Color.FromArgb(254, 242, 242) : Color.White;
            }
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    // =========================================================================
    //  CASH ON HAND - modern UI pieces (drawer card, cash count dialog, log dialog)
    // =========================================================================
    internal static class CashUi
    {
        public static readonly Color Page = Color.FromArgb(244, 246, 248);
        public static readonly Color Line = Color.FromArgb(226, 232, 240);
        public static readonly Color Ink = Color.FromArgb(17, 24, 39);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Good = Color.FromArgb(22, 163, 74);
        public static readonly Color Accent = Color.FromArgb(220, 38, 38);
        public static readonly Color Slate = Color.FromArgb(75, 85, 99);

        public const string Peso = "\u20B1";

        public static Button MakeButton(string text, Color back, Color fore, float size)
        {
            var b = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Font = new Font("Segoe UI", size, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(back.R * 85 / 100, back.G * 85 / 100, back.B * 85 / 100);
            return b;
        }

        public static string Money(decimal v)
        {
            return Peso + " " + v.ToString("N2");
        }

        public static void StyleGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = Line;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;
            g.RowTemplate.Height = 34;
            g.Font = new Font("Segoe UI", 9.5F);

            var h = g.ColumnHeadersDefaultCellStyle;
            h.BackColor = Color.Black;
            h.ForeColor = Color.White;
            h.SelectionBackColor = Color.Black;
            h.SelectionForeColor = Color.White;
            h.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            h.Alignment = DataGridViewContentAlignment.MiddleLeft;
            h.Padding = new Padding(8, 0, 8, 0);
            h.WrapMode = DataGridViewTriState.True;

            var c = g.DefaultCellStyle;
            c.BackColor = Color.White;
            c.ForeColor = Ink;
            c.SelectionBackColor = Color.FromArgb(254, 226, 226);
            c.SelectionForeColor = Color.Black;
            c.Padding = new Padding(8, 0, 8, 0);

            var a = g.AlternatingRowsDefaultCellStyle;
            a.BackColor = Color.FromArgb(249, 250, 251);
            a.ForeColor = Ink;
            a.SelectionBackColor = Color.FromArgb(254, 226, 226);
            a.SelectionForeColor = Color.Black;
        }
    }

    /// <summary>Card shown in the POS checkout panel: big amount, status pill and the three drawer actions.</summary>
    internal sealed class CashDrawerCard : Panel
    {
        public event EventHandler AddCashClicked;
        public event EventHandler LogClicked;
        public event EventHandler ResetClicked;

        private readonly Label _caption;
        private readonly Label _amount;
        private readonly Label _status;
        private readonly Label _updated;
        private readonly Button _btnAdd;
        private readonly Button _btnLog;
        private readonly Button _btnReset;
        private Color _accent = CashUi.Good;

        public CashDrawerCard()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Size = new Size(360, 214);

            _caption = new Label
            {
                AutoSize = false,
                Text = "CASH ON HAND",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = CashUi.Muted,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            _status = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false
            };

            _amount = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = CashUi.Ink,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false,
                Text = CashUi.Money(0m)
            };

            _updated = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = CashUi.Muted,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            _btnAdd = CashUi.MakeButton("+  Add Cash", CashUi.Good, Color.White, 10.5F);
            _btnAdd.Click += (s, e) => { var h = AddCashClicked; if (h != null) h(this, EventArgs.Empty); };

            _btnLog = CashUi.MakeButton("View Log", CashUi.Slate, Color.White, 9.5F);
            _btnLog.Click += (s, e) => { var h = LogClicked; if (h != null) h(this, EventArgs.Empty); };

            _btnReset = CashUi.MakeButton("Reset to 0", Color.White, CashUi.Accent, 9.5F);
            _btnReset.FlatAppearance.BorderSize = 1;
            _btnReset.FlatAppearance.BorderColor = CashUi.Accent;
            _btnReset.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            _btnReset.Click += (s, e) => { var h = ResetClicked; if (h != null) h(this, EventArgs.Empty); };

            Controls.Add(_caption);
            Controls.Add(_status);
            Controls.Add(_amount);
            Controls.Add(_updated);
            Controls.Add(_btnAdd);
            Controls.Add(_btnLog);
            Controls.Add(_btnReset);

            Resize += (s, e) => DoLayout();
            DoLayout();
            SetAmount(0m);
        }

        private void DoLayout()
        {
            const int pad = 22;
            int w = Math.Max(160, Width - pad * 2);

            _caption.SetBounds(pad, 14, Math.Max(60, w - 100), 20);
            _status.SetBounds(Width - pad - 92, 14, 92, 22);
            _amount.SetBounds(pad, 38, w, 48);
            _updated.SetBounds(pad, 88, w, 18);
            _btnAdd.SetBounds(pad, 118, w, 40);

            int half = (w - 8) / 2;
            _btnLog.SetBounds(pad, 168, half, 34);
            _btnReset.SetBounds(pad + half + 8, 168, w - half - 8, 34);
        }

        public void SetAmount(decimal amount)
        {
            _amount.Text = CashUi.Money(amount);
            _updated.Text = "Updated " + DateTime.Now.ToString("hh:mm:ss tt");

            if (amount <= 0m)
            {
                _accent = CashUi.Accent;
                _status.Text = "EMPTY";
                _status.BackColor = Color.FromArgb(254, 226, 226);
                _status.ForeColor = Color.FromArgb(185, 28, 28);
                _amount.ForeColor = CashUi.Muted;
            }
            else
            {
                _accent = CashUi.Good;
                _status.Text = "READY";
                _status.BackColor = Color.FromArgb(220, 252, 231);
                _status.ForeColor = Color.FromArgb(21, 128, 61);
                _amount.ForeColor = CashUi.Ink;
            }

            _btnReset.Enabled = amount > 0m;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(CashUi.Line))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            using (var brush = new SolidBrush(_accent))
                e.Graphics.FillRectangle(brush, 0, 0, 4, Height);
        }
    }

    /// <summary>Small summary tile (title, value, colored accent bar) used by the cash log.</summary>
    internal sealed class CashStatTile : Panel
    {
        private readonly Label _value;
        private readonly Color _accent;

        public CashStatTile(string title, Color accent)
        {
            _accent = accent;
            DoubleBuffered = true;
            Size = new Size(210, 70);
            Margin = new Padding(0, 0, 12, 0);
            BackColor = Color.White;

            Controls.Add(new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = CashUi.Muted,
                BackColor = Color.Transparent,
                Location = new Point(16, 9),
                Size = new Size(185, 18),
                Text = title.ToUpperInvariant(),
                UseMnemonic = false
            });

            _value = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = CashUi.Ink,
                BackColor = Color.Transparent,
                Location = new Point(14, 28),
                Size = new Size(190, 34),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "0",
                UseMnemonic = false
            };
            Controls.Add(_value);
        }

        public void SetValue(string text)
        {
            _value.Text = text;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(CashUi.Line))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            using (var brush = new SolidBrush(_accent))
                e.Graphics.FillRectangle(brush, 0, 0, 4, Height);
        }
    }

    /// <summary>Bills-and-coins counter. Returns the amount to ADD, or null when cancelled.</summary>
    internal static class CashCountDialog
    {
        private static readonly int[] Denominations = { 1, 5, 10, 20, 50, 100, 200, 500, 1000 };

        public static decimal? Show(IWin32Window owner, decimal currentCash)
        {
            using (var dlg = new Form())
            {
                int height = Math.Min(680, Screen.PrimaryScreen.WorkingArea.Height - 60);

                dlg.Text = currentCash > 0m ? "Add Cash on Hand" : "Cash on Hand Count";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ShowInTaskbar = false;
                dlg.ClientSize = new Size(520, height);
                dlg.BackColor = CashUi.Page;

                // ---- Header ----
                var header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Color.Black };
                header.Controls.Add(new Label
                {
                    AutoSize = false,
                    Location = new Point(22, 12),
                    Size = new Size(470, 30),
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = currentCash > 0m ? "Add Cash to Drawer" : "Opening Cash Count",
                    UseMnemonic = false
                });
                header.Controls.Add(new Label
                {
                    AutoSize = false,
                    Location = new Point(23, 46),
                    Size = new Size(470, 20),
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(170, 170, 185),
                    Text = "Current cash on hand: " + CashUi.Money(currentCash),
                    UseMnemonic = false
                });

                // ---- Running total ----
                var totals = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.White };
                totals.Paint += (s, e) =>
                {
                    using (var pen = new Pen(CashUi.Line))
                        e.Graphics.DrawLine(pen, 0, totals.Height - 1, totals.Width, totals.Height - 1);
                };
                totals.Controls.Add(new Label
                {
                    AutoSize = false,
                    Location = new Point(22, 10),
                    Size = new Size(200, 18),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = CashUi.Muted,
                    Text = "AMOUNT BEING ADDED",
                    UseMnemonic = false
                });
                var totalLabel = new Label
                {
                    AutoSize = false,
                    Location = new Point(20, 28),
                    Size = new Size(476, 38),
                    Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                    ForeColor = CashUi.Good,
                    Text = CashUi.Money(0m),
                    UseMnemonic = false
                };
                var breakdown = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    Location = new Point(22, 68),
                    Size = new Size(476, 18),
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = CashUi.Muted,
                    Text = "No bills or coins entered yet.",
                    UseMnemonic = false
                };
                totals.Controls.Add(totalLabel);
                totals.Controls.Add(breakdown);

                // ---- Footer ----
                var footer = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.White };
                footer.Paint += (s, e) =>
                {
                    using (var pen = new Pen(CashUi.Line))
                        e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
                };

                var btnSave = CashUi.MakeButton("Save Cash", CashUi.Good, Color.White, 10.5F);
                btnSave.SetBounds(520 - 22 - 150, 14, 150, 42);
                btnSave.DialogResult = DialogResult.OK;
                btnSave.Enabled = false;

                var btnCancel = CashUi.MakeButton("Cancel", Color.FromArgb(229, 231, 235), Color.FromArgb(31, 41, 55), 10F);
                btnCancel.SetBounds(btnSave.Left - 8 - 100, 14, 100, 42);
                btnCancel.DialogResult = DialogResult.Cancel;

                var btnClear = CashUi.MakeButton("Clear All", Color.White, CashUi.Slate, 9.5F);
                btnClear.FlatAppearance.BorderSize = 1;
                btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
                btnClear.SetBounds(22, 14, 100, 42);

                footer.Controls.Add(btnSave);
                footer.Controls.Add(btnCancel);
                footer.Controls.Add(btnClear);

                // ---- Denomination rows (scrolls on small screens) ----
                var rows = new Panel { Dock = DockStyle.Fill, BackColor = CashUi.Page, AutoScroll = true };

                var inputs = new Dictionary<int, NumericUpDown>();
                var amountLabels = new Dictionary<int, Label>();

                Action<string, int, int, ContentAlignment> addHeader = (text, x, w, align) =>
                    rows.Controls.Add(new Label
                    {
                        AutoSize = false,
                        Location = new Point(x, 12),
                        Size = new Size(w, 18),
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        ForeColor = CashUi.Muted,
                        TextAlign = align,
                        Text = text,
                        UseMnemonic = false
                    });
                addHeader("DENOMINATION", 22, 140, ContentAlignment.MiddleLeft);
                addHeader("QUANTITY", 186, 110, ContentAlignment.MiddleCenter);
                addHeader("AMOUNT", 320, 160, ContentAlignment.MiddleRight);

                Action recalc = () =>
                {
                    decimal total = 0m;
                    var parts = new List<string>();
                    foreach (int d in Denominations)
                    {
                        int count = (int)inputs[d].Value;
                        decimal line = (decimal)count * d;
                        amountLabels[d].Text = CashUi.Money(line);
                        amountLabels[d].ForeColor = count > 0 ? CashUi.Ink : Color.FromArgb(148, 163, 184);
                        if (count > 0)
                        {
                            total += line;
                            parts.Add(count + " x " + CashUi.Peso + d.ToString("N0"));
                        }
                    }

                    totalLabel.Text = CashUi.Money(total);
                    breakdown.Text = parts.Count > 0 ? string.Join(",  ", parts) : "No bills or coins entered yet.";
                    btnSave.Enabled = total > 0m;
                };

                int y = 38;
                foreach (int d in Denominations)
                {
                    int denomination = d;

                    var rowBack = new Panel
                    {
                        Location = new Point(14, y),
                        Size = new Size(470, 38),
                        BackColor = Color.White
                    };
                    rowBack.Paint += (s, e) =>
                    {
                        using (var pen = new Pen(CashUi.Line))
                            e.Graphics.DrawRectangle(pen, 0, 0, rowBack.Width - 1, rowBack.Height - 1);
                    };
                    rows.Controls.Add(rowBack);

                    rowBack.Controls.Add(new Label
                    {
                        AutoSize = false,
                        Location = new Point(10, 0),
                        Size = new Size(140, 38),
                        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                        ForeColor = CashUi.Ink,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Text = CashUi.Peso + " " + denomination.ToString("N0"),
                        UseMnemonic = false
                    });

                    var input = new NumericUpDown
                    {
                        Minimum = 0,
                        Maximum = 10000,
                        DecimalPlaces = 0,
                        Value = 0,
                        Font = new Font("Segoe UI", 11F),
                        TextAlign = HorizontalAlignment.Center,
                        Location = new Point(172, 5),
                        Width = 110
                    };
                    input.Enter += (s, e) => input.Select(0, input.Text.Length);
                    input.ValueChanged += (s, e) => recalc();
                    rowBack.Controls.Add(input);
                    inputs[denomination] = input;

                    var amountLabel = new Label
                    {
                        AutoSize = false,
                        Location = new Point(296, 0),
                        Size = new Size(164, 38),
                        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleRight,
                        UseMnemonic = false
                    };
                    rowBack.Controls.Add(amountLabel);
                    amountLabels[denomination] = amountLabel;

                    y += 44;
                }
                rows.AutoScrollMinSize = new Size(0, y + 10);

                btnClear.Click += (s, e) =>
                {
                    foreach (var n in inputs.Values) n.Value = 0;
                    recalc();
                };

                recalc();

                // Fill first, then Bottom, then Top (the last one added docks first).
                dlg.Controls.Add(rows);
                dlg.Controls.Add(footer);
                dlg.Controls.Add(totals);
                dlg.Controls.Add(header);
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(owner) != DialogResult.OK)
                    return null;

                decimal result = 0m;
                foreach (int d in Denominations)
                    result += inputs[d].Value * d;

                return result;
            }
        }
    }

    /// <summary>Cash on Hand history with a date-range filter and in / out summary tiles.</summary>
    internal static class CashLogDialog
    {
        private static readonly string[] RangeLabels = { "Today", "Last 7 days", "Last 30 days", "Last 90 days" };
        private static readonly string[] RangeSql =
        {
            "l.created_at >= CURDATE()",
            "l.created_at >= DATE_SUB(NOW(), INTERVAL 7 DAY)",
            "l.created_at >= DATE_SUB(NOW(), INTERVAL 30 DAY)",
            "l.created_at >= DATE_SUB(NOW(), INTERVAL 90 DAY)"
        };

        public static void Show(IWin32Window owner)
        {
            using (var dlg = new Form())
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                dlg.Text = "Cash on Hand Log";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ShowInTaskbar = false;
                dlg.MinimizeBox = false;
                dlg.ClientSize = new Size(Math.Min(1280, wa.Width - 40), Math.Min(640, wa.Height - 60));
                dlg.MinimumSize = new Size(900, 480);
                dlg.BackColor = CashUi.Page;

                // ---- Header ----
                var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.Black };
                header.Controls.Add(new Label
                {
                    AutoSize = true,
                    Location = new Point(22, 16),
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Text = "Cash on Hand Log",
                    UseMnemonic = false
                });

                var right = new FlowLayoutPanel
                {
                    Dock = DockStyle.Right,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    BackColor = Color.Transparent,
                    Padding = new Padding(0, 15, 18, 0)
                };
                var cmbRange = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F),
                    Width = 150,
                    Margin = new Padding(0, 0, 12, 0)
                };
                cmbRange.Items.AddRange(RangeLabels);
                cmbRange.SelectedIndex = 2;

                var btnClose = CashUi.MakeButton("Close", Color.White, Color.Black, 9.5F);
                btnClose.Size = new Size(84, 30);
                btnClose.Margin = new Padding(0);
                btnClose.DialogResult = DialogResult.Cancel;

                right.Controls.Add(cmbRange);
                right.Controls.Add(btnClose);
                header.Controls.Add(right);

                // ---- Summary tiles ----
                var tileIn = new CashStatTile("Cash in", CashUi.Good);
                var tileOut = new CashStatTile("Cash out", CashUi.Accent);
                var tileNet = new CashStatTile("Net movement", Color.Black);
                var tileCount = new CashStatTile("Entries", Color.FromArgb(202, 138, 4));

                var tiles = new FlowLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 92,
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = false,
                    BackColor = Color.Transparent,
                    Padding = new Padding(16, 12, 16, 10)
                };
                tiles.Controls.Add(tileIn);
                tiles.Controls.Add(tileOut);
                tiles.Controls.Add(tileNet);
                tiles.Controls.Add(tileCount);

                // ---- Grid ----
                var grid = new DataGridView { Dock = DockStyle.Fill };
                CashUi.StyleGrid(grid);
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 0, 16, 16), BackColor = CashUi.Page };
                gridHost.Controls.Add(grid);

                grid.CellFormatting += (s, ev) =>
                {
                    if (ev.RowIndex < 0 || ev.ColumnIndex < 0) return;
                    string name = grid.Columns[ev.ColumnIndex].Name;
                    if (name != "Cash +/-" && name != "Sale Amount") return;

                    if (ev.Value is decimal)
                    {
                        decimal amount = (decimal)ev.Value;
                        if (amount > 0m) ev.CellStyle.ForeColor = Color.FromArgb(0, 140, 80);
                        else if (amount < 0m) ev.CellStyle.ForeColor = Color.FromArgb(200, 40, 40);
                        else ev.CellStyle.ForeColor = Color.Gray;
                    }
                };

                Action load = () =>
                {
                    try
                    {
                        DatabaseHelper.EnsureCashLogSchema();
                        int idx = Math.Max(0, Math.Min(RangeSql.Length - 1, cmbRange.SelectedIndex));

                        DataTable data = DatabaseHelper.ExecuteQuery(
                            @"SELECT l.created_at AS 'When',
                                     COALESCE(u.full_name, 'System') AS 'Staff',
                                     l.action AS 'Action',
                                     COALESCE(l.invoice_no, '') AS 'Invoice',
                                     l.amount_before AS 'Before',
                                     l.cash_change AS 'Cash +/-',
                                     l.amount_after AS 'After',
                                     l.sale_amount AS 'Sale Amount',
                                     l.sales_total AS 'Day Sales',
                                     COALESCE(l.note, '') AS 'Note'
                              FROM cash_on_hand_logs l
                              LEFT JOIN users u ON u.id = l.user_id
                              WHERE " + RangeSql[idx] + @"
                              ORDER BY l.created_at DESC, l.id DESC");

                        grid.DataSource = data;

                        if (grid.Columns.Contains("When"))
                        {
                            grid.Columns["When"].DefaultCellStyle.Format = "MMM dd, yyyy  hh:mm tt";
                            grid.Columns["When"].FillWeight = 130;
                        }
                        foreach (string col in new[] { "Before", "After", "Day Sales" })
                        {
                            if (!grid.Columns.Contains(col)) continue;
                            grid.Columns[col].DefaultCellStyle.Format = "N2";
                            grid.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            grid.Columns[col].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                        foreach (string col in new[] { "Cash +/-", "Sale Amount" })
                        {
                            if (!grid.Columns.Contains(col)) continue;
                            grid.Columns[col].DefaultCellStyle.Format = "+#,##0.00;-#,##0.00;0.00";
                            grid.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            grid.Columns[col].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                            grid.Columns[col].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                        if (grid.Columns.Contains("Staff")) grid.Columns["Staff"].FillWeight = 90;
                        if (grid.Columns.Contains("Action")) grid.Columns["Action"].FillWeight = 120;
                        if (grid.Columns.Contains("Invoice")) grid.Columns["Invoice"].FillWeight = 130;
                        if (grid.Columns.Contains("Note")) grid.Columns["Note"].FillWeight = 220;
                        grid.ClearSelection();

                        decimal cashIn = 0m, cashOut = 0m;
                        foreach (DataRow r in data.Rows)
                        {
                            decimal change = r["Cash +/-"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Cash +/-"]);
                            if (change > 0m) cashIn += change;
                            else if (change < 0m) cashOut += -change;
                        }

                        tileIn.SetValue(CashUi.Money(cashIn));
                        tileOut.SetValue(CashUi.Money(cashOut));
                        tileNet.SetValue((cashIn - cashOut >= 0m ? "+" : "-") + " " + CashUi.Money(Math.Abs(cashIn - cashOut)));
                        tileCount.SetValue(data.Rows.Count.ToString("N0"));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Unable to load the cash log:\n\n" + ex.Message, "Cash on Hand Log",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                cmbRange.SelectedIndexChanged += (s, e) => load();

                // Fill first, then Top ones (last added docks first).
                dlg.Controls.Add(gridHost);
                dlg.Controls.Add(tiles);
                dlg.Controls.Add(header);
                dlg.CancelButton = btnClose;

                load();
                dlg.ShowDialog(owner);
            }
        }
    }
}
