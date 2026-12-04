using System;
using System.Collections.Generic;
using System.Drawing;
using System.Security.Principal;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class AdminForm : Form
    {
        private AppConfig _config;
        private readonly List<ProfileEditor> _editors = new List<ProfileEditor>();
        private readonly List<ProfileTabButton> _tabButtons = new List<ProfileTabButton>();
        private Panel _editorHost;
        private int _selectedIndex = -1;

        public AdminForm()
        {
            Text = "Configuração - Alternador de Rede PMTP";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1040, 800);
            MinimumSize = new Size(940, 720);
            BackColor = Theme.Background;
            Font = Theme.Body;
            Icon = Branding.LoadAppIcon();
            DoubleBuffered = true;

            if (!IsAdministrator())
            {
                MessageBox.Show("Abra a configuração como administrador.", "Permissão",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Load += delegate { Close(); };
                return;
            }

            LoadConfig();
            BuildUi();
        }

        public static bool IsAdministrator()
        {
            try
            {
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        private void LoadConfig()
        {
            try
            {
                _config = AppConfig.Load();
            }
            catch (Exception)
            {
                MessageBox.Show("Não foi possível ler a configuração atual. Os valores padrão serão exibidos.",
                    "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _config = null;
            }

            if (_config == null)
            {
                _config = AppConfig.CreateDefault();
            }

            AppConfig defaults = AppConfig.CreateDefault();
            foreach (NetworkProfile defaultProfile in defaults.Profiles)
            {
                if (_config.Find(defaultProfile.Id) == null)
                {
                    _config.Profiles.Add(defaultProfile);
                }
            }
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
                "Configuração da TI",
                "Gerencie os perfis de rede. Somente a equipe de TI deve alterar estes parâmetros.",
                CurrentVersionText()), 0, 0);

            TableLayoutPanel content = new TableLayoutPanel();
            content.Dock = DockStyle.Fill;
            content.ColumnCount = 2;
            content.RowCount = 1;
            content.BackColor = Theme.Background;
            content.Padding = new Padding(20, 18, 20, 16);
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.Controls.Add(content, 0, 1);

            _editorHost = new Panel();
            _editorHost.Dock = DockStyle.Fill;
            _editorHost.BackColor = Theme.Background;
            _editorHost.Padding = new Padding(0);
            _editorHost.Margin = new Padding(0);
            content.Controls.Add(_editorHost, 1, 0);

            foreach (NetworkProfile profile in _config.Profiles)
            {
                if (profile == null)
                {
                    continue;
                }

                ProfileEditor editor = new ProfileEditor(profile);
                editor.Dock = DockStyle.Fill;
                editor.Visible = false;
                _editorHost.Controls.Add(editor);
                _editors.Add(editor);
            }

            content.Controls.Add(BuildSidebar(), 0, 0);

            if (_editors.Count > 0)
            {
                SelectTab(0);
            }
            else
            {
                Label empty = new Label();
                empty.Text = "Nenhum perfil configurado.";
                empty.Dock = DockStyle.Fill;
                empty.TextAlign = ContentAlignment.MiddleCenter;
                empty.ForeColor = Theme.Muted;
                _editorHost.Controls.Add(empty);
            }

            root.Controls.Add(BuildFooter(), 0, 2);
        }

        private Control BuildSidebar()
        {
            int tabCount = _config.Profiles.Count;
            TableLayoutPanel sidebar = new TableLayoutPanel();
            sidebar.Dock = DockStyle.Fill;
            sidebar.ColumnCount = 1;
            sidebar.RowCount = tabCount + 3;
            sidebar.BackColor = Theme.Background;
            sidebar.Margin = new Padding(0, 0, 18, 0);
            sidebar.Padding = new Padding(0);
            sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Label caption = new Label();
            caption.Text = "Perfis configurados";
            caption.Font = Theme.SmallBold;
            caption.ForeColor = Theme.Muted;
            caption.AutoSize = true;
            caption.BackColor = Color.Transparent;
            caption.Margin = new Padding(2, 0, 0, 8);
            sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sidebar.Controls.Add(caption, 0, 0);

            int row = 1;
            foreach (NetworkProfile profile in _config.Profiles)
            {
                if (profile == null)
                {
                    continue;
                }

                int index = _tabButtons.Count;
                ProfileTabButton button = new ProfileTabButton(
                    profile.Name,
                    BuildTabCaption(profile),
                    GetProfileIcon(profile));
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(0, 0, 0, 8);
                button.Click += delegate { SelectTab(index); };
                sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
                sidebar.Controls.Add(button, 0, row);
                _tabButtons.Add(button);
                row++;
            }

            sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Panel spacer = new Panel();
            spacer.Dock = DockStyle.Fill;
            spacer.BackColor = Color.Transparent;
            spacer.Margin = new Padding(0);
            sidebar.Controls.Add(spacer, 0, row);
            row++;

            sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sidebar.Controls.Add(BuildAdminInfoCard(), 0, row);

            return sidebar;
        }

        private Control BuildAdminInfoCard()
        {
            ModernCard card = new ModernCard();
            card.Dock = DockStyle.Top;
            card.AutoSize = true;
            card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            card.Radius = 12;
            card.Padding = new Padding(14);
            card.Margin = new Padding(0, 12, 0, 0);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.BackColor = Color.Transparent;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.Controls.Add(layout);

            IconDisc icon = new IconDisc();
            icon.Kind = AppIconKind.Shield;
            icon.Style = IconDiscStyle.Soft;
            icon.BackColor = Theme.Card;
            icon.Size = new Size(30, 30);
            icon.Margin = new Padding(0, 1, 8, 0);
            layout.Controls.Add(icon, 0, 0);

            TableLayoutPanel text = new TableLayoutPanel();
            text.Dock = DockStyle.Fill;
            text.AutoSize = true;
            text.ColumnCount = 1;
            text.RowCount = 2;
            text.BackColor = Color.Transparent;
            text.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            text.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            text.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(text, 1, 0);

            Label title = new Label();
            title.Text = "Acesso administrativo";
            title.Font = Theme.SmallBold;
            title.ForeColor = Theme.Text;
            title.AutoSize = true;
            title.BackColor = Color.Transparent;
            title.Margin = new Padding(0, 0, 0, 2);
            text.Controls.Add(title, 0, 0);

            Label description = new Label();
            description.Text = "As alterações são gravadas pelo serviço e exigem elevação do Windows.";
            description.Font = Theme.Tiny;
            description.ForeColor = Theme.Muted;
            description.AutoSize = false;
            description.Dock = DockStyle.Top;
            description.Height = 46;
            description.BackColor = Color.Transparent;
            description.Margin = new Padding(0);
            text.Controls.Add(description, 0, 1);

            return card;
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

            TableLayoutPanel info = new TableLayoutPanel();
            info.Dock = DockStyle.Fill;
            info.ColumnCount = 1;
            info.RowCount = 2;
            info.BackColor = Color.Transparent;
            info.Margin = new Padding(0);
            info.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            info.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(info, 0, 0);

            Label access = new Label();
            access.Text = "Configuração administrativa  •  as alterações são aplicadas pelo serviço";
            access.Font = Theme.Small;
            access.ForeColor = Theme.Text;
            access.AutoSize = true;
            access.BackColor = Color.Transparent;
            access.Margin = new Padding(0, 5, 0, 1);
            info.Controls.Add(access, 0, 0);

            Label path = new Label();
            path.Text = "Config: " + AppConfig.ConfigPath;
            path.Font = Theme.Tiny;
            path.ForeColor = Theme.Muted;
            path.AutoSize = false;
            path.Dock = DockStyle.Top;
            path.Height = 17;
            path.AutoEllipsis = true;
            path.BackColor = Color.Transparent;
            path.Margin = new Padding(0);
            info.Controls.Add(path, 0, 1);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.AutoSize = true;
            buttons.BackColor = Color.Transparent;
            buttons.Margin = new Padding(0);
            layout.Controls.Add(buttons, 1, 0);

            ModernButton save = CreateButton("Salvar", ModernButtonKind.Primary, 112, AppIconKind.Check);
            save.Margin = new Padding(10, 0, 0, 0);
            save.Click += delegate { SaveConfig(); };
            buttons.Controls.Add(save);

            ModernButton cancel = CreateButton("Cancelar", ModernButtonKind.Secondary, 104, null);
            cancel.Margin = new Padding(8, 2, 0, 0);
            cancel.Click += delegate { Close(); };
            buttons.Controls.Add(cancel);

            ModernButton firefox = CreateButton("Preparar Firefox", ModernButtonKind.Ghost, 142, null);
            firefox.Margin = new Padding(6, 2, 0, 0);
            firefox.Click += delegate
            {
                try
                {
                    string result = FirefoxPolicy.Configure();
                    MessageBox.Show(result, "Firefox", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception)
                {
                    MessageBox.Show("Não foi possível preparar o Firefox.",
                        "Firefox", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            buttons.Controls.Add(firefox);

            ModernButton capture = CreateButton("Capturar rede atual", ModernButtonKind.Ghost, 166, AppIconKind.Refresh);
            capture.Margin = new Padding(6, 2, 0, 0);
            capture.Click += delegate { CaptureSelectedProfile(); };
            buttons.Controls.Add(capture);

            return footer;
        }

        private static ModernButton CreateButton(
            string text,
            ModernButtonKind kind,
            int width,
            AppIconKind? icon)
        {
            ModernButton button = new ModernButton();
            button.Text = text;
            button.Kind = kind;
            button.Icon = icon;
            button.Width = width;
            button.Height = 38;
            button.SurfaceColor = Theme.Card;
            return button;
        }

        private void SelectTab(int index)
        {
            if (index < 0 || index >= _editors.Count)
            {
                return;
            }

            _selectedIndex = index;
            for (int i = 0; i < _editors.Count; i++)
            {
                bool selected = i == index;
                _editors[i].Visible = selected;
                if (selected)
                {
                    _editors[i].BringToFront();
                }
                if (i < _tabButtons.Count)
                {
                    _tabButtons[i].Selected = selected;
                }
            }
        }

        private void CaptureSelectedProfile()
        {
            if (_selectedIndex < 0 || _selectedIndex >= _editors.Count)
            {
                return;
            }

            _editors[_selectedIndex].CaptureFromCurrentNetwork();
        }

        private void SaveConfig()
        {
            try
            {
                foreach (ProfileEditor editor in _editors)
                {
                    editor.SaveProfile(editor.Profile);
                }

                List<string> errors = _config.Validate();
                if (errors.Count > 0)
                {
                    MessageBox.Show(
                        "Corrija os pontos abaixo antes de salvar:\r\n\r\n" + string.Join("\r\n", errors.ToArray()),
                        "Configuração incompleta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _config.ConfigVersion++;
                _config.Save();

                MessageBox.Show(
                    "Configuração salva com sucesso.\r\n\r\n" +
                    "Os perfis já podem ser aplicados na tela principal.",
                    "Configuração",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Não foi possível salvar a configuração. Verifique as permissões e tente novamente.",
                    "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string BuildTabCaption(NetworkProfile profile)
        {
            string caption = profile.IsDhcp ? "DHCP automático" : "IP fixo";
            if (profile.ProxyEnabled)
            {
                caption += "  •  proxy";
            }
            return caption;
        }

        private static AppIconKind GetProfileIcon(NetworkProfile profile)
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

        private static string CurrentVersionText()
        {
            Version version = UpdateChecker.GetCurrentVersion();
            if (version.Build >= 0)
            {
                return "v" + version.Major + "." + version.Minor + "." + version.Build;
            }
            return "v" + version;
        }
    }
}
