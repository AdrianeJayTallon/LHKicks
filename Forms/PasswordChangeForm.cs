using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public partial class PasswordChangeForm : Form
    {
        // Idle rules (same as MainForm): warning after 30 s without activity, automatic logout 30 s after the warning.
        private const int IdleWarningSeconds = 30;
        private const int IdleTimeoutSeconds = 60;

        // (Not called "Margin" any more: that name hid Control.Margin and caused a compiler warning.)
        private const int FormMargin = 32;
        private const int FieldWidth = 416;

        private readonly int _userId;
        private readonly string _fullName;
        private readonly string _role;
        private readonly bool _requireCurrentPassword;
        private readonly IdleSessionGuard _idleGuard;

        private string _currentPasswordHash;
        private string _username;
        private bool _logoutInProgress;

        private Panel _strengthTrack;
        private Panel _strengthFill;

        // ---- Read by LoginForm when this window closes ----
        public int UserId { get { return _userId; } }
        public string FullName { get { return _fullName; } }
        public string Role { get { return _role; } }

        /// <summary>True when the password was changed. LoginForm then opens the main window.</summary>
        public bool PasswordChanged { get; private set; }

        /// <summary>True when the session ended (idle timeout or "Logout Now"). LoginForm then shows the login screen again.</summary>
        public bool LogoutRequested { get; private set; }

        public PasswordChangeForm(int userId, string fullName, string role, bool isFirstTimeLogin = false)
        {
            InitializeComponent();
            _userId = userId;
            _fullName = fullName;
            _role = role;
            _requireCurrentPassword = !isFirstTimeLogin;

            // Same idle guard (warning dialog with countdown) that the main window uses.
            _idleGuard = new IdleSessionGuard(
                this,
                IdleWarningSeconds,
                IdleTimeoutSeconds,
                timedOut => LogoutToLogin(timedOut
                    ? "Automatically logged out after " + IdleTimeoutSeconds + " seconds of inactivity."
                    : "Logged out from the inactivity warning."),
                form => form is LoginForm);

            Load += PasswordChangeForm_Load;
            FormClosed += PasswordChangeForm_FormClosed;
            LoadCurrentPasswordHash();

            BuildLayout();
            AcceptButton = btnChangePassword;

            // Eye icon inside each password box.
            PasswordEyeToggle.Attach(txtCurrentPassword);
            PasswordEyeToggle.Attach(txtNewPassword);
            PasswordEyeToggle.Attach(txtConfirmPassword);

            // Placeholder text inside the empty boxes.
            CueBanner.Set(txtCurrentPassword, "Enter current password");
            CueBanner.Set(txtNewPassword, "Enter new password");
            CueBanner.Set(txtConfirmPassword, "Re-enter new password");
        }

        // =====================================================================
        //  Layout (current-password row is hidden on first-time login)
        // =====================================================================
        private void BuildLayout()
        {
            // Red accent line under the header.
            var accent = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 4,
                BackColor = Color.FromArgb(220, 38, 38)
            };
            panelHeader.Controls.Add(accent);

            _strengthTrack = new Panel
            {
                Size = new Size(FieldWidth, 6),
                BackColor = Color.FromArgb(226, 232, 240)
            };
            _strengthFill = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(0, 6),
                BackColor = Color.Gray
            };
            _strengthTrack.Controls.Add(_strengthFill);
            Controls.Add(_strengthTrack);

            int y = 112;

            if (_requireCurrentPassword)
            {
                PlaceField(lblCurrentPassword, label1, txtCurrentPassword, y);
                y += 72;
            }
            else
            {
                lblCurrentPassword.Visible = false;
                label1.Visible = false;
                txtCurrentPassword.Visible = false;
            }

            PlaceField(lblNewPassword, label2, txtNewPassword, y);
            y += 72;

            PlaceField(lblConfirmPassword, label3, txtConfirmPassword, y);
            y += 72;

            _strengthTrack.Location = new Point(FormMargin, y);
            lblStrength.Location = new Point(FormMargin, y + 12);
            y += 52;

            btnChangePassword.SetBounds(FormMargin, y, 270, 44);
            btnExit.SetBounds(FormMargin + 280, y, FieldWidth - 280, 44);
            y += 44 + FormMargin;

            ClientSize = new Size(FormMargin * 2 + FieldWidth, y);
            UpdatePasswordStrengthIndicator();
        }

        private static void PlaceField(Label label, Label asterisk, TextBox box, int y)
        {
            label.Location = new Point(FormMargin, y);
            Size size = TextRenderer.MeasureText(label.Text, label.Font);
            asterisk.Location = new Point(FormMargin + size.Width - 2, y);
            box.SetBounds(FormMargin, y + 24, FieldWidth, box.Height);
        }

        // =====================================================================
        //  Idle session handling (shared IdleSessionGuard)
        // =====================================================================
        private void PasswordChangeForm_Load(object sender, EventArgs e)
        {
            var tip = new ToolTip { AutoPopDelay = 15000, InitialDelay = 300 };
            tip.SetToolTip(txtNewPassword, PasswordPolicy.RequirementsText);
            tip.SetToolTip(lblStrength, PasswordPolicy.RequirementsText);

            _idleGuard.Start();
        }

        private void PasswordChangeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _idleGuard.Dispose();
        }

        // Ends the session: clocks the user out and CLOSES this window.
        // The original LoginForm then shows itself again (see LoginForm.SessionForm_FormClosed).
        private void LogoutToLogin(string details)
        {
            if (_logoutInProgress)
                return;

            _logoutInProgress = true;
            _idleGuard.Dispose();

            try
            {
                DatabaseHelper.ClockOutUser(_userId, resetCashOnHand: false);
                DatabaseHelper.LogUserActivity(_userId, "Logged Out", details);
            }
            catch
            {
            }

            LogoutRequested = true;
            Close();
        }

        // =====================================================================
        //  Data / password logic
        // =====================================================================
        private void LoadCurrentPasswordHash()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    using (var cmd = new MySqlCommand(
                        "SELECT password_hash, username FROM users WHERE id=@id",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _userId);
                        conn.Open();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _currentPasswordHash = reader["password_hash"] == DBNull.Value ? "" : reader["password_hash"].ToString();
                                _username = reader["username"] == DBNull.Value ? "" : reader["username"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Sha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }

        private void UpdatePasswordStrengthIndicator()
        {
            if (_strengthFill == null || _strengthTrack == null)
                return;

            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                lblStrength.Text = "Password Strength: None";
                lblStrength.ForeColor = Color.Gray;
                _strengthFill.Width = 0;
                return;
            }

            int strength = PasswordPolicy.GetStrength(txtNewPassword.Text, _username);
            Color[] strengthColors =
            {
                Color.Gray,
                Color.FromArgb(220, 38, 38),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(22, 163, 74)
            };

            int index = Math.Max(0, Math.Min(4, strength));
            lblStrength.Text = "Password Strength: " + PasswordPolicy.GetStrengthLabel(index);
            lblStrength.ForeColor = strengthColors[index];
            _strengthFill.BackColor = strengthColors[index];
            _strengthFill.Width = _strengthTrack.Width * index / 4;
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (_requireCurrentPassword && string.IsNullOrEmpty(currentPassword))
            {
                MessageBox.Show("Please enter your current password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPassword.Focus();
                return;
            }

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Please enter a new password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            var policyErrors = PasswordPolicy.Validate(newPassword, _username, _requireCurrentPassword ? currentPassword : null);
            if (policyErrors.Count > 0)
            {
                MessageBox.Show("Your new password does not meet the requirements:\n\n" +
                    PasswordPolicy.FormatErrors(policyErrors),
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Password confirmation does not match the new password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            if (_requireCurrentPassword)
            {
                string currentPasswordHash = Sha256Hash(currentPassword);
                if (currentPasswordHash != _currentPasswordHash)
                {
                    MessageBox.Show("Current password is incorrect.", "Authentication Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCurrentPassword.Focus();
                    return;
                }

                if (newPassword == currentPassword)
                {
                    MessageBox.Show("New password cannot be the same as current password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPassword.Focus();
                    return;
                }
            }

            try
            {
                string newPasswordHash = Sha256Hash(newPassword);
                if (!DatabaseHelper.UpdateUserPassword(_userId, newPasswordHash))
                {
                    MessageBox.Show("Unable to update the password. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DatabaseHelper.LogUserActivity(_userId, "Password Updated", "Changed password successfully.");

                // Stop the idle watcher first so it cannot log the user out while the message is showing.
                _idleGuard.Dispose();

                MessageBox.Show("Password changed successfully! You will now be logged into your dashboard.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // LoginForm sees PasswordChanged = true and opens the main window as the new session,
                // so idle logout and Logout always return to the same login screen.
                PasswordChanged = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating password: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordStrengthIndicator();
        }
    }
}
