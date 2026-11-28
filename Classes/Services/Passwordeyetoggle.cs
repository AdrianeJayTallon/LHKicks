using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace L_HApparel.Classes
{
    /// <summary>
    /// An "eye" icon drawn inside the right edge of a password TextBox.
    /// Click it to show / hide the password. No image files needed: the icon is drawn in code.
    /// Usage:  PasswordEyeToggle.Attach(txtPassword);
    /// </summary>
    public sealed class PasswordEyeToggle : Control
    {
        private const int EM_SETMARGINS = 0xD3;
        private const int EC_RIGHTMARGIN = 0x2;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly TextBox _target;
        private readonly char _maskChar;
        private readonly ToolTip _tip = new ToolTip();
        private bool _revealed;
        private bool _hover;

        private PasswordEyeToggle(TextBox target)
        {
            _target = target;

            // Remember the mask the textbox was using, then switch to PasswordChar so
            // toggling is instant (UseSystemPasswordChar would recreate the control).
            _maskChar = (target.UseSystemPasswordChar || target.PasswordChar == '\0')
                ? '\u25CF'
                : target.PasswordChar;
            target.UseSystemPasswordChar = false;
            target.PasswordChar = _maskChar;

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;

            // Make sure the textbox keeps a visible border line.
            target.BorderStyle = BorderStyle.FixedSingle;

            // Not docked: the icon is inset by 1px so it never covers the textbox border.
            Width = 26;
            PositionInsideTarget();
            target.ClientSizeChanged += (s, e) => PositionInsideTarget();
            Cursor = Cursors.Hand;
            BackColor = target.BackColor;

            _tip.SetToolTip(this, "Show password");

            target.HandleCreated += (s, e) => ApplyTextMargin();
            target.EnabledChanged += (s, e) =>
            {
                BackColor = target.Enabled ? target.BackColor : SystemColors.Control;
                Invalidate();
            };
            ApplyTextMargin();
        }

        private void PositionInsideTarget()
        {
            Height = Math.Max(10, _target.ClientSize.Height - 2);
            Location = new Point(_target.ClientSize.Width - Width - 1, 1);
        }

        public static PasswordEyeToggle Attach(TextBox target)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            var toggle = new PasswordEyeToggle(target);
            target.Controls.Add(toggle);
            return toggle;
        }

        public bool Revealed
        {
            get { return _revealed; }
            set
            {
                _revealed = value;
                _target.PasswordChar = value ? '\0' : _maskChar;
                _tip.SetToolTip(this, value ? "Hide password" : "Show password");
                Invalidate();
            }
        }

        // Stop typed text from running underneath the icon.
        private void ApplyTextMargin()
        {
            if (_target.IsHandleCreated)
                SendMessage(_target.Handle, EM_SETMARGINS, (IntPtr)EC_RIGHTMARGIN, (IntPtr)(Width << 16));
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Revealed = !Revealed;
            _target.Focus();
            _target.SelectionStart = _target.TextLength;
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float scale = g.DpiX / 96f;
            float w = 14f * scale, h = 8f * scale;
            float cx = Width / 2f, cy = Height / 2f;
            float x0 = cx - w / 2f, x1 = cx + w / 2f;
            Color ink = _hover ? Color.FromArgb(15, 15, 15) : Color.FromArgb(75, 75, 75);

            using (var pen = new Pen(ink, 1.4f * scale) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var brush = new SolidBrush(ink))
            using (var path = new GraphicsPath())
            {
                // Almond-shaped eye outline
                path.AddBezier(x0, cy, x0 + w * 0.28f, cy - h * 1.1f, x1 - w * 0.28f, cy - h * 1.1f, x1, cy);
                path.AddBezier(x1, cy, x1 - w * 0.28f, cy + h * 1.1f, x0 + w * 0.28f, cy + h * 1.1f, x0, cy);
                path.CloseFigure();
                g.DrawPath(pen, path);

                // Pupil
                float r = 2.5f * scale;
                g.FillEllipse(brush, cx - r, cy - r, r * 2f, r * 2f);

                // Password is currently shown -> draw a slash (click to hide)
                if (_revealed)
                {
                    PointF a = new PointF(x0 + 1.5f * scale, cy + h * 1.05f);
                    PointF b = new PointF(x1 - 1.5f * scale, cy - h * 1.05f);
                    using (var gap = new Pen(BackColor, 3.5f * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawLine(gap, a, b);
                    g.DrawLine(pen, a, b);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tip.Dispose();
            base.Dispose(disposing);
        }
    }
}