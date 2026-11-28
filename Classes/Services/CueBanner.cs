using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace L_HApparel.Classes
{
    /// <summary>
    /// Light-grey placeholder ("cue banner") text shown inside an empty TextBox or editable ComboBox.
    /// It disappears as soon as the user types and comes back when the box is empty again.
    /// Works on single-line, password and multi-line text boxes.
    /// Usage:  CueBanner.Set(txtUsername, "Enter Username");
    ///
    /// Multi-line boxes (Description, Notes, Address) no longer get a Label placed on top of them.
    /// That overlay sat in front of the real text box and interfered with clicking and typing.
    /// The hint is now painted by the text box itself, so nothing can block the input.
    /// </summary>
    public static class CueBanner
    {
        private const int EM_SETCUEBANNER = 0x1501;
        private const int CB_SETCUEBANNER = 0x1703;
        private const int WM_PAINT = 0x000F;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void Set(TextBox textBox, string text)
        {
            if (textBox == null) throw new ArgumentNullException(nameof(textBox));

            // Windows ignores the native cue banner on multi-line boxes, so those paint their own hint.
            if (textBox.Multiline)
            {
                new MultilineHint(textBox, text);
                return;
            }

            // wParam = 1 keeps the hint visible while the box has focus but is still empty.
            Action apply = () =>
            {
                if (textBox.IsHandleCreated)
                    SendMessage(textBox.Handle, EM_SETCUEBANNER, (IntPtr)1, text);
            };

            textBox.HandleCreated += (s, e) => apply();
            apply();
        }

        /// <summary>Placeholder for an editable (DropDown style) ComboBox.</summary>
        public static void Set(ComboBox comboBox, string text)
        {
            if (comboBox == null) throw new ArgumentNullException(nameof(comboBox));

            Action apply = () =>
            {
                if (comboBox.IsHandleCreated)
                    SendMessage(comboBox.Handle, CB_SETCUEBANNER, IntPtr.Zero, text);
            };

            comboBox.HandleCreated += (s, e) => apply();
            apply();
        }

        /// <summary>Draws the grey hint inside an empty multi-line TextBox (no extra controls involved).</summary>
        private sealed class MultilineHint : NativeWindow
        {
            private readonly TextBox _box;
            private readonly string _text;

            public MultilineHint(TextBox box, string text)
            {
                _box = box;
                _text = text ?? string.Empty;

                _box.HandleCreated += (s, e) => Attach();
                _box.HandleDestroyed += (s, e) => Detach();
                _box.Disposed += (s, e) => Detach();
                _box.TextChanged += (s, e) => { if (_box.IsHandleCreated) _box.Invalidate(); };

                if (_box.IsHandleCreated)
                    Attach();
            }

            private void Attach()
            {
                if (Handle == IntPtr.Zero && _box.IsHandleCreated)
                    AssignHandle(_box.Handle);
            }

            private void Detach()
            {
                if (Handle != IntPtr.Zero)
                    ReleaseHandle();
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg != WM_PAINT || _box.IsDisposed || _box.TextLength != 0 || _text.Length == 0)
                    return;

                try
                {
                    using (Graphics g = Graphics.FromHwnd(Handle))
                    {
                        Rectangle r = _box.ClientRectangle;
                        r.Inflate(-2, -1);
                        TextRenderer.DrawText(g, _text, _box.Font, r, SystemColors.GrayText,
                            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                    }
                }
                catch
                {
                    // A hint that fails to paint must never break typing.
                }
            }
        }
    }
}
