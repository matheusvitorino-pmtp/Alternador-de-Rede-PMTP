using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ModernCard : Panel
    {
        private int _radius = 12;
        private Color _fillColor = Theme.Card;
        private Color _borderColor = Theme.Border;
        private Color _cornerColor = Theme.Background;
        private int _borderWidth = 1;

        public ModernCard()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = _fillColor;
            Padding = new Padding(18);
        }

        public int Radius
        {
            get { return _radius; }
            set { _radius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get { return _fillColor; }
            set
            {
                _fillColor = value;
                BackColor = value;
                Invalidate(true);
            }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public Color CornerColor
        {
            get { return _cornerColor; }
            set { _cornerColor = value; Invalidate(); }
        }

        public int BorderWidth
        {
            get { return _borderWidth; }
            set { _borderWidth = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Width <= 0 || Height <= 0)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiGeometry.RoundRect(bounds, _radius))
            {
                using (SolidBrush fill = new SolidBrush(_fillColor))
                {
                    e.Graphics.FillPath(fill, path);
                }

                if (_borderWidth > 0)
                {
                    using (Pen border = new Pen(_borderColor, _borderWidth))
                    {
                        e.Graphics.DrawPath(border, path);
                    }
                }

                if (_cornerColor != _fillColor)
                {
                    UiGeometry.ClearCorners(e.Graphics, path, bounds, _cornerColor);
                }
            }
        }
    }
}
