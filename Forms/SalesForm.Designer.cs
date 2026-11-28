using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    partial class SalesForm
    {
        private System.Windows.Forms.FlowLayoutPanel flpProducts;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.pnlCart = new System.Windows.Forms.Panel();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.pnlCartActions = new System.Windows.Forms.Panel();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.txtCartQty = new System.Windows.Forms.NumericUpDown();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.btnAddCash = new System.Windows.Forms.Button();
            this.txtAddCash = new System.Windows.Forms.NumericUpDown();
            this.lblCashOnHandValue = new System.Windows.Forms.Label();
            this.lblCashOnHand = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.txtPaid = new System.Windows.Forms.NumericUpDown();
            this.lblPaid = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDiscountLabel = new System.Windows.Forms.Label();
            this.lblDiscountValue = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.cmbPayment = new System.Windows.Forms.ComboBox();
            this.lblPayment = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlCartActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtCartQty)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAddCash)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPaid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDiscount)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlLeft.Controls.Add(this.flpProducts);
            this.pnlLeft.Controls.Add(this.dgvProducts);
            this.pnlLeft.Controls.Add(this.pnlCart);
            this.pnlLeft.Controls.Add(this.pnlSearch);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeft.Size = new System.Drawing.Size(560, 668);
            this.pnlLeft.TabIndex = 1;
            // 
            // flpProducts
            // 
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpProducts.Location = new System.Drawing.Point(10, 50);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Padding = new System.Windows.Forms.Padding(5);
            this.flpProducts.Size = new System.Drawing.Size(540, 368);
            this.flpProducts.TabIndex = 0;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvProducts.Location = new System.Drawing.Point(10, 50);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowTemplate.Height = 28;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(540, 368);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.Visible = false;
            // 
            // pnlCart
            // 
            this.pnlCart.BackColor = System.Drawing.Color.White;
            this.pnlCart.Controls.Add(this.dgvCart);
            this.pnlCart.Controls.Add(this.pnlCartActions);
            this.pnlCart.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCart.Location = new System.Drawing.Point(10, 418);
            this.pnlCart.Name = "pnlCart";
            this.pnlCart.Padding = new System.Windows.Forms.Padding(5);
            this.pnlCart.Size = new System.Drawing.Size(540, 240);
            this.pnlCart.TabIndex = 1;
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvCart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvCart.Location = new System.Drawing.Point(5, 45);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowTemplate.Height = 26;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(530, 190);
            this.dgvCart.TabIndex = 0;
            this.dgvCart.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCart_CellEndEdit);
            // 
            // pnlCartActions
            // 
            this.pnlCartActions.Controls.Add(this.btnClearCart);
            this.pnlCartActions.Controls.Add(this.btnRemove);
            this.pnlCartActions.Controls.Add(this.btnAddToCart);
            this.pnlCartActions.Controls.Add(this.txtCartQty);
            this.pnlCartActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCartActions.Location = new System.Drawing.Point(5, 5);
            this.pnlCartActions.Name = "pnlCartActions";
            this.pnlCartActions.Size = new System.Drawing.Size(530, 40);
            this.pnlCartActions.TabIndex = 1;
            // 
            // btnClearCart
            // 
            this.btnClearCart.BackColor = System.Drawing.Color.Red;
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Location = new System.Drawing.Point(270, 5);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(110, 30);
            this.btnClearCart.TabIndex = 0;
            this.btnClearCart.Text = "✖ Clear Cart";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.Red;
            this.btnRemove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(175, 5);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(90, 30);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "➖ Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.Black;
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(60, 5);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(110, 30);
            this.btnAddToCart.TabIndex = 2;
            this.btnAddToCart.Text = "➕ Add to Cart";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // txtCartQty
            // 
            this.txtCartQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCartQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCartQty.Location = new System.Drawing.Point(5, 8);
            this.txtCartQty.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.txtCartQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtCartQty.Name = "txtCartQty";
            this.txtCartQty.Size = new System.Drawing.Size(50, 23);
            this.txtCartQty.TabIndex = 3;
            this.txtCartQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCartQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // pnlSearch
            // 
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(10, 10);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(540, 40);
            this.pnlSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Black;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(390, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 30);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(5, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(380, 25);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.btnAddCash);
            this.pnlRight.Controls.Add(this.txtAddCash);
            this.pnlRight.Controls.Add(this.lblCashOnHandValue);
            this.pnlRight.Controls.Add(this.lblCashOnHand);
            this.pnlRight.Controls.Add(this.btnCheckout);
            this.pnlRight.Controls.Add(this.txtPaid);
            this.pnlRight.Controls.Add(this.lblPaid);
            this.pnlRight.Controls.Add(this.lblTotalValue);
            this.pnlRight.Controls.Add(this.lblTotal);
            this.pnlRight.Controls.Add(this.lblDiscountLabel);
            this.pnlRight.Controls.Add(this.lblDiscountValue);
            this.pnlRight.Controls.Add(this.lblSubtotalValue);
            this.pnlRight.Controls.Add(this.lblSubtotal);
            this.pnlRight.Controls.Add(this.txtDiscount);
            this.pnlRight.Controls.Add(this.lblDiscount);
            this.pnlRight.Controls.Add(this.cmbPayment);
            this.pnlRight.Controls.Add(this.lblPayment);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(560, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlRight.Size = new System.Drawing.Size(920, 668);
            this.pnlRight.TabIndex = 0;
            this.pnlRight.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRight_Paint);
            // 
            // btnAddCash
            // 
            this.btnAddCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnAddCash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCash.FlatAppearance.BorderSize = 0;
            this.btnAddCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCash.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddCash.ForeColor = System.Drawing.Color.White;
            this.btnAddCash.Location = new System.Drawing.Point(256, 455);
            this.btnAddCash.Name = "btnAddCash";
            this.btnAddCash.Size = new System.Drawing.Size(175, 25);
            this.btnAddCash.TabIndex = 21;
            this.btnAddCash.Text = "Add to Cash on Hand";
            this.btnAddCash.UseVisualStyleBackColor = false;
            this.btnAddCash.Click += new System.EventHandler(this.btnAddCash_Click);
            // 
            // txtAddCash
            // 
            this.txtAddCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddCash.DecimalPlaces = 2;
            this.txtAddCash.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddCash.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.txtAddCash.Location = new System.Drawing.Point(231, 424);
            this.txtAddCash.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtAddCash.Name = "txtAddCash";
            this.txtAddCash.Size = new System.Drawing.Size(200, 25);
            this.txtAddCash.TabIndex = 20;
            this.txtAddCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblCashOnHandValue
            // 
            this.lblCashOnHandValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCashOnHandValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblCashOnHandValue.Location = new System.Drawing.Point(281, 403);
            this.lblCashOnHandValue.Name = "lblCashOnHandValue";
            this.lblCashOnHandValue.Size = new System.Drawing.Size(150, 18);
            this.lblCashOnHandValue.TabIndex = 19;
            this.lblCashOnHandValue.Text = "₱ 0.00";
            this.lblCashOnHandValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCashOnHand
            // 
            this.lblCashOnHand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCashOnHand.Location = new System.Drawing.Point(167, 403);
            this.lblCashOnHand.Name = "lblCashOnHand";
            this.lblCashOnHand.Size = new System.Drawing.Size(200, 18);
            this.lblCashOnHand.TabIndex = 18;
            this.lblCashOnHand.Text = "Cash on Hand:";
            // 
            // btnCheckout
            // 
            this.btnCheckout.BackColor = System.Drawing.Color.Red;
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Location = new System.Drawing.Point(20, 350);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(410, 50);
            this.btnCheckout.TabIndex = 0;
            this.btnCheckout.Text = "💳 CHECKOUT";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // txtPaid
            // 
            this.txtPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPaid.DecimalPlaces = 2;
            this.txtPaid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtPaid.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.txtPaid.Location = new System.Drawing.Point(20, 308);
            this.txtPaid.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtPaid.Name = "txtPaid";
            this.txtPaid.Size = new System.Drawing.Size(410, 29);
            this.txtPaid.TabIndex = 1;
            this.txtPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPaid
            // 
            this.lblPaid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPaid.Location = new System.Drawing.Point(20, 287);
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.Size = new System.Drawing.Size(100, 18);
            this.lblPaid.TabIndex = 2;
            this.lblPaid.Text = "Amount Paid";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.Black;
            this.lblTotalValue.Location = new System.Drawing.Point(280, 248);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(150, 32);
            this.lblTotalValue.TabIndex = 3;
            this.lblTotalValue.Text = "₱ 0.00";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.Black;
            this.lblTotal.Location = new System.Drawing.Point(20, 250);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(200, 28);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "TOTAL AMOUNT:";
            this.lblTotal.Click += new System.EventHandler(this.lblTotal_Click);
            // 
            // lblDiscountLabel
            // 
            this.lblDiscountLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountLabel.Location = new System.Drawing.Point(20, 198);
            this.lblDiscountLabel.Name = "lblDiscountLabel";
            this.lblDiscountLabel.Size = new System.Drawing.Size(200, 20);
            this.lblDiscountLabel.TabIndex = 7;
            this.lblDiscountLabel.Text = "Discount:";
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblDiscountValue.Location = new System.Drawing.Point(300, 198);
            this.lblDiscountValue.Name = "lblDiscountValue";
            this.lblDiscountValue.Size = new System.Drawing.Size(130, 20);
            this.lblDiscountValue.TabIndex = 8;
            this.lblDiscountValue.Text = "₱ 0.00";
            this.lblDiscountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtotalValue.Location = new System.Drawing.Point(300, 175);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.Size = new System.Drawing.Size(130, 20);
            this.lblSubtotalValue.TabIndex = 9;
            this.lblSubtotalValue.Text = "₱ 0.00";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtotal.Location = new System.Drawing.Point(20, 175);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(200, 20);
            this.lblSubtotal.TabIndex = 10;
            this.lblSubtotal.Text = "Subtotal:";
            // 
            // txtDiscount
            // 
            this.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiscount.DecimalPlaces = 2;
            this.txtDiscount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiscount.Location = new System.Drawing.Point(20, 139);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(100, 25);
            this.txtDiscount.TabIndex = 11;
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
            // 
            // lblDiscount
            // 
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiscount.Location = new System.Drawing.Point(20, 118);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(200, 18);
            this.lblDiscount.TabIndex = 12;
            this.lblDiscount.Text = "Discount (%)";
            // 
            // cmbPayment
            // 
            this.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPayment.Items.AddRange(new object[] {
            "Cash",
            "E-wallet",
            "Other"});
            this.cmbPayment.Location = new System.Drawing.Point(20, 86);
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Size = new System.Drawing.Size(380, 25);
            this.cmbPayment.TabIndex = 13;
            // 
            // lblPayment
            // 
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPayment.Location = new System.Drawing.Point(20, 65);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(107, 18);
            this.lblPayment.TabIndex = 14;
            this.lblPayment.Text = "Payment Method";
            // 
            // SalesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1480, 668);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.Name = "SalesForm";
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlCartActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtCartQty)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtAddCash)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPaid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDiscount)).EndInit();
            this.ResumeLayout(false);

        }

        private Panel pnlLeft, pnlRight, pnlSearch, pnlCart, pnlCartActions;
        private NumericUpDown txtCartQty, txtDiscount, txtPaid, txtAddCash;
        private TextBox txtSearch;
        private Button btnSearch, btnAddToCart, btnRemove, btnClearCart, btnCheckout, btnAddCash;
        private DataGridView dgvProducts, dgvCart;
        private Label lblPayment, lblDiscount, lblSubtotal, lblSubtotalValue;
        private Label lblDiscountValue, lblTotal, lblTotalValue, lblPaid;
        private ComboBox cmbPayment;
        private Label lblDiscountLabel;
        private Label lblCashOnHand;
        private Label lblCashOnHandValue;
    }
}
