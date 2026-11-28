using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    partial class ProductsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._productImagePreview = new System.Windows.Forms.PictureBox();
            this._btnChooseImage = new System.Windows.Forms.Button();
            this._btnRemoveImage = new System.Windows.Forms.Button();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtSelling = new System.Windows.Forms.NumericUpDown();
            this.lblSelling = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.NumericUpDown();
            this.lblCost = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtSku = new System.Windows.Forms.TextBox();
            this.lblSku = new System.Windows.Forms.Label();
            this.btnToggleView = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this._productImagePreview)).BeginInit();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSelling)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCost)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // _productImagePreview
            // 
            this._productImagePreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this._productImagePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._productImagePreview.Location = new System.Drawing.Point(334, 13);
            this._productImagePreview.Name = "_productImagePreview";
            this._productImagePreview.Size = new System.Drawing.Size(190, 110);
            this._productImagePreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._productImagePreview.TabIndex = 0;
            this._productImagePreview.TabStop = false;
            // 
            // _btnChooseImage
            // 
            this._btnChooseImage.BackColor = System.Drawing.Color.Black;
            this._btnChooseImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnChooseImage.FlatAppearance.BorderSize = 0;
            this._btnChooseImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnChooseImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnChooseImage.ForeColor = System.Drawing.Color.White;
            this._btnChooseImage.Location = new System.Drawing.Point(334, 129);
            this._btnChooseImage.Name = "_btnChooseImage";
            this._btnChooseImage.Size = new System.Drawing.Size(190, 30);
            this._btnChooseImage.TabIndex = 1;
            this._btnChooseImage.Text = "Choose Photo";
            this._btnChooseImage.UseVisualStyleBackColor = false;
            // 
            // _btnRemoveImage
            // 
            this._btnRemoveImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this._btnRemoveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRemoveImage.FlatAppearance.BorderSize = 0;
            this._btnRemoveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRemoveImage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnRemoveImage.ForeColor = System.Drawing.Color.White;
            this._btnRemoveImage.Location = new System.Drawing.Point(334, 165);
            this._btnRemoveImage.Name = "_btnRemoveImage";
            this._btnRemoveImage.Size = new System.Drawing.Size(190, 30);
            this._btnRemoveImage.TabIndex = 2;
            this._btnRemoveImage.Text = "Remove";
            this._btnRemoveImage.UseVisualStyleBackColor = false;
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.label5);
            this.pnlForm.Controls.Add(this._productImagePreview);
            this.pnlForm.Controls.Add(this._btnChooseImage);
            this.pnlForm.Controls.Add(this._btnRemoveImage);
            this.pnlForm.Controls.Add(this.label4);
            this.pnlForm.Controls.Add(this.label3);
            this.pnlForm.Controls.Add(this.label2);
            this.pnlForm.Controls.Add(this.label1);
            this.pnlForm.Controls.Add(this.btnDelete);
            this.pnlForm.Controls.Add(this.btnArchive);
            this.pnlForm.Controls.Add(this.btnRestore);
            this.pnlForm.Controls.Add(this.btnClear);
            this.pnlForm.Controls.Add(this.btnAdd);
            this.pnlForm.Controls.Add(this.btnSave);
            this.pnlForm.Controls.Add(this.txtSelling);
            this.pnlForm.Controls.Add(this.lblSelling);
            this.pnlForm.Controls.Add(this.txtCost);
            this.pnlForm.Controls.Add(this.lblCost);
            this.pnlForm.Controls.Add(this.cmbCategory);
            this.pnlForm.Controls.Add(this.lblCategory);
            this.pnlForm.Controls.Add(this.txtName);
            this.pnlForm.Controls.Add(this.lblName);
            this.pnlForm.Controls.Add(this.txtSku);
            this.pnlForm.Controls.Add(this.lblSku);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlForm.Location = new System.Drawing.Point(4, 4);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new System.Windows.Forms.Padding(13);
            this.pnlForm.Size = new System.Drawing.Size(547, 800);
            this.pnlForm.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(75, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 20);
            this.label5.TabIndex = 21;
            this.label5.Text = "*";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(87, 285);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 20);
            this.label4.TabIndex = 20;
            this.label4.Text = "*";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(68, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 20);
            this.label3.TabIndex = 19;
            this.label3.Text = "*";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(65, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 20);
            this.label2.TabIndex = 18;
            this.label2.Text = "*";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(45, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 20);
            this.label1.TabIndex = 17;
            this.label1.Text = "*";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(16, 360);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(206, 30);
            this.btnDelete.TabIndex = 0;
            this.btnDelete.Text = "PERMANENT DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnArchive
            // 
            this.btnArchive.BackColor = System.Drawing.Color.Black;
            this.btnArchive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArchive.FlatAppearance.BorderSize = 0;
            this.btnArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArchive.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnArchive.ForeColor = System.Drawing.Color.White;
            this.btnArchive.Location = new System.Drawing.Point(199, 405);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(86, 30);
            this.btnArchive.TabIndex = 1;
            this.btnArchive.Text = "ARCHIVE";
            this.btnArchive.UseVisualStyleBackColor = false;
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.FlatAppearance.BorderSize = 0;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnRestore.ForeColor = System.Drawing.Color.White;
            this.btnRestore.Location = new System.Drawing.Point(291, 405);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(86, 30);
            this.btnRestore.TabIndex = 2;
            this.btnRestore.Text = "RESTORE";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Visible = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightGray;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnClear.Location = new System.Drawing.Point(251, 359);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(77, 30);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Black;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(16, 405);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "ADD";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Black;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(103, 405);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "SAVE";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtSelling
            // 
            this.txtSelling.DecimalPlaces = 2;
            this.txtSelling.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSelling.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.txtSelling.Location = new System.Drawing.Point(16, 308);
            this.txtSelling.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtSelling.Name = "txtSelling";
            this.txtSelling.Size = new System.Drawing.Size(121, 25);
            this.txtSelling.TabIndex = 7;
            // 
            // lblSelling
            // 
            this.lblSelling.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSelling.Location = new System.Drawing.Point(13, 285);
            this.lblSelling.Name = "lblSelling";
            this.lblSelling.Size = new System.Drawing.Size(86, 20);
            this.lblSelling.TabIndex = 8;
            this.lblSelling.Text = "Selling Price";
            // 
            // txtCost
            // 
            this.txtCost.DecimalPlaces = 2;
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCost.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.txtCost.Location = new System.Drawing.Point(16, 240);
            this.txtCost.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(121, 25);
            this.txtCost.TabIndex = 9;
            // 
            // lblCost
            // 
            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCost.Location = new System.Drawing.Point(16, 217);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(86, 20);
            this.lblCost.TabIndex = 10;
            this.lblCost.Text = "Cost Price";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.Location = new System.Drawing.Point(16, 165);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(249, 25);
            this.cmbCategory.TabIndex = 11;
            // 
            // lblCategory
            // 
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(13, 137);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(68, 20);
            this.lblCategory.TabIndex = 12;
            this.lblCategory.Text = "Category";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(16, 102);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(249, 25);
            this.txtName.TabIndex = 13;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(16, 79);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(53, 20);
            this.lblName.TabIndex = 14;
            this.lblName.Text = "Product Name";
            // 
            // txtSku
            // 
            this.txtSku.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSku.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSku.Location = new System.Drawing.Point(16, 41);
            this.txtSku.Name = "txtSku";
            this.txtSku.ReadOnly = true;
            this.txtSku.ShortcutsEnabled = false;
            this.txtSku.Size = new System.Drawing.Size(249, 25);
            this.txtSku.TabIndex = 15;
            this.txtSku.TabStop = false;
            // 
            // lblSku
            // 
            this.lblSku.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSku.Location = new System.Drawing.Point(13, 18);
            this.lblSku.Name = "lblSku";
            this.lblSku.Size = new System.Drawing.Size(33, 20);
            this.lblSku.TabIndex = 16;
            this.lblSku.Text = "SKU";
            // 
            // btnToggleView
            // 
            this.btnToggleView.BackColor = System.Drawing.Color.Black;
            this.btnToggleView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleView.FlatAppearance.BorderSize = 0;
            this.btnToggleView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleView.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnToggleView.ForeColor = System.Drawing.Color.White;
            this.btnToggleView.Location = new System.Drawing.Point(341, 4);
            this.btnToggleView.Name = "btnToggleView";
            this.btnToggleView.Size = new System.Drawing.Size(103, 26);
            this.btnToggleView.TabIndex = 0;
            this.btnToggleView.Text = "VIEW ARCHIVED";
            this.btnToggleView.UseVisualStyleBackColor = false;
            this.btnToggleView.Click += new System.EventHandler(this.btnToggleView_Click);
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlGrid.Controls.Add(this.flpProducts);
            this.pnlGrid.Controls.Add(this.dgvProducts);
            this.pnlGrid.Controls.Add(this.pnlSearch);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(551, 4);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(9);
            this.pnlGrid.Size = new System.Drawing.Size(562, 800);
            this.pnlGrid.TabIndex = 0;
            // 
            // flpProducts
            // 
            this.flpProducts.AutoScroll = true;
            this.flpProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.flpProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpProducts.Location = new System.Drawing.Point(9, 44);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Padding = new System.Windows.Forms.Padding(5);
            this.flpProducts.Size = new System.Drawing.Size(544, 747);
            this.flpProducts.TabIndex = 0;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvProducts.Location = new System.Drawing.Point(4, 43);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowTemplate.Height = 28;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(729, 347);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.Visible = false;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearch.Controls.Add(this.btnToggleView);
            this.pnlSearch.Controls.Add(this.btnSearch);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Location = new System.Drawing.Point(9, 9);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(4);
            this.pnlSearch.Size = new System.Drawing.Size(544, 35);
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
            this.btnSearch.Location = new System.Drawing.Point(266, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(69, 26);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(4, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(258, 25);
            this.txtSearch.TabIndex = 2;
            // 
            // ProductsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1117, 808);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlForm);
            this.Name = "ProductsForm";
            this.Padding = new System.Windows.Forms.Padding(4);
            ((System.ComponentModel.ISupportInitialize)(this._productImagePreview)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSelling)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCost)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        private Panel pnlForm;
        private Panel pnlGrid;
        private Panel pnlSearch;
        private FlowLayoutPanel flpProducts;
        private Label lblSku, lblName, lblCategory, lblCost, lblSelling;
        private NumericUpDown txtCost, txtSelling;
        private TextBox txtSku, txtName, txtSearch;
        private ComboBox cmbCategory;
        private Button btnAdd, btnSave, btnClear, btnDelete, btnArchive, btnRestore, btnToggleView, btnSearch;
        private DataGridView dgvProducts;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private System.Windows.Forms.PictureBox _productImagePreview;
        private System.Windows.Forms.Button _btnChooseImage;
        private System.Windows.Forms.Button _btnRemoveImage;
        private Label label5;
    }
}