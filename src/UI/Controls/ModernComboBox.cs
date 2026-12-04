using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ModernComboBox : UserControl
    {
        private readonly ComboBox _combo;
        private bool _focused;
        private Color _surfaceColor = Theme.Card;

        public ModernComboBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Height = 34;
            BackColor = _surfaceColor;
            Font = Theme.Body;

            _combo = new ComboBox();
            _combo.DropDownStyle = ComboBoxStyle.DropDownList;
            _combo.FlatStyle = FlatStyle.Flat;
            _combo.DrawMode = DrawMode.OwnerDrawFixed;
            _combo.ItemHeight = 24;
            _combo.IntegralHeight = false;
            _combo.DropDownHeight = 220;
            _combo.BackColor = Theme.Card;
            _combo.ForeColor = Theme.Text;
            _combo.Font = Theme.Body;
            _combo.DrawItem += DrawItem;
            _combo.GotFocus += delegate
            {
                _focused = true;
                Invalidate();
            };
            _combo.LostFocus += delegate
            {
                _focused = false;
                Invalidate();
            };
            _combo.DropDown += delegate
            {
                _focused = true;
                Invalidate();
            };
            _combo.DropDownClosed += delegate
            {
                _focused = _combo.Focused;
                Invalidate();
            };
            Controls.Add(_combo);
        }

        public ComboBox ObjectCollectionOwner
        {
            get { return _combo; }
        }

        public ComboBox.ObjectCollection Items
        {
            get { return _combo.Items; }
        }

        public int SelectedIndex
        {
            get { return _combo.SelectedIndex; }
            set { _combo.SelectedIndex = value; }
        }

        public event EventHandler SelectedIndexChanged
        {
            add { _combo.SelectedIndexChanged += value; }
            remove { _combo.SelectedIndexChanged -= value; }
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

            if (_combo == null)
            {
                return;
            }

            int height = Math.Min(26, Math.Max(20, Height - 8));
            _combo.SetBounds(8, (Height - height) / 2, Math.Max(1, Width - 16), height);
        }

        private void DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _combo.Items.Count)
            {
                return;
            }

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush background = new SolidBrush(selected ? Theme.Selection : Theme.Card))
            {
                e.Graphics.FillRectangle(background, e.Bounds);
            }

            Rectangle textBounds = new Rectangle(
                e.Bounds.X + 8,
                e.Bounds.Y,
                Math.Max(1, e.Bounds.Width - 12),
                e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                Convert.ToString(_combo.Items[e.Index]),
                _combo.Font,
                textBounds,
                selected ? Theme.Primary : Theme.Text,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (SolidBrush surface = new SolidBrush(_surfaceColor))
            {
                e.Graphics.FillRectangle(surface, ClientRectangle);
            }

            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiGeometry.RoundRect(bounds, 7))
            using (SolidBrush brush = new SolidBrush(Enabled ? Theme.Card : Theme.DisabledFill))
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

        protected override void OnEnabledChanged(EventArgs e)
        {
            _combo.BackColor = Enabled ? Theme.Card : Theme.DisabledFill;
            _combo.ForeColor = Enabled ? Theme.Text : Theme.Muted;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _combo.Focus();
            base.OnMouseDown(e);
        }
    }
}
