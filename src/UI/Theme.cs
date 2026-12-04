using System.Drawing;

namespace AlternadorRedePMTP.UI
{
    public static class Theme
    {
        // Identidade visual da Prefeitura de Tres Pontas: verde institucional.
        public static readonly Color Primary = Color.FromArgb(15, 81, 50);
        public static readonly Color PrimaryDark = Color.FromArgb(11, 62, 39);
        public static readonly Color PrimaryLight = Color.FromArgb(25, 112, 70);
        public static readonly Color Accent = Color.FromArgb(25, 135, 84);
        public static readonly Color AccentHover = Color.FromArgb(21, 118, 73);
        public static readonly Color AccentPressed = Color.FromArgb(15, 81, 50);
        public static readonly Color Background = Color.FromArgb(243, 247, 244);
        public static readonly Color Card = Color.White;
        public static readonly Color Selection = Color.FromArgb(232, 243, 236);
        public static readonly Color Text = Color.FromArgb(31, 42, 36);
        public static readonly Color Muted = Color.FromArgb(95, 111, 102);
        public static readonly Color Border = Color.FromArgb(214, 228, 219);
        public static readonly Color BorderStrong = Color.FromArgb(187, 214, 198);
        public static readonly Color Success = Color.FromArgb(25, 135, 84);
        public static readonly Color Warning = Color.FromArgb(166, 106, 18);
        public static readonly Color Danger = Color.FromArgb(176, 42, 55);
        public static readonly Color SoftGreen = Color.FromArgb(232, 243, 236);
        public static readonly Color SoftGray = Color.FromArgb(237, 242, 239);
        public static readonly Color SoftWarning = Color.FromArgb(255, 246, 229);
        public static readonly Color SoftDanger = Color.FromArgb(251, 233, 236);
        public static readonly Color SoftBlue = Color.FromArgb(231, 241, 250);
        public static readonly Color DisabledFill = Color.FromArgb(245, 248, 246);
        public static readonly Color HeaderSubtle = Color.FromArgb(207, 231, 216);

        public static Font HeaderTitle
        {
            get { return new Font("Segoe UI", 16F, FontStyle.Bold); }
        }

        public static Font HeaderOverline
        {
            get { return new Font("Segoe UI", 7.4F, FontStyle.Bold); }
        }

        public static Font Title
        {
            get { return new Font("Segoe UI", 15F, FontStyle.Bold); }
        }

        public static Font SectionTitle
        {
            get { return new Font("Segoe UI", 10.5F, FontStyle.Bold); }
        }

        public static Font Subtitle
        {
            get { return new Font("Segoe UI", 9F, FontStyle.Regular); }
        }

        public static Font CardTitle
        {
            get { return new Font("Segoe UI", 14F, FontStyle.Bold); }
        }

        public static Font Body
        {
            get { return new Font("Segoe UI", 9.5F, FontStyle.Regular); }
        }

        public static Font BodyBold
        {
            get { return new Font("Segoe UI", 9.5F, FontStyle.Bold); }
        }

        public static Font Value
        {
            get { return new Font("Segoe UI", 10F, FontStyle.Bold); }
        }

        public static Font Button
        {
            get { return new Font("Segoe UI", 9.5F, FontStyle.Bold); }
        }

        public static Font Small
        {
            get { return new Font("Segoe UI", 8.5F, FontStyle.Regular); }
        }

        public static Font SmallBold
        {
            get { return new Font("Segoe UI", 8.5F, FontStyle.Bold); }
        }

        public static Font Caption
        {
            get { return new Font("Segoe UI", 8.25F, FontStyle.Regular); }
        }

        public static Font Tiny
        {
            get { return new Font("Segoe UI", 7.5F, FontStyle.Regular); }
        }

        public static Font TinyBold
        {
            get { return new Font("Segoe UI", 7.5F, FontStyle.Bold); }
        }
    }
}
