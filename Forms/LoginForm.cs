using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public partial class LoginForm : Form
    {
        private const int MaxAttempts = 5;
        private int _attemptsLeft = MaxAttempts;
        private DateTime _lockoutTime = DateTime.MinValue;
        private readonly PasswordEyeToggle _passwordEye;
        private Form _sessionForm;

        public LoginForm()
        {
            InitializeComponent();

            // Enter key triggers LOGIN from either text box.
            AcceptButton = btnLogin;

            // Eye icon inside the password box (same control used on the other screens).
            _passwordEye = PasswordEyeToggle.Attach(txtPassword);

            // Placeholder text inside the empty boxes.
            CueBanner.Set(txtUsername, "Enter Username");
            CueBanner.Set(txtPassword, "Enter Password");

            pnlBrand.Paint += PnlBrand_Paint;
        }

        // Decorative red / white stripes at the bottom of the brand panel.
        private void PnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = pnlBrand.Width;
            int h = pnlBrand.Height;

            using (var white = new SolidBrush(Color.FromArgb(40, 40, 46)))
            using (var red = new SolidBrush(Color.FromArgb(220, 38, 38)))
            {
                g.FillRectangle(white, 0, h - 150, (int)(w * 0.62), 8);
                g.FillRectangle(red, (int)(w * 0.30), h - 126, (int)(w * 0.70), 14);
                g.FillRectangle(white, 0, h - 96, (int)(w * 0.80), 8);
                g.FillRectangle(red, 0, h - 72, (int)(w * 0.45), 14);
                g.FillRectangle(white, (int)(w * 0.20), h - 42, (int)(w * 0.80), 8);
                g.FillRectangle(red, (int)(w * 0.55), h - 18, (int)(w * 0.45), 18);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_sessionForm != null)
                return;   // a session is already open - never start a second one

            if (DateTime.Now < _lockoutTime)
            {
                double remaining = (_lockoutTime - DateTime.Now).TotalSeconds;
                MessageBox.Show("Too many failed attempts. Try again in " + Math.Ceiling(remaining) + " seconds.",
                    "Locked Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hash = Sha256Hash(pass);

            bool found = false;
            int userId = 0;
            string fullName = string.Empty;
            string role = "owner";
            int forceChange = 0;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = new MySqlCommand(
                    "SELECT id, last_name, first_name, middle_name, full_name, role, force_password_change FROM users WHERE username=@username AND password_hash=@password AND is_active=1",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@username", user);
                    cmd.Parameters.AddWithValue("@password", hash);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;
                            userId = Convert.ToInt32(reader["id"]);
                            string lastName = reader["last_name"] == DBNull.Value ? "" : reader["last_name"].ToString();
                            string firstName = reader["first_name"] == DBNull.Value ? "" : reader["first_name"].ToString();
                            string middleName = reader["middle_name"] == DBNull.Value ? "" : reader["middle_name"].ToString();
                            fullName = reader["full_name"] == DBNull.Value ? "" : reader["full_name"].ToString();

                            if (!string.IsNullOrEmpty(lastName) && !string.IsNullOrEmpty(firstName))
                                fullName = (lastName + ", " + firstName + " " + middleName).Trim();

                            role = reader["role"] == DBNull.Value ? "owner" : reader["role"].ToString();
                            forceChange = reader["force_password_change"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["force_password_change"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!found)
            {
                OnLoginFailed();
                return;
            }

            _attemptsLeft = MaxAttempts;

            try
            {
                var permissions = DatabaseHelper.GetUserPermissions(userId, role);
                DatabaseHelper.ClockInUser(userId);
                DatabaseHelper.LogUserActivity(userId, "Logged In", "Signed in successfully.");

                if (forceChange == 1)
                    StartSession(new PasswordChangeForm(userId, fullName, role, isFirstTimeLogin: true));
                else
                    StartSession(new MainForm(userId, fullName, role, permissions));
            }
            catch (Exception ex)
            {
                _sessionForm = null;
                Show();
                MessageBox.Show("Unable to open your session:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  Session flow: this one login window is hidden while a session form
        //  (MainForm / PasswordChangeForm) is open, and shown again on logout.
        // =====================================================================
        private void StartSession(Form session)
        {
            _sessionForm = session;
            session.FormClosed += SessionForm_FormClosed;

            txtPassword.Clear();
            Hide();
            session.Show();
        }

        private void SessionForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form closed = sender as Form;
            if (closed != null)
                closed.FormClosed -= SessionForm_FormClosed;

            if (ReferenceEquals(closed, _sessionForm))
                _sessionForm = null;

            // The application is shutting down.
            if (IsDisposed || Disposing)
                return;

            // First-login password window.
            PasswordChangeForm passwordForm = closed as PasswordChangeForm;
            if (passwordForm != null)
            {
                if (passwordForm.PasswordChanged)
                {
                    // Password saved: open the main window as the next session of THIS login window,
                    // so an idle timeout or Logout comes back to the login screen.
                    OpenMainSession(passwordForm.UserId, passwordForm.FullName, passwordForm.Role);
                    return;
                }

                if (passwordForm.LogoutRequested)
                {
                    ReturnToLogin();
                    return;
                }
            }

            MainForm main = closed as MainForm;
            if (main != null && main.LogoutRequested)
            {
                ReturnToLogin();
                return;
            }

            // Session window was closed normally (X button / Exit) -> close the application.
            Application.Exit();
        }

        private void OpenMainSession(int userId, string fullName, string role)
        {
            try
            {
                var permissions = DatabaseHelper.GetUserPermissions(userId, role);
                StartSession(new MainForm(userId, fullName, role, permissions));
            }
            catch (Exception ex)
            {
                _sessionForm = null;
                ReturnToLogin();
                MessageBox.Show("Unable to open your session:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Shows THIS login window again (never creates a new one).
        private void ReturnToLogin()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            _passwordEye.Revealed = false;
            _attemptsLeft = MaxAttempts;

            Show();
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;

            Activate();
            txtUsername.Focus();
        }

        private void OnLoginFailed()
        {
            _attemptsLeft--;
            if (_attemptsLeft <= 0)
            {
                _lockoutTime = DateTime.Now.AddSeconds(30);
                _attemptsLeft = MaxAttempts;
                MessageBox.Show("Too many failed attempts. Locked for 30 seconds.",
                    "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtPassword.Clear();
            txtPassword.Focus();
        }

        private static string Sha256Hash(string input)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblBrand_Click(object sender, EventArgs e)
        {

        }
    }
}
