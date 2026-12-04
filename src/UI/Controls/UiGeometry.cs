using System.Drawing;
using System.Drawing.Drawing2D;

namespace AlternadorRedePMTP.UI
{
    internal static class UiGeometry
    {
        public static GraphicsPath RoundRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(new Rectangle(0, 0, 1, 1));
                return path;
            }

            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = radius * 2;
            if (diameter > bounds.Width)
            {
                diameter = bounds.Width;
            }
            if (diameter > bounds.Height)
            {
                diameter = bounds.Height;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Recolore apenas os cantos que ficam fora do retangulo arredondado,
        /// fazendo o cartao parecer recortado sobre o fundo da tela.
        /// </summary>
        public static void ClearCorners(Graphics graphics, GraphicsPath rounded, Rectangle bounds, Color color)
        {
            using (GraphicsPath mask = new GraphicsPath())
            {
                mask.FillMode = FillMode.Alternate;
                mask.AddRectangle(bounds);
                mask.AddPath(rounded, false);

                using (SolidBrush brush = new SolidBrush(color))
                {
                    graphics.FillPath(brush, mask);
                }
            }
        }
    }
}
