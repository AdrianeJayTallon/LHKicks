using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlForm = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtRef = new System.Windows.Forms.TextBox();
            this.lblRef = new System.Windows.Forms.Label();
            this.rbAdjustment = new System.Windows.Forms.RadioButton();
            this.rbStockOut = new System.Windows.Forms.RadioButton();
            this.rbStockIn = new System.Windows.Forms.RadioButton();
            this.txtQty = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.cmbShoeSize = new System.Windows.Forms.NumericUpDown();
            this.lblShoeSize = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvStock = new System.Windows.Forms.DataGridView();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbShoeSize)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.label3);
            this.pnlForm.Controls.Add(this.label2);
            this.pnlForm.Controls.Add(this.label1);
            this.pnlForm.Controls.Add(this.btnSave);
            this.pnlForm.Controls.Add(this.txtNotes);
            this.pnlForm.Controls.Add(this.lblNotes);
            this.pnlForm.Controls.Add(this.txtRef);
            this.pnlForm.Controls.Add(this.lblRef);
            this.pnlForm.Controls.Add(this.rbAdjustment);
            this.pnlForm.Controls.Add(this.rbStockOut);
            this.pnlForm.Controls.Add(this.rbStockIn);
            this.pnlForm.Controls.Add(this.txtQty);
            this.pnlForm.Controls.Add(this.lblQty);
            this.pnlForm.Controls.Add(this.cmbShoeSize);
            this.pnlForm.Controls.Add(this.lblShoeSize);
            this.pnlForm.Controls.Add(this.cmbProduct);
            this.pnlForm.Controls.Add(this.lblProduct);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlForm.Location = new System.Drawing.Point(0, 0);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new System.Windows.Forms.Padding(15);
            this.pnlForm.Size = new System.Drawing.Size(340, 480);
            this.pnlForm.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(66, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 16;
            this.label3.Text = "*";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(75, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(21, 22);
            this.label2.TabIndex = 15;
            this.label2.Text = "*";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(66, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(16, 23);
            this.label1.TabIndex = 14;
            this.label1.Text = "*";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Red;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(15, 365);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(310, 40);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "RECORD MOVEMENT";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtNotes
            // 
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotes.Location = new System.Drawing.Point(15, 305);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(310, 50);
            this.txtNotes.TabIndex = 1;
            // 
            // lblNotes
            // 
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNotes.Location = new System.Drawing.Point(15, 280);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(100, 23);
            this.lblNotes.TabIndex = 2;
            this.lblNotes.Text = "Notes";
            // 
            // txtRef
            // 
            this.txtRef.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRef.Location = new System.Drawing.Point(15, 245);
            this.txtRef.Name = "txtRef";
            this.txtRef.ReadOnly = true;
            this.txtRef.Size = new System.Drawing.Size(310, 25);
            this.txtRef.TabIndex = 3;
            // 
            // lblRef
            // 
            this.lblRef.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRef.Location = new System.Drawing.Point(15, 220);
            this.lblRef.Name = "lblRef";
            this.lblRef.Size = new System.Drawing.Size(100, 23);
            this.lblRef.TabIndex = 4;
            this.lblRef.Text = "Reference No.";
            // 
            // rbAdjustment
            // 
            this.rbAdjustment.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbAdjustment.Location = new System.Drawing.Point(225, 185);
            this.rbAdjustment.Name = "rbAdjustment";
            this.rbAdjustment.Size = new System.Drawing.Size(104, 24);
            this.rbAdjustment.TabIndex = 5;
            this.rbAdjustment.Text = "Adjustment";
            // 
            // rbStockOut
            // 
            this.rbStockOut.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbStockOut.Location = new System.Drawing.Point(120, 185);
            this.rbStockOut.Name = "rbStockOut";
            this.rbStockOut.Size = new System.Drawing.Size(104, 24);
            this.rbStockOut.TabIndex = 6;
            this.rbStockOut.Text = "Stock OUT";
            // 
            // rbStockIn
            // 
            this.rbStockIn.Checked = true;
            this.rbStockIn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbStockIn.Location = new System.Drawing.Point(15, 185);
            this.rbStockIn.Name = "rbStockIn";
            this.rbStockIn.Size = new System.Drawing.Size(104, 24);
            this.rbStockIn.TabIndex = 7;
            this.rbStockIn.TabStop = true;
            this.rbStockIn.Text = "Stock IN";
            // 
            // txtQty
            // 
            this.txtQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQty.Location = new System.Drawing.Point(15, 150);
            this.txtQty.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.txtQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(100, 25);
            this.txtQty.TabIndex = 8;
            this.txtQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblQty
            // 
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQty.Location = new System.Drawing.Point(15, 125);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(100, 23);
            this.lblQty.TabIndex = 9;
            this.lblQty.Text = "Quantity";
            // 
            // cmbShoeSize
            // 
            this.cmbShoeSize.DecimalPlaces = 1;
            this.cmbShoeSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbShoeSize.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.cmbShoeSize.Location = new System.Drawing.Point(15, 90);
            this.cmbShoeSize.Maximum = new decimal(new int[] {
            155,
            0,
            0,
            65536});
            this.cmbShoeSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.cmbShoeSize.Name = "cmbShoeSize";
            this.cmbShoeSize.Size = new System.Drawing.Size(150, 25);
            this.cmbShoeSize.TabIndex = 10;
            this.cmbShoeSize.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // lblShoeSize
            // 
            this.lblShoeSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblShoeSize.Location = new System.Drawing.Point(15, 65);
            this.lblShoeSize.Name = "lblShoeSize";
            this.lblShoeSize.Size = new System.Drawing.Size(70, 23);
            this.lblShoeSize.TabIndex = 11;
            this.lblShoeSize.Text = "Shoe Size (inches)";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProduct.Location = new System.Drawing.Point(15, 35);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(310, 25);
            this.cmbProduct.TabIndex = 12;
            // 
            // lblProduct
            // 
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduct.Location = new System.Drawing.Point(15, 10);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(53, 23);
            this.lblProduct.TabIndex = 13;
            this.lblProduct.Text = "Product";
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlGrid.Controls.Add(this.flpProducts);
            this.pnlGrid.Controls.Add(this.dgvStock);
            this.pnlGrid.Controls.Add(this.pnlSearch);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(340, 0);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(10);
            this.pnlGrid.Size = new System.Drawing.Size(810, 480);
            this.pnlGrid.TabIndex = 0;
            // 
            // flpProducts
            // 
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpProducts.Location = new System.Drawing.Point(10, 50);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Padding = new System.Windows.Forms.Padding(5);
            this.flpProducts.Size = new System.Drawing.Size(790, 420);
            this.flpProducts.TabIndex = 0;
            // 
            // dgvStock
            // 
            this.dgvStock.AllowUserToAddRows = false;
            this.dgvStock.AllowUserToDeleteRows = false;
            this.dgvStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStock.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvStock.Location = new System.Drawing.Point(10, 50);
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.ReadOnly = true;
            this.dgvStock.RowTemplate.Height = 28;
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStock.Size = new System.Drawing.Size(790, 420);
            this.dgvStock.TabIndex = 0;
            this.dgvStock.Visible = false;
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(10, 10);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(790, 40);
            this.pnlSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Black;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(310, 5);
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
            this.txtSearch.Size = new System.Drawing.Size(300, 25);
            this.txtSearch.TabIndex = 1;
            // 
            // InventoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1150, 480);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlForm);
            this.Name = "InventoryForm";
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbShoeSize)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        private Panel pnlForm, pnlGrid, pnlSearch;
        private FlowLayoutPanel flpProducts;
        private Label lblProduct, lblShoeSize, lblQty, lblRef, lblNotes;
        private ComboBox cmbProduct;
        private NumericUpDown cmbShoeSize, txtQty;
        private TextBox txtRef, txtNotes, txtSearch;
        private RadioButton rbStockIn, rbStockOut, rbAdjustment;
        private Button btnSave, btnSearch;
        private DataGridView dgvStock;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}