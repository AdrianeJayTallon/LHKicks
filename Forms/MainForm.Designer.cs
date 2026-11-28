using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new Panel();
            this.panelLogo = new Panel();
            this.lblLogo = new Label();
            this.lblTagline = new Label();
            this.lblMenuCaption = new Label();
            this.btnDashboard = new SidebarButton();
            this.btnProducts = new SidebarButton();
            this.btnInventory = new SidebarButton();
            this.btnSales = new SidebarButton();
            this.btnSuppliers = new SidebarButton();
            this.btnExpenses = new SidebarButton();
            this.btnReports = new SidebarButton();
            this.btnUsers = new SidebarButton();
            this.btnSettings = new SidebarButton();
            this.btnLogout = new SidebarButton();
            this.panelHeader = new Panel();
            this.lblWelcome = new Label();
            this.lblRole = new PillLabel();
            this.panelContent = new Panel();

            this.panelSidebar.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.BackColor = Color.FromArgb(10, 10, 12);
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Width = 260;

            // panelLogo: brand block with a thin divider underneath
            this.panelLogo.BackColor = Color.FromArgb(10, 10, 12);
            this.panelLogo.Dock = DockStyle.Top;
            this.panelLogo.Height = 104;
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Controls.Add(this.lblTagline);
            this.panelLogo.Paint += (sender, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(38, 38, 42)))
                    e.Graphics.DrawLine(pen, 24, this.panelLogo.Height - 1, this.panelLogo.Width - 24, this.panelLogo.Height - 1);
            };

            // lblLogo (UseMnemonic off so "L&H" is shown literally)
            this.lblLogo.Text = "L&HKicks";
            this.lblLogo.UseMnemonic = false;
            this.lblLogo.AutoSize = false;
            this.lblLogo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.White;
            this.lblLogo.BackColor = Color.Transparent;
            this.lblLogo.Location = new Point(0, 20);
            this.lblLogo.Size = new Size(260, 42);
            this.lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // lblTagline
            this.lblTagline.Text = "INVENTORY  •  SALES  •  POS";
            this.lblTagline.UseMnemonic = false;
            this.lblTagline.AutoSize = false;
            this.lblTagline.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblTagline.ForeColor = Color.FromArgb(239, 68, 68);
            this.lblTagline.BackColor = Color.Transparent;
            this.lblTagline.Location = new Point(0, 64);
            this.lblTagline.Size = new Size(260, 20);
            this.lblTagline.TextAlign = ContentAlignment.MiddleCenter;

            // lblMenuCaption
            this.lblMenuCaption.Text = "MAIN MENU";
            this.lblMenuCaption.UseMnemonic = false;
            this.lblMenuCaption.AutoSize = false;
            this.lblMenuCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblMenuCaption.ForeColor = Color.FromArgb(105, 105, 118);
            this.lblMenuCaption.BackColor = Color.Transparent;
            this.lblMenuCaption.Location = new Point(28, 116);
            this.lblMenuCaption.Size = new Size(200, 22);
            this.lblMenuCaption.TextAlign = ContentAlignment.MiddleLeft;

            // Sidebar buttons (positions and heights are set by LayoutSidebar so they fit any screen)
            ConfigureSidebarBtn(this.btnDashboard, "📊", "Dashboard");
            ConfigureSidebarBtn(this.btnProducts, "👟", "Products");
            ConfigureSidebarBtn(this.btnInventory, "📦", "Inventory");
            ConfigureSidebarBtn(this.btnSales, "🛒", "Sales / POS");
            ConfigureSidebarBtn(this.btnSuppliers, "🚚", "Suppliers");
            ConfigureSidebarBtn(this.btnExpenses, "💰", "Expenses");
            ConfigureSidebarBtn(this.btnReports, "📈", "Reports");
            ConfigureSidebarBtn(this.btnUsers, "👥", "Users");
            ConfigureSidebarBtn(this.btnSettings, "⚙", "Settings");

            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            this.btnSuppliers.Click += new System.EventHandler(this.btnSuppliers_Click);
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            // btnLogout (docked at the bottom, red "danger" style)
            ConfigureSidebarBtn(this.btnLogout, "🚪", "Logout");
            this.btnLogout.Danger = true;
            this.btnLogout.Dock = DockStyle.Bottom;
            this.btnLogout.Height = 64;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.panelSidebar.Controls.Add(this.lblMenuCaption);
            this.panelSidebar.Controls.Add(this.btnSettings);
            this.panelSidebar.Controls.Add(this.btnUsers);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnExpenses);
            this.panelSidebar.Controls.Add(this.btnSuppliers);
            this.panelSidebar.Controls.Add(this.btnSales);
            this.panelSidebar.Controls.Add(this.btnInventory);
            this.panelSidebar.Controls.Add(this.btnProducts);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Resize += (sender, e) => this.LayoutSidebar();

            // panelHeader: welcome text fills, role pill sits on the right, thin divider underneath
            this.panelHeader.BackColor = Color.White;
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 64;
            this.panelHeader.Padding = new Padding(24, 0, 24, 0);

            this.lblWelcome.Text = "Welcome";
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Dock = DockStyle.Fill;
            this.lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            this.lblWelcome.UseMnemonic = false;
            this.lblWelcome.Font = new Font("Segoe UI Semibold", 14F);
            this.lblWelcome.ForeColor = Color.FromArgb(17, 24, 39);

            this.lblRole.Text = "ADMIN";
            this.lblRole.AutoSize = false;
            this.lblRole.Dock = DockStyle.Right;
            this.lblRole.Width = 180;
            this.lblRole.UseMnemonic = false;
            this.lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblRole.ForeColor = Color.FromArgb(185, 28, 28);

            var headerLine = new Panel();
            headerLine.Dock = DockStyle.Bottom;
            headerLine.Height = 1;
            headerLine.BackColor = Color.FromArgb(229, 231, 235);

            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblRole);
            this.panelHeader.Controls.Add(headerLine);

            // panelContent: every module loaded here is styled by UiStyler as it is added
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.BackColor = Color.FromArgb(245, 246, 248);
            this.panelContent.ControlAdded += (sender, args) => UiStyler.Apply(args.Control);

            // MainForm
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 700);
            this.Name = "MainForm";
            this.Text = "L&HKicks";
            this.WindowState = FormWindowState.Maximized;
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);

            this.panelSidebar.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

            this.LayoutSidebar();
        }

        private Panel panelSidebar;
        private Panel panelLogo;
        private Label lblLogo;
        private Label lblTagline;
        private Label lblMenuCaption;
        private Panel panelHeader;
        private Label lblWelcome;
        private Label lblRole;
        private Panel panelContent;
        private SidebarButton btnLogout;
        private SidebarButton btnDashboard, btnProducts, btnInventory, btnSales;
        private SidebarButton btnSuppliers, btnExpenses, btnReports;
        private SidebarButton btnUsers, btnSettings;

        private static void ConfigureSidebarBtn(SidebarButton btn, string icon, string text)
        {
            btn.Icon = icon;
            btn.Text = text;
            btn.Size = new Size(260, 60);
        }

        // Spreads the nine menu buttons over the free height: big on tall screens, still fits on small ones.
        private void LayoutSidebar()
        {
            if (this.panelSidebar == null || this.btnDashboard == null)
                return;

            SidebarButton[] items =
            {
                this.btnDashboard, this.btnProducts, this.btnInventory, this.btnSales, this.btnSuppliers,
                this.btnExpenses, this.btnReports, this.btnUsers, this.btnSettings
            };

            const int startY = 142;
            int available = this.panelSidebar.ClientSize.Height - startY - this.btnLogout.Height - 8;
            int step = Math.Max(44, Math.Min(64, available / items.Length));

            for (int i = 0; i < items.Length; i++)
            {
                items[i].SetBounds(0, startY + (i * step), this.panelSidebar.ClientSize.Width, step);
            }
        }
    }

    /// <summary>
    /// Modern sidebar navigation button: fixed-width icon column (so every label lines up),
    /// a glowing red gradient pill for the page you are on, a soft highlight on hover
    /// and a red "danger" style for Logout. MainForm.SetActiveButton toggles <see cref="Active"/>
    /// (a red BackColor set by older code is also recognised as "active").
    /// </summary>
    internal sealed class SidebarButton : Button
    {
        private static readonly Color Surface = Color.FromArgb(10, 10, 12);
        private static readonly Color AccentLight = Color.FromArgb(239, 68, 68);
        private static readonly Color AccentDark = Color.FromArgb(185, 28, 28);
        private static readonly Color HoverFill = Color.FromArgb(32, 32, 38);
        private static readonly Color IdleText = Color.FromArgb(176, 176, 190);
        private static readonly Color DangerText = Color.FromArgb(248, 113, 113);
        private static readonly Color DangerHover = Color.FromArgb(52, 20, 20);

        private readonly Font _textFont = new Font("Segoe UI", 11F);
        private readonly Font _activeFont = new Font("Segoe UI Semibold", 11F);
        private readonly Font _iconFont = new Font("Segoe UI Emoji", 15F);
        private bool _active;
        private bool _hover;
        private bool _danger;
        private string _icon = string.Empty;

        public SidebarButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public bool Active
        {
            get { return _active; }
            set { if (_active != value) { _active = value; Invalidate(); } }
        }

        public bool Danger
        {
            get { return _danger; }
            set { if (_danger != value) { _danger = value; Invalidate(); } }
        }

        public string Icon
        {
            get { return _icon; }
            set { _icon = value ?? string.Empty; Invalidate(); }
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            // Older MainForm code marks the selected page by giving its button a red BackColor.
            Color c = BackColor;
            if (c.A == 255 && c.R >= 180 && c.G <= 90 && c.B <= 90)
                Active = true;
            else if (c.A == 0)
                Active = false;

            base.OnBackColorChanged(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Surface);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Room is kept around the pill so the glow is not clipped.
            var rect = new Rectangle(18, 7, Math.Max(20, Width - 36), Math.Max(20, Height - 14));
            bool showActive = _active && !_danger;
            Color foreColor = _danger ? DangerText : IdleText;

            if (showActive)
            {
                foreColor = Color.White;

                // Red glow: stacked translucent rounded rectangles, wider = fainter
                for (int i = 6; i >= 1; i--)
                {
                    Rectangle glow = Rectangle.Inflate(rect, i, i);
                    using (var glowPath = RoundedRect(glow, 12 + i))
                    using (var glowBrush = new SolidBrush(Color.FromArgb(15, AccentLight)))
                        g.FillPath(glowBrush, glowPath);
                }

                using (var path = RoundedRect(rect, 12))
                using (var brush = new LinearGradientBrush(rect, AccentLight, AccentDark, LinearGradientMode.Horizontal))
                    g.FillPath(brush, path);

                // bright marker on the left edge
                using (var markerBrush = new SolidBrush(Color.White))
                    g.FillRectangle(markerBrush, 0, rect.Top + 10, 4, rect.Height - 20);
            }
            else if (_hover)
            {
                foreColor = _danger ? DangerText : Color.White;
                using (var path = RoundedRect(rect, 12))
                using (var brush = new SolidBrush(_danger ? DangerHover : HoverFill))
                    g.FillPath(brush, path);
            }

            using (var textBrush = new SolidBrush(foreColor))
            {
                var iconRect = new Rectangle(rect.Left + 8, rect.Top, 40, rect.Height);
                using (var iconFormat = new StringFormat(StringFormat.GenericTypographic))
                {
                    iconFormat.Alignment = StringAlignment.Center;
                    iconFormat.LineAlignment = StringAlignment.Center;
                    iconFormat.FormatFlags |= StringFormatFlags.NoWrap;
                    g.DrawString(_icon, _iconFont, textBrush, iconRect, iconFormat);
                }

                var textRect = new Rectangle(rect.Left + 56, rect.Top, Math.Max(10, rect.Width - 62), rect.Height);
                using (var textFormat = new StringFormat())
                {
                    textFormat.Alignment = StringAlignment.Near;
                    textFormat.LineAlignment = StringAlignment.Center;
                    textFormat.Trimming = StringTrimming.EllipsisCharacter;
                    textFormat.FormatFlags = StringFormatFlags.NoWrap;
                    textFormat.HotkeyPrefix = HotkeyPrefix.None;
                    g.DrawString(Text, showActive ? _activeFont : _textFont, textBrush, textRect, textFormat);
                }
            }

            if (_danger)
            {
                using (var pen = new Pen(Color.FromArgb(38, 38, 42)))
                    g.DrawLine(pen, 24, 0, Width - 24, 0);
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _textFont.Dispose();
                _activeFont.Dispose();
                _iconFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Label that paints its text inside a soft rounded "pill" aligned to the right edge.</summary>
    internal sealed class PillLabel : Label
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            string text = Text ?? string.Empty;
            SizeF size = g.MeasureString(text, Font);
            int width = (int)Math.Ceiling(size.Width) + 32;
            const int height = 30;
            var pill = new Rectangle(Math.Max(0, Width - width), Math.Max(0, (Height - height) / 2), Math.Min(width, Width), height);

            using (var path = new GraphicsPath())
            {
                int d = height;
                path.AddArc(pill.Left, pill.Top, d, d, 90, 180);
                path.AddArc(pill.Right - d, pill.Top, d, d, 270, 180);
                path.CloseFigure();
                using (var brush = new SolidBrush(Color.FromArgb(254, 226, 226)))
                    g.FillPath(brush, path);
            }

            using (var format = new StringFormat())
            using (var textBrush = new SolidBrush(ForeColor))
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.HotkeyPrefix = HotkeyPrefix.None;
                g.DrawString(text, Font, textBrush, pill, format);
            }
        }
    }

    /// <summary>
    /// One shared look for every module screen (black / red / white brand theme).
    /// Applied automatically to whatever is loaded into the main content panel, and it
    /// keeps working for controls the screens create or recolor later at runtime.
    /// </summary>
    internal static class UiStyler
    {
        public static readonly Color Page = Color.FromArgb(245, 246, 248);
        public static readonly Color Border = Color.FromArgb(224, 227, 232);
        public static readonly Color Accent = Color.FromArgb(220, 38, 38);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color TextStrong = Color.FromArgb(17, 24, 39);
        public static readonly Color TextMuted = Color.FromArgb(75, 85, 99);
        public static readonly Color RowAlt = Color.FromArgb(249, 250, 251);
        public static readonly Color RowSelected = Color.FromArgb(254, 226, 226);

        private static readonly ConditionalWeakTable<Control, object> Themed =
            new ConditionalWeakTable<Control, object>();

        public static void Apply(Control control)
        {
            if (control == null)
                return;

            object marker;
            if (Themed.TryGetValue(control, out marker))
                return;
            Themed.Add(control, new object());

            Style(control);
            control.ControlAdded += (sender, args) => Apply(args.Control);

            foreach (Control child in control.Controls)
                Apply(child);
        }

        private static int Rgb(Color c)
        {
            return (c.R << 16) | (c.G << 8) | c.B;
        }

        private static void Style(Control control)
        {
            var form = control as Form;
            if (form != null)
            {
                form.BackColor = Page;
                return;
            }

            var button = control as Button;
            if (button != null)
            {
                StyleButton(button);
                return;
            }

            var label = control as Label;
            if (label != null)
            {
                StyleLabel(label);
                return;
            }

            var grid = control as DataGridView;
            if (grid != null)
            {
                StyleGrid(grid);
                return;
            }

            var textBox = control as TextBox;
            if (textBox != null)
            {
                if (textBox.BorderStyle == BorderStyle.Fixed3D)
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                return;
            }

            var checkBox = control as CheckBox;
            if (checkBox != null)
            {
                if (checkBox.FlatStyle == FlatStyle.Flat)
                {
                    checkBox.FlatAppearance.CheckedBackColor = RowSelected;
                    checkBox.FlatAppearance.BorderColor = Border;
                }
                return;
            }

            var panel = control as Panel;
            if (panel != null)
                StylePanel(panel);
        }

        // ---------- Buttons ----------
        private static void StyleButton(Button button)
        {
            RemapButton(button);

            if (button.FlatStyle != FlatStyle.Flat)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }

            if (button.Cursor == Cursors.Default)
                button.Cursor = Cursors.Hand;

            UpdateHover(button);
            button.BackColorChanged += (sender, args) =>
            {
                RemapButton(button);
                UpdateHover(button);
            };
        }

        private static void RemapButton(Button button)
        {
            Color mapped;
            if (TryMapButtonBack(button.BackColor, out mapped))
            {
                button.BackColor = mapped;
                button.ForeColor = Color.White;
            }
        }

        private static bool TryMapButtonBack(Color c, out Color mapped)
        {
            mapped = c;
            if (c.A != 255)
                return false;

            switch (Rgb(c))
            {
                case 0x6C63FF:   // old purple
                case 0x3B4764:   // old slate
                    mapped = Color.Black;
                    return true;
                case 0xFF6584:   // old pink
                case 0xD32F2F:
                case 0x307AC6:   // old blue "update"
                case 0xDC3545:
                case 0xC82828:
                case 0xFF0000:
                    mapped = Accent;
                    return true;
                case 0x2ECC71:   // assorted greens / teal
                case 0x4CAF50:
                case 0x22C55E:
                case 0x127C4F:
                case 0x009688:
                    mapped = Success;
                    return true;
                default:
                    return false;
            }
        }

        private static void UpdateHover(Button button)
        {
            if (button.FlatStyle != FlatStyle.Flat)
                return;

            Color back = button.BackColor;
            if (back.A != 255 || back.GetBrightness() > 0.92f)
                return;

            if (back.GetBrightness() < 0.15f)
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 55, 55);
            else
                button.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(back.R * 85 / 100, back.G * 85 / 100, back.B * 85 / 100);
        }

        // ---------- Labels ----------
        private static void StyleLabel(Label label)
        {
            FixLabelText(label);
            RemapLabelFore(label);
            label.TextChanged += (sender, args) => FixLabelText(label);
            label.ForeColorChanged += (sender, args) => RemapLabelFore(label);
        }

        private static void FixLabelText(Label label)
        {
            // "L&H" must not turn into an underlined mnemonic.
            if (label.UseMnemonic && label.Text != null && label.Text.IndexOf('&') >= 0)
                label.UseMnemonic = false;

            // Some category cards lost their arrow to a text-encoding problem.
            if (label.Text == "View ?")
                label.Text = "View →";
        }

        private static void RemapLabelFore(Label label)
        {
            Color c = label.ForeColor;
            if (c.A != 255)
                return;

            Color mapped;
            switch (Rgb(c))
            {
                case 0x6C63FF:
                case 0x3B4764:
                case 0x27374D:
                case 0x1D2D44:
                case 0x1A2332:
                case 0x141E32:
                case 0x1C1C1C:
                    mapped = TextStrong;
                    break;
                case 0x6B768A:
                case 0x667085:
                case 0x526177:
                case 0x586374:
                case 0x3C3C50:
                case 0x374F5E:
                    mapped = TextMuted;
                    break;
                case 0x009688:
                case 0x26A65B:
                    mapped = Success;
                    break;
                case 0xFF0000:
                    mapped = Accent;
                    break;
                default:
                    return;
            }

            label.ForeColor = mapped;
        }

        // ---------- Panels ----------
        private static void StylePanel(Panel panel)
        {
            RemapPanelBack(panel);
            panel.BackColorChanged += (sender, args) => RemapPanelBack(panel);
        }

        private static void RemapPanelBack(Panel panel)
        {
            Color c = panel.BackColor;
            if (c.A != 255)
                return;

            switch (Rgb(c))
            {
                case 0xF8F9FC:
                case 0xEEF1F7:
                case 0xF4F6FA:
                case 0xF5F5FA:
                case 0xF5F7FA:
                case 0xF5F5F8:
                    panel.BackColor = string.Equals(panel.Name, "pnlForm", StringComparison.Ordinal)
                        ? Color.White
                        : Page;
                    break;
                case 0xFAFCFF:
                case 0xFAFAFC:
                    panel.BackColor = Color.White;
                    break;
            }
        }

        // ---------- Grids ----------
        private static void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            DataGridViewCellStyle head = grid.ColumnHeadersDefaultCellStyle;
            head.BackColor = Color.Black;
            head.ForeColor = Color.White;
            head.SelectionBackColor = Color.Black;
            head.SelectionForeColor = Color.White;
            head.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            head.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewCellStyle cells = grid.DefaultCellStyle;
            cells.BackColor = Color.White;
            cells.ForeColor = TextStrong;
            cells.SelectionBackColor = RowSelected;
            cells.SelectionForeColor = Color.Black;

            DataGridViewCellStyle alt = grid.AlternatingRowsDefaultCellStyle;
            alt.BackColor = RowAlt;
            alt.ForeColor = TextStrong;
            alt.SelectionBackColor = RowSelected;
            alt.SelectionForeColor = Color.Black;
        }
    }
}
