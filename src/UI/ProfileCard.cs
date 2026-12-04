using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProfileCard : Panel
    {
        private readonly ProfileInfo _profile;
        private readonly Label _title;
        private readonly Label _description;
        private readonly Label _details;
        private readonly Label _hint;
        private bool _selected;

        public event EventHandler SelectRequested;

        public ProfileInfo Profile
        {
            get { return _profile; }
        }

        public bool Selected
        {
            get { return _selected; }
        }

        public ProfileCard(ProfileInfo profile)
        {
            _profile = profile;
            BackColor = Theme.Card;
            Cursor = Cursors.Hand;
            Padding = new Padding(18);
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(8);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.BackColor = Color.Transparent;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);

            _title = new Label();
            _title.Text = profile.Name;
            _title.Font = Theme.CardTitle;
            _title.ForeColor = Theme.Primary;
            _title.AutoSize = true;
            _title.Margin = new Padding(0, 0, 0, 2);
            layout.Controls.Add(_title, 0, 0);

            _description = new Label();
            _description.Text = profile.Description;
            _description.Font = Theme.Body;
            _description.ForeColor = Theme.Muted;
            _description.AutoSize = true;
            _description.MaximumSize = new Size(390, 0);
            _description.Margin = new Padding(0, 0, 0, 12);
            layout.Controls.Add(_description, 0, 1);

            _details = new Label();
            _details.Text = BuildDetails(profile);
            _details.Font = Theme.Body;
            _details.ForeColor = Theme.Text;
            _details.AutoSize = true;
            _details.MaximumSize = new Size(390, 0);
            _details.Margin = new Padding(0, 0, 0, 12);
            layout.Controls.Add(_details, 0, 2);

            _hint = new Label();
            _hint.Text = "Clique para selecionar";
            _hint.Font = Theme.Small;
            _hint.ForeColor = Theme.Accent;
            _hint.AutoSize = true;
            _hint.Margin = new Padding(0);
            layout.Controls.Add(_hint, 0, 3);

            WireClick(this);
            WireClick(layout);
            WireClick(_title);
            WireClick(_description);
            WireClick(_details);
            WireClick(_hint);
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            BackColor = selected ? Theme.SoftGreen : Theme.Card;
            _hint.Text = selected ? "Selecionado" : "Clique para selecionar";
            _hint.ForeColor = selected ? Theme.Success : Theme.Accent;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (_selected)
            {
                using (Pen pen = new Pen(Theme.Accent, 3))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
                }
            }
        }

        private void WireClick(Control control)
        {
            control.Cursor = Cursors.Hand;
            control.Click += delegate
            {
                if (SelectRequested != null)
                {
                    SelectRequested(this, EventArgs.Empty);
                }
            };
        }

        private static string BuildDetails(ProfileInfo profile)
        {
            string network;
            if (string.Equals(profile.Mode, "dhcp", StringComparison.OrdinalIgnoreCase))
            {
                network = "IPv4: automatico (DHCP)";
            }
            else
            {
                network = "IPv4: " + (string.IsNullOrEmpty(profile.Ip) ? "nao configurado" : profile.Ip);
            }

            string proxy = profile.ProxyEnabled
                ? "Proxy: " + profile.ProxyServer
                : "Proxy: desligado";

            return network + "\r\n" + proxy;
        }
    }
}
