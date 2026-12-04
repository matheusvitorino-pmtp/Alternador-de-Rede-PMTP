using System;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProxyLoginForm : Form
    {
        private readonly TextBox _txtUser;
        private readonly TextBox _txtPassword;
        private NetworkCredential _credential;

        public ProxyLoginForm()
        {
            Text = "Proxy da Prefeitura";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Size = new Size(440, 245);
            BackColor = Theme.Background;
            Font = Theme.Body;
            Icon = Branding.LoadAppIcon();

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 5;
            layout.Padding = new Padding(18, 14, 18, 10);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);

            Label explanation = new Label();
            explanation.Text = "O proxy da Prefeitura pediu autenticacao para buscar atualizacoes.\r\n" +
                               "Informe o usuario e a senha do proxy.";
            explanation.AutoSize = true;
            explanation.ForeColor = Theme.Text;
            explanation.Margin = new Padding(0, 0, 0, 10);
            layout.Controls.Add(explanation, 0, 0);
            layout.SetColumnSpan(explanation, 2);

            Label userLabel = new Label();
            userLabel.Text = "Usuario";
            userLabel.Dock = DockStyle.Fill;
            userLabel.TextAlign = ContentAlignment.MiddleLeft;
            userLabel.ForeColor = Theme.Text;
            layout.Controls.Add(userLabel, 0, 1);

            _txtUser = new TextBox();
            _txtUser.Dock = DockStyle.Fill;
            _txtUser.Text = Environment.UserName;
            _txtUser.Margin = new Padding(3, 4, 3, 4);
            layout.Controls.Add(_txtUser, 1, 1);

            Label passwordLabel = new Label();
            passwordLabel.Text = "Senha";
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
            passwordLabel.ForeColor = Theme.Text;
            layout.Controls.Add(passwordLabel, 0, 2);

            _txtPassword = new TextBox();
            _txtPassword.Dock = DockStyle.Fill;
            _txtPassword.UseSystemPasswordChar = true;
            _txtPassword.Margin = new Padding(3, 4, 3, 4);
            layout.Controls.Add(_txtPassword, 1, 2);

            Label note = new Label();
            note.Text = "A senha e usada somente nesta busca e nao sera armazenada.";
            note.AutoSize = true;
            note.ForeColor = Theme.Muted;
            note.Font = Theme.Small;
            note.Margin = new Padding(0, 8, 0, 0);
            layout.Controls.Add(note, 1, 3);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.AutoSize = true;
            buttons.Margin = new Padding(0, 4, 0, 0);
            layout.Controls.Add(buttons, 0, 4);
            layout.SetColumnSpan(buttons, 2);

            Button ok = new Button();
            ok.Text = "Entrar";
            ok.Width = 90;
            ok.Height = 32;
            ok.FlatStyle = FlatStyle.Flat;
            ok.FlatAppearance.BorderSize = 0;
            ok.BackColor = Theme.Accent;
            ok.ForeColor = Color.White;
            ok.Font = Theme.BodyBold;
            ok.Click += delegate { Accept(); };
            buttons.Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancelar";
            cancel.Width = 90;
            cancel.Height = 32;
            cancel.FlatStyle = FlatStyle.Flat;
            cancel.FlatAppearance.BorderSize = 0;
            cancel.BackColor = Theme.SoftGray;
            cancel.ForeColor = Theme.Text;
            cancel.Font = Theme.BodyBold;
            cancel.DialogResult = DialogResult.Cancel;
            buttons.Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
            Shown += delegate { _txtPassword.Focus(); };
        }

        public NetworkCredential Credential
        {
            get { return _credential; }
        }

        private void Accept()
        {
            string user = (_txtUser.Text ?? "").Trim();
            string password = _txtPassword.Text ?? "";

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Informe usuario e senha do proxy.",
                    "Proxy da Prefeitura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string domain = "";
            int separator = user.IndexOf('\\');
            if (separator > 0)
            {
                domain = user.Substring(0, separator);
                user = user.Substring(separator + 1);
            }

            _credential = new NetworkCredential(user, password, domain);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
