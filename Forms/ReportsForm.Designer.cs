using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.lblReportsSubtitle = new System.Windows.Forms.Label();
            this.flowFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.cmbQuickRange = new System.Windows.Forms.ComboBox();
            this.btnApplyFilters = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabSales = new System.Windows.Forms.TabPage();
            this.tabExpenses = new System.Windows.Forms.TabPage();
            this.tabInventory = new System.Windows.Forms.TabPage();
            this.pnlSalesBar = new System.Windows.Forms.Panel();
            this.lblSalesSummary = new System.Windows.Forms.Label();
            this.dgvSalesReport = new System.Windows.Forms.DataGridView();
            this.pnlExpBar = new System.Windows.Forms.Panel();
            this.lblExpenseSummary = new System.Windows.Forms.Label();
            this.dgvExpensesReport = new System.Windows.Forms.DataGridView();
            this.pnlInvBar = new System.Windows.Forms.Panel();
            this.lblInventorySummary = new System.Windows.Forms.Label();
            this.dgvInventoryReport = new System.Windows.Forms.DataGridView();

            this.pnlTop.SuspendLayout();
            this.flowFilters.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tabSales.SuspendLayout();
            this.tabExpenses.SuspendLayout();
            this.tabInventory.SuspendLayout();
            this.pnlSalesBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).BeginInit();
            this.pnlExpBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpensesReport)).BeginInit();
            this.pnlInvBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryReport)).BeginInit();
            this.SuspendLayout();

            // pnlTop (header with title + filters)
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.flowFilters);
            this.pnlTop.Controls.Add(this.lblReportsSubtitle);
            this.pnlTop.Controls.Add(this.lblReportsTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1150, 84);
            this.pnlTop.TabIndex = 1;

            // lblReportsTitle
            this.lblReportsTitle.AutoSize = true;
            this.lblReportsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReportsTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblReportsTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReportsTitle.Location = new System.Drawing.Point(24, 10);
            this.lblReportsTitle.Name = "lblReportsTitle";
            this.lblReportsTitle.Text = "Reports";
            this.lblReportsTitle.UseMnemonic = false;

            // lblReportsSubtitle
            this.lblReportsSubtitle.AutoSize = true;
            this.lblReportsSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReportsSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReportsSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblReportsSubtitle.Location = new System.Drawing.Point(27, 52);
            this.lblReportsSubtitle.Name = "lblReportsSubtitle";
            this.lblReportsSubtitle.Text = "Review business activity and export data";
            this.lblReportsSubtitle.UseMnemonic = false;

            // flowFilters
            this.flowFilters.AutoSize = true;
            this.flowFilters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowFilters.BackColor = System.Drawing.Color.White;
            this.flowFilters.Controls.Add(this.lblFrom);
            this.flowFilters.Controls.Add(this.dtpFrom);
            this.flowFilters.Controls.Add(this.lblTo);
            this.flowFilters.Controls.Add(this.dtpTo);
            this.flowFilters.Controls.Add(this.cmbQuickRange);
            this.flowFilters.Controls.Add(this.btnApplyFilters);
            this.flowFilters.Controls.Add(this.btnExport);
            this.flowFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowFilters.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowFilters.Name = "flowFilters";
            this.flowFilters.Padding = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.flowFilters.WrapContents = false;

            // lblFrom
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.Color.Transparent;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(0, 34, 6, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "FROM";
            this.lblFrom.UseMnemonic = false;

            // dtpFrom
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 28, 14, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(118, 25);
            this.dtpFrom.ValueChanged += new System.EventHandler(this.dtpRange_ValueChanged);

            // lblTo
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 34, 6, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "TO";
            this.lblTo.UseMnemonic = false;

            // dtpTo
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 28, 14, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(118, 25);
            this.dtpTo.ValueChanged += new System.EventHandler(this.dtpRange_ValueChanged);

            // cmbQuickRange
            this.cmbQuickRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuickRange.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbQuickRange.Items.AddRange(new object[] {
            "Custom",
            "Today",
            "This Week",
            "This Month",
            "Last Month",
            "This Year"});
            this.cmbQuickRange.Margin = new System.Windows.Forms.Padding(0, 28, 14, 0);
            this.cmbQuickRange.Name = "cmbQuickRange";
            this.cmbQuickRange.Size = new System.Drawing.Size(125, 25);
            this.cmbQuickRange.SelectedIndexChanged += new System.EventHandler(this.cmbQuickRange_SelectedIndexChanged);

            // btnApplyFilters
            this.btnApplyFilters.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnApplyFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplyFilters.FlatAppearance.BorderSize = 0;
            this.btnApplyFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilters.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilters.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilters.Margin = new System.Windows.Forms.Padding(0, 25, 8, 0);
            this.btnApplyFilters.Name = "btnApplyFilters";
            this.btnApplyFilters.Size = new System.Drawing.Size(84, 34);
            this.btnApplyFilters.Text = "Apply";
            this.btnApplyFilters.UseVisualStyleBackColor = false;
            this.btnApplyFilters.Click += new System.EventHandler(this.btnApplyFilters_Click);

            // btnExport
            this.btnExport.BackColor = System.Drawing.Color.Black;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 25, 0, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(116, 34);
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Visible = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // pnlBody
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            this.pnlBody.Controls.Add(this.tabReports);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 12, 20, 14);
            this.pnlBody.TabIndex = 0;

            // tabReports
            this.tabReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReports.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabReports.ItemSize = new System.Drawing.Size(122, 38);
            this.tabReports.Multiline = true;
            this.tabReports.Name = "tabReports";
            this.tabReports.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabReports.TabPages.Add(this.tabSales);
            this.tabReports.TabPages.Add(this.tabExpenses);
            this.tabReports.TabPages.Add(this.tabInventory);
            this.tabReports.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabReports_DrawItem);

            // tabSales
            this.tabSales.Name = "tabSales";
            this.tabSales.Text = "Sales";
            this.tabSales.Controls.Add(this.dgvSalesReport);
            this.tabSales.Controls.Add(this.pnlSalesBar);

            this.pnlSalesBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSalesBar.Name = "pnlSalesBar";
            this.pnlSalesBar.Size = new System.Drawing.Size(200, 56);
            this.pnlSalesBar.Controls.Add(this.lblSalesSummary);

            this.lblSalesSummary.AutoSize = true;
            this.lblSalesSummary.Name = "lblSalesSummary";
            this.lblSalesSummary.Text = "No data loaded.";

            this.dgvSalesReport.Name = "dgvSalesReport";
            ConfigureGrid(this.dgvSalesReport);

            // tabExpenses
            this.tabExpenses.Name = "tabExpenses";
            this.tabExpenses.Text = "Expenses";
            this.tabExpenses.Controls.Add(this.dgvExpensesReport);
            this.tabExpenses.Controls.Add(this.pnlExpBar);

            this.pnlExpBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExpBar.Name = "pnlExpBar";
            this.pnlExpBar.Size = new System.Drawing.Size(200, 56);
            this.pnlExpBar.Controls.Add(this.lblExpenseSummary);

            this.lblExpenseSummary.AutoSize = true;
            this.lblExpenseSummary.Name = "lblExpenseSummary";
            this.lblExpenseSummary.Text = "No data loaded.";

            this.dgvExpensesReport.Name = "dgvExpensesReport";
            ConfigureGrid(this.dgvExpensesReport);

            // tabInventory
            this.tabInventory.Name = "tabInventory";
            this.tabInventory.Text = "Inventory";
            this.tabInventory.Controls.Add(this.dgvInventoryReport);
            this.tabInventory.Controls.Add(this.pnlInvBar);

            this.pnlInvBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInvBar.Name = "pnlInvBar";
            this.pnlInvBar.Size = new System.Drawing.Size(200, 56);
            this.pnlInvBar.Controls.Add(this.lblInventorySummary);

            this.lblInventorySummary.AutoSize = true;
            this.lblInventorySummary.Name = "lblInventorySummary";
            this.lblInventorySummary.Text = "No data loaded.";

            this.dgvInventoryReport.Name = "dgvInventoryReport";
            ConfigureGrid(this.dgvInventoryReport);

            // ReportsForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 246, 248);
            this.ClientSize = new System.Drawing.Size(1150, 600);
            this.Name = "ReportsForm";
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTop);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.flowFilters.ResumeLayout(false);
            this.flowFilters.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.tabReports.ResumeLayout(false);
            this.tabSales.ResumeLayout(false);
            this.tabExpenses.ResumeLayout(false);
            this.tabInventory.ResumeLayout(false);
            this.pnlSalesBar.ResumeLayout(false);
            this.pnlSalesBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).EndInit();
            this.pnlExpBar.ResumeLayout(false);
            this.pnlExpBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpensesReport)).EndInit();
            this.pnlInvBar.ResumeLayout(false);
            this.pnlInvBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryReport)).EndInit();
            this.ResumeLayout(false);
        }

        private static void ConfigureGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.BackgroundColor = Color.White;
            dgv.Font = new Font("Segoe UI", 9.5F);
            dgv.Dock = DockStyle.Fill;
        }

        private Panel pnlTop, pnlBody, pnlSalesBar, pnlExpBar, pnlInvBar;
        private FlowLayoutPanel flowFilters;
        private Label lblReportsTitle, lblReportsSubtitle;
        private Label lblFrom, lblTo, lblSalesSummary, lblExpenseSummary, lblInventorySummary;
        private DateTimePicker dtpFrom, dtpTo;
        private ComboBox cmbQuickRange;
        private Button btnApplyFilters, btnExport;
        private TabControl tabReports;
        private TabPage tabSales, tabExpenses, tabInventory;
        private DataGridView dgvSalesReport, dgvExpensesReport, dgvInventoryReport;
    }
}
