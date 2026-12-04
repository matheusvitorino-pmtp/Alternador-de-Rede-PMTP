using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProfileCard : ModernCard
    {
        private readonly ProfileInfo _profile;
        private readonly Label _description;
        private readonly Label _hint;
        private readonly Label _ipv4;
        private readonly Label _dns;
        private readonly Label _proxy;
        private readonly StatusBadge _selectedBadge;
        private readonly IconDisc _icon;
        private bool _selected;
        private bool _hover;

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

            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Padding = new Padding(18);
            Margin = new Padding(0);
            Radius = 12;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 5;
            root.BackColor = Color.Transparent;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 19));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            Controls.Add(root);

            TableLayoutPanel top = new TableLayoutPanel();
            top.Dock = DockStyle.Fill;
            top.AutoSize = false;
            top.ColumnCount = 2;
            top.RowCount = 1;
            top.BackColor = Color.Transparent;
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            top.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            top.Margin = new Padding(0);
            root.Controls.Add(top, 0, 0);

            _icon = new IconDisc();
            _icon.Kind = GetProfileIcon(profile);
            _icon.Size = new Size(38, 38);
            _icon.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _icon.Margin = new Padding(0, 3, 10, 0);
            _icon.Cursor = Cursors.Hand;
            top.Controls.Add(_icon, 0, 0);

            TableLayoutPanel titles = new TableLayoutPanel();
            titles.Dock = DockStyle.Fill;
            titles.ColumnCount = 1;
            titles.RowCount = 2;
            titles.BackColor = Color.Transparent;
            titles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            titles.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            titles.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            titles.Margin = new Padding(0);
            top.Controls.Add(titles, 1, 0);

            Label title = new Label();
            title.Text = profile.Name;
            title.Font = Theme.CardTitle;
            title.ForeColor = Theme.Primary;
            title.AutoSize = false;
            title.Dock = DockStyle.Fill;
            title.AutoEllipsis = true;
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.BackColor = Color.Transparent;
            title.Margin = new Padding(0);
            titles.Controls.Add(title, 0, 0);

            _description = new Label();
            _description.Text = string.IsNullOrEmpty(profile.Description) ? "Sem descrição" : profile.Description;
            _description.Font = Theme.Small;
            _description.ForeColor = Theme.Muted;
            _description.AutoSize = false;
            _description.Dock = DockStyle.Fill;
            _description.AutoEllipsis = true;
            _description.TextAlign = ContentAlignment.MiddleLeft;
            _description.BackColor = Color.Transparent;
            _description.Margin = new Padding(0);
            titles.Controls.Add(_description, 0, 1);

            Panel divider = new Panel();
            divider.Dock = DockStyle.Top;
            divider.Height = 1;
            divider.BackColor = Theme.Border;
            divider.Margin = new Padding(0, 10, 0, 8);
            root.Controls.Add(divider, 0, 1);

            TableLayoutPanel details = new TableLayoutPanel();
            details.Dock = DockStyle.Fill;
            details.AutoSize = false;
            details.ColumnCount = 2;
            details.RowCount = 3;
            details.BackColor = Color.Transparent;
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            details.Margin = new Padding(0);
            details.Padding = new Padding(0);
            root.Controls.Add(details, 0, 2);

            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));

            _ipv4 = AddDetailRow(details, 0, "IPv4", BuildIpv4(profile));
            _dns = AddDetailRow(details, 1, "DNS", BuildDns(profile));
            _proxy = AddDetailRow(details, 2, "Proxy", BuildProxy(profile));

            TableLayoutPanel bottom = new TableLayoutPanel();
            bottom.Dock = DockStyle.Fill;
            bottom.AutoSize = false;
            bottom.ColumnCount = 2;
            bottom.RowCount = 1;
            bottom.BackColor = Color.Transparent;
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            bottom.Margin = new Padding(0);
            root.Controls.Add(bottom, 0, 4);

            _hint = new Label();
            _hint.Text = "Clique para selecionar";
            _hint.Font = Theme.SmallBold;
            _hint.ForeColor = Theme.Accent;
            _hint.AutoSize = false;
            _hint.Dock = DockStyle.Fill;
            _hint.TextAlign = ContentAlignment.MiddleLeft;
            _hint.AutoEllipsis = true;
            _hint.BackColor = Color.Transparent;
            _hint.Margin = new Padding(0);
            bottom.Controls.Add(_hint, 0, 0);

            _selectedBadge = new StatusBadge();
            _selectedBadge.Text = "Selecionado";
            _selectedBadge.Tone = StatusTone.Emphasis;
            _selectedBadge.SurfaceColor = Theme.Card;
            _selectedBadge.Visible = false;
            _selectedBadge.Anchor = AnchorStyles.Right;
            _selectedBadge.Margin = new Padding(8, 0, 0, 0);
            _selectedBadge.Cursor = Cursors.Hand;
            bottom.Controls.Add(_selectedBadge, 1, 0);

            AttachInteraction(this);
            AttachInteraction(root);
            AttachInteraction(top);
            AttachInteraction(titles);
            AttachInteraction(title);
            AttachInteraction(_description);
            AttachInteraction(_icon);
            AttachInteraction(details);
            AttachInteraction(bottom);
            AttachInteraction(_hint);
            AttachInteraction(_selectedBadge);
            foreach (Control control in details.Controls)
            {
                AttachInteraction(control);
            }

            UpdateAppearance();
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            _selectedBadge.Visible = selected;
            _hint.Text = selected ? "Pronto para aplicar" : "Clique para selecionar";
            _hint.ForeColor = selected ? Theme.Success : Theme.Accent;
            UpdateAppearance();
        }

        private void UpdateAppearance()
        {
            FillColor = _selected
                ? Theme.Selection
                : (_hover ? Color.FromArgb(249, 252, 250) : Theme.Card);
            BorderColor = _selected ? Theme.Accent : (_hover ? Theme.BorderStrong : Theme.Border);
            BorderWidth = _selected ? 2 : 1;
            _icon.Style = _selected ? IconDiscStyle.Solid : IconDiscStyle.Soft;
            _icon.BackColor = _selected ? Theme.Selection : (_hover ? Color.FromArgb(249, 252, 250) : Theme.Card);
            _selectedBadge.SurfaceColor = _selected ? Theme.Selection : Theme.Card;
            Invalidate();
        }

        private void SetHover(bool hover)
        {
            if (_hover == hover)
            {
                return;
            }
            _hover = hover;
            UpdateAppearance();
        }

        private void AttachInteraction(Control control)
        {
            control.Cursor = Cursors.Hand;
            control.Click += delegate
            {
                if (SelectRequested != null)
                {
                    SelectRequested(this, EventArgs.Empty);
                }
            };
            control.MouseEnter += delegate { SetHover(true); };
            control.MouseLeave += delegate
            {
                if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
                {
                    SetHover(false);
                }
            };
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                if (SelectRequested != null)
                {
                    SelectRequested(this, EventArgs.Empty);
                }
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            UpdateAppearance();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            UpdateAppearance();
            base.OnLostFocus(e);
        }

        private static Label AddDetailRow(TableLayoutPanel details, int row, string caption, string value)
        {
            Label label = new Label();
            label.Text = caption;
            label.Font = Theme.Small;
            label.ForeColor = Theme.Muted;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.BackColor = Color.Transparent;
            label.Margin = new Padding(0);
            details.Controls.Add(label, 0, row);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = Theme.BodyBold;
            valueLabel.ForeColor = Theme.Text;
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleRight;
            valueLabel.AutoEllipsis = true;
            valueLabel.BackColor = Color.Transparent;
            valueLabel.Margin = new Padding(0);
            details.Controls.Add(valueLabel, 1, row);
            return valueLabel;
        }

        private static AppIconKind GetProfileIcon(ProfileInfo profile)
        {
            string id = (profile.Id ?? "").ToLowerInvariant();
            string name = (profile.Name ?? "").ToLowerInvariant();

            if (id.Contains("casa") || name.Contains("casa") || name.Contains("resid"))
            {
                return AppIconKind.Home;
            }

            if (id.Contains("prefeitura") || name.Contains("prefeitura") || name.Contains("corpor"))
            {
                return AppIconKind.Building;
            }

            return AppIconKind.Network;
        }

        private static string BuildIpv4(ProfileInfo profile)
        {
            if (string.Equals(profile.Mode, "dhcp", StringComparison.OrdinalIgnoreCase))
            {
                return "Automático (DHCP)";
            }

            return string.IsNullOrEmpty(profile.Ip) ? "Não configurado" : profile.Ip;
        }

        private static string BuildDns(ProfileInfo profile)
        {
            if (string.Equals(profile.Mode, "dhcp", StringComparison.OrdinalIgnoreCase))
            {
                return "Automático";
            }

            return string.IsNullOrEmpty(profile.Dns) ? "Não configurado" : profile.Dns;
        }

        private static string BuildProxy(ProfileInfo profile)
        {
            if (!profile.ProxyEnabled)
            {
                return "Sem proxy";
            }

            return string.IsNullOrEmpty(profile.ProxyServer) ? "Configurado" : profile.ProxyServer;
        }
    }
}
