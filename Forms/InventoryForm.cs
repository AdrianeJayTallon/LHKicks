using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public enum InventoryFormMode
    {
        AddQuantity,
        UpdateInventory,
        ViewInventory,
        FullAccess
    }

    public partial class InventoryForm : Form
    {
        // ---- Modern palette ----
        private static readonly Color TextStrong = Color.FromArgb(17, 24, 39);
        private static readonly Color TextLabel = Color.FromArgb(55, 65, 81);
        private static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color ChipOnBack = Color.FromArgb(254, 226, 226);
        private static readonly Color ChipOnText = Color.FromArgb(185, 28, 28);
        private static readonly Color GoodColor = Color.FromArgb(22, 163, 74);
        private static readonly Color WarnColor = Color.FromArgb(202, 138, 4);
        private static readonly Color DangerColor = Color.FromArgb(220, 38, 38);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        // How far the lower part of the form moves down while the Return options are showing.
        private const int ReturnShift = 198;

        private const decimal MinShoeSizeInches = 1m;
        private const decimal MaxShoeSizeInches = 15.5m;
        private readonly int _userId;
        private readonly InventoryFormMode _mode;
        private readonly bool _canAdd;
        private readonly bool _canView;
        private readonly bool _canUpdate;

        private Label _lblFormTitle;
        private Label _lblFormHint;
        private Label _lblMovement;
        private Label _lblResultCount;
        private Label _lblAvailable;
        private ComboBox _cmbStatus;
        private FlowLayoutPanel _pnlStats;
        private StatTile _tileItems;
        private StatTile _tileUnits;
        private StatTile _tileLow;
        private StatTile _tileOut;
        private string _selectedVariantKey;
        private bool _updatingFilters;
        private bool _updateMode;
        private FlowLayoutPanel _filterFlow;
        private FlowLayoutPanel _productPanel;

        // ---- Return (formerly Adjustment) controls ----
        private Panel _pnlReturn;
        private Label _lblReturnType;
        private Label _lblReceipt;
        private RadioButton rbReturnIn;
        private RadioButton rbReturnOut;
        private PictureBox _picReceipt;
        private Button _btnChooseReceipt;
        private Button _btnRemoveReceipt;
        private string _receiptSourcePath;
        private bool _returnMode;
        private int _returnShift;
        private readonly OpenFileDialog _receiptDialog = new OpenFileDialog
        {
            Filter = "Image files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All files|*.*",
            Title = "Select a picture of the receipt"
        };

        public InventoryForm(int userId, InventoryFormMode mode = InventoryFormMode.AddQuantity)
            : this(userId, mode, true, true, true)
        {
        }

        public InventoryForm(int userId, InventoryFormMode mode, bool canAdd, bool canView, bool canUpdate)
        {
            _userId = userId;
            _mode = mode;
            _canAdd = canAdd;
            _canView = canView;
            _canUpdate = canUpdate;
            InitializeComponent();
            ApplyModernStyle();
            ArrangeFormLayout();
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            flpProducts.Resize += (s, e) => ResizeInventoryPanels();
            rbStockIn.CheckedChanged += (s, e) => OnMovementTypeChanged();
            rbStockOut.CheckedChanged += (s, e) => OnMovementTypeChanged();
            rbAdjustment.CheckedChanged += (s, e) => OnMovementTypeChanged();
            rbReturnIn.CheckedChanged += (s, e) => UpdateSaveButtonAppearance();
            rbReturnOut.CheckedChanged += (s, e) => UpdateSaveButtonAppearance();
            dgvStock.Visible = false;
            SetupInputValidation();
            CueBanner.Set(txtRef, "Auto-generated reference no.");
            CueBanner.Set(txtNotes, "Enter notes (reason for stock out or return)");
            Disposed += (s, e) => DisposeReceiptPreview();
            Load += InventoryForm_Load;
        }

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

        // =====================================================================
        //  Shared helpers
        // =====================================================================
        private static int ReadStock(DataRow row)
        {
            if (row == null || row["stock"] == DBNull.Value)
                return 0;

            return DatabaseHelper.NormalizeStockQuantity(Convert.ToInt32(row["stock"]));
        }

        private static Tuple<Color, Color> GetStatusColors(string status)
        {
            switch (status)
            {
                case "Out of Stock":
                case "Critical Stock":
                case "Low Stock":
                    return Tuple.Create(Color.FromArgb(254, 226, 226), DangerColor);
                case "Good Stock":
                    return Tuple.Create(Color.FromArgb(220, 252, 231), GoodColor);
                default:
                    return Tuple.Create(Color.FromArgb(254, 243, 199), WarnColor);
            }
        }

        private static bool MatchesStatus(int filter, string status)
        {
            bool isOut = status == "Out of Stock";
            bool isGood = status == "Good Stock";

            switch (filter)
            {
                case 1: return isGood;
                case 2: return !isGood && !isOut;
                case 3: return isOut;
                default: return true;
            }
        }

        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // =====================================================================
        //  Modern look
        // =====================================================================
        private void ApplyModernStyle()
        {
            BackColor = PageColor;

            // ---- Left form panel ----
            pnlForm.BackColor = Color.White;
            pnlForm.AutoScroll = true;
            pnlForm.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                {
                    e.Graphics.DrawLine(pen, pnlForm.ClientSize.Width - 1, 0, pnlForm.ClientSize.Width - 1, pnlForm.ClientSize.Height);
                    e.Graphics.TranslateTransform(pnlForm.AutoScrollPosition.X, pnlForm.AutoScrollPosition.Y);
                    e.Graphics.DrawLine(pen, 20, 208, 360, 208);
                    e.Graphics.DrawLine(pen, 20, 466 + _returnShift, 360, 466 + _returnShift);
                }
            };
            pnlForm.Resize += (s, e) => pnlForm.Invalidate();
            pnlForm.Scroll += (s, e) => pnlForm.Invalidate();

            _lblFormTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = TextStrong,
                BackColor = Color.Transparent,
                Text = "Stock Movement"
            };
            _lblFormHint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = TextMuted,
                BackColor = Color.Transparent,
                Text = "Select an item, then record the movement."
            };
            _lblMovement = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                BackColor = Color.Transparent,
                Text = "Movement Type"
            };
            _lblAvailable = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextMuted,
                BackColor = Color.Transparent,
                Text = "Select an item to see its available stock."
            };
            pnlForm.Controls.Add(_lblFormTitle);
            pnlForm.Controls.Add(_lblFormHint);
            pnlForm.Controls.Add(_lblMovement);
            pnlForm.Controls.Add(_lblAvailable);

            // "Adjustment" is now called "Return".
            rbAdjustment.Text = "Return";
            lblNotes.Text = "Notes (required for Stock OUT and Return)";

            foreach (var label in new[] { lblProduct, lblShoeSize, lblQty, lblRef, lblNotes })
            {
                label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                label.ForeColor = TextLabel;
                label.BackColor = Color.Transparent;
            }

            cmbProduct.Font = new Font("Segoe UI", 10.5F);
            cmbProduct.BackColor = Color.White;
            cmbProduct.ForeColor = TextStrong;

            foreach (var num in new[] { cmbShoeSize, txtQty })
            {
                num.Font = new Font("Segoe UI", 10.5F);
                num.BorderStyle = BorderStyle.FixedSingle;
                num.TextAlign = HorizontalAlignment.Right;
                num.BackColor = Color.White;
                num.ForeColor = TextStrong;
            }

            txtRef.Font = new Font("Segoe UI", 10.5F);
            txtRef.BorderStyle = BorderStyle.FixedSingle;
            txtRef.BackColor = Color.FromArgb(243, 244, 246);
            txtRef.ForeColor = TextStrong;

            txtNotes.Font = new Font("Segoe UI", 10.5F);
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.BackColor = Color.White;
            txtNotes.ForeColor = TextStrong;

            StyleSegment(rbStockIn, GoodColor);
            StyleSegment(rbStockOut, DangerColor);
            StyleSegment(rbAdjustment, Color.Black);

            BuildReturnControls();

            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;

            // ---- Right panel (stats + search + filters + cards) ----
            pnlGrid.BackColor = PageColor;
            pnlGrid.Padding = new Padding(16, 12, 16, 12);

            BuildStatsPanel();

            pnlSearch.BackColor = Color.Transparent;
            pnlSearch.BorderStyle = BorderStyle.None;
            pnlSearch.Padding = Padding.Empty;
            pnlSearch.AutoSize = false;
            pnlSearch.Height = 52;

            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F);
            txtSearch.BackColor = Color.White;
            txtSearch.ForeColor = TextStrong;
            txtSearch.Width = 300;
            txtSearch.Location = new Point(0, 11);
            txtSearch.HandleCreated += (s, e) =>
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 1, "Search by product, SKU or size...");

            btnSearch.BackColor = Color.Black;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.SetBounds(310, 9, 84, 30);

            _cmbStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.White,
                ForeColor = TextStrong,
                Location = new Point(406, 11),
                Width = 150
            };
            _cmbStatus.Items.AddRange(new object[] { "All stock levels", "Good stock", "Low stock", "Out of stock" });
            _cmbStatus.SelectedIndex = 0;
            _cmbStatus.SelectedIndexChanged += (s, e) => RefreshVisibleProducts();
            pnlSearch.Controls.Add(_cmbStatus);

            _lblResultCount = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextMuted,
                BackColor = Color.Transparent,
                Location = new Point(570, 17),
                Text = string.Empty
            };
            pnlSearch.Controls.Add(_lblResultCount);

            flpProducts.BackColor = PageColor;
            flpProducts.Padding = new Padding(2, 6, 2, 6);
            flpProducts.AutoScroll = true;
        }

        private void BuildStatsPanel()
        {
            _tileItems = new StatTile("Items", Color.Black);
            _tileUnits = new StatTile("Units in stock", GoodColor);
            _tileLow = new StatTile("Low stock", WarnColor);
            _tileOut = new StatTile("Out of stock", DangerColor);

            _pnlStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 92,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 2, 0, 10),
                Margin = Padding.Empty
            };
            _pnlStats.Controls.Add(_tileItems);
            _pnlStats.Controls.Add(_tileUnits);
            _pnlStats.Controls.Add(_tileLow);
            _pnlStats.Controls.Add(_tileOut);

            // Added last + sent to back = docked first = sits above the search bar.
            pnlGrid.Controls.Add(_pnlStats);
            _pnlStats.SendToBack();
        }

        private void UpdateStats()
        {
            if (_tileItems == null)
                return;

            var thresholds = DatabaseHelper.GetStockThresholdSettings();
            int items = 0;
            int units = 0;
            int low = 0;
            int outOf = 0;

            if (_inventoryProducts != null)
            {
                foreach (DataRow row in _inventoryProducts.Rows)
                {
                    int stock = ReadStock(row);
                    string status = DatabaseHelper.GetStockStatusText(stock, thresholds);

                    items++;
                    units += stock;

                    if (status == "Out of Stock")
                        outOf++;
                    else if (status != "Good Stock")
                        low++;
                }
            }

            _tileItems.SetValue(items.ToString("N0", CultureInfo.CurrentCulture));
            _tileUnits.SetValue(units.ToString("N0", CultureInfo.CurrentCulture));
            _tileLow.SetValue(low.ToString("N0", CultureInfo.CurrentCulture));
            _tileOut.SetValue(outOf.ToString("N0", CultureInfo.CurrentCulture));
        }

        private static void StyleSegment(RadioButton radio, Color checkedBack)
        {
            radio.Appearance = Appearance.Button;
            radio.FlatStyle = FlatStyle.Flat;
            radio.FlatAppearance.BorderSize = 1;
            radio.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            radio.FlatAppearance.CheckedBackColor = checkedBack;
            radio.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            radio.TextAlign = ContentAlignment.MiddleCenter;
            radio.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            radio.Cursor = Cursors.Hand;
            radio.BackColor = Color.White;
            radio.ForeColor = radio.Checked ? Color.White : TextLabel;
            radio.CheckedChanged += (s, e) => radio.ForeColor = radio.Checked ? Color.White : TextLabel;
        }

        // =====================================================================
        //  Return options (Inventory In / Inventory Out + receipt picture)
        // =====================================================================
        private void BuildReturnControls()
        {
            _pnlReturn = new Panel
            {
                Location = new Point(20, 296),
                Size = new Size(340, 186),
                BackColor = Color.White,
                Visible = false
            };

            _lblReturnType = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                BackColor = Color.Transparent,
                Text = "Return Type",
                Location = new Point(0, 0),
                UseMnemonic = false
            };

            rbReturnIn = new RadioButton
            {
                Text = "Inventory In",
                Location = new Point(0, 24),
                Size = new Size(164, 34),
                Checked = true
            };
            rbReturnOut = new RadioButton
            {
                Text = "Inventory Out",
                Location = new Point(172, 24),
                Size = new Size(168, 34)
            };
            StyleSegment(rbReturnIn, GoodColor);
            StyleSegment(rbReturnOut, DangerColor);

            _lblReceipt = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                BackColor = Color.Transparent,
                Text = "Receipt Photo",
                Location = new Point(0, 70),
                UseMnemonic = false
            };
            Size receiptTextSize = TextRenderer.MeasureText(_lblReceipt.Text, _lblReceipt.Font);
            var receiptStar = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = DangerColor,
                BackColor = Color.Transparent,
                Text = "*",
                Location = new Point(receiptTextSize.Width - 2, 70),
                UseMnemonic = false
            };

            _picReceipt = new PictureBox
            {
                Location = new Point(0, 94),
                Size = new Size(130, 90),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(243, 244, 246),
                Image = CreateReceiptPlaceholder()
            };

            _btnChooseReceipt = new Button
            {
                Text = "Insert Receipt Photo",
                Location = new Point(142, 94),
                Size = new Size(198, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            _btnChooseReceipt.FlatAppearance.BorderSize = 0;
            _btnChooseReceipt.Click += btnChooseReceipt_Click;

            _btnRemoveReceipt = new Button
            {
                Text = "Remove Photo",
                Location = new Point(142, 144),
                Size = new Size(198, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(229, 231, 235),
                ForeColor = Color.FromArgb(31, 41, 55),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            _btnRemoveReceipt.FlatAppearance.BorderSize = 0;
            _btnRemoveReceipt.Click += (s, e) => SetReceiptPreview(null);

            _pnlReturn.Controls.Add(_lblReturnType);
            _pnlReturn.Controls.Add(rbReturnIn);
            _pnlReturn.Controls.Add(rbReturnOut);
            _pnlReturn.Controls.Add(_lblReceipt);
            _pnlReturn.Controls.Add(receiptStar);
            _pnlReturn.Controls.Add(_picReceipt);
            _pnlReturn.Controls.Add(_btnChooseReceipt);
            _pnlReturn.Controls.Add(_btnRemoveReceipt);
            pnlForm.Controls.Add(_pnlReturn);
        }

        private static Image CreateReceiptPlaceholder()
        {
            var image = new Bitmap(130, 90);
            using (var g = Graphics.FromImage(image))
            {
                g.Clear(Color.FromArgb(243, 244, 246));
                using (var pen = new Pen(Color.FromArgb(203, 213, 225)))
                    g.DrawRectangle(pen, 1, 1, image.Width - 3, image.Height - 3);

                using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("NO RECEIPT\nPHOTO", font, Brushes.Gray, new RectangleF(0, 0, image.Width, image.Height), format);
            }
            return image;
        }

        private void DisposeReceiptPreview()
        {
            if (_picReceipt == null)
                return;

            Image old = _picReceipt.Image;
            _picReceipt.Image = null;
            if (old != null)
                old.Dispose();
        }

        // path = null clears the picture and shows the placeholder again.
        private void SetReceiptPreview(string path)
        {
            DisposeReceiptPreview();

            if (!string.IsNullOrWhiteSpace(path))
            {
                Bitmap loaded = ReturnReceiptStore.LoadImage(path);
                if (loaded != null)
                {
                    _picReceipt.Image = loaded;
                    _receiptSourcePath = path;
                    return;
                }
            }

            _receiptSourcePath = null;
            _picReceipt.Image = CreateReceiptPlaceholder();
        }

        private void btnChooseReceipt_Click(object sender, EventArgs e)
        {
            if (_receiptDialog.ShowDialog(this) != DialogResult.OK)
                return;

            string path = _receiptDialog.FileName;
            if (!ReturnReceiptStore.IsSupportedImage(path))
            {
                MessageBox.Show("Please choose a picture file (JPG, PNG, GIF or BMP).", "Receipt Photo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ReturnReceiptStore.LoadImage(path) == null)
            {
                MessageBox.Show("That picture could not be opened. Please choose a different file.", "Receipt Photo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetReceiptPreview(path);
        }

        private void OnMovementTypeChanged()
        {
            bool isReturn = rbAdjustment.Checked;
            if (isReturn != _returnMode)
            {
                _returnMode = isReturn;
                LayoutLowerSection();
            }

            UpdateSaveButtonAppearance();
        }

        // Moves Reference / Notes / Save down while the Return options are visible.
        private void LayoutLowerSection()
        {
            _returnShift = _returnMode ? ReturnShift : 0;
            _pnlReturn.Visible = _returnMode;

            lblNotes.Text = _returnMode
                ? "Notes (required for Return)"
                : "Notes (required for Stock OUT)";

            PlaceLabel(lblRef, 20, 296 + _returnShift);
            txtRef.Location = new Point(20, 318 + _returnShift);
            txtRef.Width = 340;

            PlaceLabel(lblNotes, 20, 358 + _returnShift);
            txtNotes.SetBounds(20, 380 + _returnShift, 340, 72);

            btnSave.SetBounds(20, 482 + _returnShift, 340, 44);

            pnlForm.AutoScrollMinSize = new Size(0, 548 + _returnShift);
            pnlForm.Invalidate();
        }

        private void UpdateSaveButtonAppearance()
        {
            if (rbAdjustment.Checked)
            {
                bool returnIn = rbReturnIn != null && rbReturnIn.Checked;
                btnSave.Text = returnIn ? "RECORD RETURN - INVENTORY IN" : "RECORD RETURN - INVENTORY OUT";
                btnSave.BackColor = returnIn ? GoodColor : DangerColor;
            }
            else if (_updateMode)
            {
                btnSave.Text = "UPDATE INVENTORY";
                btnSave.BackColor = Color.Black;
            }
            else if (rbStockOut.Checked)
            {
                btnSave.Text = "RECORD STOCK OUT";
                btnSave.BackColor = DangerColor;
            }
            else
            {
                btnSave.Text = "RECORD STOCK IN";
                btnSave.BackColor = GoodColor;
            }

            btnSave.ForeColor = Color.White;
        }

        private static void PlaceLabel(Label label, int x, int y)
        {
            Size size = TextRenderer.MeasureText(label.Text, label.Font);
            label.AutoSize = false;
            label.SetBounds(x, y, size.Width + 4, 20);
        }

        private static void SetRequiredMarker(Label redAsterisk, Label fieldLabel)
        {
            redAsterisk.AutoSize = true;
            redAsterisk.Text = "*";
            redAsterisk.BackColor = Color.Transparent;
            redAsterisk.ForeColor = DangerColor;
            redAsterisk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            redAsterisk.Location = new Point(fieldLabel.Right, fieldLabel.Top - 1);
            redAsterisk.BringToFront();
            redAsterisk.Visible = true;
        }

        private void ArrangeFormLayout()
        {
            pnlForm.Width = 400;

            _lblFormTitle.Location = new Point(20, 14);
            _lblFormHint.Location = new Point(22, 46);

            PlaceLabel(lblProduct, 20, 84);
            cmbProduct.Location = new Point(20, 106);
            cmbProduct.Width = 340;
            _lblAvailable.Location = new Point(22, 138);

            lblShoeSize.Text = "Shoe Size (in)";
            PlaceLabel(lblShoeSize, 20, 164);
            cmbShoeSize.Location = new Point(20, 186);
            cmbShoeSize.Width = 170;

            PlaceLabel(lblQty, 206, 164);
            txtQty.Location = new Point(206, 186);
            txtQty.Width = 154;

            _lblMovement.Location = new Point(20, 224);
            rbStockIn.SetBounds(20, 248, 108, 34);
            rbStockOut.SetBounds(132, 248, 108, 34);
            rbAdjustment.Text = "Return";
            rbAdjustment.SetBounds(244, 248, 116, 34);

            _pnlReturn.Location = new Point(20, 296);

            // Reference, Notes and Save are positioned here (they move down in Return mode).
            LayoutLowerSection();

            SetRequiredMarker(label1, lblProduct);
            SetRequiredMarker(label2, lblShoeSize);
            SetRequiredMarker(label3, lblQty);
        }

        private void SetupInputValidation()
        {
            txtQty.Minimum = 1;
            txtQty.Maximum = 100000;
            txtQty.DecimalPlaces = 0;
            txtQty.Value = 1;

            cmbShoeSize.Minimum = MinShoeSizeInches;
            cmbShoeSize.Maximum = MaxShoeSizeInches;
            cmbShoeSize.DecimalPlaces = 1;
            cmbShoeSize.Increment = 0.5m;
            cmbShoeSize.Value = 7m;
        }

        private bool TryGetShoeSize(out decimal shoeSize)
        {
            shoeSize = cmbShoeSize.Value;

            if (shoeSize < MinShoeSizeInches || shoeSize > MaxShoeSizeInches)
                return false;

            return true;
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Inventory"))
                return;

            try { DatabaseHelper.EnsureStockReturnSchema(); }
            catch (Exception ex)
            {
                MessageBox.Show("Could not prepare the return receipt columns:\n\n" + ex.Message, "Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ApplyModeSettings();
            LoadProducts();
            LoadShoeSizes();
            LoadGrid();
            txtRef.Text = DatabaseHelper.GenerateReferenceNo();
        }

        private void ApplyModeSettings()
        {
            bool canAdd = _mode == InventoryFormMode.FullAccess ? _canAdd : _mode == InventoryFormMode.AddQuantity;
            bool canView = _mode == InventoryFormMode.FullAccess ? _canView : _mode == InventoryFormMode.ViewInventory;
            bool canUpdate = _mode == InventoryFormMode.FullAccess ? _canUpdate : _mode == InventoryFormMode.UpdateInventory;

            bool isAddMode = canAdd && !canView && !canUpdate;
            bool isViewMode = canView && !canAdd && !canUpdate;
            bool isUpdateMode = canUpdate && !canAdd && !canView;
            bool canEdit = canAdd || canUpdate;

            _updateMode = isUpdateMode;

            pnlGrid.Visible = canView || canUpdate || !isAddMode;
            btnSave.Visible = canEdit;
            btnSave.Enabled = canEdit;
            UpdateSaveButtonAppearance();

            if (isViewMode)
            {
                _lblFormTitle.Text = "View Inventory";
                _lblFormHint.Text = "View only - editing is disabled.";
            }
            else if (isUpdateMode)
            {
                _lblFormTitle.Text = "Update Inventory";
                _lblFormHint.Text = "Adjust stock levels for an item.";
            }
            else if (isAddMode)
            {
                _lblFormTitle.Text = "Add Quantity";
                _lblFormHint.Text = "Record incoming stock for an item.";
            }

            cmbProduct.Enabled = canEdit;
            cmbShoeSize.Enabled = canEdit;
            txtQty.Enabled = canEdit;
            rbStockIn.Enabled = canEdit;
            rbStockOut.Enabled = canEdit;
            rbAdjustment.Enabled = canEdit;
            _pnlReturn.Enabled = canEdit;
            txtNotes.Enabled = canEdit;
            txtRef.ReadOnly = true;

            if (isViewMode)
            {
                Enabled = true;
                btnSave.Visible = false;
                btnSave.Enabled = false;
                pnlGrid.Visible = true;
                flpProducts.Visible = true;
                flpProducts.Enabled = true;
                dgvStock.Visible = false;
                pnlSearch.Visible = false;
                txtSearch.Enabled = false;
                pnlForm.Enabled = false;
                RenderCategoryOverview();
            }
            else
            {
                flpProducts.Visible = true;
                dgvStock.Visible = false;
                pnlSearch.Visible = canEdit;
                txtSearch.Enabled = canEdit;
            }
        }

        private void LoadShoeSizes()
        {
            try
            {
                cmbShoeSize.Minimum = MinShoeSizeInches;
                cmbShoeSize.Maximum = MaxShoeSizeInches;
                cmbShoeSize.DecimalPlaces = 1;
                cmbShoeSize.Increment = 0.5m;
                cmbShoeSize.Value = 7m;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading shoe sizes: " + ex.Message);
            }
        }

        private DataTable _inventoryProducts;
        private DataTable _inventoryCategories;
        private readonly List<CheckBox> _categoryFilterCheckboxes = new List<CheckBox>();
        private Panel _inventoryFilterPanel;

        private void LoadProducts()
        {
            try
            {
                _inventoryCategories = DatabaseHelper.ExecuteQuery("SELECT id, name AS category_name FROM categories WHERE is_active=1 ORDER BY name");
                _inventoryProducts = DatabaseHelper.ExecuteQuery(@"SELECT p.id, p.sku, p.name, p.category_id, p.image_path,
                    c.name AS category_name,
                    COALESCE(sm.size, 'One Size') AS size,
                    COALESCE(SUM(CASE WHEN sm.movement_type='in' THEN sm.quantity
                                      WHEN sm.movement_type='out' THEN -sm.quantity
                                      WHEN sm.movement_type='adjustment' THEN sm.quantity ELSE 0 END), 0) AS stock,
                    CONCAT(p.id, '|', COALESCE(sm.size, 'One Size')) AS variant_key
                    FROM products p
                    LEFT JOIN categories c ON c.id = p.category_id
                    LEFT JOIN stock_movements sm ON sm.product_id = p.id
                    WHERE p.is_active=1
                    GROUP BY p.id, p.sku, p.name, p.category_id, p.image_path, c.name, COALESCE(sm.size, 'One Size')
                    ORDER BY c.name, p.name, size");

                _inventoryProducts.Columns.Add("display_name", typeof(string));
                foreach (DataRow row in _inventoryProducts.Rows)
                {
                    row["stock"] = ReadStock(row);

                    string sizeValue = row["size"] == DBNull.Value || string.IsNullOrWhiteSpace(row["size"].ToString())
                        ? "One Size"
                        : DatabaseHelper.NormalizeSizeValue(row["size"].ToString());
                    row["display_name"] = $"{row["name"]} ({sizeValue})";
                }

                cmbProduct.SelectedIndexChanged -= cmbProduct_SelectedIndexChanged;
                cmbProduct.DisplayMember = "display_name";
                cmbProduct.ValueMember = "variant_key";
                cmbProduct.DataSource = _inventoryProducts;
                cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
                cmbProduct.SelectedIndex = -1;
                _selectedVariantKey = null;
                UpdateAvailableLabel(null);
                UpdateStats();
                RenderCategoryOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void DisposeAllProductControls()
        {
            var oldControls = flpProducts.Controls.Cast<Control>().ToList();
            flpProducts.Controls.Clear();
            foreach (var control in oldControls)
                control.Dispose();

            _inventoryFilterPanel = null;
            _filterFlow = null;
            _productPanel = null;
            _categoryFilterCheckboxes.Clear();
        }

        private int GetContentWidth()
        {
            int width = flpProducts.ClientSize.Width - flpProducts.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 4;
            return Math.Max(320, width);
        }

        // Height of the "Filter by category" box: header + all chip rows + comfortable bottom space.
        private int GetFilterPanelHeight(int width)
        {
            int flowHeight = _filterFlow.GetPreferredSize(new Size(width - 28, 0)).Height;
            return 40 + flowHeight + 14;
        }

        private void ResizeInventoryPanels()
        {
            int width = GetContentWidth();

            if (_inventoryFilterPanel != null && _filterFlow != null)
            {
                _inventoryFilterPanel.Width = width;
                _filterFlow.MaximumSize = new Size(width - 28, 0);
                _inventoryFilterPanel.Height = GetFilterPanelHeight(width);
            }

            if (_productPanel != null)
                _productPanel.MaximumSize = new Size(width, 0);
        }

        // Chips have a fixed size measured from their text, so the label is never cut off.
        private CheckBox CreateChip(string text, bool bold, object tag)
        {
            var font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular);
            Size textSize = TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            var chip = new CheckBox
            {
                Appearance = Appearance.Button,
                AutoSize = false,
                BackColor = Color.White,
                Checked = true,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = font,
                ForeColor = ChipOnText,
                Margin = new Padding(0, 0, 8, 8),
                Padding = Padding.Empty,
                Size = new Size(textSize.Width + 32, 32),
                Tag = tag,
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
                UseMnemonic = false,
                UseVisualStyleBackColor = false
            };
            chip.FlatAppearance.BorderSize = 1;
            chip.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            chip.FlatAppearance.CheckedBackColor = ChipOnBack;
            chip.CheckedChanged += (s, e) => chip.ForeColor = chip.Checked ? ChipOnText : TextLabel;
            return chip;
        }

        private void RenderCategoryOverview()
        {
            DisposeAllProductControls();

            if ((_inventoryCategories == null || _inventoryCategories.Rows.Count == 0) && (_inventoryProducts == null || _inventoryProducts.Rows.Count == 0))
            {
                if (_lblResultCount != null)
                    _lblResultCount.Text = "0 items";

                flpProducts.Controls.Add(CreateEmptyLabel("No products found"));
                return;
            }

            var categories = GetCategorySummaries();
            int width = GetContentWidth();

            _inventoryFilterPanel = new Panel
            {
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 12),
                Width = width,
                Height = 90
            };
            _inventoryFilterPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, _inventoryFilterPanel.Width - 1, _inventoryFilterPanel.Height - 1);
            };

            var filterHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TextStrong,
                BackColor = Color.Transparent,
                Location = new Point(14, 10),
                Text = "Filter by category",
                UseMnemonic = false
            };

            _filterFlow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Location = new Point(14, 40),
                MaximumSize = new Size(width - 28, 0)
            };

            var allCheckbox = CreateChip("Show All", true, null);
            allCheckbox.CheckedChanged += (sender, args) =>
            {
                if (_updatingFilters || _categoryFilterCheckboxes.Count == 0)
                    return;

                _updatingFilters = true;
                foreach (var checkBox in _categoryFilterCheckboxes.Where(cb => cb != allCheckbox))
                    checkBox.Checked = allCheckbox.Checked;
                _updatingFilters = false;

                RefreshVisibleProducts();
            };

            _filterFlow.Controls.Add(allCheckbox);
            _categoryFilterCheckboxes.Add(allCheckbox);

            foreach (var category in categories.OrderBy(x => x.CategoryName, StringComparer.CurrentCultureIgnoreCase))
            {
                var categoryCheckBox = CreateChip($"{category.CategoryName} ({category.ProductCount})", false, category.CategoryId);
                categoryCheckBox.CheckedChanged += (sender, args) =>
                {
                    if (_updatingFilters)
                        return;

                    _updatingFilters = true;
                    bool allChecked = _categoryFilterCheckboxes.Skip(1).All(cb => cb.Checked);
                    if (allCheckbox.Checked != allChecked)
                        allCheckbox.Checked = allChecked;
                    _updatingFilters = false;

                    RefreshVisibleProducts();
                };

                _categoryFilterCheckboxes.Add(categoryCheckBox);
                _filterFlow.Controls.Add(categoryCheckBox);
            }

            _inventoryFilterPanel.Controls.Add(filterHeader);
            _inventoryFilterPanel.Controls.Add(_filterFlow);
            _inventoryFilterPanel.Height = GetFilterPanelHeight(width);
            flpProducts.Controls.Add(_inventoryFilterPanel);
            RefreshVisibleProducts();
        }

        private static Label CreateEmptyLabel(string text)
        {
            return new Label
            {
                AutoSize = false,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = TextMuted,
                Padding = new Padding(10),
                Size = new Size(300, 100),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private List<CategorySummary> GetCategorySummaries()
        {
            var categories = new List<CategorySummary>();

            if (_inventoryCategories != null && _inventoryCategories.Rows.Count > 0)
            {
                foreach (DataRow row in _inventoryCategories.Rows)
                {
                    int categoryId = row["id"] == DBNull.Value ? 0 : Convert.ToInt32(row["id"]);
                    string categoryName = row["category_name"]?.ToString().Trim();
                    int productCount = _inventoryProducts == null ? 0 : _inventoryProducts.Rows.Cast<DataRow>()
                        .Where(r => r["category_id"] != DBNull.Value && Convert.ToInt32(r["category_id"]) == categoryId)
                        .Select(r => Convert.ToInt32(r["id"]))
                        .Distinct()
                        .Count();

                    categories.Add(new CategorySummary
                    {
                        CategoryId = categoryId,
                        CategoryName = string.IsNullOrWhiteSpace(categoryName) ? "Uncategorized" : categoryName,
                        ProductCount = productCount
                    });
                }
            }

            if (_inventoryProducts != null)
            {
                var uncategorizedCount = _inventoryProducts.Rows.Cast<DataRow>()
                    .Where(r => r["category_id"] == DBNull.Value || r["category_id"] == null)
                    .Select(r => Convert.ToInt32(r["id"]))
                    .Distinct()
                    .Count();

                if (uncategorizedCount > 0 && !categories.Any(c => c.CategoryId == 0))
                {
                    categories.Add(new CategorySummary { CategoryId = 0, CategoryName = "Uncategorized", ProductCount = uncategorizedCount });
                }
            }

            if (categories.Count == 0 && _inventoryProducts != null)
            {
                categories = _inventoryProducts.Rows.Cast<DataRow>()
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

            return categories
                .OrderBy(x => x.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        private void RefreshVisibleProducts()
        {
            if (flpProducts.Controls.Count == 0 || _inventoryFilterPanel == null)
            {
                return;
            }

            var selectedCategoryIds = new HashSet<int>();
            foreach (var checkBox in _categoryFilterCheckboxes.Where(cb => cb != null && cb.Checked))
            {
                if (checkBox.Tag is int categoryId)
                    selectedCategoryIds.Add(categoryId);
            }

            var thresholds = DatabaseHelper.GetStockThresholdSettings();
            int goodLevel = Convert.ToInt32(thresholds.GoodStock);
            int statusFilter = _cmbStatus == null ? 0 : _cmbStatus.SelectedIndex;
            var searchTerm = txtSearch == null ? string.Empty : txtSearch.Text.Trim();

            var visibleProducts = _inventoryProducts == null
                ? new List<DataRow>()
                : _inventoryProducts.Rows.Cast<DataRow>().Where(row =>
                {
                    int rowCategoryId = row["category_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["category_id"]);
                    bool categoryMatch = selectedCategoryIds.Count > 0 && selectedCategoryIds.Contains(rowCategoryId);
                    if (!categoryMatch)
                        return false;

                    if (statusFilter > 0)
                    {
                        string rowStatus = DatabaseHelper.GetStockStatusText(ReadStock(row), thresholds);
                        if (!MatchesStatus(statusFilter, rowStatus))
                            return false;
                    }

                    if (string.IsNullOrWhiteSpace(searchTerm))
                        return true;

                    string rowText = $"{row["name"]} {row["sku"]} {row["category_name"]} {row["size"]}";
                    return rowText.IndexOf(searchTerm, StringComparison.CurrentCultureIgnoreCase) >= 0;
                })
                .OrderBy(row => row["name"]?.ToString() ?? string.Empty, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(row => row["size"]?.ToString() ?? "One Size", StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            if (_lblResultCount != null)
                _lblResultCount.Text = visibleProducts.Count == 1 ? "1 item" : visibleProducts.Count + " items";

            var productPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = Padding.Empty,
                Padding = new Padding(0, 4, 0, 0),
                MaximumSize = new Size(GetContentWidth(), 0)
            };

            if (visibleProducts.Count == 0)
            {
                productPanel.Controls.Add(CreateEmptyLabel("No products match the selected filters"));
            }
            else
            {
                foreach (var row in visibleProducts)
                {
                    int productId = Convert.ToInt32(row["id"]);
                    string sku = row["sku"]?.ToString() ?? "-";
                    string name = row["name"]?.ToString() ?? "Unnamed";
                    string size = row["size"] == DBNull.Value || string.IsNullOrWhiteSpace(row["size"]?.ToString()) ? "One Size" : row["size"].ToString();
                    int stock = ReadStock(row);
                    string imagePath = row.Table.Columns.Contains("image_path") && row["image_path"] != DBNull.Value
                        ? row["image_path"].ToString()
                        : string.Empty;
                    string variantKey = row["variant_key"]?.ToString() ?? $"{productId}|{DatabaseHelper.NormalizeSizeValue(size)}";
                    string statusText = DatabaseHelper.GetStockStatusText(stock, thresholds);

                    var card = new ProductCardControl(productId, name, sku, size, stock, imagePath, variantKey, statusText, goodLevel);
                    card.SetSelected(string.Equals(variantKey, _selectedVariantKey, StringComparison.OrdinalIgnoreCase));
                    card.ProductSelected += (sender, args) =>
                    {
                        _selectedVariantKey = card.VariantKey;
                        foreach (ProductCardControl otherCard in productPanel.Controls.OfType<ProductCardControl>())
                            otherCard.SetSelected(otherCard == card);

                        if (cmbProduct.Items.Count > 0)
                        {
                            cmbProduct.SelectedValue = card.VariantKey;
                        }
                    };

                    productPanel.Controls.Add(card);
                }
            }

            var oldControls = flpProducts.Controls.Cast<Control>().Where(c => c != _inventoryFilterPanel).ToList();
            flpProducts.Controls.Clear();
            foreach (var control in oldControls)
                control.Dispose();

            _productPanel = productPanel;
            flpProducts.Controls.Add(_inventoryFilterPanel);
            flpProducts.Controls.Add(productPanel);
        }

        private void LoadGrid(string filter = "")
        {
            try
            {
                string sql = @"SELECT sm.id, p.sku, p.name AS product, sm.size,
                              CASE
                                  WHEN COALESCE(sm.is_return, 0) = 1 THEN CONCAT('RETURN - INVENTORY ', UPPER(sm.movement_type))
                                  WHEN LOWER(COALESCE(sm.notes, '')) LIKE '%dmg%' OR LOWER(COALESCE(sm.notes, '')) LIKE '%damaged%' THEN 'DMG'
                                  ELSE sm.movement_type
                              END AS type,
                              sm.quantity, sm.reference_no, sm.notes, sm.created_by,
                              COALESCE(CONCAT(u.last_name, ', ', u.first_name, ' ', u.middle_name), u.full_name) AS created_by_name, sm.created_at
                        FROM stock_movements sm
                        INNER JOIN products p ON sm.product_id=p.id
                        LEFT JOIN users u ON sm.created_by=u.id
                        WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    sql += " AND (p.name LIKE @filter OR sm.reference_no LIKE @filter)";
                    sql += " ORDER BY sm.created_at DESC LIMIT 100";
                    dgvStock.DataSource = DatabaseHelper.ExecuteQuery(sql,
                        new[] { DatabaseHelper.CreateParam("@filter", "%" + filter.Trim() + "%") });
                    return;
                }

                sql += " ORDER BY sm.created_at DESC LIMIT 100";
                dgvStock.DataSource = DatabaseHelper.ExecuteQuery(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock movements: " + ex.Message);
            }
        }

        private static bool IsDamageReason(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
                return false;

            var normalized = notes.Trim();
            return normalized.Equals("dmg", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("damaged", StringComparison.OrdinalIgnoreCase)
                || normalized.IndexOf("dmg", StringComparison.OrdinalIgnoreCase) >= 0
                || normalized.IndexOf("damaged", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void UpdateCardSelection()
        {
            if (_productPanel == null)
                return;

            foreach (ProductCardControl card in _productPanel.Controls.OfType<ProductCardControl>())
                card.SetSelected(string.Equals(card.VariantKey, _selectedVariantKey, StringComparison.OrdinalIgnoreCase));
        }

        private void UpdateAvailableLabel(DataRow row)
        {
            if (_lblAvailable == null)
                return;

            if (row == null)
            {
                _lblAvailable.Text = "Select an item to see its available stock.";
                _lblAvailable.ForeColor = TextMuted;
                return;
            }

            int stock = ReadStock(row);
            string status = DatabaseHelper.GetStockStatusText(stock, DatabaseHelper.GetStockThresholdSettings());
            _lblAvailable.Text = $"Available: {stock} pcs  \u2022  {status}";
            _lblAvailable.ForeColor = GetStatusColors(status).Item2;
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbProduct.SelectedItem is DataRowView selectedRowView))
            {
                _selectedVariantKey = null;
                UpdateCardSelection();
                UpdateAvailableLabel(null);
                return;
            }

            var selectedRow = selectedRowView.Row;
            if (selectedRow == null)
                return;

            _selectedVariantKey = selectedRow["variant_key"]?.ToString();
            UpdateCardSelection();
            UpdateAvailableLabel(selectedRow);

            string selectedSize = selectedRow["size"] == DBNull.Value ? "One Size" : selectedRow["size"].ToString();
            if (string.IsNullOrWhiteSpace(selectedSize))
                selectedSize = "One Size";

            string normalizedSize = DatabaseHelper.NormalizeSizeValue(selectedSize);
            if (decimal.TryParse(normalizedSize, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal parsedSize))
            {
                cmbShoeSize.Value = Math.Max(MinShoeSizeInches, Math.Min(MaxShoeSizeInches, parsedSize));
            }
            else
            {
                cmbShoeSize.Value = 7m;
            }
        }

        private int GetCurrentStockForProduct(int productId, string normalizedSize)
        {
            var resultBySize = DatabaseHelper.ExecuteScalar(
                @"SELECT COALESCE(SUM(
                        CASE
                            WHEN movement_type = 'in' THEN quantity
                            WHEN movement_type = 'out' THEN -quantity
                            WHEN movement_type = 'adjustment' THEN quantity
                            ELSE 0
                        END), 0)
                  FROM stock_movements
                  WHERE product_id = @product_id
                    AND LOWER(COALESCE(size, 'One Size')) = LOWER(@size)",
                new[]
                {
                    DatabaseHelper.CreateParam("@product_id", productId),
                    DatabaseHelper.CreateParam("@size", normalizedSize)
                });

            if (resultBySize != null && resultBySize != DBNull.Value)
            {
                int stockBySize = DatabaseHelper.NormalizeStockQuantity(Convert.ToInt32(resultBySize));
                if (stockBySize > 0)
                    return stockBySize;
            }

            var resultAll = DatabaseHelper.ExecuteScalar(
                @"SELECT COALESCE(SUM(
                        CASE
                            WHEN movement_type = 'in' THEN quantity
                            WHEN movement_type = 'out' THEN -quantity
                            WHEN movement_type = 'adjustment' THEN quantity
                            ELSE 0
                        END), 0)
                  FROM stock_movements
                  WHERE product_id = @product_id",
                new[]
                {
                    DatabaseHelper.CreateParam("@product_id", productId)
                });

            if (resultAll == null || resultAll == DBNull.Value)
                return 0;

            return DatabaseHelper.NormalizeStockQuantity(Convert.ToInt32(resultAll));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Inventory"))
                return;

            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Please select a product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = ((DataRowView)cmbProduct.SelectedItem).Row;
            int productId = Convert.ToInt32(selectedRow["id"]);
            decimal shoeSize;
            if (!TryGetShoeSize(out shoeSize))
            {
                MessageBox.Show($"Please enter a valid shoe size in inches between {MinShoeSizeInches} and {MaxShoeSizeInches}.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity = (int)txtQty.Value;
            if (quantity <= 0)
            {
                MessageBox.Show("Enter a valid quantity greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isReturn = rbAdjustment.Checked;
            bool returnIn = rbReturnIn.Checked;

            // Return Inventory In adds to stock ('in'); Return Inventory Out counts as stock out ('out').
            string movementType = isReturn
                ? (returnIn ? "in" : "out")
                : (rbStockIn.Checked ? "in" : (rbStockOut.Checked ? "out" : "adjustment"));

            string referenceNo = txtRef.Text.Trim();
            string notes = txtNotes.Text.Trim();

            if (rbStockOut.Checked && string.IsNullOrWhiteSpace(notes))
            {
                MessageBox.Show("Please enter a reason in Notes before confirming stock out.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isReturn)
            {
                // 1) Notes first
                if (string.IsNullOrWhiteSpace(notes))
                {
                    MessageBox.Show("Please enter the reason for the return in Notes before recording it.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNotes.Focus();
                    return;
                }

                // 2) Then the picture of the receipt
                if (string.IsNullOrWhiteSpace(_receiptSourcePath) || !File.Exists(_receiptSourcePath))
                {
                    MessageBox.Show("Please insert a picture of the receipt before recording the return.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _btnChooseReceipt.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(referenceNo))
                {
                    referenceNo = DatabaseHelper.GenerateReferenceNo();
                    txtRef.Text = referenceNo;
                }

                notes = (returnIn ? "Return - Inventory In: " : "Return - Inventory Out: ") + notes;
            }

            string formattedShoeSize = shoeSize.ToString("0.##", CultureInfo.InvariantCulture) + " in";
            string normalizedSizeForMovement = DatabaseHelper.NormalizeSizeValue(shoeSize.ToString("0.##", CultureInfo.InvariantCulture));

            bool isDamageMovement = rbStockOut.Checked && IsDamageReason(notes);
            if (isDamageMovement)
            {
                movementType = "out";
                notes = string.IsNullOrWhiteSpace(notes) ? "Damaged" : notes.Trim();
                if (!notes.Equals("Damaged", StringComparison.OrdinalIgnoreCase) && !notes.Equals("dmg", StringComparison.OrdinalIgnoreCase) && notes.IndexOf("damaged", StringComparison.OrdinalIgnoreCase) < 0 && notes.IndexOf("dmg", StringComparison.OrdinalIgnoreCase) < 0)
                    notes = $"Damaged - {notes}";
            }

            if (string.IsNullOrEmpty(notes))
                notes = $"Shoe Size: {formattedShoeSize}";
            else
                notes = $"{notes} [Shoe Size: {formattedShoeSize}]";

            // Only stock OUT must be limited by the available quantity.
            if (string.Equals(movementType, "out", StringComparison.OrdinalIgnoreCase))
            {
                int currentStock = GetCurrentStockForProduct(productId, normalizedSizeForMovement);
                currentStock = DatabaseHelper.NormalizeStockQuantity(currentStock);

                if (currentStock <= 0)
                {
                    MessageBox.Show($"{selectedRow["name"]} is already out of stock and cannot go below zero.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (quantity > currentStock)
                {
                    MessageBox.Show($"Cannot stock out {quantity} for {selectedRow["name"]}. Only {currentStock} item(s) are available.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                string savedReceiptPath = null;
                if (isReturn)
                {
                    string schemaError;
                    if (!ReturnReceiptStore.EnsureSchema(out schemaError))
                    {
                        MessageBox.Show("The database could not be prepared for returns:\n\n" + schemaError, "Return",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    savedReceiptPath = ReturnReceiptStore.SaveCopy(_receiptSourcePath, referenceNo);
                }

                string sql = isReturn
                    ? @"INSERT INTO stock_movements (product_id, size, movement_type, quantity, reference_no, notes, created_by, is_return, receipt_image)
                        VALUES (@product_id, @size, @movement_type, @quantity, @reference_no, @notes, @created_by, 1, @receipt_image)"
                    : @"INSERT INTO stock_movements (product_id, size, movement_type, quantity, reference_no, notes, created_by)
                        VALUES (@product_id, @size, @movement_type, @quantity, @reference_no, @notes, @created_by)";

                var parameters = new List<MySqlParameter>
                {
                    DatabaseHelper.CreateParam("@product_id", productId),
                    DatabaseHelper.CreateParam("@size", normalizedSizeForMovement),
                    DatabaseHelper.CreateParam("@movement_type", movementType),
                    DatabaseHelper.CreateParam("@quantity", quantity),
                    DatabaseHelper.CreateParam("@reference_no", string.IsNullOrEmpty(referenceNo) ? (object)DBNull.Value : referenceNo),
                    DatabaseHelper.CreateParam("@notes", string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes),
                    DatabaseHelper.CreateParam("@created_by", _userId)
                };
                if (isReturn)
                    parameters.Add(DatabaseHelper.CreateParam("@receipt_image", savedReceiptPath));

                DatabaseHelper.ExecuteNonQuery(sql, parameters.ToArray());

                string movementLabel;
                if (isReturn)
                    movementLabel = returnIn ? "Return - Inventory In" : "Return - Inventory Out";
                else
                    movementLabel = string.Equals(movementType, "in", StringComparison.OrdinalIgnoreCase) ? "Stock In" :
                        string.Equals(movementType, "out", StringComparison.OrdinalIgnoreCase) ? "Stock Out" : "Stock Adjustment";

                string returnDetails = isReturn ? $" Ref: {referenceNo}. Receipt attached." : string.Empty;
                DatabaseHelper.LogUserActivity(
                    _userId,
                    movementLabel,
                    $"{movementLabel} for {selectedRow["name"]} ({normalizedSizeForMovement}) - quantity {quantity}.{returnDetails} {(string.IsNullOrWhiteSpace(notes) ? "No notes provided." : notes)}");

                txtQty.Value = 1;
                txtRef.Text = DatabaseHelper.GenerateReferenceNo();
                txtNotes.Clear();
                cmbShoeSize.Value = MinShoeSizeInches;
                SetReceiptPreview(null);
                LoadProducts();
                LoadGrid();

                MessageBox.Show(
                    isReturn
                        ? (returnIn ? "Return recorded as Inventory In. The quantity was added to the inventory."
                                    : "Return recorded as Inventory Out. The quantity was counted as stock out.")
                        : "Stock movement recorded.",
                    "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error recording stock movement: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshVisibleProducts();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (Visible)
                RefreshVisibleProducts();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshVisibleProducts();
            }
        }

        private sealed class CategorySummary
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public int ProductCount { get; set; }
        }

        // =====================================================================
        //  Summary tile (title, big number, colored accent bar)
        // =====================================================================
        private sealed class StatTile : Panel
        {
            private readonly Label _value;
            private readonly Color _accent;

            public StatTile(string title, Color accent)
            {
                _accent = accent;
                DoubleBuffered = true;
                Size = new Size(190, 78);
                Margin = new Padding(0, 0, 12, 0);
                BackColor = Color.White;

                var titleLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = TextMuted,
                    BackColor = Color.Transparent,
                    Location = new Point(16, 11),
                    Size = new Size(165, 18),
                    Text = title.ToUpperInvariant()
                };

                _value = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                    ForeColor = TextStrong,
                    BackColor = Color.Transparent,
                    Location = new Point(14, 31),
                    Size = new Size(165, 38),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = "0"
                };

                Controls.Add(titleLabel);
                Controls.Add(_value);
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

        // =====================================================================
        //  Modern inventory card (accent bar, status pill, stock level meter)
        // =====================================================================
        private sealed class ProductCardControl : Panel
        {
            public event EventHandler ProductSelected;

            public string VariantKey { get; }

            private static readonly Color BorderIdle = Color.FromArgb(226, 232, 240);
            private static readonly Color BorderHover = Color.FromArgb(203, 213, 225);
            private static readonly Color Accent = Color.FromArgb(220, 38, 38);

            private readonly PictureBox _imageBox;
            private readonly Color _statusBack;
            private readonly Color _statusFore;
            private readonly string _statusText;
            private readonly double _ratio;
            private bool _selected;
            private bool _hover;

            public ProductCardControl(int productId, string name, string sku, string size, int stock, string imagePath, string variantKey, string statusText, int goodLevel)
            {
                VariantKey = variantKey ?? $"{productId}|{DatabaseHelper.NormalizeSizeValue(size)}";
                DoubleBuffered = true;
                Width = 244;
                Height = 138;
                Margin = new Padding(8);
                BackColor = Color.White;
                Cursor = Cursors.Hand;

                var statusColors = GetStatusColors(statusText);
                _statusBack = statusColors.Item1;
                _statusFore = statusColors.Item2;
                _statusText = statusText ?? string.Empty;

                if (goodLevel > 0)
                    _ratio = Math.Max(0d, Math.Min(1d, (double)stock / goodLevel));
                else
                    _ratio = stock > 0 ? 1d : 0d;

                _imageBox = new PictureBox
                {
                    Size = new Size(56, 56),
                    Location = new Point(18, 14),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.None,
                    BackColor = Color.FromArgb(243, 244, 246),
                    Image = LoadCardImage(imagePath)
                };

                var nameLabel = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(17, 24, 39),
                    BackColor = Color.Transparent,
                    Location = new Point(86, 12),
                    Size = new Size(146, 38),
                    Text = name
                };

                var skuLabel = new Label
                {
                    AutoSize = false,
                    AutoEllipsis = true,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    BackColor = Color.Transparent,
                    Location = new Point(86, 52),
                    Size = new Size(146, 18),
                    Text = string.IsNullOrWhiteSpace(size) ? sku : $"{sku} \u2022 {size}"
                };

                var stockLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(17, 24, 39),
                    BackColor = Color.Transparent,
                    Location = new Point(16, 88),
                    Size = new Size(110, 28),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Text = $"Qty: {stock}"
                };

                Controls.Add(_imageBox);
                Controls.Add(nameLabel);
                Controls.Add(skuLabel);
                Controls.Add(stockLabel);

                WireCardSelection();
                WireHover(this);
                SetSelected(false);
            }

            private static Image LoadCardImage(string imagePath)
            {
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    try
                    {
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
                var image = new Bitmap(56, 56);
                using (var graphics = Graphics.FromImage(image))
                {
                    graphics.Clear(Color.FromArgb(243, 244, 246));
                    using (var pen = new Pen(Color.FromArgb(203, 213, 225)))
                    {
                        graphics.DrawRectangle(pen, 1, 1, image.Width - 3, image.Height - 3);
                    }

                    using (var font = new Font("Segoe UI", 10F, FontStyle.Bold))
                    {
                        graphics.DrawString("IMG", font, Brushes.Gray, 11, 17);
                    }
                }

                return image;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (_selected)
                {
                    using (var pen = new Pen(Accent, 2f))
                        g.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
                }
                else
                {
                    using (var pen = new Pen(_hover ? BorderHover : BorderIdle))
                        g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                }

                using (var sep = new Pen(Color.FromArgb(241, 245, 249)))
                    g.DrawLine(sep, 18, 80, Width - 18, 80);

                using (var brush = new SolidBrush(_statusFore))
                    g.FillRectangle(brush, 0, 0, 4, Height);

                // Status pill
                var pill = new Rectangle(Width - 18 - 100, 90, 100, 24);
                using (var path = RoundedPath(pill, 12))
                using (var pillBrush = new SolidBrush(_statusBack))
                    g.FillPath(pillBrush, path);

                using (var pillFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                using (var pillFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var pillText = new SolidBrush(_statusFore))
                    g.DrawString(_statusText, pillFont, pillText, pill, pillFormat);

                // Stock level meter
                var track = new Rectangle(18, Height - 14, Width - 36, 5);
                using (var trackPath = RoundedPath(track, 2))
                using (var trackBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    g.FillPath(trackBrush, trackPath);

                int fillWidth = (int)Math.Round(track.Width * _ratio);
                if (fillWidth >= 4)
                {
                    var fill = new Rectangle(track.X, track.Y, fillWidth, track.Height);
                    using (var fillPath = RoundedPath(fill, 2))
                    using (var fillBrush = new SolidBrush(_statusFore))
                        g.FillPath(fillBrush, fillPath);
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

            private void WireHover(Control parent)
            {
                parent.MouseEnter += (sender, args) => SetHover(true);
                parent.MouseLeave += (sender, args) =>
                    SetHover(ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position)));

                foreach (Control child in parent.Controls)
                    WireHover(child);
            }

            private void SetHover(bool hover)
            {
                if (_hover == hover)
                    return;

                _hover = hover;
                ApplyBackground();
                Invalidate();
            }

            private void ApplyBackground()
            {
                if (_selected)
                    BackColor = Color.FromArgb(254, 242, 242);
                else
                    BackColor = _hover ? Color.FromArgb(249, 250, 251) : Color.White;
            }

            public void SetSelected(bool selected)
            {
                _selected = selected;
                ApplyBackground();
                Invalidate();
            }
        }
    }
}
