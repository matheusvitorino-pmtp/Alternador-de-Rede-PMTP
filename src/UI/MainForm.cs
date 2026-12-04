using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class MainForm : Form
    {
        private readonly ServiceClient _client = new ServiceClient();
        private readonly List<ProfileInfo> _profiles = new List<ProfileInfo>();
        private ServiceStatus _status;
        private string _selectedId;
        private bool _serviceOk;
        private string _serviceError;
        private string _configWarning;
        private BackgroundWorker _worker;
        private BackgroundWorker _updateWorker;
        private NetworkCredential _proxyCredential;

        private Label _lblStatus;
        private Label _lblDetail;
        private Label _lblService;
        private Label _lblVersion;
        private LinkLabel _lnkUpdate;
        private TableLayoutPanel _cards;
        private Button _btnApply;
        private Button _btnRefresh;
        private Button _btnConfigure;
        private Button _btnExit;

        public MainForm()
        {
            Text = "Alternador de Rede PMTP";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(820, 580);
            MinimumSize = new Size(740, 520);
            BackColor = Theme.Background;
            Font = Theme.Body;
            Icon = Branding.LoadAppIcon();

            BuildUi();
            Load += delegate { LoadData(); };
        }

        private void BuildUi()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 4;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
            root.BackColor = Theme.Background;
            Controls.Add(root);

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildStatusPanel(), 0, 1);

            _cards = new TableLayoutPanel();
            _cards.Dock = DockStyle.Fill;
            _cards.BackColor = Theme.Background;
            _cards.Padding = new Padding(16, 12, 16, 8);
            _cards.ColumnCount = 2;
            _cards.RowCount = 1;
            _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(_cards, 0, 2);

            root.Controls.Add(BuildFooter(), 0, 3);
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Theme.Primary;
            header.Padding = new Padding(24, 12, 22, 10);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.BackColor = Color.Transparent;
            header.Controls.Add(layout);

            Panel titles = new Panel();
            titles.Dock = DockStyle.Fill;
            titles.BackColor = Color.Transparent;
            layout.Controls.Add(titles, 0, 0);

            Label title = new Label();
            title.Text = "Alternador de Rede PMTP";
            title.Font = Theme.Title;
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.AutoSize = true;
            titles.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Escolha onde este computador está sendo usado";
            subtitle.Font = Theme.Subtitle;
            subtitle.ForeColor = Color.FromArgb(211, 233, 218);
            subtitle.Dock = DockStyle.Top;
            subtitle.AutoSize = true;
            subtitle.Padding = new Padding(1, 2, 0, 0);
            titles.Controls.Add(subtitle);
            subtitle.BringToFront();

            layout.Controls.Add(Branding.CreateHeaderBrand(), 1, 0);

            return header;
        }

        private Panel BuildStatusPanel()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Theme.SoftGreen;
            panel.Padding = new Padding(24, 8, 24, 8);

            TableLayoutPanel outer = new TableLayoutPanel();
            outer.Dock = DockStyle.Fill;
            outer.ColumnCount = 2;
            outer.RowCount = 1;
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.Controls.Add(outer);

            TableLayoutPanel left = new TableLayoutPanel();
            left.Dock = DockStyle.Fill;
            left.ColumnCount = 1;
            left.RowCount = 2;
            left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            outer.Controls.Add(left, 0, 0);

            _lblStatus = new Label();
            _lblStatus.Text = "Verificando...";
            _lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblStatus.ForeColor = Theme.Primary;
            _lblStatus.AutoSize = true;
            _lblStatus.Margin = new Padding(0, 0, 0, 2);
            left.Controls.Add(_lblStatus, 0, 0);

            _lblDetail = new Label();
            _lblDetail.Text = "Aguarde enquanto o status e carregado.";
            _lblDetail.Font = Theme.Body;
            _lblDetail.ForeColor = Theme.Text;
            _lblDetail.Dock = DockStyle.Fill;
            _lblDetail.AutoSize = false;
            _lblDetail.TextAlign = ContentAlignment.TopLeft;
            _lblDetail.Margin = new Padding(0);
            left.Controls.Add(_lblDetail, 0, 1);

            _lblService = new Label();
            _lblService.Text = "Servico: verificando";
            _lblService.Font = Theme.Small;
            _lblService.ForeColor = Theme.Muted;
            _lblService.AutoSize = true;
            _lblService.TextAlign = ContentAlignment.TopRight;
            _lblService.Margin = new Padding(12, 2, 0, 0);
            outer.Controls.Add(_lblService, 1, 0);

            return panel;
        }

        private Panel BuildFooter()
        {
            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.BackColor = Theme.Card;
            footer.Padding = new Padding(18, 14, 18, 12);

            FlowLayoutPanel left = new FlowLayoutPanel();
            left.Dock = DockStyle.Left;
            left.AutoSize = true;
            left.FlowDirection = FlowDirection.LeftToRight;
            left.WrapContents = false;
            left.Margin = new Padding(0);
            left.Padding = new Padding(0, 6, 0, 0);
            footer.Controls.Add(left);

            LinkLabel diagnostic = new LinkLabel();
            diagnostic.Text = "Diagnostico";
            diagnostic.AutoSize = true;
            diagnostic.LinkColor = Theme.Accent;
            diagnostic.Font = Theme.Small;
            diagnostic.Margin = new Padding(0, 0, 16, 0);
            diagnostic.LinkClicked += delegate { ShowDiagnostic(); };
            left.Controls.Add(diagnostic);

            _lblVersion = new Label();
            _lblVersion.Text = "v" + UpdateChecker.GetCurrentVersion().ToString(3);
            _lblVersion.AutoSize = true;
            _lblVersion.Font = Theme.Small;
            _lblVersion.ForeColor = Theme.Muted;
            _lblVersion.Margin = new Padding(0, 1, 4, 0);
            left.Controls.Add(_lblVersion);

            Label separator = new Label();
            separator.Text = "•";
            separator.AutoSize = true;
            separator.Font = Theme.Small;
            separator.ForeColor = Theme.Muted;
            separator.Margin = new Padding(0, 1, 4, 0);
            left.Controls.Add(separator);

            _lnkUpdate = new LinkLabel();
            _lnkUpdate.Text = "atualizar";
            _lnkUpdate.AutoSize = true;
            _lnkUpdate.LinkColor = Theme.Accent;
            _lnkUpdate.Font = Theme.Small;
            _lnkUpdate.Margin = new Padding(0, 0, 0, 0);
            _lnkUpdate.LinkClicked += delegate { CheckUpdates(); };
            left.Controls.Add(_lnkUpdate);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Right;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.AutoSize = true;
            footer.Controls.Add(buttons);

            _btnApply = MakeButton("Aplicar perfil", Theme.Accent, Color.White, 170, 40);
            _btnApply.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnApply.Click += delegate { ApplySelected(); };
            buttons.Controls.Add(_btnApply);

            _btnRefresh = MakeButton("Recarregar", Theme.SoftGray, Theme.Text, 95, 36);
            _btnRefresh.Click += delegate { LoadData(); };
            buttons.Controls.Add(_btnRefresh);

            _btnConfigure = MakeButton("Configurar", Theme.SoftGray, Theme.Text, 105, 36);
            _btnConfigure.Click += delegate { OpenConfiguration(); };
            buttons.Controls.Add(_btnConfigure);

            _btnExit = MakeButton("Sair", Theme.SoftGray, Theme.Text, 70, 36);
            _btnExit.Click += delegate { Close(); };
            buttons.Controls.Add(_btnExit);

            return footer;
        }

        private static Button MakeButton(string text, Color backColor, Color foreColor, int width, int height)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = height;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = Theme.BodyBold;
            button.Margin = new Padding(6, 0, 0, 0);
            return button;
        }

        private void LoadData()
        {
            if (_worker != null)
            {
                return;
            }

            _profiles.Clear();
            _status = null;
            _serviceOk = false;
            _serviceError = null;
            _configWarning = null;

            try
            {
                ServiceResponse statusResponse = _client.GetStatus();
                if (!statusResponse.Ok)
                {
                    throw new InvalidOperationException(statusResponse.Message);
                }

                ServiceResponse profilesResponse = _client.ListProfiles();
                if (!profilesResponse.Ok)
                {
                    throw new InvalidOperationException(
                        profilesResponse.Message +
                        (string.IsNullOrEmpty(profilesResponse.Detail) ? "" : "\r\n" + profilesResponse.Detail));
                }

                _status = statusResponse.Status;
                if (profilesResponse.Profiles != null)
                {
                    _profiles.AddRange(profilesResponse.Profiles);
                }
                if (!string.IsNullOrEmpty(profilesResponse.Detail))
                {
                    _configWarning = profilesResponse.Detail;
                }
                _serviceOk = true;
            }
            catch (Exception exception)
            {
                _serviceError = exception.Message;

                try
                {
                    AppConfig config = AppConfig.Load();
                    if (config != null)
                    {
                        foreach (NetworkProfile profile in config.Profiles)
                        {
                            if (profile != null && profile.Visible)
                            {
                                _profiles.Add(ProfileInfo.From(profile));
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            if (string.IsNullOrEmpty(_selectedId) || !_profiles.Any(p => p.Id == _selectedId))
            {
                _selectedId = _status != null ? _status.CurrentProfileId : null;
            }
            if (string.IsNullOrEmpty(_selectedId) && _profiles.Count > 0)
            {
                _selectedId = _profiles[0].Id;
            }

            RenderCards();
            UpdateStatus();
        }

        private void RenderCards()
        {
            _cards.SuspendLayout();
            foreach (Control control in _cards.Controls.Cast<Control>().ToArray())
            {
                control.Dispose();
            }
            _cards.Controls.Clear();
            _cards.ColumnStyles.Clear();
            _cards.RowStyles.Clear();
            _cards.ColumnCount = Math.Max(1, _profiles.Count);
            _cards.RowCount = 1;

            if (_profiles.Count == 0)
            {
                _cards.ColumnCount = 1;
                _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                Label empty = new Label();
                empty.Text = "Nenhum perfil configurado.\r\n\r\nClique em Configurar (TI) para definir o IP, DNS e proxy.";
                empty.Dock = DockStyle.Fill;
                empty.TextAlign = ContentAlignment.MiddleCenter;
                empty.ForeColor = Theme.Muted;
                empty.Font = Theme.Body;
                _cards.Controls.Add(empty, 0, 0);
            }
            else
            {
                for (int i = 0; i < _profiles.Count; i++)
                {
                    _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / _profiles.Count));
                    _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                    ProfileInfo profile = _profiles[i];
                    ProfileCard card = new ProfileCard(profile);
                    card.Dock = DockStyle.Fill;
                    card.SelectRequested += delegate(object sender, EventArgs args)
                    {
                        ProfileCard selectedCard = sender as ProfileCard;
                        if (selectedCard != null)
                        {
                            SelectProfile(selectedCard.Profile.Id);
                        }
                    };
                    card.SetSelected(profile.Id == _selectedId);
                    _cards.Controls.Add(card, i, 0);
                }
            }

            _cards.ResumeLayout();
        }

        private void SelectProfile(string id)
        {
            _selectedId = id;
            foreach (Control control in _cards.Controls)
            {
                ProfileCard card = control as ProfileCard;
                if (card != null)
                {
                    card.SetSelected(card.Profile.Id == id);
                }
            }
            UpdateApplyButton();
        }

        private void UpdateStatus()
        {
            if (!_serviceOk)
            {
                _lblStatus.Text = "Servico indisponivel";
                _lblStatus.ForeColor = Theme.Danger;
                _lblDetail.Text = "Instale ou inicie o servico AlternadorRedePMTP.\r\n" +
                                  "Abra o PowerShell como administrador e execute Instalar.ps1.\r\n" +
                                  "Detalhe: " + (_serviceError ?? "sem resposta");
                _lblService.Text = "Servico: indisponivel";
                _lblService.ForeColor = Theme.Danger;
                UpdateApplyButton();
                return;
            }

            _lblStatus.ForeColor = Theme.Primary;

            if (_status == null)
            {
                _lblStatus.Text = "Status: sem dados";
                _lblDetail.Text = "O servico nao retornou o estado atual.";
                _lblService.Text = "Servico: OK";
                _lblService.ForeColor = Theme.Success;
                UpdateApplyButton();
                return;
            }

            string profileName = string.IsNullOrEmpty(_status.CurrentProfileName)
                ? "Nao identificado"
                : _status.CurrentProfileName;

            _lblStatus.Text = "Perfil atual: " + profileName;
            _lblDetail.Text =
                "IP: " + Safe(_status.Ip) +
                "   Gateway: " + Safe(_status.Gateway) +
                "   DHCP: " + Safe(_status.DhcpEnabled) + "\r\n" +
                "DNS: " + Safe(_status.Dns) +
                "   Proxy: " + (string.IsNullOrEmpty(_status.WinHttpProxy) ? "?" : _status.WinHttpProxy);

            _lblService.Text = "Servico: OK  •  v" + Safe(_status.ServiceVersion) +
                               "  •  Config v" + Safe(_status.ConfigVersion);
            _lblService.ForeColor = Theme.Success;

            if (_status.LastApplied != null)
            {
                _lblService.Text += "  •  " + _status.LastApplied;
            }

            if (!string.IsNullOrEmpty(_configWarning))
            {
                _lblDetail.Text += "\r\nAtencao: configuracao incompleta. Abra Configurar.";
            }

            UpdateApplyButton();
        }

        private static string Safe(string value)
        {
            return string.IsNullOrEmpty(value) ? "-" : value;
        }

        private void UpdateApplyButton()
        {
            bool idle = _worker == null && _updateWorker == null;
            _btnApply.Enabled = _serviceOk && _selectedId != null && idle;
            _btnRefresh.Enabled = idle;
            _lnkUpdate.Enabled = idle;
            _btnConfigure.Enabled = idle;
        }

        private void CheckUpdates()
        {
            if (_updateWorker != null)
            {
                return;
            }

            _updateWorker = new BackgroundWorker();
            _updateWorker.DoWork += delegate(object sender, DoWorkEventArgs args)
            {
                args.Result = UpdateChecker.GetLatest(_proxyCredential);
            };
            _updateWorker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _updateWorker = null;
                UpdateApplyButton();

                if (args.Error is ProxyAuthRequiredException)
                {
                    NetworkCredential credential = PromptProxyLogin();
                    if (credential == null)
                    {
                        return;
                    }
                    _proxyCredential = credential;
                    CheckUpdates();
                    return;
                }

                if (args.Error != null)
                {
                    MessageBox.Show(
                        "Nao foi possivel verificar as atualizacoes.\r\n\r\n" +
                        "Verifique a internet.\r\n\r\n" + args.Error.Message,
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UpdateInfo info = args.Result as UpdateInfo;
                Version current = UpdateChecker.GetCurrentVersion();
                Version remote;

                if (info == null || !Version.TryParse(info.Version, out remote))
                {
                    MessageBox.Show("O manifesto de atualizacao retornou uma versao invalida.",
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (remote <= current)
                {
                    MessageBox.Show(
                        "Voce ja esta usando a versao mais recente (" + current + ").",
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string message = "Nova versao disponivel: " + remote + "\r\n" +
                                 "Versao instalada: " + current + "\r\n\r\n" +
                                 (string.IsNullOrEmpty(info.Notes) ? "" : info.Notes + "\r\n\r\n") +
                                 "Deseja baixar e instalar agora?\r\n" +
                                 "O aplicativo sera fechado e o Windows pedira elevacao uma vez.";

                DialogResult answer = MessageBox.Show(message, "Atualizacao disponivel",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    DownloadUpdate(info);
                }
            };
            _updateWorker.RunWorkerAsync();
            UpdateApplyButton();
        }

        private void DownloadUpdate(UpdateInfo info)
        {
            _updateWorker = new BackgroundWorker();
            _updateWorker.DoWork += delegate(object sender, DoWorkEventArgs args)
            {
                args.Result = UpdateChecker.Download(info, _proxyCredential);
            };
            _updateWorker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _updateWorker = null;
                UpdateApplyButton();

                if (args.Error is ProxyAuthRequiredException)
                {
                    NetworkCredential credential = PromptProxyLogin();
                    if (credential == null)
                    {
                        return;
                    }
                    _proxyCredential = credential;
                    DownloadUpdate(info);
                    return;
                }

                if (args.Error != null)
                {
                    MessageBox.Show(
                        "Falha ao baixar a atualizacao.\r\n\r\n" + args.Error.Message,
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string file = args.Result as string;
                if (string.IsNullOrEmpty(file) || !System.IO.File.Exists(file))
                {
                    MessageBox.Show("O arquivo de atualizacao nao foi encontrado.",
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Atualizacao baixada e verificada.\r\n\r\n" +
                    "O aplicativo sera fechado para instalar. " +
                    "Ao terminar, abra o Alternador de Rede PMTP novamente.",
                    "Instalar atualizacao", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (answer != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    UpdateChecker.LaunchInstaller(file);
                    System.Threading.Thread.Sleep(900);
                    Application.Exit();
                }
                catch (Win32Exception)
                {
                    MessageBox.Show("A instalacao da atualizacao foi cancelada.",
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    MessageBox.Show("Nao foi possivel iniciar o instalador:\r\n" + exception.Message,
                        "Atualizacoes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            _updateWorker.RunWorkerAsync();
            UpdateApplyButton();
        }

        private void ApplySelected()
        {
            ProfileInfo profile = _profiles.FirstOrDefault(p => p.Id == _selectedId);
            if (profile == null)
            {
                MessageBox.Show("Selecione um perfil.", "Aplicar perfil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string question = "Aplicar o perfil \"" + profile.Name + "\" neste computador?";
            if (profile.ProxyEnabled)
            {
                question += "\r\n\r\nProxy: " + profile.ProxyServer;
            }

            DialogResult answer = MessageBox.Show(question, "Confirmar troca",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            _btnApply.Enabled = false;
            _btnRefresh.Enabled = false;
            _btnConfigure.Enabled = false;
            _lblStatus.Text = "Aplicando perfil " + profile.Name + "...";
            _lblStatus.ForeColor = Theme.Primary;
            Cursor = Cursors.WaitCursor;

            _worker = new BackgroundWorker();
            _worker.DoWork += delegate(object sender, DoWorkEventArgs args)
            {
                ApplyUiResult result = new ApplyUiResult();
                try
                {
                    result.Response = _client.ApplyProfile(profile.Id, Environment.UserName);
                    if (result.Response.Ok)
                    {
                        ProxyManager.Apply(profile);
                        result.ProxyOk = true;
                    }
                }
                catch (Exception exception)
                {
                    result.Error = exception.Message;
                }
                args.Result = result;
            };
            _worker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _worker = null;
                Cursor = Cursors.Default;

                ApplyUiResult result = args.Result as ApplyUiResult;
                if (result == null)
                {
                    MessageBox.Show("Falha inesperada ao aplicar o perfil.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (!string.IsNullOrEmpty(result.Error))
                {
                    MessageBox.Show("Nao foi possivel aplicar o perfil:\r\n\r\n" + result.Error,
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (result.Response == null || !result.Response.Ok)
                {
                    string detail = result.Response == null ? "" : result.Response.Detail;
                    MessageBox.Show(
                        (result.Response == null ? "O servico nao respondeu." : result.Response.Message) +
                        (string.IsNullOrEmpty(detail) ? "" : "\r\n\r\n" + detail),
                        "Perfil nao aplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (!result.ProxyOk)
                {
                    MessageBox.Show(
                        "A rede foi alterada, mas o proxy do usuario nao foi aplicado.\r\n\r\n" +
                        (string.IsNullOrEmpty(result.Response.Detail) ? "" : result.Response.Detail),
                        "Atencao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        result.Response.Message + "\r\n\r\n" +
                        (string.IsNullOrEmpty(result.Response.Detail) ? "" : result.Response.Detail),
                        "Perfil aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadData();
            };
            _worker.RunWorkerAsync();
        }

        private NetworkCredential PromptProxyLogin()
        {
            using (ProxyLoginForm form = new ProxyLoginForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return null;
                }
                return form.Credential;
            }
        }

        private void OpenConfiguration()
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = Application.ExecutablePath;
                startInfo.Arguments = "--admin";
                startInfo.UseShellExecute = true;
                startInfo.Verb = "runas";

                Process process = Process.Start(startInfo);
                if (process != null)
                {
                    process.EnableRaisingEvents = true;
                    process.Exited += delegate
                    {
                        if (!IsDisposed)
                        {
                            try { BeginInvoke(new Action(LoadData)); } catch { }
                        }
                    };
                }
            }
            catch (Win32Exception)
            {
                // Usuario cancelou o UAC.
            }
            catch (Exception exception)
            {
                MessageBox.Show("Nao foi possivel abrir a configuracao:\r\n" + exception.Message,
                    "Configuracao", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDiagnostic()
        {
            string text =
                "Alternador de Rede PMTP\r\n" +
                "Fornecedor: Prefeitura Municipal de Três Pontas\r\n" +
                "Divisão de Tecnologia da Informação (DTI)\r\n\r\n" +
                "Servico: " + (_serviceOk ? "OK" : "indisponivel") + "\r\n" +
                (_status == null ? "" :
                    "Perfil: " + Safe(_status.CurrentProfileName) + "\r\n" +
                    "Adaptador: " + Safe(_status.AdapterName) + "\r\n" +
                    "Descricao: " + Safe(_status.AdapterDescription) + "\r\n" +
                    "IP: " + Safe(_status.Ip) + "\r\n" +
                    "Mascara: " + Safe(_status.Mask) + "\r\n" +
                    "Gateway: " + Safe(_status.Gateway) + "\r\n" +
                    "DNS: " + Safe(_status.Dns) + "\r\n" +
                    "DHCP: " + Safe(_status.DhcpEnabled) + "\r\n" +
                    "WinHTTP: " + Safe(_status.WinHttpProxy) + "\r\n" +
                    "Proxy do usuario: " + ProxyManager.GetSummary() + "\r\n") +
                "\r\nConfig: " + AppConfig.ConfigPath +
                "\r\nLogs: " + AppConfig.LogDirectory +
                (_serviceError == null ? "" : "\r\n\r\nErro do servico: " + _serviceError);

            MessageBox.Show(text, "Diagnostico", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private class ApplyUiResult
        {
            public ServiceResponse Response { get; set; }
            public bool ProxyOk { get; set; }
            public string Error { get; set; }
        }
    }
}
