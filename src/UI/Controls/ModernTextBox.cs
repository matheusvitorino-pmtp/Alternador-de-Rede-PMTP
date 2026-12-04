using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ModernTextBox : UserControl
    {
        private readonly TextBox _box;
        private bool _focused;
        private bool _readOnly;
        private Color _surfaceColor = Theme.Card;

        public ModernTextBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Height = 34;
            BackColor = _surfaceColor;
            Cursor = Cursors.IBeam;
            Font = Theme.Body;

            _box = new TextBox();
            _box.BorderStyle = BorderStyle.None;
            _box.Font = Theme.Body;
            _box.BackColor = Theme.Card;
            _box.ForeColor = Theme.Text;
            _box.TabStop = true;
            _box.GotFocus += delegate
            {
                _focused = true;
                Invalidate();
            };
            _box.LostFocus += delegate
            {
                _focused = false;
                Invalidate();
            };
            _box.TextChanged += delegate
            {
                OnTextChanged(EventArgs.Empty);
            };
            Controls.Add(_box);
        }

        public TextBox InnerTextBox
        {
            get { return _box; }
        }

        public override string Text
        {
            get { return _box.Text; }
            set { _box.Text = value ?? ""; }
        }

        public bool Multiline
        {
            get { return _box.Multiline; }
            set
            {
                _box.Multiline = value;
                _box.AcceptsReturn = value;
                if (value)
                {
                    _box.ScrollBars = ScrollBars.Vertical;
                    Height = 64;
                }
                else
                {
                    _box.ScrollBars = ScrollBars.None;
                    Height = 34;
                }
            }
        }

        public ScrollBars ScrollBars
        {
            get { return _box.ScrollBars; }
            set { _box.ScrollBars = value; }
        }

        public bool ReadOnly
        {
            get { return _readOnly; }
            set
            {
                _readOnly = value;
                _box.ReadOnly = value;
                _box.TabStop = !value;
                Invalidate();
            }
        }

        public bool UseSystemPasswordChar
        {
            get { return _box.UseSystemPasswordChar; }
            set { _box.UseSystemPasswordChar = value; }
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

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (_box == null)
            {
                return;
            }

            int left = 10;
            int width = Math.Max(1, Width - 20);

            if (_box.Multiline)
            {
                _box.SetBounds(left, 6, width, Math.Max(1, Height - 12));
            }
            else
            {
                int textHeight = _box.PreferredHeight;
                _box.SetBounds(left, Math.Max(3, (Height - textHeight) / 2), width, textHeight);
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

            Color fill = !Enabled
                ? Theme.DisabledFill
                : (_readOnly ? Theme.SoftGray : Theme.Card);

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiGeometry.RoundRect(bounds, 7))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                e.Graphics.FillPath(brush, path);

                using (Pen border = new Pen(
                    _focused && Enabled ? Theme.Accent : Theme.Border,
                    _focused && Enabled ? 1.6F : 1F))
                {
                    e.Graphics.DrawPath(border, path);
                }
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _box.Focus();
            base.OnMouseDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            _box.BackColor = Enabled ? Theme.Card : Theme.DisabledFill;
            Invalidate();
            base.OnEnabledChanged(e);
        }
    }
}
