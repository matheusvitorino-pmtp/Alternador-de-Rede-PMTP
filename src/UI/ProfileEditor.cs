using System;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProfileEditor : UserControl
    {
        private readonly NetworkProfile _profile;

        private ModernTextBox _txtId;
        private ModernTextBox _txtName;
        private ModernTextBox _txtDescription;
        private ModernComboBox _cboMode;
        private ModernTextBox _txtIp;
        private ModernTextBox _txtMask;
        private ModernTextBox _txtGateway;
        private ModernTextBox _txtDns1;
        private ModernTextBox _txtDns2;
        private ModernTextBox _txtSuffix;
        private ModernComboBox _cboAdapterType;
        private ModernTextBox _txtAdapterMatch;
        private CheckBox _chkProxy;
        private ModernTextBox _txtProxyServer;
        private ModernTextBox _txtProxyBypass;
        private Label _lblCaptureInfo;
        private Label _lblModeHint;

        public ProfileEditor(NetworkProfile profile)
        {
            _profile = profile;
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = Theme.Background;
            Padding = new Padding(4, 4, 10, 16);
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
            root.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            root.ColumnCount = 2;
            root.RowCount = 2;
            root.BackColor = Color.Transparent;
            root.Padding = new Padding(0);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(root);

            SectionPanel identification = BuildIdentificationSection();
            root.Controls.Add(identification, 0, 0);
            root.SetColumnSpan(identification, 2);

            TableLayoutPanel left = new TableLayoutPanel();
            left.Dock = DockStyle.Top;
            left.AutoSize = true;
            left.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            left.ColumnCount = 1;
            left.RowCount = 2;
            left.BackColor = Color.Transparent;
            left.Margin = new Padding(0, 0, 14, 0);
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Controls.Add(left, 0, 1);

            SectionPanel ipv4 = BuildNetworkSection();
            left.Controls.Add(ipv4, 0, 0);
            left.Controls.Add(BuildTipSection(), 0, 1);

            TableLayoutPanel right = new TableLayoutPanel();
            right.Dock = DockStyle.Top;
            right.AutoSize = true;
            right.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            right.ColumnCount = 1;
            right.RowCount = 2;
            right.BackColor = Color.Transparent;
            right.Margin = new Padding(0);
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Controls.Add(right, 1, 1);

            right.Controls.Add(BuildDnsSection(), 0, 0);
            right.Controls.Add(BuildProxySection(), 0, 1);
        }

        private SectionPanel BuildIdentificationSection()
        {
            SectionPanel section = CreateSection(
                "Identificação",
                "Dados exibidos na tela inicial e usados para identificar o perfil.");

            TableLayoutPanel grid = CreateGrid(2, new float[] { 64, 36 });

            _txtName = new ModernTextBox();
            _txtId = new ModernTextBox();
            _txtId.ReadOnly = true;
            _txtId.Text = _profile.Id;

            AddRow(grid,
                BuildField("Nome do perfil", _txtName),
                BuildField("Identificador (não editável)", _txtId));

            _txtDescription = new ModernTextBox();
            _txtDescription.Multiline = true;
            _txtDescription.Height = 54;
            AddFullRow(grid, BuildField("Descrição", _txtDescription));

            section.Body.Controls.Add(grid);
            return section;
        }

        private SectionPanel BuildNetworkSection()
        {
            SectionPanel section = CreateSection(
                "Configuração IPv4",
                "Modo de operação, endereço e seleção do adaptador de rede.");

            TableLayoutPanel grid = CreateGrid(2, new float[] { 50, 50 });

            _cboMode = new ModernComboBox();
            _cboMode.Items.Add("IP fixo");
            _cboMode.Items.Add("DHCP");
            _cboMode.SelectedIndexChanged += delegate { UpdateEnabledState(); };

            _cboAdapterType = new ModernComboBox();
            _cboAdapterType.Items.Add("Qualquer adaptador físico");
            _cboAdapterType.Items.Add("Somente Ethernet");
            _cboAdapterType.Items.Add("Somente Wi-Fi");

            AddRow(grid,
                BuildField("Modo de operação", _cboMode),
                BuildField("Tipo de adaptador", _cboAdapterType));

            _txtIp = new ModernTextBox();
            _txtMask = new ModernTextBox();
            AddRow(grid,
                BuildField("Endereço IP", _txtIp),
                BuildField("Máscara de sub-rede", _txtMask));

            _txtGateway = new ModernTextBox();
            _txtAdapterMatch = new ModernTextBox();
            AddRow(grid,
                BuildField("Gateway", _txtGateway),
                BuildField("Filtro do adaptador (opcional)", _txtAdapterMatch));

            AddFullRow(grid, BuildCaptureRow());

            _lblModeHint = new Label();
            _lblModeHint.AutoSize = false;
            _lblModeHint.Dock = DockStyle.Top;
            _lblModeHint.Height = 30;
            _lblModeHint.Font = Theme.Small;
            _lblModeHint.ForeColor = Theme.Muted;
            _lblModeHint.BackColor = Color.Transparent;
            _lblModeHint.Margin = new Padding(0, 2, 0, 0);
            _lblModeHint.Text = "";
            AddFullRow(grid, _lblModeHint);

            section.Body.Controls.Add(grid);
            return section;
        }

        private SectionPanel BuildDnsSection()
        {
            SectionPanel section = CreateSection(
                "DNS",
                "Servidores e sufixo de pesquisa utilizados neste perfil.");

            TableLayoutPanel grid = CreateGrid(2, new float[] { 50, 50 });

            _txtDns1 = new ModernTextBox();
            _txtDns2 = new ModernTextBox();
            AddRow(grid,
                BuildField("DNS primário", _txtDns1),
                BuildField("DNS secundário", _txtDns2));

            _txtSuffix = new ModernTextBox();
            AddFullRow(grid, BuildField("Sufixo DNS", _txtSuffix));

            Label hint = new Label();
            hint.Text = "Opcional. Deixe em branco para usar a configuração do Windows.";
            hint.Font = Theme.Small;
            hint.ForeColor = Theme.Muted;
            hint.AutoSize = false;
            hint.Dock = DockStyle.Top;
            hint.Height = 30;
            hint.BackColor = Color.Transparent;
            hint.Margin = new Padding(0, 4, 0, 0);
            AddFullRow(grid, hint);

            section.Body.Controls.Add(grid);
            return section;
        }

        private SectionPanel BuildProxySection()
        {
            SectionPanel section = CreateSection(
                "Proxy",
                "Proxy do usuário aplicado quando este perfil for selecionado.");

            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Top;
            body.AutoSize = true;
            body.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            body.ColumnCount = 1;
            body.RowCount = 3;
            body.BackColor = Theme.Card;
            body.Padding = new Padding(0);
            body.Margin = new Padding(0);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            body.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _chkProxy = new CheckBox();
            _chkProxy.Text = "Usar proxy neste perfil";
            _chkProxy.AutoSize = true;
            _chkProxy.Font = Theme.Body;
            _chkProxy.ForeColor = Theme.Text;
            _chkProxy.BackColor = Theme.Card;
            _chkProxy.Margin = new Padding(0, 0, 0, 10);
            _chkProxy.CheckedChanged += delegate { UpdateEnabledState(); };
            body.Controls.Add(_chkProxy, 0, 0);

            TableLayoutPanel grid = CreateGrid(1, new float[] { 100 });
            _txtProxyServer = new ModernTextBox();
            AddFullRow(grid, BuildField("Servidor do proxy", _txtProxyServer));

            _txtProxyBypass = new ModernTextBox();
            _txtProxyBypass.Multiline = true;
            _txtProxyBypass.Height = 68;
            AddFullRow(grid, BuildField("Exceções (bypass)", _txtProxyBypass));

            Label hint = new Label();
            hint.Text = "Separe as exceções por ponto e vírgula. Ex.: <local>;10.*;192.168.*";
            hint.Font = Theme.Small;
            hint.ForeColor = Theme.Muted;
            hint.AutoSize = false;
            hint.Dock = DockStyle.Top;
            hint.Height = 30;
            hint.BackColor = Color.Transparent;
            hint.Margin = new Padding(0, 4, 0, 0);
            AddFullRow(grid, hint);

            body.Controls.Add(grid, 0, 1);

            section.Body.Controls.Add(body);
            return section;
        }

        private SectionPanel BuildTipSection()
        {
            SectionPanel section = CreateSection(
                "Sobre o modo DHCP",
                "Quando o modo DHCP está selecionado, os campos manuais ficam desabilitados.");

            Label text = new Label();
            text.Text = "Use Capturar rede atual para preencher os campos com os dados do adaptador ativo. " +
                        "O filtro do adaptador é opcional e ajuda a escolher a placa correta quando há mais de uma.";
            text.Font = Theme.Small;
            text.ForeColor = Theme.Muted;
            text.AutoSize = false;
            text.Dock = DockStyle.Top;
            text.Height = 54;
            text.BackColor = Theme.Card;
            text.Margin = new Padding(0);
            section.Body.Controls.Add(text);

            return section;
        }

        private static SectionPanel CreateSection(string title, string subtitle)
        {
            SectionPanel section = new SectionPanel(title, subtitle);
            section.Dock = DockStyle.Top;
            section.Margin = new Padding(0, 0, 0, 14);
            return section;
        }

        private static TableLayoutPanel CreateGrid(int columns, float[] widths)
        {
            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Top;
            grid.AutoSize = true;
            grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grid.ColumnCount = columns;
            grid.RowCount = 0;
            grid.BackColor = Theme.Card;
            grid.Padding = new Padding(0);
            grid.Margin = new Padding(0);

            for (int i = 0; i < columns; i++)
            {
                float width = widths != null && i < widths.Length
                    ? widths[i]
                    : (100F / columns);
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            }

            return grid;
        }

        private static Control BuildField(string caption, Control input)
        {
            TableLayoutPanel field = new TableLayoutPanel();
            field.Dock = DockStyle.Fill;
            field.AutoSize = true;
            field.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            field.ColumnCount = 1;
            field.RowCount = 2;
            field.BackColor = Theme.Card;
            field.Margin = new Padding(0, 0, 12, 10);
            field.Padding = new Padding(0);
            field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label label = new Label();
            label.Text = caption;
            label.Font = Theme.Caption;
            label.ForeColor = Theme.Muted;
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.Margin = new Padding(1, 0, 0, 4);
            field.Controls.Add(label, 0, 0);

            input.Dock = DockStyle.Top;
            input.Margin = new Padding(0);
            field.Controls.Add(input, 0, 1);

            return field;
        }

        private static void AddRow(TableLayoutPanel grid, Control left, Control right)
        {
            int row = grid.RowCount;
            grid.RowCount = row + 1;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.Controls.Add(left, 0, row);
            grid.Controls.Add(right, 1, row);
        }

        private static void AddFullRow(TableLayoutPanel grid, Control control)
        {
            int row = grid.RowCount;
            grid.RowCount = row + 1;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            grid.Controls.Add(control, 0, row);
            grid.SetColumnSpan(control, grid.ColumnCount);
        }

        private Control BuildCaptureRow()
        {
            TableLayoutPanel row = new TableLayoutPanel();
            row.Dock = DockStyle.Fill;
            row.AutoSize = true;
            row.ColumnCount = 2;
            row.RowCount = 1;
            row.BackColor = Theme.Card;
            row.Margin = new Padding(0, 2, 0, 8);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            ModernButton capture = new ModernButton();
            capture.Text = "Capturar rede atual";
            capture.Kind = ModernButtonKind.Secondary;
            capture.Icon = AppIconKind.Refresh;
            capture.Width = 176;
            capture.Height = 34;
            capture.SurfaceColor = Theme.Card;
            capture.Margin = new Padding(0, 0, 12, 0);
            capture.Click += delegate { CaptureCurrent(); };
            row.Controls.Add(capture, 0, 0);

            _lblCaptureInfo = new Label();
            _lblCaptureInfo.Text = "Lê os dados do adaptador ativo. Não altera nada.";
            _lblCaptureInfo.Font = Theme.Small;
            _lblCaptureInfo.ForeColor = Theme.Muted;
            _lblCaptureInfo.AutoSize = false;
            _lblCaptureInfo.Dock = DockStyle.Fill;
            _lblCaptureInfo.TextAlign = ContentAlignment.MiddleLeft;
            _lblCaptureInfo.AutoEllipsis = true;
            _lblCaptureInfo.BackColor = Color.Transparent;
            _lblCaptureInfo.Margin = new Padding(0);
            row.Controls.Add(_lblCaptureInfo, 1, 0);

            return row;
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

            _lblModeHint.Text = isStatic
                ? "No modo IP fixo, informe os dados de rede fornecidos pela rede."
                : "No modo DHCP, o Windows obtém IP, gateway e DNS automaticamente.";

            bool proxy = _chkProxy.Checked;
            _txtProxyServer.Enabled = proxy;
            _txtProxyBypass.Enabled = proxy;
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
                MessageBox.Show("Nenhum adaptador físico ativo foi encontrado.",
                    "Capturar configuração", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ip;
            string mask;
            string gateway;
            string dns;

            if (!NetworkInfo.TryGetCurrentIPv4(nic, out ip, out mask, out gateway, out dns))
            {
                MessageBox.Show("O adaptador " + nic.Name + " não tem endereço IPv4 ativo.",
                    "Capturar configuração", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
