using System.Drawing;
using System.Windows.Forms;

namespace L_HApparel.Classes
{
    public static class ThemePalette
    {
        public static readonly Color Red = Color.FromArgb(220, 38, 38);
        public static readonly Color Black = Color.FromArgb(17, 17, 17);
        public static readonly Color White = Color.FromArgb(255, 255, 255);
        public static readonly Color Background = White;
        public static readonly Color Surface = Color.FromArgb(248, 250, 252);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color MutedText = Color.FromArgb(100, 116, 139);
        public static readonly Color SecondaryText = Color.FromArgb(71, 85, 105);
        public static readonly Color Good = Color.FromArgb(34, 197, 94);
        public static readonly Color Archive = Color.FromArgb(245, 194, 66);

        public static readonly Font AppFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font HeaderFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 22F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI", 11F, FontStyle.Bold);

        public static void ApplyDefaultFormStyle(Form form)
        {
            if (form == null)
                return;

            form.BackColor = Background;
            form.ForeColor = Black;
            form.Font = AppFont;
        }
    }
}
