using System.Drawing;

namespace AlternadorRedePMTP.UI
{
    public static class Theme
    {
        // Identidade visual da Prefeitura de Tres Pontas: verde institucional.
        public static readonly Color Primary = Color.FromArgb(15, 81, 50);
        public static readonly Color PrimaryLight = Color.FromArgb(25, 112, 70);
        public static readonly Color Accent = Color.FromArgb(25, 135, 84);
        public static readonly Color Background = Color.FromArgb(243, 247, 244);
        public static readonly Color Card = Color.White;
        public static readonly Color Text = Color.FromArgb(31, 42, 36);
        public static readonly Color Muted = Color.FromArgb(95, 111, 102);
        public static readonly Color Border = Color.FromArgb(214, 228, 219);
        public static readonly Color Success = Color.FromArgb(15, 123, 79);
        public static readonly Color Danger = Color.FromArgb(176, 42, 55);
        public static readonly Color SoftGreen = Color.FromArgb(232, 243, 236);
        public static readonly Color SoftGray = Color.FromArgb(237, 242, 239);

        public static Font Title
        {
            get { return new Font("Segoe UI", 18F, FontStyle.Bold); }
        }

        public static Font Subtitle
        {
            get { return new Font("Segoe UI", 9.5F, FontStyle.Regular); }
        }

        public static Font CardTitle
        {
            get { return new Font("Segoe UI", 15F, FontStyle.Bold); }
        }

        public static Font Body
        {
            get { return new Font("Segoe UI", 9.5F, FontStyle.Regular); }
        }

        public static Font BodyBold
        {
            get { return new Font("Segoe UI", 9.5F, FontStyle.Bold); }
        }

        public static Font Small
        {
            get { return new Font("Segoe UI", 8.5F, FontStyle.Regular); }
        }
    }
}
