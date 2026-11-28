using L_HApparel.Classes;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    /// <summary>
    /// Shows the receipt pictures attached to inventory Returns.
    /// Opened from Reports (Audit Logs and Inventory tabs). Built entirely in code.
    /// Put this file in the Forms folder.
    /// </summary>
    public partial class ReturnReceiptViewerForm : Form
    {
        private static readonly Color PageColor = Color.FromArgb(244, 246, 248);
        private static readonly Color LineColor = Color.FromArgb(226, 232, 240);
        private static readonly Color Ink = Color.FromArgb(17, 24, 39);
        private static readonly Color Muted = Color.FromArgb(100, 116, 139);

        private readonly string _reference;
        private string _product;

        private readonly Label _lblFilter;
        private readonly Button _btnShowAll;
        private readonly DataGridView _grid;
        private readonly PictureBox _pic;
        private readonly Label _lblInfo;
        private readonly Button _btnOpenFile;
        private DataTable _table;
        private string _currentPath;

        public ReturnReceiptViewerForm(string referenceNo, string productName)
        {
            _reference = (referenceNo ?? string.Empty).Trim();
            _product = (productName ?? string.Empty).Trim();

            Text = "Return Receipts";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            BackColor = PageColor;

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            ClientSize = new Size(Math.Min(1180, wa.Width - 40), Math.Min(660, wa.Height - 60));
            MinimumSize = new Size(860, 480);

            // ---- Header ----
            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Color.Black };
            header.Controls.Add(new Label
            {
                AutoSize = true,
                Location = new Point(22, 8),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = "Return Receipts",
                UseMnemonic = false
            });
            _lblFilter = new Label
            {
                AutoSize = true,
                Location = new Point(24, 38),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(170, 170, 185),
                UseMnemonic = false
            };
            header.Controls.Add(_lblFilter);

            var btnClose = MakeButton("Close", Color.White, Color.Black, 9.5F);
            btnClose.Size = new Size(84, 32);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(header.Width - 84 - 20, 16);
            btnClose.DialogResult = DialogResult.Cancel;
            header.Controls.Add(btnClose);

            _btnShowAll = MakeButton("Show All", Color.FromArgb(75, 85, 99), Color.White, 9.5F);
            _btnShowAll.Size = new Size(100, 32);
            _btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnShowAll.Location = new Point(btnClose.Left - 100 - 8, 16);
            _btnShowAll.Click += (s, e) =>
            {
                _product = string.Empty;
                LoadData();
            };
            header.Controls.Add(_btnShowAll);

            // ---- Right: receipt picture ----
            var right = new Panel { Dock = DockStyle.Right, Width = 420, BackColor = Color.White, Padding = new Padding(16) };
            right.Paint += (s, e) =>
            {
                using (var pen = new Pen(LineColor))
                    e.Graphics.DrawLine(pen, 0, 0, 0, right.Height);
            };

            _btnOpenFile = MakeButton("Open Full Size", Color.Black, Color.White, 9.5F);
            _btnOpenFile.Dock = DockStyle.Bottom;
            _btnOpenFile.Height = 40;
            _btnOpenFile.Enabled = false;
            _btnOpenFile.Click += (s, e) => OpenCurrentFile();

            _lblInfo = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Muted,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            _pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(243, 244, 246),
                BorderStyle = BorderStyle.FixedSingle
            };

            right.Controls.Add(_pic);
            right.Controls.Add(_lblInfo);
            right.Controls.Add(_btnOpenFile);

            // ---- Left: list ----
            _grid = new DataGridView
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
            _grid.RowTemplate.Height = 34;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.Black;
            _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            _grid.DefaultCellStyle.BackColor = Color.White;
            _grid.DefaultCellStyle.ForeColor = Ink;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            _grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            _grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            _grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 226, 226);
            _grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
            _grid.SelectionChanged += (s, e) => ShowSelectedReceipt();
            _grid.DoubleClick += (s, e) => OpenCurrentFile();

            var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = PageColor };
            gridHost.Controls.Add(_grid);

            // Fill first, then Right, then Top (last added docks first).
            Controls.Add(gridHost);
            Controls.Add(right);
            Controls.Add(header);
            CancelButton = btnClose;

            FormClosed += (s, e) => ClearPicture();
            Load += (s, e) => LoadData();
        }

        private static Button MakeButton(string text, Color back, Color fore, float size)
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
            return b;
        }

        private void ClearPicture()
        {
            Image old = _pic.Image;
            _pic.Image = null;
            if (old != null)
                old.Dispose();
        }

        private void LoadData()
        {
            try
            {
                string error;
                if (!ReturnReceiptStore.EnsureSchema(out error))
                {
                    MessageBox.Show("The return receipts could not be prepared:\n\n" + error, "Return Receipts",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _table = DatabaseHelper.ExecuteQuery(
                    @"SELECT sm.id,
                              sm.created_at AS 'Date & Time',
                              p.name AS 'Product',
                              COALESCE(sm.size, 'One Size') AS 'Size',
                              CASE WHEN sm.movement_type = 'in' THEN 'Inventory In' ELSE 'Inventory Out' END AS 'Type',
                              sm.quantity AS 'Qty',
                              COALESCE(sm.reference_no, '') AS 'Reference',
                                     COALESCE(sm.notes, '') AS 'Notes',
                                     COALESCE(sm.receipt_image, '') AS receipt_image
                              FROM stock_movements sm
                       INNER JOIN products p ON p.id = sm.product_id
                       WHERE sm.is_return = 1
                         AND (@ref = '' OR sm.reference_no = @ref)
                         AND (@prod = '' OR p.name = @prod)
                       ORDER BY sm.created_at DESC, sm.id DESC
                       LIMIT 500",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@ref", _reference),
                        DatabaseHelper.CreateParam("@prod", _product)
                    });

                _grid.DataSource = _table;

                if (_grid.Columns.Contains("id")) _grid.Columns["id"].Visible = false;
                if (_grid.Columns.Contains("receipt_image")) _grid.Columns["receipt_image"].Visible = false;
                if (_grid.Columns.Contains("Date & Time"))
                {
                    _grid.Columns["Date & Time"].DefaultCellStyle.Format = "yyyy-MM-dd hh:mm tt";
                    _grid.Columns["Date & Time"].FillWeight = 120;
                }
                if (_grid.Columns.Contains("Qty")) _grid.Columns["Qty"].FillWeight = 40;
                if (_grid.Columns.Contains("Size")) _grid.Columns["Size"].FillWeight = 55;
                if (_grid.Columns.Contains("Type")) _grid.Columns["Type"].FillWeight = 85;
                if (_grid.Columns.Contains("Notes")) _grid.Columns["Notes"].FillWeight = 180;

                string filter = "All returns";
                if (_reference.Length > 0) filter = "Reference " + _reference;
                else if (_product.Length > 0) filter = "Product: " + _product;
                _lblFilter.Text = filter + "   |   " + _table.Rows.Count.ToString(CultureInfo.InvariantCulture) + " record(s)";
                _btnShowAll.Visible = _reference.Length > 0 || _product.Length > 0;

                if (_table.Rows.Count > 0)
                {
                    _grid.ClearSelection();
                    _grid.Rows[0].Selected = true;
                    _grid.CurrentCell = _grid.Rows[0].Cells[GetFirstVisibleColumnIndex()];
                }

                ShowSelectedReceipt();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load the return receipts:\n\n" + ex.Message, "Return Receipts",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int GetFirstVisibleColumnIndex()
        {
            foreach (DataGridViewColumn col in _grid.Columns)
            {
                if (col.Visible)
                    return col.Index;
            }
            return 0;
        }

        private void ShowSelectedReceipt()
        {
            ClearPicture();
            _currentPath = null;
            _btnOpenFile.Enabled = false;

            if (_grid.SelectedRows.Count == 0)
            {
                _lblInfo.Text = _table != null && _table.Rows.Count == 0
                    ? "No return receipts found."
                    : "Select a return to see its receipt.";
                return;
            }

            DataGridViewRow row = _grid.SelectedRows[0];
            string path = Convert.ToString(row.Cells["receipt_image"].Value);

            if (string.IsNullOrWhiteSpace(path))
            {
                _lblInfo.Text = "No receipt picture is saved for this record.";
                return;
            }

            if (!File.Exists(path))
            {
                _lblInfo.Text = "Receipt file not found:\n" + path;
                return;
            }

            Bitmap image = ReturnReceiptStore.LoadImage(path);
            if (image == null)
            {
                _lblInfo.Text = "The receipt picture could not be opened.";
                return;
            }

            _pic.Image = image;
            _currentPath = path;
            _btnOpenFile.Enabled = true;
            _lblInfo.Text = Path.GetFileName(path);
        }

        private void OpenCurrentFile()
        {
            if (string.IsNullOrWhiteSpace(_currentPath) || !File.Exists(_currentPath))
                return;

            try
            {
                Process.Start(new ProcessStartInfo(_currentPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("The receipt picture could not be opened:\n\n" + ex.Message, "Return Receipts",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
