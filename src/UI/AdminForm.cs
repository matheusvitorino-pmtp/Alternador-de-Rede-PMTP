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
        private TabControl _tabs;

        public AdminForm()
        {
            Text = "Configuracao - Alternador de Rede PMTP";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(880, 780);
            MinimumSize = new Size(800, 680);
            BackColor = Theme.Background;
            Font = Theme.Body;
            Icon = Branding.LoadAppIcon();

            if (!IsAdministrator())
            {
                MessageBox.Show("Abra a configuracao como administrador.", "Permissao",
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
            catch (Exception exception)
            {
                MessageBox.Show("Nao foi possivel ler a configuracao atual:\r\n" + exception.Message,
                    "Configuracao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            Controls.Add(root);

            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Theme.Primary;
            header.Padding = new Padding(22, 12, 22, 10);

            TableLayoutPanel headerLayout = new TableLayoutPanel();
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.ColumnCount = 2;
            headerLayout.RowCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            headerLayout.BackColor = Color.Transparent;
            header.Controls.Add(headerLayout);

            Panel titles = new Panel();
            titles.Dock = DockStyle.Fill;
            titles.BackColor = Color.Transparent;
            headerLayout.Controls.Add(titles, 0, 0);

            Label title = new Label();
            title.Text = "Configuração da TI";
            title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.AutoSize = true;
            titles.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Defina o IP, DNS e proxy de cada perfil. O usuário final apenas escolhe o perfil.";
            subtitle.Font = Theme.Subtitle;
            subtitle.ForeColor = Color.FromArgb(211, 233, 218);
            subtitle.Dock = DockStyle.Top;
            subtitle.AutoSize = true;
            subtitle.Padding = new Padding(0, 4, 0, 0);
            titles.Controls.Add(subtitle);
            subtitle.BringToFront();

            headerLayout.Controls.Add(Branding.CreateHeaderBrand(), 1, 0);

            root.Controls.Add(header, 0, 0);

            _tabs = new TabControl();
            _tabs.Dock = DockStyle.Fill;
            _tabs.Font = Theme.Body;
            _tabs.Padding = new Point(14, 5);
            root.Controls.Add(_tabs, 0, 1);

            foreach (NetworkProfile profile in _config.Profiles)
            {
                if (profile == null)
                {
                    continue;
                }

                TabPage page = new TabPage(profile.Name);
                page.BackColor = Theme.Background;
                page.Padding = new Padding(4);

                ProfileEditor editor = new ProfileEditor(profile);
                editor.Dock = DockStyle.Fill;
                page.Controls.Add(editor);

                _tabs.TabPages.Add(page);
                _editors.Add(editor);
            }

            if (_tabs.TabPages.Count > 0)
            {
                _tabs.SelectedIndex = 0;
            }

            root.Controls.Add(BuildFooter(), 0, 2);
        }

        private Panel BuildFooter()
        {
            Panel footer = new Panel();
            footer.Dock = DockStyle.Fill;
            footer.BackColor = Theme.SoftGray;
            footer.Padding = new Padding(16, 10, 16, 10);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            footer.Controls.Add(layout);

            Label path = new Label();
            path.Text = "Config: " + AppConfig.ConfigPath;
            path.Dock = DockStyle.Fill;
            path.AutoSize = false;
            path.AutoEllipsis = true;
            path.TextAlign = ContentAlignment.MiddleLeft;
            path.ForeColor = Theme.Muted;
            path.Font = Theme.Small;
            path.Margin = new Padding(0, 0, 12, 0);
            layout.Controls.Add(path, 0, 0);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.AutoSize = true;
            buttons.Margin = new Padding(0);
            layout.Controls.Add(buttons, 1, 0);

            Button save = MakeButton("Salvar", Theme.Accent, Color.White, 90);
            save.Click += delegate { SaveConfig(); };
            buttons.Controls.Add(save);

            Button cancel = MakeButton("Cancelar", Theme.SoftGray, Theme.Text, 90);
            cancel.Click += delegate { Close(); };
            buttons.Controls.Add(cancel);

            Button capture = MakeButton("Capturar rede atual", Theme.SoftGray, Theme.Text, 142);
            capture.Click += delegate { CaptureSelectedProfile(); };
            buttons.Controls.Add(capture);

            Button firefox = MakeButton("Preparar Firefox", Theme.SoftGray, Theme.Text, 126);
            firefox.Click += delegate
            {
                try
                {
                    string result = FirefoxPolicy.Configure();
                    MessageBox.Show(result, "Firefox", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception exception)
                {
                    MessageBox.Show("Falha ao configurar o Firefox:\r\n" + exception.Message,
                        "Firefox", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            buttons.Controls.Add(firefox);

            return footer;
        }

        private void CaptureSelectedProfile()
        {
            if (_tabs.SelectedIndex < 0 || _tabs.SelectedIndex >= _editors.Count)
            {
                return;
            }

            _editors[_tabs.SelectedIndex].CaptureFromCurrentNetwork();
        }

        private static Button MakeButton(string text, Color backColor, Color foreColor, int width)
        {
            Button button = new Button();
            button.Text = text;
            button.Width = width;
            button.Height = 34;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = Theme.BodyBold;
            button.Margin = new Padding(6, 2, 0, 2);
            return button;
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
                        "Configuracao incompleta",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                _config.ConfigVersion++;
                _config.Save();

                MessageBox.Show(
                    "Configuracao salva.\r\n\r\nO servico ja pode aplicar os perfis. " +
                    "Feche esta janela e clique em Atualizar na tela principal.",
                    "Configuracao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show("Falha ao salvar a configuracao:\r\n" + exception.Message,
                    "Configuracao", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
