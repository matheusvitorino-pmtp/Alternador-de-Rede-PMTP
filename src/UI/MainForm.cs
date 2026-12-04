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
        private readonly ToolTip _tooltip = new ToolTip();

        private ServiceStatus _status;
        private string _selectedId;
        private bool _serviceOk;
        private string _serviceError;
        private string _configWarning;
        private bool _loading = true;

        private BackgroundWorker _loadWorker;
        private BackgroundWorker _applyWorker;
        private BackgroundWorker _updateWorker;
        private NetworkCredential _proxyCredential;

        private StatusBadge _badge;
        private BusyIndicator _busy;
        private Label _lblBusy;
        private Label _lblService;
        private Label _lblVersion;
        private Label _valProfile;
        private Label _valIp;
        private Label _valGateway;
        private Label _valDns;
        private Label _valDhcp;
        private Label _valProxy;
        private TableLayoutPanel _cards;
        private ModernButton _btnApply;
        private ModernButton _btnRefresh;
        private ModernButton _btnConfigure;
        private ModernButton _btnExit;
        private LinkLabel _lnkUpdate;
        private LinkLabel _lnkDiagnostic;

        public MainForm()
        {
            Text = "Alternador de Rede PMTP";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1010, 750);
            MinimumSize = new Size(900, 700);
            BackColor = Theme.Background;
            Font = Theme.Body;
            Icon = Branding.LoadAppIcon();
            DoubleBuffered = true;

            _tooltip.AutoPopDelay = 12000;
            _tooltip.InitialDelay = 350;
            _tooltip.ReshowDelay = 100;

            BuildUi();
            Load += delegate { LoadData(); };
        }

        private void BuildUi()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.BackColor = Theme.Background;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            Controls.Add(root);

            root.Controls.Add(new AppHeader(
                "Alternador de Rede PMTP",
                "Divisão de Tecnologia da Informação  •  Escolha onde este computador está sendo usado",
                CurrentVersionText()), 0, 0);

            root.Controls.Add(BuildContent(), 0, 1);
            root.Controls.Add(BuildFooter(), 0, 2);
        }

        private Control BuildContent()
        {
            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.ColumnCount = 1;
            content.RowCount = 3;
            content.BackColor = Theme.Background;
            content.Padding = new Padding(22, 16, 22, 14);
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 186));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            content.Controls.Add(BuildStatusCard(), 0, 0);
            content.Controls.Add(BuildProfilesHeader(), 0, 1);

            _cards = new TableLayoutPanel();
            _cards.Dock = DockStyle.Fill;
            _cards.BackColor = Theme.Background;
            _cards.Padding = new Padding(0);
            _cards.ColumnCount = 1;
            _cards.RowCount = 1;
            _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.Controls.Add(_cards, 0, 2);

            RenderCards();
            return content;
        }

        private Control BuildStatusCard()
        {
            ModernCard card = new ModernCard();
            card.Dock = DockStyle.Fill;
            card.Radius = 14;
            card.Padding = new Padding(20, 15, 20, 12);
            card.Margin = new Padding(0);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.BackColor = Color.Transparent;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.Controls.Add(layout);

            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.AutoSize = true;
            header.ColumnCount = 2;
            header.RowCount = 1;
            header.BackColor = Color.Transparent;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(header, 0, 0);

            Label title = new Label();
            title.Text = "Status da conexão";
            title.Font = Theme.SectionTitle;
            title.ForeColor = Theme.Text;
            title.AutoSize = true;
            title.BackColor = Color.Transparent;
            title.Margin = new Padding(0, 2, 0, 0);
            header.Controls.Add(title, 0, 0);

            FlowLayoutPanel right = new FlowLayoutPanel();
            right.AutoSize = true;
            right.WrapContents = false;
            right.FlowDirection = FlowDirection.RightToLeft;
            right.BackColor = Color.Transparent;
            right.Margin = new Padding(0);
            right.Anchor = AnchorStyles.Right;
            header.Controls.Add(right, 1, 0);

            _badge = new StatusBadge();
            _badge.Text = "Verificando...";
            _badge.Tone = StatusTone.Neutral;
            _badge.SurfaceColor = Theme.Card;
            _badge.Margin = new Padding(10, 0, 0, 0);
            right.Controls.Add(_badge);

            _lblBusy = new Label();
            _lblBusy.Text = "";
            _lblBusy.AutoSize = true;
            _lblBusy.Font = Theme.Small;
            _lblBusy.ForeColor = Theme.Muted;
            _lblBusy.BackColor = Color.Transparent;
            _lblBusy.Margin = new Padding(8, 4, 0, 0);
            _lblBusy.Visible = false;
            right.Controls.Add(_lblBusy);

            _busy = new BusyIndicator();
            _busy.Margin = new Padding(6, 3, 0, 0);
            right.Controls.Add(_busy);

            TableLayoutPanel fields = new TableLayoutPanel();
            fields.Dock = DockStyle.Fill;
            fields.ColumnCount = 3;
            fields.RowCount = 2;
            fields.BackColor = Color.Transparent;
            fields.Margin = new Padding(0, 10, 0, 0);
            fields.Padding = new Padding(0);
            for (int i = 0; i < 3; i++)
            {
                fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            }
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            fields.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.Controls.Add(fields, 0, 1);

            fields.Controls.Add(BuildStatusField("Perfil atual", out _valProfile), 0, 0);
            fields.Controls.Add(BuildStatusField("Endereço IP", out _valIp), 1, 0);
            fields.Controls.Add(BuildStatusField("Gateway", out _valGateway), 2, 0);
            fields.Controls.Add(BuildStatusField("DNS", out _valDns), 0, 1);
            fields.Controls.Add(BuildStatusField("DHCP", out _valDhcp), 1, 1);
            fields.Controls.Add(BuildStatusField("Proxy", out _valProxy), 2, 1);

            _lblService = new Label();
            _lblService.Text = "Conectando ao serviço...";
            _lblService.AutoSize = false;
            _lblService.Dock = DockStyle.Top;
            _lblService.Height = 21;
            _lblService.AutoEllipsis = true;
            _lblService.TextAlign = ContentAlignment.MiddleLeft;
            _lblService.Font = Theme.Small;
            _lblService.ForeColor = Theme.Muted;
            _lblService.BackColor = Color.Transparent;
            _lblService.Margin = new Padding(0, 4, 0, 0);
            layout.Controls.Add(_lblService, 0, 2);

            return card;
        }

        private Control BuildStatusField(string caption, out Label value)
        {
            TableLayoutPanel field = new TableLayoutPanel();
            field.Dock = DockStyle.Fill;
            field.ColumnCount = 1;
            field.RowCount = 2;
            field.BackColor = Color.Transparent;
            field.Margin = new Padding(0, 0, 18, 4);
            field.Padding = new Padding(0);
            field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label label = new Label();
            label.Text = caption;
            label.Font = Theme.Caption;
            label.ForeColor = Theme.Muted;
            label.AutoSize = true;
            label.BackColor = Color.Transparent;
            label.Margin = new Padding(0, 0, 0, 1);
            field.Controls.Add(label, 0, 0);

            value = new Label();
            value.Text = "—";
            value.Font = Theme.Value;
            value.ForeColor = Theme.Text;
            value.AutoSize = false;
            value.Dock = DockStyle.Fill;
            value.AutoEllipsis = true;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.BackColor = Color.Transparent;
            value.Margin = new Padding(0);
            field.Controls.Add(value, 0, 1);

            return field;
        }

        private Control BuildProfilesHeader()
        {
            TableLayoutPanel header = new TableLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.ColumnCount = 2;
            header.RowCount = 1;
            header.BackColor = Theme.Background;
            header.Padding = new Padding(0, 8, 0, 0);
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            TableLayoutPanel titles = new TableLayoutPanel();
            titles.Dock = DockStyle.Fill;
            titles.ColumnCount = 1;
            titles.RowCount = 2;
            titles.BackColor = Color.Transparent;
            titles.Margin = new Padding(0);
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            titles.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            header.Controls.Add(titles, 0, 0);

            Label title = new Label();
            title.Text = "Perfis de rede";
            title.Font = Theme.SectionTitle;
            title.ForeColor = Theme.Text;
            title.AutoSize = true;
            title.BackColor = Color.Transparent;
            title.Margin = new Padding(0);
            titles.Controls.Add(title, 0, 0);

            Label subtitle = new Label();
            subtitle.Text = "Selecione o local de uso deste computador.";
            subtitle.Font = Theme.Small;
            subtitle.ForeColor = Theme.Muted;
            subtitle.AutoSize = true;
            subtitle.BackColor = Color.Transparent;
            subtitle.Margin = new Padding(0, 1, 0, 0);
            titles.Controls.Add(subtitle, 0, 1);

            Label hint = new Label();
            hint.Text = "Depois clique em Aplicar perfil.";
            hint.Font = Theme.Small;
            hint.ForeColor = Theme.Muted;
            hint.AutoSize = false;
            hint.Dock = DockStyle.Fill;
            hint.TextAlign = ContentAlignment.MiddleRight;
            hint.AutoEllipsis = true;
            hint.BackColor = Color.Transparent;
            header.Controls.Add(hint, 1, 0);

            return header;
        }

        private Control BuildFooter()
        {
            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.BackColor = Theme.Card;
            footer.Padding = new Padding(20, 12, 20, 12);
            footer.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
                }
            };

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.BackColor = Color.Transparent;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            footer.Controls.Add(layout);

            FlowLayoutPanel left = new FlowLayoutPanel();
            left.Dock = DockStyle.Fill;
            left.AutoSize = true;
            left.WrapContents = false;
            left.FlowDirection = FlowDirection.LeftToRight;
            left.BackColor = Color.Transparent;
            left.Margin = new Padding(0);
            left.Padding = new Padding(0, 9, 0, 0);
            layout.Controls.Add(left, 0, 0);

            _lblVersion = new Label();
            _lblVersion.Text = CurrentVersionText();
            _lblVersion.AutoSize = true;
            _lblVersion.Font = Theme.Small;
            _lblVersion.ForeColor = Theme.Muted;
            _lblVersion.BackColor = Color.Transparent;
            _lblVersion.Margin = new Padding(0, 1, 5, 0);
            left.Controls.Add(_lblVersion);

            Label separator = new Label();
            separator.Text = "•";
            separator.AutoSize = true;
            separator.Font = Theme.Small;
            separator.ForeColor = Theme.Muted;
            separator.BackColor = Color.Transparent;
            separator.Margin = new Padding(0, 1, 5, 0);
            left.Controls.Add(separator);

            _lnkUpdate = CreateLink("atualizar");
            _lnkUpdate.LinkClicked += delegate { CheckUpdates(); };
            left.Controls.Add(_lnkUpdate);

            Label spacer = new Label();
            spacer.Text = "";
            spacer.AutoSize = false;
            spacer.Width = 20;
            spacer.Height = 1;
            spacer.Margin = new Padding(0);
            left.Controls.Add(spacer);

            _lnkDiagnostic = CreateLink("Diagnóstico");
            _lnkDiagnostic.LinkClicked += delegate { ShowDiagnostic(); };
            left.Controls.Add(_lnkDiagnostic);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.AutoSize = true;
            buttons.BackColor = Color.Transparent;
            buttons.Margin = new Padding(0);
            layout.Controls.Add(buttons, 1, 0);

            _btnApply = CreateActionButton("Aplicar perfil", ModernButtonKind.Primary, 184, 42, AppIconKind.Check);
            _btnApply.Margin = new Padding(10, 0, 0, 0);
            _btnApply.Click += delegate { ApplySelected(); };
            buttons.Controls.Add(_btnApply);

            _btnConfigure = CreateActionButton("Configurar", ModernButtonKind.Secondary, 128, 38, AppIconKind.Settings);
            _btnConfigure.Margin = new Padding(8, 2, 0, 0);
            _btnConfigure.Click += delegate { OpenConfiguration(); };
            buttons.Controls.Add(_btnConfigure);

            _btnRefresh = CreateActionButton("Recarregar", ModernButtonKind.Ghost, 118, 38, AppIconKind.Refresh);
            _btnRefresh.Margin = new Padding(6, 2, 0, 0);
            _btnRefresh.Click += delegate { LoadData(); };
            buttons.Controls.Add(_btnRefresh);

            _btnExit = CreateActionButton("Sair", ModernButtonKind.Ghost, 78, 38, null);
            _btnExit.Margin = new Padding(6, 2, 0, 0);
            _btnExit.Click += delegate { Close(); };
            buttons.Controls.Add(_btnExit);

            return footer;
        }

        private static LinkLabel CreateLink(string text)
        {
            LinkLabel link = new LinkLabel();
            link.Text = text;
            link.AutoSize = true;
            link.Font = Theme.Small;
            link.LinkColor = Theme.Accent;
            link.ActiveLinkColor = Theme.Primary;
            link.VisitedLinkColor = Theme.Accent;
            link.LinkBehavior = LinkBehavior.HoverUnderline;
            link.BackColor = Color.Transparent;
            link.Margin = new Padding(0, 1, 0, 0);
            return link;
        }

        private static ModernButton CreateActionButton(
            string text,
            ModernButtonKind kind,
            int width,
            int height,
            AppIconKind? icon)
        {
            ModernButton button = new ModernButton();
            button.Text = text;
            button.Kind = kind;
            button.Icon = icon;
            button.Width = width;
            button.Height = height;
            button.SurfaceColor = Theme.Card;
            return button;
        }

        private void LoadData()
        {
            if (_loadWorker != null)
            {
                return;
            }

            _loading = true;
            if (_profiles.Count == 0)
            {
                RenderCards();
            }
            SetBusy("Carregando informações...");
            UpdateApplyButton();

            _loadWorker = new BackgroundWorker();
            _loadWorker.DoWork += delegate(object sender, DoWorkEventArgs args)
            {
                args.Result = BuildSnapshot();
            };
            _loadWorker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _loadWorker = null;
                if (IsDisposed)
                {
                    return;
                }

                SetBusy(null);
                SnapshotResult snapshot = args.Result as SnapshotResult;
                if (snapshot != null)
                {
                    ApplySnapshot(snapshot);
                }
                else
                {
                    _loading = false;
                    UpdateStatus();
                }
                UpdateApplyButton();
            };
            _loadWorker.RunWorkerAsync();
        }

        private SnapshotResult BuildSnapshot()
        {
            SnapshotResult snapshot = new SnapshotResult();
            snapshot.Profiles = new List<ProfileInfo>();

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

                snapshot.Status = statusResponse.Status;
                if (profilesResponse.Profiles != null)
                {
                    snapshot.Profiles.AddRange(profilesResponse.Profiles);
                }
                snapshot.ConfigWarning = profilesResponse.Detail;
                snapshot.ServiceOk = true;
            }
            catch (Exception exception)
            {
                snapshot.ServiceError = exception.Message;

                try
                {
                    AppConfig config = AppConfig.Load();
                    if (config != null)
                    {
                        foreach (NetworkProfile profile in config.Profiles)
                        {
                            if (profile != null && profile.Visible)
                            {
                                snapshot.Profiles.Add(ProfileInfo.From(profile));
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            return snapshot;
        }

        private void ApplySnapshot(SnapshotResult snapshot)
        {
            _profiles.Clear();
            _profiles.AddRange(snapshot.Profiles);
            _status = snapshot.Status;
            _serviceOk = snapshot.ServiceOk;
            _serviceError = snapshot.ServiceError;
            _configWarning = snapshot.ConfigWarning;
            _loading = false;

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
            _cards.ColumnCount = 1;
            _cards.RowCount = 1;
            _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            if (_loading || _profiles.Count == 0)
            {
                _cards.Controls.Add(BuildEmptyState(), 0, 0);
                _cards.ResumeLayout();
                return;
            }

            _cards.ColumnCount = _profiles.Count;
            _cards.ColumnStyles.Clear();
            for (int i = 0; i < _profiles.Count; i++)
            {
                _cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / _profiles.Count));
            }
            _cards.RowCount = 1;
            _cards.RowStyles.Clear();
            _cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            for (int i = 0; i < _profiles.Count; i++)
            {
                ProfileInfo profile = _profiles[i];
                ProfileCard card = new ProfileCard(profile);
                card.Dock = DockStyle.Fill;
                card.Margin = new Padding(0, 0, i == _profiles.Count - 1 ? 0 : 14, 0);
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

            _cards.ResumeLayout();
        }

        private Control BuildEmptyState()
        {
            ModernCard card = new ModernCard();
            card.Dock = DockStyle.Fill;
            card.Radius = 12;
            card.Margin = new Padding(0);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 5;
            layout.BackColor = Color.Transparent;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            card.Controls.Add(layout);

            IconDisc icon = new IconDisc();
            icon.Kind = _loading ? AppIconKind.Refresh : AppIconKind.Info;
            icon.Style = IconDiscStyle.Soft;
            icon.BackColor = Theme.Card;
            icon.Size = new Size(46, 46);
            icon.Anchor = AnchorStyles.None;
            icon.Margin = new Padding(0, 0, 0, 10);
            layout.Controls.Add(icon, 0, 1);

            Label title = new Label();
            title.Text = _loading ? "Carregando perfis..." : "Nenhum perfil configurado";
            title.Font = Theme.SectionTitle;
            title.ForeColor = Theme.Text;
            title.AutoSize = true;
            title.Anchor = AnchorStyles.None;
            title.BackColor = Color.Transparent;
            title.Margin = new Padding(0, 0, 0, 4);
            layout.Controls.Add(title, 0, 2);

            Label message = new Label();
            message.Text = _loading
                ? "Aguarde enquanto o serviço retorna os perfis."
                : "A equipe de TI precisa configurar os perfis antes do uso.";
            message.Font = Theme.Small;
            message.ForeColor = Theme.Muted;
            message.AutoSize = true;
            message.Anchor = AnchorStyles.None;
            message.BackColor = Color.Transparent;
            message.Margin = new Padding(0);
            layout.Controls.Add(message, 0, 3);

            return card;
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
            if (_loading)
            {
                _badge.Text = "Verificando...";
                _badge.Tone = StatusTone.Neutral;
                SetStatusValue(_valProfile, "—");
                SetStatusValue(_valIp, "—");
                SetStatusValue(_valGateway, "—");
                SetStatusValue(_valDns, "—");
                SetStatusValue(_valDhcp, "—");
                SetStatusValue(_valProxy, "—");
                _lblService.Text = "Conectando ao serviço...";
                _lblService.ForeColor = Theme.Muted;
                _tooltip.SetToolTip(_lblService, "");
                UpdateApplyButton();
                return;
            }

            if (!_serviceOk)
            {
                _badge.Text = "Serviço indisponível";
                _badge.Tone = StatusTone.Danger;
                SetStatusValue(_valProfile, "—");
                SetStatusValue(_valIp, "—");
                SetStatusValue(_valGateway, "—");
                SetStatusValue(_valDns, "—");
                SetStatusValue(_valDhcp, "—");
                SetStatusValue(_valProxy, "—");
                _lblService.Text = "●  Serviço indisponível — verifique a instalação com a TI.";
                _lblService.ForeColor = Theme.Danger;
                _tooltip.SetToolTip(_lblService, _serviceError ?? "");
                UpdateApplyButton();
                return;
            }

            if (_status == null)
            {
                _badge.Text = "Sem dados";
                _badge.Tone = StatusTone.Warning;
                _lblService.Text = "●  O serviço não retornou o estado atual.";
                _lblService.ForeColor = Theme.Warning;
                _tooltip.SetToolTip(_lblService, "");
                UpdateApplyButton();
                return;
            }

            string profileName = string.IsNullOrEmpty(_status.CurrentProfileName)
                ? "Personalizado"
                : _status.CurrentProfileName;

            SetStatusValue(_valProfile, profileName);
            SetStatusValue(_valIp, _status.Ip);
            SetStatusValue(_valGateway, _status.Gateway);
            SetStatusValue(_valDns, _status.Dns);
            SetStatusValue(_valDhcp, FormatDhcp(_status.DhcpEnabled));
            SetStatusValue(_valProxy, FormatProxy(_status.WinHttpProxy));

            bool warning = !string.IsNullOrEmpty(_configWarning);
            _badge.Text = warning ? "Configuração incompleta" : "Operacional";
            _badge.Tone = warning ? StatusTone.Warning : StatusTone.Success;

            string serviceLine = "●  Serviço operacional  •  v" + DisplayVersion(_status.ServiceVersion) +
                                 "  •  Config v" + Safe(_status.ConfigVersion);
            if (!string.IsNullOrEmpty(_status.LastApplied))
            {
                serviceLine += "  •  Última aplicação: " + _status.LastApplied;
            }

            if (warning)
            {
                _lblService.Text = "●  Configuração incompleta — a TI precisa revisar os perfis.";
                _lblService.ForeColor = Theme.Warning;
                _tooltip.SetToolTip(_lblService, _configWarning);
            }
            else
            {
                _lblService.Text = serviceLine;
                _lblService.ForeColor = Theme.Success;
                _tooltip.SetToolTip(_lblService, serviceLine);
            }

            UpdateApplyButton();
        }

        private void SetStatusValue(Label label, string text)
        {
            string value = string.IsNullOrEmpty(text) ? "—" : text;
            label.Text = value;
            _tooltip.SetToolTip(label, string.IsNullOrEmpty(text) || text == "—" ? "" : text);
        }

        private static string FormatDhcp(string value)
        {
            if (string.Equals(value, "Sim", StringComparison.OrdinalIgnoreCase))
            {
                return "Ativado";
            }
            if (string.Equals(value, "Nao", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "Não", StringComparison.OrdinalIgnoreCase))
            {
                return "Desativado";
            }
            if (string.Equals(value, "?", StringComparison.OrdinalIgnoreCase))
            {
                return "Desconhecido";
            }
            return value;
        }

        private static string FormatProxy(string value)
        {
            if (string.IsNullOrEmpty(value) ||
                string.Equals(value, "Indisponivel", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "Indisponível", StringComparison.OrdinalIgnoreCase))
            {
                return "—";
            }
            if (string.Equals(value, "Direto", StringComparison.OrdinalIgnoreCase))
            {
                return "Sem proxy";
            }
            if (string.Equals(value, "Automatico", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "Automático", StringComparison.OrdinalIgnoreCase))
            {
                return "Automático";
            }
            if (value.StartsWith("Proxy ", StringComparison.OrdinalIgnoreCase))
            {
                return value.Substring(6);
            }
            return value;
        }

        private static string Safe(string value)
        {
            return string.IsNullOrEmpty(value) ? "-" : value;
        }

        private static string DisplayVersion(string version)
        {
            if (string.IsNullOrEmpty(version))
            {
                return "?";
            }

            Version parsed;
            if (Version.TryParse(version, out parsed) && parsed.Build >= 0)
            {
                return parsed.Major + "." + parsed.Minor + "." + parsed.Build;
            }
            return version;
        }

        private static string CurrentVersionText()
        {
            Version version = UpdateChecker.GetCurrentVersion();
            return "v" + DisplayVersion(version.ToString());
        }

        private void SetBusy(string text)
        {
            bool active = !string.IsNullOrEmpty(text);
            _lblBusy.Text = active ? text : "";
            _lblBusy.Visible = active;
            _busy.Active = active;
        }

        private void UpdateApplyButton()
        {
            bool idle = _loadWorker == null && _applyWorker == null && _updateWorker == null;

            _btnApply.Enabled = _serviceOk && _selectedId != null && idle;
            _btnApply.Text = _applyWorker == null ? "Aplicar perfil" : "Aplicando...";
            _btnRefresh.Enabled = idle;
            _lnkUpdate.Enabled = idle;
            _btnConfigure.Enabled = idle;
        }

        private void CheckUpdates()
        {
            if (_updateWorker != null || _loadWorker != null || _applyWorker != null)
            {
                return;
            }

            SetBusy("Verificando atualizações...");
            _updateWorker = new BackgroundWorker();
            _updateWorker.DoWork += delegate(object sender, DoWorkEventArgs args)
            {
                args.Result = UpdateChecker.GetLatest(_proxyCredential);
            };
            _updateWorker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _updateWorker = null;
                if (IsDisposed)
                {
                    return;
                }

                SetBusy(null);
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
                        "Não foi possível verificar as atualizações.\r\n\r\n" +
                        "Verifique a conexão com a internet e tente novamente.",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UpdateInfo info = args.Result as UpdateInfo;
                Version current = UpdateChecker.GetCurrentVersion();
                Version remote;

                if (info == null || !Version.TryParse(info.Version, out remote))
                {
                    MessageBox.Show("O manifesto de atualização retornou uma versão inválida.",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (remote <= current)
                {
                    MessageBox.Show(
                        "Você já está usando a versão mais recente (" + current + ").",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string message = "Nova versão disponível: " + remote + "\r\n" +
                                 "Versão instalada: " + current + "\r\n\r\n" +
                                 (string.IsNullOrEmpty(info.Notes) ? "" : info.Notes + "\r\n\r\n") +
                                 "Deseja baixar e instalar agora?\r\n" +
                                 "O aplicativo será fechado e o Windows pedirá elevação uma vez.";

                DialogResult answer = MessageBox.Show(message, "Atualização disponível",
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
            SetBusy("Baixando atualização...");
            _updateWorker = new BackgroundWorker();
            _updateWorker.DoWork += delegate(object sender, DoWorkEventArgs args)
            {
                args.Result = UpdateChecker.Download(info, _proxyCredential);
            };
            _updateWorker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _updateWorker = null;
                if (IsDisposed)
                {
                    return;
                }

                SetBusy(null);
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
                        "Não foi possível baixar a atualização.\r\n\r\n" +
                        "Verifique a conexão com a internet e tente novamente.",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string file = args.Result as string;
                if (string.IsNullOrEmpty(file) || !System.IO.File.Exists(file))
                {
                    MessageBox.Show("O arquivo de atualização não foi encontrado.",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult answer = MessageBox.Show(
                    "Atualização baixada e verificada.\r\n\r\n" +
                    "O aplicativo será fechado para instalar. " +
                    "Ao terminar, abra o Alternador de Rede PMTP novamente.",
                    "Instalar atualização", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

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
                    MessageBox.Show("A instalação da atualização foi cancelada.",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception)
                {
                    MessageBox.Show("Não foi possível iniciar o instalador da atualização.",
                        "Atualizações", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show("Selecione um perfil antes de aplicar.", "Aplicar perfil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ipv4 = string.Equals(profile.Mode, "dhcp", StringComparison.OrdinalIgnoreCase)
                ? "Automático (DHCP)"
                : (string.IsNullOrEmpty(profile.Ip) ? "Não configurado" : profile.Ip);

            string question = "Aplicar o perfil \"" + profile.Name + "\" neste computador?\r\n\r\n" +
                              "IPv4: " + ipv4 + "\r\n" +
                              "Proxy: " + (profile.ProxyEnabled
                                  ? (string.IsNullOrEmpty(profile.ProxyServer) ? "Configurado" : profile.ProxyServer)
                                  : "Sem proxy");

            DialogResult answer = MessageBox.Show(question, "Confirmar troca de perfil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            SetBusy("Aplicando perfil...");
            _badge.Text = "Aplicando perfil";
            _badge.Tone = StatusTone.Info;

            _applyWorker = new BackgroundWorker();
            _applyWorker.DoWork += delegate(object sender, DoWorkEventArgs args)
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
            _applyWorker.RunWorkerCompleted += delegate(object sender, RunWorkerCompletedEventArgs args)
            {
                _applyWorker = null;
                if (IsDisposed)
                {
                    return;
                }

                SetBusy(null);

                ApplyUiResult result = args.Result as ApplyUiResult;
                if (result == null)
                {
                    MessageBox.Show("Ocorreu uma falha inesperada ao aplicar o perfil.",
                        "Aplicar perfil", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (!string.IsNullOrEmpty(result.Error))
                {
                    MessageBox.Show(
                        "Não foi possível aplicar o perfil.\r\n\r\n" +
                        "Verifique se o serviço está em execução e tente novamente.",
                        "Aplicar perfil", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (result.Response == null || !result.Response.Ok)
                {
                    string detail = result.Response == null ? "" : result.Response.Detail;
                    MessageBox.Show(
                        (result.Response == null
                            ? "O serviço não respondeu. Verifique se ele está em execução."
                            : result.Response.Message) +
                        (string.IsNullOrEmpty(detail) ? "" : "\r\n\r\n" + detail),
                        "Perfil não aplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (!result.ProxyOk)
                {
                    MessageBox.Show(
                        "A rede foi alterada, mas o proxy do usuário não foi aplicado.\r\n\r\n" +
                        "Abra o Diagnóstico ou avise a TI.",
                        "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Perfil \"" + profile.Name + "\" aplicado com sucesso.\r\n\r\n" +
                        (string.IsNullOrEmpty(result.Response.Detail) ? "" : result.Response.Detail),
                        "Perfil aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                UpdateApplyButton();
                LoadData();
            };
            _applyWorker.RunWorkerAsync();
            UpdateApplyButton();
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
                // O usuário cancelou a elevação.
            }
            catch (Exception)
            {
                MessageBox.Show("Não foi possível abrir a configuração.",
                    "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDiagnostic()
        {
            string text =
                "Alternador de Rede PMTP\r\n" +
                "Fornecedor: Prefeitura Municipal de Três Pontas\r\n" +
                "Divisão de Tecnologia da Informação (DTI)\r\n" +
                "Versão do aplicativo: " + CurrentVersionText() + "\r\n\r\n" +
                "Serviço: " + (_serviceOk ? "OK" : "indisponível") + "\r\n" +
                (_status == null ? "" :
                    "Perfil: " + Safe(_status.CurrentProfileName) + "\r\n" +
                    "Adaptador: " + Safe(_status.AdapterName) + "\r\n" +
                    "Descrição: " + Safe(_status.AdapterDescription) + "\r\n" +
                    "IP: " + Safe(_status.Ip) + "\r\n" +
                    "Máscara: " + Safe(_status.Mask) + "\r\n" +
                    "Gateway: " + Safe(_status.Gateway) + "\r\n" +
                    "DNS: " + Safe(_status.Dns) + "\r\n" +
                    "DHCP: " + Safe(_status.DhcpEnabled) + "\r\n" +
                    "WinHTTP: " + Safe(_status.WinHttpProxy) + "\r\n" +
                    "Proxy do usuário: " + ProxyManager.GetSummary() + "\r\n") +
                "\r\nConfig: " + AppConfig.ConfigPath +
                "\r\nLogs: " + AppConfig.LogDirectory +
                (_serviceError == null ? "" : "\r\n\r\nErro do serviço: " + _serviceError);

            MessageBox.Show(text, "Diagnóstico", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _tooltip.Dispose();
            }
            base.Dispose(disposing);
        }

        private class SnapshotResult
        {
            public ServiceStatus Status { get; set; }
            public List<ProfileInfo> Profiles { get; set; }
            public bool ServiceOk { get; set; }
            public string ServiceError { get; set; }
            public string ConfigWarning { get; set; }
        }

        private class ApplyUiResult
        {
            public ServiceResponse Response { get; set; }
            public bool ProxyOk { get; set; }
            public string Error { get; set; }
        }
    }
}
