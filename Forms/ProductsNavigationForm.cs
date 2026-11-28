using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using L_HApparel.Classes;

namespace L_HApparel.Forms
{
    public partial class ProductsNavigationForm : Form
    {
        private readonly int _userId;
        private readonly HashSet<string> _permissions;
        private readonly Panel _contentPanel;
        private readonly Panel _menuPanel;
        private readonly Button _backButton;

        public ProductsNavigationForm(int userId, IEnumerable<string> permissions = null)
        {
            _userId = userId;
            _permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (permissions != null)
            {
                foreach (var permission in permissions)
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        _permissions.Add(permission.Trim());
                }
            }

            this.Text = "Products";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(248, 249, 252);
            this.Padding = new Padding(16);
            this.Width = 980;
            this.Height = 680;
            this.Resize += (s, e) => LayoutMainMenu();

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = ThemePalette.Black
            };

            var title = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = ThemePalette.White,
                Location = new Point(18, 19),
                Text = "Products"
            };

            _backButton = new Button
            {
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemePalette.White,
                ForeColor = ThemePalette.Black,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(190, 36),
                Text = "← Back to Products Menu",
                Cursor = Cursors.Hand,
                Visible = false
            };
            _backButton.FlatAppearance.BorderSize = 0;
            _backButton.Click += (sender, args) => ShowMainMenu();

            header.Controls.Add(_backButton);
            header.Controls.Add(title);

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 249, 252)
            };

            _menuPanel = new Panel
            {
                AutoScroll = true,
                BackColor = Color.FromArgb(248, 249, 252),
                Width = 820,
                Height = 520,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                AutoSize = false
            };

            this.Controls.Add(_contentPanel);
            this.Controls.Add(header);
            ShowMainMenu();
        }

        private bool HasAssignedPermission(string permissionKey)
        {
            var effectivePermissions = new HashSet<string>(_permissions, StringComparer.OrdinalIgnoreCase);

            if (_userId > 0)
            {
                foreach (var permission in DatabaseHelper.GetUserPermissions(_userId))
                {
                    if (!string.IsNullOrWhiteSpace(permission))
                        effectivePermissions.Add(permission.Trim());
                }
            }

            if (_userId > 0 && DatabaseHelper.IsUserAdmin(_userId))
                return true;

            if (effectivePermissions.Any(p => p.Equals(DatabaseHelper.AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            if (effectivePermissions.Count == 0)
                return false;

            return DatabaseHelper.HasAnyPermission(effectivePermissions, permissionKey);
        }

        private void ShowMainMenu()
        {
            _backButton.Visible = false;
            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(_menuPanel);
            _menuPanel.Controls.Clear();

            var productActions = new List<MenuAction>();
            if (HasAssignedPermission(DatabaseHelper.ProductCreatePermission) || HasAssignedPermission(DatabaseHelper.ProductPermission))
                productActions.Add(new MenuAction("Add Products", "Create and save a new product.", () => OpenManagementForm(new ProductsForm(_userId, ProductFormMode.Add))));
            if (HasAssignedPermission(DatabaseHelper.ProductViewPermission) || HasAssignedPermission(DatabaseHelper.ProductPermission))
                productActions.Add(new MenuAction("View Products", "Review product information in read-only mode.", () => OpenManagementForm(new ProductsForm(_userId, ProductFormMode.View))));
            if (HasAssignedPermission(DatabaseHelper.ProductUpdatePermission) || HasAssignedPermission(DatabaseHelper.ProductPermission))
                productActions.Add(new MenuAction("Update Products", "Edit, archive, or delete a product.", () => OpenManagementForm(new ProductsForm(_userId, ProductFormMode.Update))));
            if (productActions.Count > 0)
                AddSection("Products", productActions.ToArray());

            var categoryActions = new List<MenuAction>();
            if (HasAssignedPermission(DatabaseHelper.CategoriesCreatePermission))
                categoryActions.Add(new MenuAction("Add Categories", "Create and save a new product category.", () => OpenManagementForm(new CategoriesForm(_userId, CategoryFormMode.Add))));
            if (HasAssignedPermission(DatabaseHelper.CategoriesViewPermission))
                categoryActions.Add(new MenuAction("View Categories", "Review categories in read-only mode.", () => OpenManagementForm(new CategoriesForm(_userId, CategoryFormMode.View))));
            if (HasAssignedPermission(DatabaseHelper.CategoriesUpdatePermission))
                categoryActions.Add(new MenuAction("Update Categories", "Edit, archive, or delete an existing category.", () => OpenManagementForm(new CategoriesForm(_userId, CategoryFormMode.Update))));
            if (categoryActions.Count > 0)
                AddSection("Categories", categoryActions.ToArray());

            LayoutMainMenu();
        }

        private void LayoutMainMenu()
        {
            if (_menuPanel == null || _contentPanel == null || _contentPanel.Width <= 0)
                return;

            const int cardWidth = 220;
            const int cardHeight = 140;
            const int gap = 24;
            const int sectionSpacing = 24;
            const int columns = 3;

            _menuPanel.Width = Math.Min(_contentPanel.Width - 24, 820);
            _menuPanel.Height = 520;
            _menuPanel.Left = 10;
            _menuPanel.Top = 18;

            int currentY = 8;
            for (int sectionIndex = 0; sectionIndex < _menuPanel.Controls.Count; sectionIndex++)
            {
                var section = _menuPanel.Controls[sectionIndex] as Panel;
                if (section == null)
                    continue;

                section.Left = 12;
                section.Top = currentY;
                section.Width = _menuPanel.Width - 24;

                var titleLabel = section.Controls[0] as Label;
                if (titleLabel != null)
                {
                    titleLabel.Left = 8;
                    titleLabel.Top = 4;
                }

                var cardPanel = section.Controls[1] as Panel;
                if (cardPanel != null)
                {
                    int visibleCards = cardPanel.Controls.Count;
                    int rows = Math.Max(1, (int)Math.Ceiling(visibleCards / (double)columns));
                    int totalWidth = (cardWidth * columns) + (gap * (columns - 1));

                    cardPanel.Left = Math.Max(8, (section.Width - totalWidth) / 2);
                    cardPanel.Top = 36;
                    cardPanel.Width = totalWidth + 10;
                    cardPanel.Height = (cardHeight * rows) + (gap * (rows - 1)) + 12;
                    section.Height = cardPanel.Top + cardPanel.Height + 12;

                    for (int cardIndex = 0; cardIndex < cardPanel.Controls.Count; cardIndex++)
                    {
                        var card = cardPanel.Controls[cardIndex] as Button;
                        if (card == null)
                            continue;

                        card.Width = cardWidth;
                        card.Height = cardHeight;
                        card.Left = (cardIndex % columns) * (cardWidth + gap);
                        card.Top = (cardIndex / columns) * (cardHeight + gap);
                    }
                }

                currentY += section.Height + sectionSpacing;
            }

            _backButton.Location = new Point(_contentPanel.Width - _backButton.Width - 20, 18);
        }

        private void AddSection(string title, MenuAction[] actions)
        {
            const int gap = 24;
            const int cardWidth = 220;
            const int cardHeight = 140;

            var section = new Panel
            {
                Width = _menuPanel.Width - 24,
                Height = 240,
                BackColor = Color.FromArgb(248, 249, 252),
                BorderStyle = BorderStyle.None,
                Margin = new Padding(0, 0, 0, 14)
            };

            var titleLabel = new Label
            {
                Text = title,
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 28, 28),
                Location = new Point(8, 4)
            };
            section.Controls.Add(titleLabel);

            var cardPanel = new Panel
            {
                Width = section.Width - 16,
                Height = 170,
                BackColor = Color.FromArgb(248, 249, 252),
                Location = new Point(8, 36),
                BorderStyle = BorderStyle.None
            };

            for (int i = 0; i < actions.Length; i++)
            {
                var action = actions[i];
                var card = new ModuleCardButton(action.Title, action.Description)
                {
                    Width = cardWidth,
                    Height = cardHeight,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    UseVisualStyleBackColor = false,
                    Text = string.Empty
                };

                card.FlatAppearance.BorderColor = Color.FromArgb(222, 226, 230);
                card.FlatAppearance.BorderSize = 1;

                card.Click += (sender, args) => action.Action();
                card.MouseEnter += (sender, args) =>
                {
                    card.BackColor = Color.FromArgb(247, 248, 250);
                    card.FlatAppearance.BorderColor = Color.FromArgb(186, 196, 218);
                };
                card.MouseLeave += (sender, args) =>
                {
                    card.BackColor = Color.White;
                    card.FlatAppearance.BorderColor = Color.FromArgb(222, 226, 230);
                };

                card.Left = (i % 3) * (cardWidth + gap);
                card.Top = (i / 3) * (cardHeight + gap);
                cardPanel.Controls.Add(card);
            }

            section.Controls.Add(cardPanel);
            _menuPanel.Controls.Add(section);
        }

        private sealed class ModuleCardButton : Button
        {
            private readonly string _title;
            private readonly string _description;

            public ModuleCardButton(string title, string description)
            {
                _title = title;
                _description = description;
                Text = string.Empty;
                Padding = new Padding(14, 12, 14, 12);
                FlatStyle = FlatStyle.Flat;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                var g = e.Graphics;
                using (var titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
                using (var descFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (var titleBrush = new SolidBrush(Color.FromArgb(28, 28, 28)))
                using (var descBrush = new SolidBrush(Color.FromArgb(88, 99, 116)))
                {
                    var titleRect = new Rectangle(14, 14, Width - 28, 28);
                    var descRect = new Rectangle(14, 46, Width - 28, 70);

                    g.DrawString(_title, titleFont, titleBrush, titleRect, new StringFormat
                    {
                        Alignment = StringAlignment.Near,
                        LineAlignment = StringAlignment.Near,
                        Trimming = StringTrimming.EllipsisCharacter,
                        FormatFlags = StringFormatFlags.NoWrap
                    });

                    g.DrawString(_description, descFont, descBrush, descRect, new StringFormat
                    {
                        Alignment = StringAlignment.Near,
                        LineAlignment = StringAlignment.Near,
                        Trimming = StringTrimming.EllipsisCharacter,
                        FormatFlags = StringFormatFlags.NoClip
                    });
                }
            }
        }

        private sealed class MenuAction
        {
            public MenuAction(string title, string description, Action action)
            {
                Title = title;
                Description = description;
                Action = action;
            }

            public string Title { get; }
            public string Description { get; }
            public Action Action { get; }
        }

        private void OpenManagementForm(Form form)
        {
            _contentPanel.Controls.Clear();
            _backButton.Visible = true;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Show();
            _contentPanel.Controls.Add(form);
        }
    }
}
