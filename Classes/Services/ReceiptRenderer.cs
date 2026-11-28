using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace L_HApparel.Classes
{
    public class ReceiptItem
    {
        public string Name { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class ReceiptData
    {
        public string InvoiceNo { get; set; }
        public DateTime Date { get; set; }
        public string Cashier { get; set; }
        public string Customer { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Change { get; set; }
        public List<ReceiptItem> Items { get; } = new List<ReceiptItem>();
    }

    /// <summary>
    /// Draws a sales receipt sized for 80 mm thermal paper.
    ///   Canvas  : 640 px wide  (80 mm at 203 dpi - the standard thermal head resolution)
    ///   Margins : 32 px each side -> 576 px (72 mm) printable width, ~48 characters per line
    /// The SAME bitmap is used for the on-screen preview, the printout, the PNG and the PDF,
    /// so what the cashier sees is exactly what comes out of the printer / file.
    /// </summary>
    public static class ReceiptRenderer
    {
        public const float Dpi = 203f;
        public const int PaperWidthPx = 640;   // 80 mm
        public const int MarginPx = 32;        // 4 mm per side

        // ---- Edit these to change the header printed on every receipt ----
        public const string StoreName = "L&HKicks";
        public static readonly string[] HeaderLines = new string[]
        {
            // "Your street address, City",
            // "Tel: 0900 000 0000",
            // "TIN: 000-000-000-000",
        };
        public static readonly string[] FooterLines = new string[]
        {
            "Thank you for shopping with us!",
            "Please keep this receipt for exchanges."
        };

        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static string _fontName;
        private static readonly StringFormat Fmt = CreateFormat();

        private static StringFormat CreateFormat()
        {
            var f = new StringFormat(StringFormat.GenericTypographic);
            f.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
            return f;
        }

        private static Font MakeFont(float px, bool bold)
        {
            if (_fontName == null)
            {
                bool hasConsolas = FontFamily.Families.Any(ff => string.Equals(ff.Name, "Consolas", StringComparison.OrdinalIgnoreCase));
                _fontName = hasConsolas ? "Consolas" : "Courier New";
            }
            return new Font(_fontName, px, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        }

        // =====================================================================
        //  Public API
        // =====================================================================
        public static Bitmap Render(ReceiptData data)
        {
            // Pass 1: lay the receipt out on a scratch bitmap just to find its height.
            int height;
            using (var probe = new Bitmap(PaperWidthPx, 16))
            using (Graphics g = Prepare(probe))
            {
                height = Layout(g, data);
            }

            // Pass 2: draw it for real.
            var bmp = new Bitmap(PaperWidthPx, Math.Max(height, 100), PixelFormat.Format24bppRgb);
            bmp.SetResolution(Dpi, Dpi);
            using (Graphics g = Prepare(bmp))
            {
                g.Clear(Color.White);
                Layout(g, data);
            }
            return bmp;
        }

        public static string GetReceiptFolder()
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "L&H Apparel", "Receipts");
            Directory.CreateDirectory(path);
            return path;
        }

        public static string GetReceiptPath(string invoiceNo)
        {
            string safeInvoice = string.IsNullOrWhiteSpace(invoiceNo) ? "receipt" : invoiceNo;
            foreach (char c in Path.GetInvalidFileNameChars())
                safeInvoice = safeInvoice.Replace(c, '_');
            safeInvoice = safeInvoice.Trim();
            if (string.IsNullOrEmpty(safeInvoice))
                safeInvoice = "receipt";

            return Path.Combine(GetReceiptFolder(), "Receipt_" + safeInvoice + ".pdf");
        }

        public static string SaveReceiptFile(ReceiptData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            string path = GetReceiptPath(data.InvoiceNo);
            File.WriteAllBytes(path, ToPdf(Render(data)));
            return path;
        }

        /// <summary>Wraps the receipt bitmap in a one-page PDF whose page is exactly 80 mm wide.</summary>
        public static byte[] ToPdf(Bitmap bmp)
        {
            byte[] jpeg = ToJpeg(bmp, 95L);
            string w = (bmp.Width * 72.0 / Dpi).ToString("0.##", Inv);
            string h = (bmp.Height * 72.0 / Dpi).ToString("0.##", Inv);
            string content = "q " + w + " 0 0 " + h + " 0 0 cm /Im0 Do Q";

            using (var ms = new MemoryStream())
            {
                var offsets = new List<long>();
                Action<string> put = s =>
                {
                    byte[] b = Encoding.ASCII.GetBytes(s);
                    ms.Write(b, 0, b.Length);
                };

                put("%PDF-1.4\n");

                offsets.Add(ms.Position);
                put("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                offsets.Add(ms.Position);
                put("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

                offsets.Add(ms.Position);
                put("3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " + w + " " + h + "] "
                    + "/Resources << /XObject << /Im0 4 0 R >> /ProcSet [/PDF /ImageC] >> /Contents 5 0 R >>\nendobj\n");

                offsets.Add(ms.Position);
                put("4 0 obj\n<< /Type /XObject /Subtype /Image /Width " + bmp.Width.ToString(Inv)
                    + " /Height " + bmp.Height.ToString(Inv)
                    + " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length "
                    + jpeg.Length.ToString(Inv) + " >>\nstream\n");
                ms.Write(jpeg, 0, jpeg.Length);
                put("\nendstream\nendobj\n");

                offsets.Add(ms.Position);
                put("5 0 obj\n<< /Length " + content.Length.ToString(Inv) + " >>\nstream\n" + content + "\nendstream\nendobj\n");

                long xrefPos = ms.Position;
                put("xref\n0 " + (offsets.Count + 1).ToString(Inv) + "\n");
                put("0000000000 65535 f \n");
                foreach (long o in offsets)
                    put(o.ToString("D10", Inv) + " 00000 n \n");
                put("trailer\n<< /Size " + (offsets.Count + 1).ToString(Inv) + " /Root 1 0 R >>\nstartxref\n"
                    + xrefPos.ToString(Inv) + "\n%%EOF\n");

                return ms.ToArray();
            }
        }

        private static byte[] ToJpeg(Bitmap bmp, long quality)
        {
            ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using (var ep = new EncoderParameters(1))
            using (var ms = new MemoryStream())
            {
                ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                bmp.Save(ms, codec, ep);
                return ms.ToArray();
            }
        }

        // =====================================================================
        //  Layout
        // =====================================================================
        private static Graphics Prepare(Bitmap bmp)
        {
            Graphics g = Graphics.FromImage(bmp);
            g.PageUnit = GraphicsUnit.Pixel;
            g.SmoothingMode = SmoothingMode.None;
            g.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;   // crisp black/white text for thermal heads
            return g;
        }

        private static int Layout(Graphics g, ReceiptData d)
        {
            int left = MarginPx;
            int right = PaperWidthPx - MarginPx;
            int width = right - left;
            int y = 22;

            using (Font fTitle = MakeFont(36, true))
            using (Font fBody = MakeFont(21, false))
            using (Font fBold = MakeFont(21, true))
            using (Font fTotal = MakeFont(30, true))
            using (Font fSmall = MakeFont(18, false))
            using (var dash = new Pen(Color.Black, 2f))
            {
                dash.DashStyle = DashStyle.Dash;

                // ---- Header ----
                y = DrawCentered(g, StoreName, fTitle, y);
                foreach (string line in HeaderLines)
                    y = DrawCentered(g, line, fSmall, y);
                y = DrawCentered(g, "SALES RECEIPT", fBold, y + 6);
                y = Divider(g, dash, left, right, y + 6);

                // ---- Transaction info ----
                y = DrawRow(g, "Invoice", d.InvoiceNo, fBody, left, right, y);
                y = DrawRow(g, "Date", d.Date.ToString("MMM dd, yyyy", Inv), fBody, left, right, y);
                y = DrawRow(g, "Time", d.Date.ToString("hh:mm:ss tt", Inv), fBody, left, right, y);
                y = DrawRow(g, "Cashier", d.Cashier, fBody, left, right, y);
                if (!string.IsNullOrWhiteSpace(d.Customer))
                    y = DrawRow(g, "Customer", d.Customer, fBody, left, right, y);
                y = Divider(g, dash, left, right, y + 4);

                // ---- Items ----
                y = DrawRow(g, "ITEM", "AMOUNT (PHP)", fBold, left, right, y);
                y += 4;

                int totalQty = 0;
                foreach (ReceiptItem it in d.Items)
                {
                    string title = it.Name ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(it.Size) &&
                        !it.Size.Trim().Equals("One Size", StringComparison.OrdinalIgnoreCase))
                        title += " (" + it.Size.Trim() + ")";

                    foreach (string line in Wrap(g, title, fBold, width))
                        y = DrawLeft(g, line, fBold, left, y);

                    string calc = it.Quantity.ToString(Inv) + " x " + Money(it.UnitPrice);
                    DrawLeft(g, calc, fBody, left + 24, y);
                    DrawRight(g, Money(it.LineTotal), fBody, right, y);
                    y += LineHeight(g, fBody) + 8;

                    totalQty += it.Quantity;
                }
                y = Divider(g, dash, left, right, y);

                // ---- Totals ----
                y = DrawRow(g, "Subtotal", Money(d.Subtotal), fBody, left, right, y);
                if (d.DiscountAmount > 0m)
                {
                    string pct = d.DiscountPercent.ToString("0.##", Inv);
                    y = DrawRow(g, "Discount (" + pct + "%)", "-" + Money(d.DiscountAmount), fBody, left, right, y);
                }
                y += 6;
                y = DrawRow(g, "TOTAL", Money(d.Total), fTotal, left, right, y);
                y = Divider(g, dash, left, right, y + 4);

                // ---- Payment ----
                y = DrawRow(g, "Payment", d.PaymentMethod, fBody, left, right, y);
                y = DrawRow(g, "Amount Paid", Money(d.AmountPaid), fBody, left, right, y);
                y = DrawRow(g, "Change", Money(d.Change), fBold, left, right, y);
                y = Divider(g, dash, left, right, y + 4);

                // ---- Footer ----
                y = DrawCentered(g, totalQty.ToString(Inv) + (totalQty == 1 ? " item" : " items"), fSmall, y + 2);
                y += 8;
                for (int i = 0; i < FooterLines.Length; i++)
                    y = DrawCentered(g, FooterLines[i], i == 0 ? fBold : fSmall, y);

                y += 70;   // blank paper so the tear-off / auto-cutter doesn't clip the last line
            }
            return y;
        }

        // =====================================================================
        //  Drawing helpers
        // =====================================================================
        private static string Money(decimal v)
        {
            return v.ToString("N2", Inv);
        }

        private static int LineHeight(Graphics g, Font f)
        {
            return (int)Math.Ceiling(f.GetHeight(g));
        }

        private static float TextWidth(Graphics g, string s, Font f)
        {
            if (string.IsNullOrEmpty(s)) return 0f;
            return g.MeasureString(s, f, PointF.Empty, Fmt).Width;
        }

        private static int DrawLeft(Graphics g, string s, Font f, int x, int y)
        {
            if (!string.IsNullOrEmpty(s))
                g.DrawString(s, f, Brushes.Black, x, y, Fmt);
            return y + LineHeight(g, f);
        }

        private static void DrawRight(Graphics g, string s, Font f, int rightX, int y)
        {
            if (string.IsNullOrEmpty(s)) return;
            float w = TextWidth(g, s, f);
            g.DrawString(s, f, Brushes.Black, rightX - w, y, Fmt);
        }

        private static int DrawCentered(Graphics g, string s, Font f, int y)
        {
            if (!string.IsNullOrEmpty(s))
            {
                float w = TextWidth(g, s, f);
                g.DrawString(s, f, Brushes.Black, (PaperWidthPx - w) / 2f, y, Fmt);
            }
            return y + LineHeight(g, f);
        }

        /// <summary>"Label ............ value" on one line; if it would not fit, the value drops to the next line.</summary>
        private static int DrawRow(Graphics g, string label, string value, Font f, int left, int right, int y)
        {
            value = value ?? string.Empty;
            int width = right - left;

            if (TextWidth(g, label, f) + TextWidth(g, value, f) + 16 <= width)
            {
                DrawLeft(g, label, f, left, y);
                DrawRight(g, value, f, right, y);
                return y + LineHeight(g, f);
            }

            y = DrawLeft(g, label, f, left, y);
            foreach (string line in Wrap(g, value, f, width - 24))
            {
                DrawRight(g, line, f, right, y);
                y += LineHeight(g, f);
            }
            return y;
        }

        private static int Divider(Graphics g, Pen pen, int left, int right, int y)
        {
            g.DrawLine(pen, left, y + 6, right, y + 6);
            return y + 16;
        }

        private static List<string> Wrap(Graphics g, string text, Font f, int maxWidth)
        {
            var lines = new List<string>();
            if (string.IsNullOrEmpty(text))
            {
                lines.Add(string.Empty);
                return lines;
            }

            string current = string.Empty;
            foreach (string word in text.Split(' '))
            {
                string candidate = current.Length == 0 ? word : current + " " + word;
                if (TextWidth(g, candidate, f) <= maxWidth)
                {
                    current = candidate;
                    continue;
                }

                if (current.Length > 0)
                {
                    lines.Add(current);
                    current = string.Empty;
                }

                // A single word wider than the paper: break it by characters.
                string chunk = word;
                while (chunk.Length > 1 && TextWidth(g, chunk, f) > maxWidth)
                {
                    int n = chunk.Length - 1;
                    while (n > 1 && TextWidth(g, chunk.Substring(0, n), f) > maxWidth) n--;
                    lines.Add(chunk.Substring(0, n));
                    chunk = chunk.Substring(n);
                }
                current = chunk;
            }

            if (current.Length > 0) lines.Add(current);
            return lines;
        }
    }
}
