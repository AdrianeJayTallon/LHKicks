using L_HApparel.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace L_HApparel.Forms
{
    public enum CategoryFormMode
    {
        Add,
        View,
        Update,
        FullAccess
    }

    public partial class CategoriesForm : Form
    {
        private readonly int _userId;
        private readonly CategoryFormMode _mode;
        private readonly bool _canAdd;
        private readonly bool _canView;
        private readonly bool _canUpdate;
        private int? _selectedCategoryId;
        private Panel _selectedCard;

        // Effective permissions after the mode is applied.
        private bool _effAdd;
        private bool _effUpdate;

        public CategoriesForm(int userId, CategoryFormMode mode = CategoryFormMode.Add)
            : this(userId, mode, true, true, true)
        {
        }

        public CategoriesForm(int userId, CategoryFormMode mode, bool canAdd, bool canView, bool canUpdate)
        {
            _userId = userId;
            _mode = mode;
            _canAdd = canAdd;
            _canView = canView;
            _canUpdate = canUpdate;
            InitializeComponent();
            ApplyProfessionalFormatting();
            Load += CategoriesForm_Load;
        }

        private bool IsClockedIn()
        {
            try { return DatabaseHelper.IsUserClockedIn(_userId); }
            catch { return false; }
        }

        private bool EnsureClockedIn(string featureName)
        {
            if (IsClockedIn())
                return true;

            MessageBox.Show(
                "You are currently timed out.\n\nPlease Time In first before using " + featureName + ".",
                "Time In Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Enabled = false;
            return false;
        }

        private void ApplyProfessionalFormatting()
        {
            pnlForm.Padding = new Padding(18, 14, 18, 18);
            pnlForm.BackColor = Color.FromArgb(248, 249, 252);
            BackColor = Color.FromArgb(238, 241, 247);

            if (label1 != null)
            {
                label1.Visible = true;
                label1.ForeColor = Color.Red;
                label1.Text = "*";
                label1.BringToFront();
                label1.Location = new Point(lblName.Right + 4, lblName.Top - 1);
            }

            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(39, 55, 77);
            lblDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesc.ForeColor = Color.FromArgb(39, 55, 77);

            txtName.BackColor = Color.White;
            txtDesc.BackColor = Color.White;
            txtName.MaxLength = 100;

            flpCategories.AutoScroll = true;
            flpCategories.WrapContents = true;
            flpCategories.FlowDirection = FlowDirection.LeftToRight;
            flpCategories.Padding = new Padding(10);
            flpCategories.BackColor = Color.FromArgb(245, 247, 250);

            CueBanner.Set(txtName, "e.g. Running Shoes");
            CueBanner.Set(txtDesc, "Optional: short description of this category");
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Categories"))
                return;

            ApplyModeSettings();
            LoadGrid();
        }

        private void ApplyModeSettings()
        {
            bool canAdd = _mode == CategoryFormMode.FullAccess ? _canAdd : _mode == CategoryFormMode.Add;
            bool canView = _mode == CategoryFormMode.FullAccess ? _canView : _mode == CategoryFormMode.View;
            bool canUpdate = _mode == CategoryFormMode.FullAccess ? _canUpdate : _mode == CategoryFormMode.Update;

            _effAdd = canAdd;
            _effUpdate = canUpdate;

            bool isAddMode = canAdd && !canView && !canUpdate;
            bool isViewMode = canView && !canAdd && !canUpdate;

            pnlGrid.Visible = canView || canUpdate || !isAddMode;
            btnSave.Visible = canAdd || canUpdate;
            btnSave.Enabled = canAdd || canUpdate;
            btnClear.Visible = canAdd || canUpdate;
            btnClear.Enabled = canAdd || canUpdate;
            btnDelete.Visible = canUpdate;
            btnDelete.Enabled = canUpdate;

            txtName.ReadOnly = isViewMode || (!canAdd && !canUpdate);
            txtDesc.ReadOnly = isViewMode || (!canAdd && !canUpdate);

            if (isViewMode)
            {
                btnSave.Visible = false;
                btnClear.Visible = false;
                btnDelete.Visible = false;
                pnlForm.Enabled = false;
                pnlGrid.Enabled = true;
                flpCategories.Enabled = true;
            }
            else if (isAddMode)
            {
                btnDelete.Visible = false;
            }

            UpdateSaveButton();
        }

        // Button text always reflects what the button will do.
        private void UpdateSaveButton()
        {
            if (_selectedCategoryId.HasValue)
            {
                btnSave.Text = "UPDATE";
                btnSave.BackColor = Color.Red;
            }
            else
            {
                btnSave.Text = "SAVE";
                btnSave.BackColor = Color.Black;
            }
            btnSave.ForeColor = Color.White;
        }

        private void ClearCards()
        {
            var old = flpCategories.Controls.Cast<Control>().ToList();
            flpCategories.Controls.Clear();
            foreach (var c in old)
                c.Dispose();
            _selectedCard = null;
        }

        private void LoadGrid()
        {
            try
            {
                DataTable categories = DatabaseHelper.ExecuteQuery(
                    @"SELECT c.id,
                             c.name AS 'CategoryName',
                             c.description AS 'Description',
                             (SELECT COUNT(*) FROM products p WHERE p.category_id=c.id) AS 'Products'
                      FROM categories c
                      WHERE c.is_active=1
                      ORDER BY c.name");

                flpCategories.SuspendLayout();
                try
                {
                    ClearCards();
                    _selectedCategoryId = null;
                    UpdateSaveButton();

                    if (categories.Rows.Count == 0)
                    {
                        flpCategories.Controls.Add(new Label
                        {
                            AutoSize = false,
                            Width = Math.Max(200, flpCategories.Width - 45),
                            Height = 60,
                            Text = "No categories available yet.",
                            ForeColor = Color.FromArgb(102, 112, 133),
                            Font = new Font("Segoe UI", 11F, FontStyle.Italic),
                            TextAlign = ContentAlignment.MiddleCenter,
                            BackColor = Color.White,
                            BorderStyle = BorderStyle.FixedSingle,
                            Margin = new Padding(8)
                        });
                        return;
                    }

                    foreach (DataRow row in categories.Rows)
                    {
                        int categoryId = row["id"] != DBNull.Value ? Convert.ToInt32(row["id"]) : 0;
                        string categoryName = Convert.ToString(row["CategoryName"]) ?? string.Empty;
                        string description = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]);
                        int productCount = row["Products"] != DBNull.Value ? Convert.ToInt32(row["Products"]) : 0;

                        flpCategories.Controls.Add(BuildCard(categoryId, categoryName, description, productCount));
                    }
                }
                finally
                {
                    flpCategories.ResumeLayout(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message, "Categories",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel BuildCard(int categoryId, string name, string description, int productCount)
        {
            var card = new Panel
            {
                Width = 220,
                Height = 140,
                Margin = new Padding(8),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Tag = categoryId
            };

            card.Controls.Add(new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 55, 77),
                Location = new Point(14, 12),
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Size = new Size(190, 28),
                TextAlign = ContentAlignment.MiddleLeft
            });

            card.Controls.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(description) ? "No description" : description,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(82, 97, 119),
                Location = new Point(14, 44),
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Size = new Size(190, 48),
                TextAlign = ContentAlignment.TopLeft
            });

            card.Controls.Add(new Label
            {
                Text = productCount + (productCount == 1 ? " product" : " products"),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 99, 255),
                Location = new Point(14, 98),
                AutoSize = false,
                UseMnemonic = false,
                Size = new Size(190, 22),
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Every part of the card (including the labels inside it) is clickable.
            EventHandler onClick = (s, e) => SelectCategory(card, categoryId, name, description);
            card.Click += onClick;
            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += onClick;
            }

            return card;
        }

        private void SelectCategory(Panel card, int categoryId, string categoryName, string description)
        {
            if (card == null || card.IsDisposed)
                return;

            if (_selectedCard != null && !_selectedCard.IsDisposed)
                _selectedCard.BackColor = Color.White;

            _selectedCard = card;
            _selectedCategoryId = categoryId;
            card.BackColor = Color.FromArgb(238, 244, 255);

            txtName.Text = categoryName;
            txtDesc.Text = description ?? string.Empty;
            UpdateSaveButton();
        }

        private static string NullIfEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Categories"))
                return;

            string name = (txtName.Text ?? string.Empty).Trim();
            string desc = NullIfEmpty(txtDesc.Text);

            if (name.Length == 0)
            {
                MessageBox.Show("Category name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            bool isUpdate = _selectedCategoryId.HasValue;

            if (isUpdate && !_effUpdate)
            {
                MessageBox.Show("You do not have permission to update categories.", "Permission",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isUpdate && !_effAdd)
            {
                MessageBox.Show("Please select a category to update.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Duplicate check among existing (not deleted) categories.
                object dup = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM categories WHERE is_active=1 AND LOWER(name)=LOWER(@name) AND id<>@id",
                    new[]
                    {
                        DatabaseHelper.CreateParam("@name", name),
                        DatabaseHelper.CreateParam("@id", isUpdate ? _selectedCategoryId.Value : 0)
                    });

                if (dup != null && dup != DBNull.Value && Convert.ToInt32(dup) > 0)
                {
                    MessageBox.Show("A category named '" + name + "' already exists.", "Duplicate Category",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                // Remove any leftover soft-deleted row with this name so the name can be reused.
                PurgeInactiveByName(name, isUpdate ? _selectedCategoryId.Value : 0);

                if (isUpdate)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE categories SET name=@name, description=@desc WHERE id=@id",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@name", name),
                            DatabaseHelper.CreateParam("@desc", desc),
                            DatabaseHelper.CreateParam("@id", _selectedCategoryId.Value)
                        });
                    DatabaseHelper.LogUserActivity(_userId, "Updated Category", "Updated category '" + name + "'.");
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO categories (name, description) VALUES (@name, @desc)",
                        new[]
                        {
                            DatabaseHelper.CreateParam("@name", name),
                            DatabaseHelper.CreateParam("@desc", desc)
                        });
                    DatabaseHelper.LogUserActivity(_userId, "Added Category", "Added category '" + name + "'.");
                }

                ClearForm();
                LoadGrid();
                MessageBox.Show(isUpdate ? "Category updated." : "Category saved.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving category: " + ex.Message, "Categories",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Deletes old soft-deleted categories (is_active=0) that have the same name.
        private static void PurgeInactiveByName(string name, int exceptId)
        {
            DataTable stale = DatabaseHelper.ExecuteQuery(
                "SELECT id FROM categories WHERE is_active=0 AND LOWER(name)=LOWER(@name) AND id<>@id",
                new[]
                {
                    DatabaseHelper.CreateParam("@name", name),
                    DatabaseHelper.CreateParam("@id", exceptId)
                });

            foreach (DataRow row in stale.Rows)
                DeleteCategoryRow(Convert.ToInt32(row["id"]));
        }

        // Permanently removes a category. Its products are kept and become uncategorized.
        private static void DeleteCategoryRow(int categoryId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new MySqlCommand("UPDATE products SET category_id=NULL WHERE category_id=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", categoryId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var cmd = new MySqlCommand("DELETE FROM categories WHERE id=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", categoryId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            _selectedCategoryId = null;
            txtName.Clear();
            txtDesc.Clear();

            if (_selectedCard != null && !_selectedCard.IsDisposed)
                _selectedCard.BackColor = Color.White;
            _selectedCard = null;

            UpdateSaveButton();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureClockedIn("Categories"))
                return;

            if (!_selectedCategoryId.HasValue)
            {
                MessageBox.Show("Please select a category to delete.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int categoryId = _selectedCategoryId.Value;
            string categoryName = (txtName.Text ?? string.Empty).Trim();
            if (categoryName.Length == 0)
                categoryName = "this category";

            try
            {
                DataTable affected = DatabaseHelper.ExecuteQuery(
                    "SELECT name FROM products WHERE category_id=@id ORDER BY name",
                    new[] { DatabaseHelper.CreateParam("@id", categoryId) });

                var names = affected.Rows.Cast<DataRow>()
                    .Select(r => Convert.ToString(r["name"]))
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .ToList();

                string details = names.Count == 0
                    ? "No products are assigned to this category."
                    : "These products will become uncategorized:\n- " + string.Join("\n- ", names.Take(15)) +
                      (names.Count > 15 ? "\n... and " + (names.Count - 15) + " more." : string.Empty);

                if (MessageBox.Show(
                        "Delete the category '" + categoryName + "'?\n\n" + details +
                        "\n\nThe name can be used again afterwards.",
                        "Confirm Delete Category", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                DeleteCategoryRow(categoryId);
                DatabaseHelper.LogUserActivity(_userId, "Deleted Category", "Deleted category '" + categoryName + "'.");

                ClearForm();
                LoadGrid();
                MessageBox.Show("Category deleted successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category: " + ex.Message, "Delete failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
