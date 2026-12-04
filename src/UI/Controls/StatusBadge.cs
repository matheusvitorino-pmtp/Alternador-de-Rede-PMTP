using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public enum StatusTone
    {
        Neutral,
        Success,
        Warning,
        Danger,
        Info,
        Emphasis
    }

    public class StatusBadge : Control
    {
        private string _text = "";
        private StatusTone _tone = StatusTone.Neutral;
        private Color _surfaceColor = Theme.Card;

        public StatusBadge()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Font = Theme.SmallBold;
            Height = 24;
            Width = 80;
            BackColor = _surfaceColor;
        }

        public override string Text
        {
            get { return _text; }
            set
            {
                _text = value ?? "";
                UpdateSize();
                Invalidate();
            }
        }

        public StatusTone Tone
        {
            get { return _tone; }
            set
            {
                _tone = value;
                Invalidate();
            }
        }

        public Color SurfaceColor
        {
            get { return _surfaceColor; }
            set
            {
                _surfaceColor = value;
                BackColor = value;
                Invalidate();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            UpdateSize();
            base.OnFontChanged(e);
        }

        private void UpdateSize()
        {
            Size textSize = TextRenderer.MeasureText(_text, Font, new Size(int.MaxValue, 24), TextFormatFlags.NoPadding);
            Width = Math.Max(52, textSize.Width + 28);
            Height = 24;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (SolidBrush surface = new SolidBrush(_surfaceColor))
            {
                e.Graphics.FillRectangle(surface, ClientRectangle);
            }

            Color fill;
            Color dot;
            Color text;

            if (_tone == StatusTone.Emphasis)
            {
                fill = Theme.Accent;
                dot = Color.White;
                text = Color.White;
            }
            else
            {
                ResolveTone(out fill, out dot, out text);
            }

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Height / 2;
            using (GraphicsPath path = UiGeometry.RoundRect(bounds, radius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                e.Graphics.FillPath(brush, path);
            }

            int dotSize = 6;
            int dotX = 10;
            int dotY = (Height - dotSize) / 2;
            using (SolidBrush dotBrush = new SolidBrush(dot))
            {
                e.Graphics.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);
            }

            Rectangle textBounds = new Rectangle(dotX + dotSize + 6, 0, Width - (dotX + dotSize + 10), Height);
            TextRenderer.DrawText(
                e.Graphics,
                _text,
                Font,
                textBounds,
                text,
                TextFormatFlags.NoPadding |
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        private void ResolveTone(out Color fill, out Color dot, out Color text)
        {
            switch (_tone)
            {
                case StatusTone.Success:
                    fill = Theme.SoftGreen;
                    dot = Theme.Success;
                    text = Theme.Primary;
                    break;
                case StatusTone.Warning:
                    fill = Theme.SoftWarning;
                    dot = Theme.Warning;
                    text = Color.FromArgb(122, 78, 12);
                    break;
                case StatusTone.Danger:
                    fill = Theme.SoftDanger;
                    dot = Theme.Danger;
                    text = Color.FromArgb(140, 34, 46);
                    break;
                case StatusTone.Info:
                    fill = Theme.SoftBlue;
                    dot = Color.FromArgb(48, 111, 174);
                    text = Color.FromArgb(36, 84, 135);
                    break;
                default:
                    fill = Theme.SoftGray;
                    dot = Theme.Muted;
                    text = Color.FromArgb(66, 83, 74);
                    break;
            }
        }
    }
}
