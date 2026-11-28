using L_HApparel.Classes;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    /// <summary>
    /// Pops up after a successful checkout. Shows the 80 mm receipt and lets the cashier
    /// print it (thermal printer) or save it as a PDF / PNG file.
    /// Built entirely in code - no designer file needed.
    /// </summary>
    public class ReceiptForm : Form
    {
        private const float PreviewScale = 0.70f;
        private const float PaperWidthHundredthsInch = 315f;   // 80 mm

        // Remembered for the rest of the session so the cashier doesn't re-pick them every sale.
        private static string _lastPrinter;
        private static string _lastSaveFolder;

        private readonly ReceiptData _data;
        private readonly Bitmap _bitmap;
        private readonly Panel _scroll;
        private readonly PictureBox _pic;
        private readonly Label _status;
        private int _printOffsetY;

        public ReceiptForm(ReceiptData data, string bannerText)
        {
            _data = data;
            _bitmap = ReceiptRenderer.Render(data);

            Text = "Receipt - " + data.InvoiceNo;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(235, 237, 240);
            ClientSize = new Size(540, 620);   // fits 1366x768 screens
            MinimumSize = new Size(500, 460);
            KeyPreview = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));    // banner
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));    // preview
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));    // status line
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));    // buttons

            // ---- Banner ----
            var banner = new Label
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = bannerText ?? "Sale completed!"
            };

            // ---- Preview (scrollable, receipt shown like a strip of paper) ----
            _scroll = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                AutoScroll = true,
                BackColor = Color.FromArgb(214, 218, 224)
            };
            _scroll.AutoScrollMargin = new Size(0, 16);

            _pic = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Image = _bitmap,
                Size = new Size((int)(_bitmap.Width * PreviewScale), (int)(_bitmap.Height * PreviewScale))
            };
            _scroll.Controls.Add(_pic);
            _scroll.Resize += (s, e) => CenterPreview();
            Load += (s, e) => CenterPreview();

            // ---- Status line ----
            _status = new Label
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(55, 79, 94),
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "80 mm thermal receipt  |  Ctrl+P = Print   Ctrl+S = Save   Esc = Close"
            };

            // ---- Buttons ----
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(12, 12, 12, 12),
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White
            };
            Button btnClose = MakeButton("Close", Color.Gray);
            Button btnSave = MakeButton("Save PDF / Image", Color.FromArgb(59, 71, 100));
            Button btnPrint = MakeButton("Print", Color.FromArgb(0, 150, 136));
            btnClose.Click += (s, e) => Close();
            btnSave.Click += (s, e) => DoSave();
            btnPrint.Click += (s, e) => DoPrint();
            btnSave.Width = 170;
            bar.Controls.Add(btnClose);
            bar.Controls.Add(btnSave);
            bar.Controls.Add(btnPrint);

            root.Controls.Add(banner, 0, 0);
            root.Controls.Add(_scroll, 0, 1);
            root.Controls.Add(_status, 0, 2);
            root.Controls.Add(bar, 0, 3);
            Controls.Add(root);

            CancelButton = btnClose;
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.P) { e.SuppressKeyPress = true; DoPrint(); }
                else if (e.Control && e.KeyCode == Keys.S) { e.SuppressKeyPress = true; DoSave(); }
            };

            FormClosed += (s, e) =>
            {
                _pic.Image = null;
                _bitmap.Dispose();
            };
        }

        private static Button MakeButton(string text, Color color)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(120, 42),
                Margin = new Padding(8, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void CenterPreview()
        {
            if (_pic == null || _scroll == null) return;
            _pic.Left = Math.Max(16, (_scroll.ClientSize.Width - _pic.Width) / 2);
            if (_scroll.AutoScrollPosition.Y == 0) _pic.Top = 16;
        }

        // =====================================================================
        //  Save as PDF / PNG
        // =====================================================================
        private void DoSave()
        {
            try
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Title = "Save receipt";
                    sfd.Filter = "PDF document (*.pdf)|*.pdf|PNG image (*.png)|*.png";
                    sfd.FilterIndex = 1;
                    sfd.AddExtension = true;
                    sfd.OverwritePrompt = true;
                    sfd.FileName = "Receipt_" + SafeFileName(_data.InvoiceNo);
                    sfd.InitialDirectory = (_lastSaveFolder != null && Directory.Exists(_lastSaveFolder))
                        ? _lastSaveFolder
                        : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                    if (sfd.ShowDialog(this) != DialogResult.OK) return;

                    if (string.Equals(Path.GetExtension(sfd.FileName), ".png", StringComparison.OrdinalIgnoreCase))
                        _bitmap.Save(sfd.FileName, ImageFormat.Png);
                    else
                        File.WriteAllBytes(sfd.FileName, ReceiptRenderer.ToPdf(_bitmap));

                    _lastSaveFolder = Path.GetDirectoryName(sfd.FileName);
                    _status.Text = "Saved: " + sfd.FileName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the receipt:\n\n" + ex.Message, "Save Receipt",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "receipt";
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name;
        }

        // =====================================================================
        //  Print (80 mm thermal printer)
        // =====================================================================
        private void DoPrint()
        {
            try
            {
                using (var doc = new PrintDocument())
                {
                    doc.DocumentName = "Receipt " + _data.InvoiceNo;
                    doc.OriginAtMargins = false;
                    doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);

                    if (!string.IsNullOrEmpty(_lastPrinter))
                    {
                        doc.PrinterSettings.PrinterName = _lastPrinter;
                        if (!doc.PrinterSettings.IsValid)
                            doc.PrinterSettings = new PrinterSettings();   // printer was removed -> back to the default one
                    }

                    using (var dlg = new PrintDialog())
                    {
                        dlg.Document = doc;
                        dlg.UseEXDialog = true;
                        dlg.AllowSomePages = false;
                        dlg.AllowSelection = false;
                        if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    }

                    _lastPrinter = doc.PrinterSettings.PrinterName;
                    UseRollPaperIfAvailable(doc);

                    _printOffsetY = 0;
                    doc.PrintController = new StandardPrintController();   // no "Printing page..." popup
                    doc.PrintPage += Doc_PrintPage;
                    doc.Print();

                    _status.Text = "Sent to printer: " + doc.PrinterSettings.PrinterName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not print the receipt:\n\n" + ex.Message +
                    "\n\nTip: use \"Save PDF / Image\" and print it later.", "Print Receipt",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Thermal drivers list roll sizes such as "80mm x 297mm" / "Roll Paper 80mm" (width ~315 in 1/100 inch).
        private static bool LooksLikeRollPaper(PaperSize p)
        {
            return p != null && p.Width >= 270 && p.Width <= 330;
        }

        private static void UseRollPaperIfAvailable(PrintDocument doc)
        {
            try
            {
                if (LooksLikeRollPaper(doc.DefaultPageSettings.PaperSize)) return;   // already on a roll size

                foreach (PaperSize ps in doc.PrinterSettings.PaperSizes)
                {
                    if (LooksLikeRollPaper(ps))
                    {
                        doc.DefaultPageSettings.PaperSize = ps;
                        return;
                    }
                }
            }
            catch
            {
                // Keep the printer's own default paper if it can't be changed.
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TranslateTransform(-e.PageSettings.HardMarginX, -e.PageSettings.HardMarginY);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            // Units here are 1/100 inch. Print at true 80 mm width (or the paper width if the roll is narrower).
            float destW = Math.Min(PaperWidthHundredthsInch, (float)e.PageBounds.Width);
            float scale = destW / _bitmap.Width;

            int remaining = _bitmap.Height - _printOffsetY;
            int fitRows = (int)Math.Floor(e.PageBounds.Height / scale);
            int srcH = Math.Min(remaining, Math.Max(fitRows, 1));

            var dest = new RectangleF(0, 0, destW, srcH * scale);
            var src = new RectangleF(0, _printOffsetY, _bitmap.Width, srcH);
            g.DrawImage(_bitmap, dest, src, GraphicsUnit.Pixel);

            _printOffsetY += srcH;
            e.HasMorePages = _printOffsetY < _bitmap.Height;
        }
    }
}
