using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public enum ModernButtonKind
    {
        Primary,
        Secondary,
        Ghost
    }

    public class ModernButton : Button
    {
        private ModernButtonKind _kind = ModernButtonKind.Primary;
        private AppIconKind? _icon;
        private Color _surfaceColor = Theme.Card;
        private bool _hover;
        private bool _pressed;

        public ModernButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Font = Theme.Button;
            Height = 38;
            Width = 120;
            Cursor = Cursors.Hand;
            TabStop = true;
            BackColor = _surfaceColor;
        }

        public ModernButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public AppIconKind? Icon
        {
            get { return _icon; }
            set { _icon = value; Invalidate(); }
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

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (SolidBrush surface = new SolidBrush(_surfaceColor))
            {
                e.Graphics.FillRectangle(surface, ClientRectangle);
            }

            Color backColor;
            Color borderColor;
            Color foreColor;
            ResolveColors(out backColor, out borderColor, out foreColor);

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiGeometry.RoundRect(bounds, 8))
            {
                using (SolidBrush fill = new SolidBrush(backColor))
                {
                    e.Graphics.FillPath(fill, path);
                }

                if (_kind == ModernButtonKind.Secondary || (Focused && Enabled))
                {
                    using (Pen border = new Pen(borderColor, 1))
                    {
                        e.Graphics.DrawPath(border, path);
                    }
                }
            }

            int iconSize = 16;
            int gap = _icon.HasValue ? 8 : 0;
            Size textSize = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, Height), TextFormatFlags.NoPadding);
            int totalWidth = textSize.Width + (_icon.HasValue ? iconSize + gap : 0);
            int startX = Math.Max(10, (Width - totalWidth) / 2);
            int centerY = Height / 2;
            int textY = centerY - (textSize.Height / 2);

            if (_icon.HasValue)
            {
                AppIcons.Draw(
                    e.Graphics,
                    new Rectangle(startX, centerY - (iconSize / 2), iconSize, iconSize),
                    _icon.Value,
                    foreColor,
                    1.8F);
                startX += iconSize + gap;
            }

            Rectangle textBounds = new Rectangle(
                startX,
                textY,
                Math.Max(1, Width - startX - 8),
                textSize.Height);

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                textBounds,
                foreColor,
                TextFormatFlags.NoPadding |
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            if (Focused && Enabled)
            {
                Rectangle focus = new Rectangle(5, 5, Width - 11, Height - 11);
                using (Pen focusPen = new Pen(Color.FromArgb(95, foreColor), 1))
                {
                    focusPen.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawRectangle(focusPen, focus);
                }
            }
        }

        private void ResolveColors(out Color backColor, out Color borderColor, out Color foreColor)
        {
            if (!Enabled)
            {
                if (_kind == ModernButtonKind.Primary)
                {
                    backColor = Color.FromArgb(168, 203, 183);
                    borderColor = backColor;
                    foreColor = Color.White;
                }
                else
                {
                    backColor = Theme.DisabledFill;
                    borderColor = Theme.Border;
                    foreColor = Color.FromArgb(157, 171, 163);
                }
                return;
            }

            if (_kind == ModernButtonKind.Primary)
            {
                backColor = _pressed ? Theme.AccentPressed : (_hover ? Theme.AccentHover : Theme.Accent);
                borderColor = backColor;
                foreColor = Color.White;
                return;
            }

            if (_kind == ModernButtonKind.Secondary)
            {
                backColor = _pressed
                    ? Color.FromArgb(223, 237, 228)
                    : (_hover ? Color.FromArgb(241, 248, 243) : Theme.Card);
                borderColor = _hover ? Theme.BorderStrong : Theme.Border;
                foreColor = Theme.Text;
                return;
            }

            backColor = _pressed
                ? Color.FromArgb(226, 234, 228)
                : (_hover ? Theme.SoftGray : _surfaceColor);
            borderColor = backColor;
            foreColor = _hover ? Theme.Primary : Theme.Muted;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Cursor = Enabled ? Cursors.Hand : Cursors.Default;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }
    }
}
