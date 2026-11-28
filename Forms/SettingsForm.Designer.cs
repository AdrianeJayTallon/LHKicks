using System;
using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabSettings;
        private TabPage tabAccount;
        private TabPage tabPrivacy;
        private TabPage tabMyActivities;
        private TabPage tabAbout;

        private Label lblTitle;
        private Label lblAccountHint;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblAttendanceTitle;
        private Label lblAttendanceStatus;
        private Button btnTimeIn;
        private Button btnTimeOut;
        private Label lblBackupDatabase;
        private TextBox txtBackupDatabase;
        private Button btnBackupDatabase;

        private Label lblPrivacyTitle;
        private Label lblPrivacyHint;
        private Label lblCurrentPassword;
        private TextBox txtCurrentPassword;
        private Label lblNewPassword;
        private TextBox txtNewPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowPasswords;
        private Button btnChangePassword;

        private Label lblActivityTitle;
        private Label lblActivitySearch;
        private TextBox txtActivitySearch;
        private DataGridView dgvMyActivities;

        private Label lblAboutTitle;
        private TextBox txtAbout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Color ink = Color.FromArgb(17, 24, 39);
            Color muted = Color.FromArgb(100, 116, 139);
            Color label = Color.FromArgb(55, 65, 81);

            this.tabSettings = new TabControl();
            this.tabAccount = new TabPage();
            this.tabPrivacy = new TabPage();
            this.tabMyActivities = new TabPage();
            this.tabAbout = new TabPage();

            this.lblTitle = new Label();
            this.lblAccountHint = new Label();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblAttendanceTitle = new Label();
            this.lblAttendanceStatus = new Label();
            this.btnTimeIn = new Button();
            this.btnTimeOut = new Button();
            this.lblBackupDatabase = new Label();
            this.txtBackupDatabase = new TextBox();
            this.btnBackupDatabase = new Button();

            this.lblPrivacyTitle = new Label();
            this.lblPrivacyHint = new Label();
            this.lblCurrentPassword = new Label();
            this.txtCurrentPassword = new TextBox();
            this.lblNewPassword = new Label();
            this.txtNewPassword = new TextBox();
            this.lblConfirmPassword = new Label();
            this.txtConfirmPassword = new TextBox();
            this.chkShowPasswords = new CheckBox();
            this.btnChangePassword = new Button();

            this.lblActivityTitle = new Label();
            this.lblActivitySearch = new Label();
            this.txtActivitySearch = new TextBox();
            this.dgvMyActivities = new DataGridView();

            this.lblAboutTitle = new Label();
            this.txtAbout = new TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMyActivities)).BeginInit();
            this.tabSettings.SuspendLayout();
            this.tabAccount.SuspendLayout();
            this.tabPrivacy.SuspendLayout();
            this.tabMyActivities.SuspendLayout();
            this.tabAbout.SuspendLayout();
            this.SuspendLayout();

            // ---------- Tab control (owner-drawn tabs, see tabSettings_DrawItem) ----------
            this.tabSettings.Dock = DockStyle.Fill;
            this.tabSettings.DrawMode = TabDrawMode.OwnerDrawFixed;
            this.tabSettings.Font = new Font("Segoe UI", 10F);
            this.tabSettings.ItemSize = new Size(170, 40);
            this.tabSettings.Location = new Point(14, 14);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.SelectedIndex = 0;
            this.tabSettings.SizeMode = TabSizeMode.Fixed;
            this.tabSettings.Size = new Size(872, 592);
            this.tabSettings.DrawItem += new DrawItemEventHandler(this.tabSettings_DrawItem);

            // ---------- Account ----------
            this.tabAccount.BackColor = Color.White;
            this.tabAccount.Controls.Add(this.lblTitle);
            this.tabAccount.Controls.Add(this.lblAccountHint);
            this.tabAccount.Controls.Add(this.lblFullName);
            this.tabAccount.Controls.Add(this.txtFullName);
            this.tabAccount.Controls.Add(this.lblAttendanceTitle);
            this.tabAccount.Controls.Add(this.lblAttendanceStatus);
            this.tabAccount.Controls.Add(this.btnTimeIn);
            this.tabAccount.Controls.Add(this.btnTimeOut);
            this.tabAccount.Controls.Add(this.lblBackupDatabase);
            this.tabAccount.Controls.Add(this.txtBackupDatabase);
            this.tabAccount.Controls.Add(this.btnBackupDatabase);
            this.tabAccount.Location = new Point(4, 44);
            this.tabAccount.Name = "tabAccount";
            this.tabAccount.Padding = new Padding(18);
            this.tabAccount.Size = new Size(864, 544);
            this.tabAccount.Text = "Account";
            this.tabAccount.UseVisualStyleBackColor = false;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Text = "Account Settings";
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = ink;
            this.lblTitle.Location = new Point(25, 18);
            this.lblTitle.UseMnemonic = false;

            this.lblAccountHint.AutoSize = true;
            this.lblAccountHint.Text = "Your profile and daily attendance.";
            this.lblAccountHint.Font = new Font("Segoe UI", 9F);
            this.lblAccountHint.ForeColor = muted;
            this.lblAccountHint.Location = new Point(28, 56);
            this.lblAccountHint.UseMnemonic = false;

            this.lblFullName.AutoSize = true;
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblFullName.ForeColor = label;
            this.lblFullName.Location = new Point(25, 92);
            this.lblFullName.UseMnemonic = false;

            this.txtFullName.Font = new Font("Segoe UI", 10.5F);
            this.txtFullName.Location = new Point(25, 114);
            this.txtFullName.Size = new Size(470, 27);
            this.txtFullName.BorderStyle = BorderStyle.FixedSingle;
            this.txtFullName.ReadOnly = true;
            this.txtFullName.BackColor = Color.FromArgb(243, 244, 246);
            this.txtFullName.ForeColor = ink;
            this.txtFullName.TabStop = false;

            this.lblAttendanceTitle.AutoSize = true;
            this.lblAttendanceTitle.Text = "Staff Attendance";
            this.lblAttendanceTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblAttendanceTitle.ForeColor = ink;
            this.lblAttendanceTitle.Location = new Point(25, 178);
            this.lblAttendanceTitle.UseMnemonic = false;

            this.lblAttendanceStatus.AutoSize = true;
            this.lblAttendanceStatus.Text = "Current status: Clocked out.";
            this.lblAttendanceStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblAttendanceStatus.ForeColor = muted;
            this.lblAttendanceStatus.Location = new Point(27, 212);
            this.lblAttendanceStatus.UseMnemonic = false;

            this.btnTimeIn.Text = "TIME IN";
            this.btnTimeIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnTimeIn.BackColor = Color.FromArgb(22, 163, 74);
            this.btnTimeIn.ForeColor = Color.White;
            this.btnTimeIn.Size = new Size(130, 40);
            this.btnTimeIn.Location = new Point(25, 246);
            this.btnTimeIn.FlatStyle = FlatStyle.Flat;
            this.btnTimeIn.FlatAppearance.BorderSize = 0;
            this.btnTimeIn.UseVisualStyleBackColor = false;
            this.btnTimeIn.Cursor = Cursors.Hand;
            this.btnTimeIn.Click += new System.EventHandler(this.btnTimeIn_Click);

            this.btnTimeOut.Text = "TIME OUT";
            this.btnTimeOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnTimeOut.BackColor = Color.FromArgb(220, 38, 38);
            this.btnTimeOut.ForeColor = Color.White;
            this.btnTimeOut.Size = new Size(130, 40);
            this.btnTimeOut.Location = new Point(165, 246);
            this.btnTimeOut.FlatStyle = FlatStyle.Flat;
            this.btnTimeOut.FlatAppearance.BorderSize = 0;
            this.btnTimeOut.UseVisualStyleBackColor = false;
            this.btnTimeOut.Cursor = Cursors.Hand;
            this.btnTimeOut.Click += new System.EventHandler(this.btnTimeOut_Click);

            this.lblBackupDatabase.AutoSize = true;
            this.lblBackupDatabase.Text = "Backup file name";
            this.lblBackupDatabase.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBackupDatabase.ForeColor = label;
            this.lblBackupDatabase.Location = new Point(25, 324);
            this.lblBackupDatabase.UseMnemonic = false;
            this.lblBackupDatabase.Visible = false;

            this.txtBackupDatabase.Font = new Font("Segoe UI", 10.5F);
            this.txtBackupDatabase.Location = new Point(25, 346);
            this.txtBackupDatabase.Size = new Size(380, 27);
            this.txtBackupDatabase.BorderStyle = BorderStyle.FixedSingle;
            this.txtBackupDatabase.ForeColor = ink;
            this.txtBackupDatabase.Text = "lh_apparel_backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql";
            this.txtBackupDatabase.Visible = false;

            this.btnBackupDatabase.Text = "BACKUP DATABASE";
            this.btnBackupDatabase.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBackupDatabase.BackColor = Color.Black;
            this.btnBackupDatabase.ForeColor = Color.White;
            this.btnBackupDatabase.Size = new Size(190, 40);
            this.btnBackupDatabase.Location = new Point(25, 386);
            this.btnBackupDatabase.FlatStyle = FlatStyle.Flat;
            this.btnBackupDatabase.FlatAppearance.BorderSize = 0;
            this.btnBackupDatabase.UseVisualStyleBackColor = false;
            this.btnBackupDatabase.Cursor = Cursors.Hand;
            this.btnBackupDatabase.Visible = false;
            this.btnBackupDatabase.Click += new System.EventHandler(this.btnBackupDatabase_Click);

            // ---------- Privacy & Security ----------
            this.tabPrivacy.BackColor = Color.White;
            this.tabPrivacy.Controls.Add(this.lblPrivacyTitle);
            this.tabPrivacy.Controls.Add(this.lblPrivacyHint);
            this.tabPrivacy.Controls.Add(this.lblCurrentPassword);
            this.tabPrivacy.Controls.Add(this.txtCurrentPassword);
            this.tabPrivacy.Controls.Add(this.lblNewPassword);
            this.tabPrivacy.Controls.Add(this.txtNewPassword);
            this.tabPrivacy.Controls.Add(this.lblConfirmPassword);
            this.tabPrivacy.Controls.Add(this.txtConfirmPassword);
            this.tabPrivacy.Controls.Add(this.chkShowPasswords);
            this.tabPrivacy.Controls.Add(this.btnChangePassword);
            this.tabPrivacy.Location = new Point(4, 44);
            this.tabPrivacy.Name = "tabPrivacy";
            this.tabPrivacy.Padding = new Padding(18);
            this.tabPrivacy.Size = new Size(864, 544);
            this.tabPrivacy.Text = "Privacy & Security";
            this.tabPrivacy.UseVisualStyleBackColor = false;

            this.lblPrivacyTitle.AutoSize = true;
            this.lblPrivacyTitle.Text = "Privacy & Security";
            this.lblPrivacyTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblPrivacyTitle.ForeColor = ink;
            this.lblPrivacyTitle.Location = new Point(25, 18);
            this.lblPrivacyTitle.UseMnemonic = false;

            this.lblPrivacyHint.AutoSize = true;
            this.lblPrivacyHint.Text = "Choose a new password of at least 6 characters.";
            this.lblPrivacyHint.Font = new Font("Segoe UI", 9F);
            this.lblPrivacyHint.ForeColor = muted;
            this.lblPrivacyHint.Location = new Point(28, 56);
            this.lblPrivacyHint.UseMnemonic = false;

            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Text = "Current password";
            this.lblCurrentPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCurrentPassword.ForeColor = label;
            this.lblCurrentPassword.Location = new Point(25, 96);
            this.lblCurrentPassword.UseMnemonic = false;

            this.txtCurrentPassword.Font = new Font("Segoe UI", 10.5F);
            this.txtCurrentPassword.Location = new Point(25, 118);
            this.txtCurrentPassword.Size = new Size(430, 27);
            this.txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtCurrentPassword.UseSystemPasswordChar = true;

            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Text = "New password";
            this.lblNewPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblNewPassword.ForeColor = label;
            this.lblNewPassword.Location = new Point(25, 164);
            this.lblNewPassword.UseMnemonic = false;

            this.txtNewPassword.Font = new Font("Segoe UI", 10.5F);
            this.txtNewPassword.Location = new Point(25, 186);
            this.txtNewPassword.Size = new Size(430, 27);
            this.txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtNewPassword.UseSystemPasswordChar = true;

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Text = "Confirm new password";
            this.lblConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = label;
            this.lblConfirmPassword.Location = new Point(25, 232);
            this.lblConfirmPassword.UseMnemonic = false;

            this.txtConfirmPassword.Font = new Font("Segoe UI", 10.5F);
            this.txtConfirmPassword.Location = new Point(25, 254);
            this.txtConfirmPassword.Size = new Size(430, 27);
            this.txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.chkShowPasswords.AutoSize = true;
            this.chkShowPasswords.Text = "Show passwords";
            this.chkShowPasswords.Font = new Font("Segoe UI", 9F);
            this.chkShowPasswords.ForeColor = label;
            this.chkShowPasswords.Cursor = Cursors.Hand;
            this.chkShowPasswords.Location = new Point(25, 296);
            this.chkShowPasswords.UseMnemonic = false;
            this.chkShowPasswords.CheckedChanged += new System.EventHandler(this.chkShowPasswords_CheckedChanged);

            this.btnChangePassword.Text = "CHANGE PASSWORD";
            this.btnChangePassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnChangePassword.Location = new Point(25, 336);
            this.btnChangePassword.Size = new Size(200, 40);
            this.btnChangePassword.BackColor = Color.Black;
            this.btnChangePassword.ForeColor = Color.White;
            this.btnChangePassword.FlatStyle = FlatStyle.Flat;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Cursor = Cursors.Hand;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);

            // ---------- My Activities ----------
            this.tabMyActivities.BackColor = Color.White;
            this.tabMyActivities.Location = new Point(4, 44);
            this.tabMyActivities.Name = "tabMyActivities";
            this.tabMyActivities.Padding = new Padding(18);
            this.tabMyActivities.Size = new Size(864, 544);
            this.tabMyActivities.Text = "My Activities";
            this.tabMyActivities.UseVisualStyleBackColor = false;

            this.lblActivityTitle.AutoSize = true;
            this.lblActivityTitle.Text = "Recent Activity";
            this.lblActivityTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblActivityTitle.ForeColor = ink;
            this.lblActivityTitle.Location = new Point(25, 14);
            this.lblActivityTitle.UseMnemonic = false;

            this.lblActivitySearch.AutoSize = true;
            this.lblActivitySearch.Text = "SEARCH ACTIVITY";
            this.lblActivitySearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblActivitySearch.ForeColor = muted;
            this.lblActivitySearch.Location = new Point(27, 58);
            this.lblActivitySearch.UseMnemonic = false;

            this.txtActivitySearch.Font = new Font("Segoe UI", 10.5F);
            this.txtActivitySearch.Location = new Point(25, 80);
            this.txtActivitySearch.Size = new Size(260, 27);
            this.txtActivitySearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.txtActivitySearch.BorderStyle = BorderStyle.FixedSingle;
            this.txtActivitySearch.ForeColor = ink;
            this.txtActivitySearch.TextChanged += new System.EventHandler(this.txtActivitySearch_TextChanged);

            this.dgvMyActivities.AllowUserToAddRows = false;
            this.dgvMyActivities.AllowUserToDeleteRows = false;
            this.dgvMyActivities.AllowUserToResizeRows = false;
            this.dgvMyActivities.AutoGenerateColumns = true;
            this.dgvMyActivities.BackgroundColor = Color.White;
            this.dgvMyActivities.BorderStyle = BorderStyle.None;
            this.dgvMyActivities.Location = new Point(300, 60);
            this.dgvMyActivities.Name = "dgvMyActivities";
            this.dgvMyActivities.ReadOnly = true;
            this.dgvMyActivities.RowHeadersVisible = false;
            this.dgvMyActivities.Size = new Size(540, 430);
            this.dgvMyActivities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvMyActivities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyActivities.MultiSelect = false;

            this.tabMyActivities.Controls.Add(this.lblActivityTitle);
            this.tabMyActivities.Controls.Add(this.lblActivitySearch);
            this.tabMyActivities.Controls.Add(this.txtActivitySearch);
            this.tabMyActivities.Controls.Add(this.dgvMyActivities);

            // ---------- About ----------
            this.tabAbout.BackColor = Color.White;
            this.tabAbout.Controls.Add(this.lblAboutTitle);
            this.tabAbout.Controls.Add(this.txtAbout);
            this.tabAbout.Location = new Point(4, 44);
            this.tabAbout.Name = "tabAbout";
            this.tabAbout.Padding = new Padding(18);
            this.tabAbout.Size = new Size(864, 544);
            this.tabAbout.Text = "About";
            this.tabAbout.UseVisualStyleBackColor = false;

            this.lblAboutTitle.AutoSize = true;
            this.lblAboutTitle.Text = "About L&HKicks";
            this.lblAboutTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblAboutTitle.ForeColor = ink;
            this.lblAboutTitle.Location = new Point(25, 18);
            this.lblAboutTitle.UseMnemonic = false;

            this.txtAbout.Multiline = true;
            this.txtAbout.ReadOnly = true;
            this.txtAbout.Font = new Font("Segoe UI", 10.5F);
            this.txtAbout.Location = new Point(25, 70);
            this.txtAbout.Size = new Size(580, 250);
            this.txtAbout.BorderStyle = BorderStyle.FixedSingle;
            this.txtAbout.BackColor = Color.FromArgb(248, 250, 252);
            this.txtAbout.ForeColor = ink;
            this.txtAbout.TabStop = false;
            this.txtAbout.Text = "L&HKicks\r\n\r\nInventory and sales management for daily operations.\r\n\r\nFeatures include product catalog management, sales tracking, attendance logging, and user management.\r\n\r\nThis version is designed to help staff manage store operations efficiently and securely.";

            // ---------- Form ----------
            this.tabSettings.Controls.Add(this.tabAccount);
            this.tabSettings.Controls.Add(this.tabPrivacy);
            this.tabSettings.Controls.Add(this.tabMyActivities);
            this.tabSettings.Controls.Add(this.tabAbout);

            this.Controls.Add(this.tabSettings);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(244, 246, 248);
            this.ClientSize = new Size(900, 620);
            this.Name = "SettingsForm";
            this.Padding = new Padding(14);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Settings";

            ((System.ComponentModel.ISupportInitialize)(this.dgvMyActivities)).EndInit();
            this.tabSettings.ResumeLayout(false);
            this.tabAccount.ResumeLayout(false);
            this.tabAccount.PerformLayout();
            this.tabPrivacy.ResumeLayout(false);
            this.tabPrivacy.PerformLayout();
            this.tabMyActivities.ResumeLayout(false);
            this.tabMyActivities.PerformLayout();
            this.tabAbout.ResumeLayout(false);
            this.tabAbout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
