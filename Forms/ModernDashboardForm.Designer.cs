namespace L_HApparel.Forms
{
    partial class ModernDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label salesTrendTitle;
        private System.Windows.Forms.FlowLayoutPanel pnlShortcuts;
        private System.Windows.Forms.Panel cardTotalSales;
        private System.Windows.Forms.Label lblTotalSalesValue;
        private System.Windows.Forms.Panel cardSalesToday;
        private System.Windows.Forms.Panel cardSalesMonth;
        private System.Windows.Forms.Panel cardProducts;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Panel cardExpenses;
        private System.Windows.Forms.Label lblTodayValue;
        private System.Windows.Forms.Label lblMonthValue;
        private System.Windows.Forms.Label lblProductsValue;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Label lblExpensesValue;
        private System.Windows.Forms.Label lblAttendanceTitle;
        private System.Windows.Forms.Label lblBestProductTitle;
        private System.Windows.Forms.Label lblBestProductValue;
        private System.Windows.Forms.Label lblLowestProductTitle;
        private System.Windows.Forms.Label lblLowestProductValue;
        private System.Windows.Forms.ComboBox cboSalesPeriod;
        private System.Windows.Forms.DataVisualization.Charting.Chart salesChart;
        private System.Windows.Forms.DataGridView dgvAttendance;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

            this.pnlMain = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(250))))),
                Padding = new System.Windows.Forms.Padding(24),
                AutoScroll = true
            };

            this.lblTitle = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                Location = new System.Drawing.Point(24, 24),
                Text = "Dashboard"
            };

            this.lblSubtitle = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(118)))), ((int)(((byte)(138))))),
                Location = new System.Drawing.Point(24, 68),
                Text = "Quick access to your assigned work"
            };

            this.lblDate = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(118)))), ((int)(((byte)(138))))),
                Location = new System.Drawing.Point(900, 36),
                Text = System.DateTime.Now.ToString("dddd, MMMM d, yyyy")
            };

            this.pnlShortcuts = new System.Windows.Forms.FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink,
                FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight,
                WrapContents = true,
                Location = new System.Drawing.Point(24, 100),
                Padding = new System.Windows.Forms.Padding(0, 6, 0, 0),
                BackColor = System.Drawing.Color.Transparent
            };

            this.cardTotalSales = this.CreateStatCard("Total Sales", "₱ 0.00",
            System.Drawing.Color.FromArgb(22, 163, 74),
            System.Drawing.Color.FromArgb(240, 253, 244));
            this.cardTotalSales.Location = new System.Drawing.Point(270, 170);

            this.cardSalesToday = this.CreateStatCard("Today's Sales", "₱ 0.00", System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))), System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242))))));
            this.cardSalesToday.Location = new System.Drawing.Point(24, 170);

            this.cardSalesMonth = this.CreateStatCard("This Month", "₱ 0.00", System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17))))), System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252))))));
            this.cardSalesMonth.Location = new System.Drawing.Point(270, 170);

            this.cardProducts = this.CreateStatCard("Products", "0", System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))), System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242))))));
            this.cardProducts.Location = new System.Drawing.Point(516, 170);

            this.cardLowStock = this.CreateStatCard("Low Stock", "0", System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17))))), System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252))))));
            this.cardLowStock.Location = new System.Drawing.Point(762, 170);

            this.cardExpenses = this.CreateStatCard("Expenses", "₱ 0.00", System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))), System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242))))));
            this.cardExpenses.Location = new System.Drawing.Point(24, 290);

            this.cboSalesPeriod = new System.Windows.Forms.ComboBox
            {
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(1008, 100),
                Size = new System.Drawing.Size(176, 32),
                BackColor = System.Drawing.Color.White,
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                DataSource = null
            };
            this.cboSalesPeriod.Items.AddRange(new object[] { "This Week", "Last Week", "This Month", "Last Month", "This Year", "Last Year" });
            this.cboSalesPeriod.SelectedIndex = 2;
            this.cboSalesPeriod.SelectedIndexChanged += (sender, args) => this.LoadSalesChart();

            this.salesChart = new System.Windows.Forms.DataVisualization.Charting.Chart
            {
                Location = new System.Drawing.Point(24, 430),
                Size = new System.Drawing.Size(1160, 230),
                BackColor = System.Drawing.Color.White,
                BorderlineColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(224))))),
                BorderlineWidth = 1,
                TabStop = false,
                AntiAliasing = System.Windows.Forms.DataVisualization.Charting.AntiAliasingStyles.All
            };

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea("SalesArea")
            {
                BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252))))),
            };
            chartArea.AxisX.LabelAutoFitStyle = System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.StaggeredLabels;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.LabelStyle.Format = "#,##0";
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            chartArea.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(224)))));
            chartArea.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(224)))));
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            chartArea.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            this.salesChart.ChartAreas.Add(chartArea);

            var previousSeries = new System.Windows.Forms.DataVisualization.Charting.Series("Previous Sales")
            {
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline,
                Color = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128))))),
                BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128))))),
                BorderWidth = 3,
                MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle,
                MarkerSize = 5,
                MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128))))),
                IsValueShownAsLabel = false,
                XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.String,
                YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double,
                ShadowOffset = 1
            };
            previousSeries.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;

            var currentSeries = new System.Windows.Forms.DataVisualization.Charting.Series("Current Sales")
            {
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline,
                Color = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))),
                BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))),
                BorderWidth = 4,
                MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle,
                MarkerSize = 6,
                MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))),
                IsValueShownAsLabel = false,
                XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.String,
                YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Double,
                ShadowOffset = 1
            };

            this.salesChart.Series.Add(previousSeries);
            this.salesChart.Series.Add(currentSeries);

            var chartLegend = new System.Windows.Forms.DataVisualization.Charting.Legend("SalesLegend")
            {
                Enabled = true,
                Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                BackColor = System.Drawing.Color.Transparent,
                BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(214)))), ((int)(((byte)(224))))),
                LegendStyle = System.Windows.Forms.DataVisualization.Charting.LegendStyle.Row
            };
            this.salesChart.Legends.Add(chartLegend);

            this.salesTrendTitle = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                Location = new System.Drawing.Point(24, 390),
                Text = "Sales Trend"
            };

            this.lblBestProductTitle = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                Location = new System.Drawing.Point(24, 680),
                Text = "Best Selling Product"
            };

            this.lblBestProductValue = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38))))),
                Location = new System.Drawing.Point(24, 706),
                Text = "No sales yet"
            };

            this.lblLowestProductTitle = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                Location = new System.Drawing.Point(400, 680),
                Text = "Lowest Selling Product"
            };

            this.lblLowestProductValue = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17))))),
                Location = new System.Drawing.Point(400, 706),
                Text = "No sales yet"
            };

            this.lblAttendanceTitle = new System.Windows.Forms.Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(45)))), ((int)(((byte)(68))))),
                Location = new System.Drawing.Point(24, 760),
                Text = "My Attendance"
            };

            this.dgvAttendance = new System.Windows.Forms.DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = System.Drawing.Color.White,
                BorderStyle = System.Windows.Forms.BorderStyle.None,
                ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing,
                ReadOnly = true,
                RowHeadersVisible = false,
                Location = new System.Drawing.Point(24, 792),
                Size = new System.Drawing.Size(1160, 160),
                SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new System.Drawing.Font("Segoe UI", 10F),
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 34 }
            };

            this.pnlMain.Controls.Add(this.lblTitle);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.lblDate);
            this.pnlMain.Controls.Add(this.pnlShortcuts);
            this.pnlMain.Controls.Add(this.cboSalesPeriod);
            this.pnlMain.Controls.Add(this.cardTotalSales);
            this.pnlMain.Controls.Add(this.cardSalesToday);
            this.pnlMain.Controls.Add(this.cardSalesMonth);
            this.pnlMain.Controls.Add(this.cardProducts);
            this.pnlMain.Controls.Add(this.cardLowStock);
            this.pnlMain.Controls.Add(this.cardExpenses);
            this.pnlMain.Controls.Add(this.salesTrendTitle);
            this.pnlMain.Controls.Add(this.salesChart);
            this.pnlMain.Controls.Add(this.lblBestProductTitle);
            this.pnlMain.Controls.Add(this.lblBestProductValue);
            this.pnlMain.Controls.Add(this.lblLowestProductTitle);
            this.pnlMain.Controls.Add(this.lblLowestProductValue);
            this.pnlMain.Controls.Add(this.lblAttendanceTitle);
            this.pnlMain.Controls.Add(this.dgvAttendance);

            this.Controls.Add(this.pnlMain);
            this.ResumeLayout(false);
        }
    }
}
