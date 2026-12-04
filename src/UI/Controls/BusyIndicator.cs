using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class BusyIndicator : Control
    {
        private readonly Timer _timer;
        private bool _active;
        private float _angle;

        public BusyIndicator()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            Size = new Size(18, 18);
            BackColor = Theme.Card;
            Visible = false;

            _timer = new Timer();
            _timer.Interval = 70;
            _timer.Tick += delegate
            {
                _angle += 32F;
                if (_angle >= 360F)
                {
                    _angle -= 360F;
                }
                Invalidate();
            };
        }

        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value;
                Visible = value;
                _timer.Enabled = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (!_active)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bounds = new Rectangle(2, 2, Width - 5, Height - 5);

            using (Pen track = new Pen(Color.FromArgb(226, 237, 230), 2F))
            {
                e.Graphics.DrawEllipse(track, bounds);
            }

            using (Pen arc = new Pen(Theme.Accent, 2F))
            {
                arc.StartCap = LineCap.Round;
                arc.EndCap = LineCap.Round;
                e.Graphics.DrawArc(arc, bounds, _angle, 250F);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
