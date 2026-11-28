using L_HApparel.Classes;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    /// <summary>
    /// Adds the "Max Product Limit" tab to Settings (Owner and Admin only).
    /// This is a second part of SettingsForm; SettingsForm.cs does not need to change.
    /// Put this file in the Forms folder.
    /// </summary>
    public partial class SettingsForm
    {
        private TabPage tabMaxLimit;
        private TextBox txtMaxLimit;
        private Label lblMaxLimitCurrent;
        private Label lblMaxLimitError;
        private Button btnSaveMaxLimit;
        private bool _maxLimitTextBusy;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AddMaxProductLimitTab();
        }

        private void AddMaxProductLimitTab()
        {
            if (tabMaxLimit != null)
                return;

            // Staff never get this tab at all.
            bool allowed;
            try { allowed = ProductLimitSettings.CanManage(_userId); }
            catch { allowed = false; }

            if (!allowed)
                return;

            tabMaxLimit = new TabPage
            {
                BackColor = Color.White,
                Padding = new Padding(18),
                Text = "Max Product Limit",
                UseVisualStyleBackColor = false
            };

            var title = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Ink,
                Location = new Point(25, 18),
                Text = "Max Product Limit",
                UseMnemonic = false
            };

            var hint = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Muted,
                Location = new Point(28, 56),
                Text = "Highest stock a single product (all sizes together) may hold. Enter 0 for no limit.",
                UseMnemonic = false
            };

            lblMaxLimitCurrent = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Good,
                Location = new Point(25, 92),
                UseMnemonic = false
            };

            var fieldLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TextLabel,
                Location = new Point(25, 132),
                Text = "Maximum stock per product (pcs)",
                UseMnemonic = false
            };

            txtMaxLimit = new TextBox
            {
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(25, 154),
                Size = new Size(200, 27),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = Ink,
                MaxLength = 7
            };
            CueBanner.Set(txtMaxLimit, "e.g. 500 (0 = no limit)");

            lblMaxLimitError = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(153, 27, 27),
                Location = new Point(25, 194),
                Visible = false,
                UseMnemonic = false
            };

            btnSaveMaxLimit = new Button
            {
                Text = "SAVE LIMIT",
                Location = new Point(25, 230),
                Size = new Size(200, 40),
                Cursor = Cursors.Hand
            };
            StyleButton(btnSaveMaxLimit, Color.Black, Color.White, 10F);
            btnSaveMaxLimit.Click += btnSaveMaxLimit_Click;

            txtMaxLimit.KeyPress += (s, ev) =>
            {
                if (!char.IsControl(ev.KeyChar) && !char.IsDigit(ev.KeyChar))
                    ev.Handled = true;
            };
            txtMaxLimit.TextChanged += (s, ev) => OnMaxLimitTextChanged();
            txtMaxLimit.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                {
                    ev.SuppressKeyPress = true;
                    if (btnSaveMaxLimit.Enabled)
                        btnSaveMaxLimit_Click(btnSaveMaxLimit, EventArgs.Empty);
                }
            };

            tabMaxLimit.Controls.Add(title);
            tabMaxLimit.Controls.Add(hint);
            tabMaxLimit.Controls.Add(lblMaxLimitCurrent);
            tabMaxLimit.Controls.Add(fieldLabel);
            tabMaxLimit.Controls.Add(txtMaxLimit);
            tabMaxLimit.Controls.Add(lblMaxLimitError);
            tabMaxLimit.Controls.Add(btnSaveMaxLimit);

            tabSettings.TabPages.Add(tabMaxLimit);

            LoadMaxProductLimit();
        }

        private void LoadMaxProductLimit()
        {
            int limit = ProductLimitSettings.GetMaxProductLimit();

            _maxLimitTextBusy = true;
            try { txtMaxLimit.Text = limit.ToString(CultureInfo.InvariantCulture); }
            finally { _maxLimitTextBusy = false; }

            lblMaxLimitCurrent.Text = "Current limit: " + ProductLimitSettings.Describe(limit);
            RefreshMaxLimitValidation();
        }

        private void OnMaxLimitTextChanged()
        {
            if (_maxLimitTextBusy)
                return;

            // Keep digits only (covers pasted text).
            string digits = new string(txtMaxLimit.Text.Where(char.IsDigit).ToArray());
            if (digits != txtMaxLimit.Text)
            {
                _maxLimitTextBusy = true;
                try
                {
                    txtMaxLimit.Text = digits;
                    txtMaxLimit.SelectionStart = txtMaxLimit.TextLength;
                }
                finally { _maxLimitTextBusy = false; }
            }

            RefreshMaxLimitValidation();
        }

        private bool TryReadMaxLimit(out int limit, out string error)
        {
            limit = 0;
            error = string.Empty;

            string text = txtMaxLimit.Text.Trim();
            if (text.Length == 0)
            {
                error = "Enter a whole number (0 means no limit).";
                return false;
            }

            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out limit))
            {
                error = "The limit must be a whole number.";
                return false;
            }

            if (limit > ProductLimitSettings.MaxAllowedValue)
            {
                error = "The limit cannot be higher than " + ProductLimitSettings.MaxAllowedValue.ToString("N0") + ".";
                return false;
            }

            return true;
        }

        private void RefreshMaxLimitValidation()
        {
            int limit;
            string error;
            bool valid = TryReadMaxLimit(out limit, out error);

            btnSaveMaxLimit.Enabled = valid;
            lblMaxLimitError.Text = error;
            lblMaxLimitError.Visible = !valid;
            txtMaxLimit.BackColor = valid ? Color.White : Color.FromArgb(255, 240, 240);
        }

        private void btnSaveMaxLimit_Click(object sender, EventArgs e)
        {
            // Checked again here, so the rule holds even if the button were reached some other way.
            if (!ProductLimitSettings.CanManage(_userId))
            {
                MessageBox.Show("Only Owner and Admin accounts can change the max product limit.", "Restricted Access",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DatabaseHelper.IsUserClockedIn(_userId))
            {
                MessageBox.Show("You are currently timed out.\n\nPlease Time In first before changing this setting.",
                    "Time In Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int limit;
            string error;
            if (!TryReadMaxLimit(out limit, out error))
            {
                RefreshMaxLimitValidation();
                return;
            }

            try
            {
                if (!ProductLimitSettings.SaveMaxProductLimit(limit, _userId))
                {
                    MessageBox.Show("Unable to save the max product limit. Please try again.", "Max Product Limit",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoadMaxProductLimit();
                LoadMyActivities();

                string message = limit <= 0
                    ? "Max product limit removed. Products can hold any amount of stock."
                    : "Max product limit saved: " + limit.ToString("N0") + " pcs per product.";

                int over = ProductLimitSettings.CountProductsOverLimit(limit);
                if (over > 0)
                    message += "\n\nNote: " + over + " product(s) already hold more than this limit. " +
                               "Their stock is not changed, but Stock IN is blocked for them until they drop below it.";

                MessageBox.Show(message, "Max Product Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save the max product limit:\n\n" + ex.Message, "Max Product Limit",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
