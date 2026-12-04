using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public enum AppIconKind
    {
        Building,
        Home,
        Network,
        Check,
        Settings,
        Refresh,
        Shield,
        Info,
        Warning,
        Error,
        Globe,
        Laptop
    }

    public enum IconDiscStyle
    {
        Soft,
        Solid,
        Plain
    }

    public static class AppIcons
    {
        public static void Draw(Graphics graphics, Rectangle bounds, AppIconKind kind, Color color, float stroke)
        {
            if (graphics == null || bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }

            GraphicsState state = graphics.Save();
            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                float scale = Math.Min(bounds.Width, bounds.Height) / 24F;
                graphics.TranslateTransform(
                    bounds.X + (bounds.Width - (24F * scale)) / 2F,
                    bounds.Y + (bounds.Height - (24F * scale)) / 2F);
                graphics.ScaleTransform(scale, scale);

                using (Pen pen = new Pen(color, stroke <= 0 ? 1.7F : stroke))
                using (SolidBrush brush = new SolidBrush(color))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    switch (kind)
                    {
                        case AppIconKind.Building:
                            DrawBuilding(graphics, pen, brush);
                            break;
                        case AppIconKind.Home:
                            DrawHome(graphics, pen, brush);
                            break;
                        case AppIconKind.Network:
                            DrawNetwork(graphics, pen, brush);
                            break;
                        case AppIconKind.Check:
                            DrawCheck(graphics, pen);
                            break;
                        case AppIconKind.Settings:
                            DrawSettings(graphics, pen, brush);
                            break;
                        case AppIconKind.Refresh:
                            DrawRefresh(graphics, pen, brush);
                            break;
                        case AppIconKind.Shield:
                            DrawShield(graphics, pen);
                            break;
                        case AppIconKind.Info:
                            DrawInfo(graphics, pen, brush);
                            break;
                        case AppIconKind.Warning:
                            DrawWarning(graphics, pen, brush);
                            break;
                        case AppIconKind.Error:
                            DrawError(graphics, pen);
                            break;
                        case AppIconKind.Globe:
                            DrawGlobe(graphics, pen);
                            break;
                        case AppIconKind.Laptop:
                            DrawLaptop(graphics, pen, brush);
                            break;
                    }
                }
            }
            finally
            {
                graphics.Restore(state);
            }
        }

        private static void DrawBuilding(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawLine(pen, 3, 20, 21, 20);
            graphics.DrawLine(pen, 4, 9, 12, 4);
            graphics.DrawLine(pen, 12, 4, 20, 9);
            graphics.DrawLine(pen, 5, 9, 5, 20);
            graphics.DrawLine(pen, 19, 9, 19, 20);

            graphics.DrawRectangle(pen, 7, 11, 3, 3);
            graphics.DrawRectangle(pen, 14, 11, 3, 3);
            graphics.DrawRectangle(pen, 7, 16, 3, 3);
            graphics.FillRectangle(brush, 14, 16, 3, 4);
            graphics.DrawLine(pen, 10.5F, 20, 10.5F, 15.5F);
            graphics.DrawLine(pen, 13.5F, 15.5F, 13.5F, 20);
            graphics.DrawLine(pen, 10.5F, 15.5F, 13.5F, 15.5F);
        }

        private static void DrawHome(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawLine(pen, 3, 11, 12, 4);
            graphics.DrawLine(pen, 12, 4, 21, 11);
            graphics.DrawLine(pen, 5, 10, 5, 20);
            graphics.DrawLine(pen, 19, 10, 19, 20);
            graphics.DrawLine(pen, 5, 20, 19, 20);
            graphics.FillRectangle(brush, 10, 14, 4, 6);
        }

        private static void DrawNetwork(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawLine(pen, 12, 7, 12, 12);
            graphics.DrawLine(pen, 12, 12, 6.5F, 16.5F);
            graphics.DrawLine(pen, 12, 12, 17.5F, 16.5F);

            graphics.DrawEllipse(pen, 10, 2, 4, 4);
            graphics.DrawEllipse(pen, 4, 15, 4, 4);
            graphics.DrawEllipse(pen, 16, 15, 4, 4);

            graphics.FillEllipse(brush, 11.2F, 3.2F, 1.6F, 1.6F);
            graphics.FillEllipse(brush, 5.2F, 16.2F, 1.6F, 1.6F);
            graphics.FillEllipse(brush, 17.2F, 16.2F, 1.6F, 1.6F);
        }

        private static void DrawCheck(Graphics graphics, Pen pen)
        {
            graphics.DrawLine(pen, 4.5F, 12.5F, 9.5F, 17.5F);
            graphics.DrawLine(pen, 9.5F, 17.5F, 19.5F, 6.5F);
        }

        private static void DrawSettings(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawLine(pen, 3, 7, 21, 7);
            graphics.DrawLine(pen, 3, 12, 21, 12);
            graphics.DrawLine(pen, 3, 17, 21, 17);
            graphics.FillEllipse(brush, 7, 5, 4, 4);
            graphics.FillEllipse(brush, 14, 10, 4, 4);
            graphics.FillEllipse(brush, 9, 15, 4, 4);
        }

        private static void DrawRefresh(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawArc(pen, 4, 4, 16, 16, -55, 285);
            PointF[] arrow = new PointF[]
            {
                new PointF(16.5F, 3.5F),
                new PointF(20, 7.5F),
                new PointF(14.8F, 8.6F)
            };
            graphics.FillPolygon(brush, arrow);
        }

        private static void DrawShield(Graphics graphics, Pen pen)
        {
            PointF[] shield = new PointF[]
            {
                new PointF(12, 2.8F),
                new PointF(20, 5.8F),
                new PointF(20, 11.5F),
                new PointF(12, 21),
                new PointF(4, 11.5F),
                new PointF(4, 5.8F)
            };
            graphics.DrawPolygon(pen, shield);
            graphics.DrawLine(pen, 8.2F, 11.7F, 11, 14.5F);
            graphics.DrawLine(pen, 11, 14.5F, 16, 8.8F);
        }

        private static void DrawInfo(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawEllipse(pen, 3, 3, 18, 18);
            graphics.FillEllipse(brush, 11, 6.8F, 2, 2);
            graphics.DrawLine(pen, 12, 11, 12, 17);
        }

        private static void DrawWarning(Graphics graphics, Pen pen, SolidBrush brush)
        {
            PointF[] triangle = new PointF[]
            {
                new PointF(12, 3),
                new PointF(21.5F, 20),
                new PointF(2.5F, 20)
            };
            graphics.DrawPolygon(pen, triangle);
            graphics.FillRectangle(brush, 11.1F, 8.5F, 1.8F, 6.5F);
            graphics.FillEllipse(brush, 11.1F, 16.5F, 1.9F, 1.9F);
        }

        private static void DrawError(Graphics graphics, Pen pen)
        {
            graphics.DrawEllipse(pen, 3, 3, 18, 18);
            graphics.DrawLine(pen, 8, 8, 16, 16);
            graphics.DrawLine(pen, 16, 8, 8, 16);
        }

        private static void DrawGlobe(Graphics graphics, Pen pen)
        {
            graphics.DrawEllipse(pen, 3, 3, 18, 18);
            graphics.DrawEllipse(pen, 8.5F, 3, 7, 18);
            graphics.DrawLine(pen, 3, 12, 21, 12);
            graphics.DrawArc(pen, 4.5F, 6, 15, 12, 180, 180);
            graphics.DrawArc(pen, 4.5F, 6, 15, 12, 0, 180);
        }

        private static void DrawLaptop(Graphics graphics, Pen pen, SolidBrush brush)
        {
            graphics.DrawRectangle(pen, 4, 4, 16, 11);
            graphics.DrawLine(pen, 3, 19, 21, 19);
            graphics.DrawLine(pen, 6, 16.5F, 5, 19);
            graphics.DrawLine(pen, 18, 16.5F, 19, 19);
            graphics.FillRectangle(brush, 7, 19, 10, 1.2F);
        }
    }

    public class IconDisc : Control
    {
        private AppIconKind _kind = AppIconKind.Network;
        private IconDiscStyle _style = IconDiscStyle.Soft;

        public IconDisc()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            Size = new Size(40, 40);
            BackColor = Theme.Card;
        }

        public AppIconKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public IconDiscStyle Style
        {
            get { return _style; }
            set { _style = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill;
            Color glyph;

            if (_style == IconDiscStyle.Solid)
            {
                fill = Theme.Accent;
                glyph = Color.White;
            }
            else if (_style == IconDiscStyle.Plain)
            {
                fill = BackColor;
                glyph = Theme.Accent;
            }
            else
            {
                fill = Theme.SoftGreen;
                glyph = Theme.Primary;
            }

            if (_style != IconDiscStyle.Plain)
            {
                Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath path = UiGeometry.RoundRect(bounds, 10))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            int padding = Math.Max(7, Width / 4);
            AppIcons.Draw(
                e.Graphics,
                new Rectangle(padding, padding, Width - (padding * 2), Height - (padding * 2)),
                _kind,
                glyph,
                1.8F);
        }
    }
}
