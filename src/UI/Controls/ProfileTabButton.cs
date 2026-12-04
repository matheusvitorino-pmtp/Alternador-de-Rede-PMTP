using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProfileTabButton : Control
    {
        private readonly string _title;
        private readonly string _caption;
        private readonly AppIconKind _icon;
        private bool _selected;
        private bool _hover;

        public ProfileTabButton(string title, string caption, AppIconKind icon)
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            _title = title ?? "";
            _caption = caption ?? "";
            _icon = icon;

            Height = 58;
            Cursor = Cursors.Hand;
            BackColor = Theme.Background;
            TabStop = true;
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (SolidBrush surface = new SolidBrush(Theme.Background))
            {
                e.Graphics.FillRectangle(surface, ClientRectangle);
            }

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill = _selected ? Theme.Selection : (_hover ? Color.FromArgb(250, 252, 251) : Theme.Card);
            Color border = _selected ? Theme.Accent : (_hover ? Theme.BorderStrong : Theme.Border);

            using (GraphicsPath path = UiGeometry.RoundRect(bounds, 10))
            {
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    e.Graphics.FillPath(brush, path);
                }
                using (Pen pen = new Pen(border, _selected ? 1.6F : 1F))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }

            Rectangle discBounds = new Rectangle(12, 12, 34, 34);
            using (GraphicsPath disc = UiGeometry.RoundRect(discBounds, 9))
            using (SolidBrush discBrush = new SolidBrush(_selected ? Theme.Accent : Theme.SoftGreen))
            {
                e.Graphics.FillPath(discBrush, disc);
            }

            AppIcons.Draw(
                e.Graphics,
                new Rectangle(20, 20, 18, 18),
                _icon,
                _selected ? Color.White : Theme.Primary,
                1.8F);

            int textWidth = Math.Max(1, Width - 92);
            TextRenderer.DrawText(
                e.Graphics,
                _title,
                Theme.BodyBold,
                new Rectangle(56, 11, textWidth, 19),
                Theme.Text,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            TextRenderer.DrawText(
                e.Graphics,
                _caption,
                Theme.Small,
                new Rectangle(56, 30, textWidth, 18),
                Theme.Muted,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);

            if (_selected)
            {
                Rectangle checkBounds = new Rectangle(Width - 32, (Height - 18) / 2, 18, 18);
                using (SolidBrush checkFill = new SolidBrush(Theme.Accent))
                {
                    e.Graphics.FillEllipse(checkFill, checkBounds);
                }
                AppIcons.Draw(
                    e.Graphics,
                    new Rectangle(checkBounds.X + 4, checkBounds.Y + 4, 10, 10),
                    AppIconKind.Check,
                    Color.White,
                    2.4F);
            }

            if (Focused)
            {
                using (Pen focus = new Pen(Color.FromArgb(90, Theme.Accent), 1F))
                {
                    focus.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawRectangle(focus, 4, 4, Width - 9, Height - 9);
                }
            }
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
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }
    }
}
