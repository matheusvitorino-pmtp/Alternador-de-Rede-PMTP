using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class AppHeader : Panel
    {
        private readonly string _title;
        private readonly string _subtitle;
        private readonly string _version;

        public AppHeader(string title, string subtitle, string version)
        {
            _title = title;
            _subtitle = subtitle;
            _version = version;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Dock = DockStyle.Fill;
            BackColor = Theme.Primary;
            Padding = new Padding(24, 10, 24, 10);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 1;
            root.BackColor = Color.Transparent;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            TableLayoutPanel brand = new TableLayoutPanel();
            brand.Dock = DockStyle.Fill;
            brand.ColumnCount = 2;
            brand.RowCount = 1;
            brand.BackColor = Color.Transparent;
            brand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
            brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            brand.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(brand, 0, 0);

            BrandBadge badge = new BrandBadge();
            badge.Dock = DockStyle.Fill;
            badge.Margin = new Padding(0, 4, 12, 4);
            brand.Controls.Add(badge, 0, 0);

            TableLayoutPanel titles = new TableLayoutPanel();
            titles.Dock = DockStyle.Fill;
            titles.ColumnCount = 1;
            titles.RowCount = 5;
            titles.BackColor = Color.Transparent;
            titles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            titles.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            titles.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            brand.Controls.Add(titles, 1, 0);

            Label overline = new Label();
            overline.Text = "PREFEITURA MUNICIPAL DE TRÊS PONTAS";
            overline.Font = Theme.HeaderOverline;
            overline.ForeColor = Color.FromArgb(168, 213, 188);
            overline.AutoSize = true;
            overline.BackColor = Color.Transparent;
            overline.Margin = new Padding(0, 0, 0, 1);
            titles.Controls.Add(overline, 0, 1);

            Label titleLabel = new Label();
            titleLabel.Text = _title;
            titleLabel.Font = Theme.HeaderTitle;
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Margin = new Padding(0);
            titles.Controls.Add(titleLabel, 0, 2);

            Label subtitleLabel = new Label();
            subtitleLabel.Text = _subtitle;
            subtitleLabel.Font = Theme.Subtitle;
            subtitleLabel.ForeColor = Theme.HeaderSubtle;
            subtitleLabel.AutoSize = true;
            subtitleLabel.BackColor = Color.Transparent;
            subtitleLabel.Margin = new Padding(1, 1, 0, 0);
            titles.Controls.Add(subtitleLabel, 0, 3);

            TableLayoutPanel right = new TableLayoutPanel();
            right.Dock = DockStyle.Fill;
            right.ColumnCount = 1;
            right.RowCount = 5;
            right.BackColor = Color.Transparent;
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            root.Controls.Add(right, 1, 0);

            if (!string.IsNullOrEmpty(_version))
            {
                HeaderChip chip = new HeaderChip(_version);
                chip.Anchor = AnchorStyles.Right;
                chip.Margin = new Padding(0, 0, 0, 3);
                right.Controls.Add(chip, 0, 1);
            }

            Label internalUse = new Label();
            internalUse.Text = "USO INTERNO";
            internalUse.Font = Theme.TinyBold;
            internalUse.ForeColor = Color.FromArgb(160, 207, 181);
            internalUse.AutoSize = true;
            internalUse.BackColor = Color.Transparent;
            internalUse.Anchor = AnchorStyles.Right;
            internalUse.Margin = new Padding(0);
            right.Controls.Add(internalUse, 0, 2);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Rectangle bounds = ClientRectangle;
            using (LinearGradientBrush gradient = new LinearGradientBrush(
                bounds,
                Theme.Primary,
                Theme.PrimaryDark,
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(gradient, bounds);
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush soft = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(soft, Width - 200, -110, 280, 280);
                e.Graphics.FillEllipse(soft, Width - 95, 52, 150, 150);
            }

            using (SolidBrush accent = new SolidBrush(Theme.Accent))
            {
                e.Graphics.FillRectangle(accent, 0, Height - 3, Width, 3);
            }
        }

        private class BrandBadge : Control
        {
            private readonly Image _image;

            public BrandBadge()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);

                BackColor = Color.Transparent;
                _image = Branding.LoadBrasao();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath path = UiGeometry.RoundRect(bounds, 12))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(238, 255, 255, 255)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                if (_image != null)
                {
                    int padding = 5;
                    Rectangle imageBounds = new Rectangle(
                        padding,
                        padding,
                        Math.Max(1, Width - (padding * 2)),
                        Math.Max(1, Height - (padding * 2)));

                    GraphicsState state = e.Graphics.Save();
                    try
                    {
                        using (GraphicsPath clip = UiGeometry.RoundRect(bounds, 12))
                        {
                            e.Graphics.SetClip(clip);
                        }
                        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        e.Graphics.DrawImage(_image, imageBounds);
                    }
                    finally
                    {
                        e.Graphics.Restore(state);
                    }
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && _image != null)
                {
                    _image.Dispose();
                }
                base.Dispose(disposing);
            }
        }

        private class HeaderChip : Control
        {
            private readonly string _text;

            public HeaderChip(string text)
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);

                _text = text ?? "";
                BackColor = Color.Transparent;
                Height = 26;
                Size textSize = TextRenderer.MeasureText(_text, Theme.SmallBold, new Size(int.MaxValue, 26), TextFormatFlags.NoPadding);
                Width = textSize.Width + 22;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath path = UiGeometry.RoundRect(bounds, 8))
                {
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(36, 255, 255, 255)))
                    {
                        e.Graphics.FillPath(fill, path);
                    }
                    using (Pen border = new Pen(Color.FromArgb(62, 255, 255, 255), 1F))
                    {
                        e.Graphics.DrawPath(border, path);
                    }
                }

                Rectangle textBounds = new Rectangle(0, 0, Width, Height);
                TextRenderer.DrawText(
                    e.Graphics,
                    _text,
                    Theme.SmallBold,
                    textBounds,
                    Color.White,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix |
                    TextFormatFlags.NoPadding);
            }
        }
    }
}
