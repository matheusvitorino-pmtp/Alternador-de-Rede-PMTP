using System;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProfileEditor : UserControl
    {
        private readonly NetworkProfile _profile;

        private TextBox _txtName;
        private TextBox _txtDescription;
        private ComboBox _cboMode;
        private TextBox _txtIp;
        private TextBox _txtMask;
        private TextBox _txtGateway;
        private TextBox _txtDns1;
        private TextBox _txtDns2;
        private TextBox _txtSuffix;
        private ComboBox _cboAdapterType;
        private TextBox _txtAdapterMatch;
        private CheckBox _chkProxy;
        private TextBox _txtProxyServer;
        private TextBox _txtProxyBypass;
        private Label _lblCaptureInfo;

        public ProfileEditor(NetworkProfile profile)
        {
            _profile = profile;
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = Theme.Background;
            Padding = new Padding(12);
            BuildUi();
            LoadProfile(profile);
        }

        public NetworkProfile Profile
        {
            get { return _profile; }
        }

        private void BuildUi()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Top;
            root.AutoSize = true;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Theme.Background;
            root.Padding = new Padding(0);
            Controls.Add(root);

            root.Controls.Add(BuildIdentificationGroup(), 0, 0);
            root.Controls.Add(BuildNetworkGroup(), 0, 1);
            root.Controls.Add(BuildProxyGroup(), 0, 2);
        }

        private GroupBox BuildIdentificationGroup()
        {
            GroupBox group = new GroupBox();
            group.Text = "Identificacao";
            group.Dock = DockStyle.Top;
            group.AutoSize = true;
            group.Font = Theme.BodyBold;
            group.ForeColor = Theme.Text;
            group.Padding = new Padding(10);

            TableLayoutPanel table = CreateTable(3);
            AddLabel(table, "Nome", 0);
            _txtName = AddTextBox(table, 0);
            AddLabel(table, "Descricao", 1);
            _txtDescription = AddTextBox(table, 1);
            _txtDescription.Multiline = true;
            _txtDescription.Height = 46;
            _txtDescription.ScrollBars = ScrollBars.Vertical;
            AddLabel(table, "Identificador", 2);
            Label id = new Label();
            id.Text = _profile.Id;
            id.Dock = DockStyle.Fill;
            id.TextAlign = ContentAlignment.MiddleLeft;
            id.ForeColor = Theme.Muted;
            table.Controls.Add(id, 1, 2);

            group.Controls.Add(table);
            return group;
        }

        private GroupBox BuildNetworkGroup()
        {
            GroupBox group = new GroupBox();
            group.Text = "Rede";
            group.Dock = DockStyle.Top;
            group.AutoSize = true;
            group.Font = Theme.BodyBold;
            group.ForeColor = Theme.Text;
            group.Padding = new Padding(10);

            TableLayoutPanel table = CreateTable(10);

            AddLabel(table, "Modo", 0);
            _cboMode = new ComboBox();
            _cboMode.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboMode.Dock = DockStyle.Fill;
            _cboMode.Items.Add("IP fixo");
            _cboMode.Items.Add("DHCP");
            _cboMode.SelectedIndexChanged += delegate { UpdateEnabledState(); };
            table.Controls.Add(_cboMode, 1, 0);

            AddLabel(table, "Endereco IP", 1);
            _txtIp = AddTextBox(table, 1);
            AddLabel(table, "Mascara", 2);
            _txtMask = AddTextBox(table, 2);
            AddLabel(table, "Gateway", 3);
            _txtGateway = AddTextBox(table, 3);
            AddLabel(table, "DNS 1", 4);
            _txtDns1 = AddTextBox(table, 4);
            AddLabel(table, "DNS 2", 5);
            _txtDns2 = AddTextBox(table, 5);
            AddLabel(table, "Sufixo DNS", 6);
            _txtSuffix = AddTextBox(table, 6);

            AddLabel(table, "Tipo de adaptador", 7);
            _cboAdapterType = new ComboBox();
            _cboAdapterType.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboAdapterType.Dock = DockStyle.Fill;
            _cboAdapterType.Items.Add("Qualquer adaptador fisico");
            _cboAdapterType.Items.Add("Somente Ethernet");
            _cboAdapterType.Items.Add("Somente Wi-Fi");
            table.Controls.Add(_cboAdapterType, 1, 7);

            AddLabel(table, "Filtro do adaptador", 8);
            _txtAdapterMatch = AddTextBox(table, 8);
            _txtAdapterMatch.ForeColor = Theme.Muted;

            Panel capturePanel = new Panel();
            capturePanel.Dock = DockStyle.Fill;
            capturePanel.AutoSize = true;

            Button capture = new Button();
            capture.Text = "Capturar configuracao atual";
            capture.AutoSize = true;
            capture.FlatStyle = FlatStyle.Flat;
            capture.BackColor = Theme.SoftGray;
            capture.ForeColor = Theme.Text;
            capture.FlatAppearance.BorderColor = Theme.Border;
            capture.Click += delegate { CaptureCurrent(); };
            capturePanel.Controls.Add(capture);

            _lblCaptureInfo = new Label();
            _lblCaptureInfo.AutoSize = true;
            _lblCaptureInfo.ForeColor = Theme.Muted;
            _lblCaptureInfo.Font = Theme.Small;
            _lblCaptureInfo.Location = new Point(capture.Width + 12, 8);
            _lblCaptureInfo.Text = "Le os dados do adaptador ativo. Nao altera nada.";
            capturePanel.Controls.Add(_lblCaptureInfo);

            table.Controls.Add(capturePanel, 1, 9);

            group.Controls.Add(table);
            return group;
        }

        private GroupBox BuildProxyGroup()
        {
            GroupBox group = new GroupBox();
            group.Text = "Proxy";
            group.Dock = DockStyle.Top;
            group.AutoSize = true;
            group.Font = Theme.BodyBold;
            group.ForeColor = Theme.Text;
            group.Padding = new Padding(10);

            TableLayoutPanel table = CreateTable(4);

            _chkProxy = new CheckBox();
            _chkProxy.Text = "Usar proxy neste perfil";
            _chkProxy.AutoSize = true;
            _chkProxy.CheckedChanged += delegate { UpdateEnabledState(); };
            table.Controls.Add(_chkProxy, 0, 0);
            table.SetColumnSpan(_chkProxy, 2);

            AddLabel(table, "Servidor", 1);
            _txtProxyServer = AddTextBox(table, 1);
            _txtProxyServer.ForeColor = Theme.Muted;

            AddLabel(table, "Bypass", 2);
            _txtProxyBypass = AddTextBox(table, 2);
            _txtProxyBypass.Multiline = true;
            _txtProxyBypass.Height = 58;
            _txtProxyBypass.ScrollBars = ScrollBars.Vertical;

            Label hint = new Label();
            hint.Text = "Separe as excecoes por ponto e virgula. Ex.: <local>;10.*;192.168.*";
            hint.AutoSize = true;
            hint.ForeColor = Theme.Muted;
            hint.Font = Theme.Small;
            table.Controls.Add(hint, 1, 3);

            group.Controls.Add(table);
            return group;
        }

        private static TableLayoutPanel CreateTable(int rows)
        {
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.ColumnCount = 2;
            table.RowCount = rows;
            table.Padding = new Padding(4);
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return table;
        }

        private static void AddLabel(TableLayoutPanel table, string text, int row)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = Theme.Text;
            label.Font = Theme.Body;
            label.Margin = new Padding(3, 6, 3, 6);
            table.Controls.Add(label, 0, row);
        }

        private static TextBox AddTextBox(TableLayoutPanel table, int row)
        {
            TextBox box = new TextBox();
            box.Dock = DockStyle.Fill;
            box.Font = Theme.Body;
            box.Margin = new Padding(3, 4, 3, 4);
            table.Controls.Add(box, 1, row);
            return box;
        }

        public void LoadProfile(NetworkProfile profile)
        {
            _txtName.Text = profile.Name;
            _txtDescription.Text = profile.Description;
            _cboMode.SelectedIndex = profile.IsDhcp ? 1 : 0;
            _txtIp.Text = profile.Ip;
            _txtMask.Text = profile.Mask;
            _txtGateway.Text = profile.Gateway;
            _txtDns1.Text = profile.Dns1;
            _txtDns2.Text = profile.Dns2;
            _txtSuffix.Text = profile.DnsSuffix;
            _txtAdapterMatch.Text = profile.AdapterMatch;

            if (string.Equals(profile.AdapterType, "ethernet", StringComparison.OrdinalIgnoreCase))
            {
                _cboAdapterType.SelectedIndex = 1;
            }
            else if (string.Equals(profile.AdapterType, "wifi", StringComparison.OrdinalIgnoreCase))
            {
                _cboAdapterType.SelectedIndex = 2;
            }
            else
            {
                _cboAdapterType.SelectedIndex = 0;
            }

            _chkProxy.Checked = profile.ProxyEnabled;
            _txtProxyServer.Text = profile.ProxyServer;
            _txtProxyBypass.Text = profile.ProxyBypass;
            UpdateEnabledState();
        }

        public void SaveProfile(NetworkProfile profile)
        {
            profile.Name = _txtName.Text.Trim();
            profile.Description = _txtDescription.Text.Trim();
            profile.Mode = _cboMode.SelectedIndex == 1 ? "dhcp" : "static";
            profile.Ip = _txtIp.Text.Trim();
            profile.Mask = _txtMask.Text.Trim();
            profile.Gateway = _txtGateway.Text.Trim();
            profile.Dns1 = _txtDns1.Text.Trim();
            profile.Dns2 = _txtDns2.Text.Trim();
            profile.DnsSuffix = _txtSuffix.Text.Trim();
            profile.AdapterMatch = _txtAdapterMatch.Text.Trim();
            profile.ProxyEnabled = _chkProxy.Checked;
            profile.ProxyServer = _txtProxyServer.Text.Trim();
            profile.ProxyBypass = _txtProxyBypass.Text.Trim();

            if (_cboAdapterType.SelectedIndex == 1)
            {
                profile.AdapterType = "ethernet";
            }
            else if (_cboAdapterType.SelectedIndex == 2)
            {
                profile.AdapterType = "wifi";
            }
            else
            {
                profile.AdapterType = "any";
            }
        }

        private void UpdateEnabledState()
        {
            bool isStatic = _cboMode.SelectedIndex == 0;
            _txtIp.Enabled = isStatic;
            _txtMask.Enabled = isStatic;
            _txtGateway.Enabled = isStatic;
            _txtDns1.Enabled = isStatic;
            _txtDns2.Enabled = isStatic;
            _txtSuffix.Enabled = isStatic;

            _txtProxyServer.Enabled = _chkProxy.Checked;
            _txtProxyBypass.Enabled = _chkProxy.Checked;
        }

        public void CaptureFromCurrentNetwork()
        {
            CaptureCurrent();
        }

        private void CaptureCurrent()
        {
            NetworkInterface nic = NetworkInfo.SelectPrimary();
            if (nic == null)
            {
                MessageBox.Show("Nenhum adaptador fisico ativo encontrado.", "Capturar configuracao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ip;
            string mask;
            string gateway;
            string dns;

            if (!NetworkInfo.TryGetCurrentIPv4(nic, out ip, out mask, out gateway, out dns))
            {
                MessageBox.Show("O adaptador " + nic.Name + " nao tem endereco IPv4 ativo.", "Capturar configuracao",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _txtIp.Text = ip;
            _txtMask.Text = string.IsNullOrEmpty(mask) ? "255.255.255.0" : mask;
            _txtGateway.Text = gateway;

            string[] dnsParts = dns.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            _txtDns1.Text = dnsParts.Length > 0 ? dnsParts[0].Trim() : "";
            _txtDns2.Text = dnsParts.Length > 1 ? dnsParts[1].Trim() : "";

            int index = NetworkInfo.GetIPv4Index(nic);
            bool? dhcp = NetworkInfo.IsDhcpEnabled(index);
            if (dhcp.HasValue && dhcp.Value)
            {
                _cboMode.SelectedIndex = 1;
            }
            else
            {
                _cboMode.SelectedIndex = 0;
                int prefix = -1;
                try
                {
                    prefix = AppConfig.MaskToPrefix(System.Net.IPAddress.Parse(mask));
                }
                catch
                {
                }
                _txtMask.Text = prefix > 0
                    ? AppConfig.PrefixToMask(prefix)
                    : (string.IsNullOrEmpty(mask) ? "255.255.255.0" : mask);
            }

            _txtAdapterMatch.Text = nic.Description;

            if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
            {
                _cboAdapterType.SelectedIndex = 2;
            }
            else
            {
                _cboAdapterType.SelectedIndex = 1;
            }

            UpdateEnabledState();
            _lblCaptureInfo.Text = "Capturado de: " + nic.Name + " (" + nic.Description + ")";
        }
    }
}
