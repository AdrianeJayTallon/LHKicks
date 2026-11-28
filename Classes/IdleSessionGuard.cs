using System;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace L_HApparel.Classes
{
    /// <summary>
    /// Watches for user inactivity on one form.
    ///   after warningSeconds idle  -> a warning dialog appears with a live countdown
    ///                                 ("Stay Signed In" / "Logout Now")
    ///   after timeoutSeconds idle  -> the session is logged out automatically
    ///
    /// While the warning is showing, mouse movement does NOT dismiss it (so the buttons can be reached);
    /// only "Stay Signed In" (or Enter / Esc) keeps the session alive.
    ///
    /// Before the logout callback runs, any dialogs / message boxes that are still open are closed,
    /// so the logout never leaves stray windows behind.
    /// Put this file in the Classes folder.
    /// </summary>
    public sealed class IdleSessionGuard : IDisposable
    {
        private const int WM_CLOSE = 0x0010;
        private const int WM_COMMAND = 0x0111;
        private const int IDNO = 7;
        private const int MaxPopupRetries = 6;   // x 500 ms

        private delegate bool EnumThreadWndProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumThreadWindows(uint dwThreadId, EnumThreadWndProc lpfn, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        private readonly Form _owner;
        private readonly int _warningSeconds;
        private readonly int _timeoutSeconds;
        private readonly Action<bool> _onLogout;
        private readonly Func<Form, bool> _keepOpen;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly ActivityFilter _filter;

        private DateTime _lastActivity = DateTime.UtcNow;
        private Form _warning;
        private Label _countdown;
        private bool _started;
        private bool _disposed;
        private bool _finishing;
        private bool _timedOut;
        private int _popupRetries;

        /// <param name="owner">The form being protected.</param>
        /// <param name="onLogout">Called once when the session must end. Argument: true = automatic (timeout), false = user clicked "Logout Now".</param>
        /// <param name="keepOpen">Optional: return true for forms that must NOT be closed on logout (e.g. the hidden login form).</param>
        public IdleSessionGuard(Form owner, int warningSeconds, int timeoutSeconds, Action<bool> onLogout, Func<Form, bool> keepOpen = null)
        {
            if (owner == null) throw new ArgumentNullException("owner");
            if (onLogout == null) throw new ArgumentNullException("onLogout");

            _owner = owner;
            _warningSeconds = warningSeconds;
            _timeoutSeconds = timeoutSeconds;
            _onLogout = onLogout;
            _keepOpen = keepOpen;

            _filter = new ActivityFilter(this);
            _timer = new System.Windows.Forms.Timer { Interval = 500 };
            _timer.Tick += Timer_Tick;
        }

        public void Start()
        {
            if (_started || _disposed)
                return;

            _started = true;
            _lastActivity = DateTime.UtcNow;
            Application.AddMessageFilter(_filter);
            _timer.Start();
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            if (_started)
                Application.RemoveMessageFilter(_filter);

            _timer.Stop();
            _timer.Tick -= Timer_Tick;
            _timer.Dispose();
            CloseWarning();
        }

        // =====================================================================
        //  Activity tracking
        // =====================================================================
        private void NoteActivity()
        {
            // While the warning is up, only its buttons count.
            if (_disposed || _finishing || _warning != null)
                return;

            _lastActivity = DateTime.UtcNow;
        }

        private sealed class ActivityFilter : IMessageFilter
        {
            private readonly IdleSessionGuard _guard;
            private Point _lastPoint = Cursor.Position;

            public ActivityFilter(IdleSessionGuard guard)
            {
                _guard = guard;
            }

            public bool PreFilterMessage(ref Message m)
            {
                switch (m.Msg)
                {
                    case 0x0200:   // WM_MOUSEMOVE - only a real move counts (Windows sends fake ones)
                        {
                            Point p = Cursor.Position;
                            if (p != _lastPoint)
                            {
                                _lastPoint = p;
                                _guard.NoteActivity();
                            }
                            break;
                        }
                    case 0x0100:   // WM_KEYDOWN
                    case 0x0104:   // WM_SYSKEYDOWN
                    case 0x0201:   // WM_LBUTTONDOWN
                    case 0x0204:   // WM_RBUTTONDOWN
                    case 0x0207:   // WM_MBUTTONDOWN
                    case 0x020A:   // WM_MOUSEWHEEL
                        _guard.NoteActivity();
                        break;
                }

                return false;
            }
        }

        // =====================================================================
        //  Timer
        // =====================================================================
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_disposed)
                return;

            if (_owner.IsDisposed)
            {
                Dispose();
                return;
            }

            if (!_owner.IsHandleCreated)
                return;

            if (_finishing)
            {
                // Give open dialogs a moment to close, then log out.
                if (ClosePopups() && ++_popupRetries < MaxPopupRetries)
                    return;

                CompleteLogout();
                return;
            }

            double idle = (DateTime.UtcNow - _lastActivity).TotalSeconds;

            if (idle >= _timeoutSeconds)
            {
                BeginLogout(true);
                return;
            }

            if (idle >= _warningSeconds)
            {
                ShowWarning();
                UpdateCountdown(_timeoutSeconds - idle);
            }
        }

        // =====================================================================
        //  Logout
        // =====================================================================
        private void BeginLogout(bool timedOut)
        {
            if (_finishing || _disposed)
                return;

            _finishing = true;
            _timedOut = timedOut;
            CloseWarning();

            // Nothing else open -> log out right away; otherwise wait for the popups to go away.
            if (!ClosePopups())
                CompleteLogout();
        }

        private void CompleteLogout()
        {
            bool timedOut = _timedOut;
            Action<bool> callback = _onLogout;

            Dispose();   // stops the timer + message filter first, so this can only ever run once
            callback(timedOut);
        }

        // Closes open dialogs (WinForms forms and Windows message boxes / file dialogs).
        // Returns true when something was found, so the caller waits a moment before logging out.
        private bool ClosePopups()
        {
            bool found = false;

            try
            {
                foreach (Form f in Application.OpenForms.Cast<Form>().ToList())
                {
                    if (f == null || f == _owner || f == _warning || f.IsDisposed || !f.TopLevel || !f.Visible)
                        continue;

                    if (_keepOpen != null && _keepOpen(f))
                        continue;

                    found = true;
                    try { f.Close(); } catch { }
                }
            }
            catch
            {
            }

            try
            {
                var name = new StringBuilder(64);
                EnumThreadWndProc callback = delegate (IntPtr hWnd, IntPtr lParam)
                {
                    if (!IsWindowVisible(hWnd))
                        return true;

                    name.Length = 0;
                    GetClassName(hWnd, name, name.Capacity);

                    if (name.ToString() == "#32770")   // standard Windows dialog / MessageBox
                    {
                        found = true;
                        PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                        PostMessage(hWnd, WM_COMMAND, (IntPtr)IDNO, IntPtr.Zero);   // answers "No" on Yes/No boxes
                    }

                    return true;
                };

                EnumThreadWindows(GetCurrentThreadId(), callback, IntPtr.Zero);
                GC.KeepAlive(callback);
            }
            catch
            {
            }

            return found;
        }

        // =====================================================================
        //  Warning dialog
        // =====================================================================
        private void ShowWarning()
        {
            if (_warning != null || _finishing || _disposed)
                return;

            Form parent = Form.ActiveForm;
            if (parent == null || parent.IsDisposed)
                parent = _owner;

            var dlg = new Form
            {
                Text = "Session Timeout Warning",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ControlBox = false,
                ShowInTaskbar = false,
                TopMost = true,
                BackColor = Color.White,
                ClientSize = new Size(440, 226)
            };

            var accent = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Color.FromArgb(220, 38, 38) };

            var title = new Label
            {
                AutoSize = true,
                Text = "Are you still there?",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(24, 22),
                UseMnemonic = false
            };

            var message = new Label
            {
                AutoSize = true,
                Text = "You have been inactive for " + _warningSeconds + " seconds.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(26, 62),
                UseMnemonic = false
            };

            _countdown = new Label
            {
                AutoSize = false,
                Size = new Size(392, 30),
                Text = string.Empty,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 38, 38),
                Location = new Point(26, 92),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            var stay = new Button
            {
                Text = "Stay Signed In",
                Size = new Size(200, 46),
                Location = new Point(24, 148),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            stay.FlatAppearance.BorderSize = 0;
            stay.Click += (s, e) => StaySignedIn();

            var logout = new Button
            {
                Text = "Logout Now",
                Size = new Size(168, 46),
                Location = new Point(248, 148),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            logout.FlatAppearance.BorderSize = 0;
            logout.Click += (s, e) => BeginLogout(false);

            dlg.Controls.Add(accent);
            dlg.Controls.Add(title);
            dlg.Controls.Add(message);
            dlg.Controls.Add(_countdown);
            dlg.Controls.Add(stay);
            dlg.Controls.Add(logout);
            dlg.AcceptButton = stay;   // Enter = stay signed in
            dlg.CancelButton = stay;   // Esc   = stay signed in

            // If the dialog is closed any other way, treat it as "stay signed in".
            dlg.FormClosed += (s, e) =>
            {
                if (ReferenceEquals(_warning, dlg))
                {
                    _warning = null;
                    _countdown = null;
                    _lastActivity = DateTime.UtcNow;
                }
            };

            _warning = dlg;

            try { dlg.Show(parent); }
            catch { dlg.Show(); }

            dlg.Activate();
        }

        private void UpdateCountdown(double remainingSeconds)
        {
            if (_countdown == null || _countdown.IsDisposed)
                return;

            int secs = Math.Max(0, (int)Math.Ceiling(remainingSeconds));
            _countdown.Text = "You will be logged out in " + secs + (secs == 1 ? " second." : " seconds.");
        }

        private void StaySignedIn()
        {
            CloseWarning();
            _lastActivity = DateTime.UtcNow;
        }

        private void CloseWarning()
        {
            Form w = _warning;
            _warning = null;
            _countdown = null;

            if (w != null && !w.IsDisposed)
            {
                try { w.Close(); } catch { }
            }
        }
    }
}
