using System;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class ProxyLoginForm : Form
    {
        private readonly ModernTextBox _txtUser;
        private readonly ModernTextBox _txtPassword;
        private NetworkCredential _credential;

        public ProxyLoginForm()
        {
            Text = "Proxy da Prefeitura";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(540, 430);
            BackColor = Theme.Background;
            Font = Theme.Body;
            Icon = Branding.LoadAppIcon();
            DoubleBuffered = true;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.BackColor = Theme.Background;
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            root.Controls.Add(new AppHeader(
                "Proxy da Prefeitura",
                "Informe suas credenciais para continuar",
                ""), 0, 0);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = Theme.Background;
            content.Padding = new Padding(20, 16, 20, 20);
            root.Controls.Add(content, 1, 0);

            ModernCard card = new ModernCard();
            card.Dock = DockStyle.Fill;
            card.Radius = 14;
            card.Padding = new Padding(22, 18, 22, 18);
            content.Controls.Add(card);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 6;
            layout.BackColor = Color.Transparent;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.Controls.Add(layout);

            Label explanation = new Label();
            explanation.Text = "O proxy da Prefeitura pediu autenticação. Informe seu usuário e senha do proxy para continuar.";
            explanation.Font = Theme.Body;
            explanation.ForeColor = Theme.Text;
            explanation.AutoSize = false;
            explanation.Dock = DockStyle.Top;
            explanation.Height = 40;
            explanation.BackColor = Color.Transparent;
            explanation.Margin = new Padding(0, 0, 0, 12);
            layout.Controls.Add(explanation, 0, 0);

            _txtUser = new ModernTextBox();
            _txtUser.Text = Environment.UserName;
            layout.Controls.Add(BuildField("Usuário", _txtUser), 0, 1);

            _txtPassword = new ModernTextBox();
            _txtPassword.UseSystemPasswordChar = true;
            layout.Controls.Add(BuildField("Senha", _txtPassword), 0, 2);

            Label note = new Label();
            note.Text = "A senha é usada somente nesta atualização e não será armazenada.";
            note.Font = Theme.Tiny;
            note.ForeColor = Theme.Muted;
            note.AutoSize = false;
            note.Dock = DockStyle.Top;
            note.Height = 20;
            note.BackColor = Color.Transparent;
            note.Margin = new Padding(0, 2, 0, 0);
            layout.Controls.Add(note, 0, 3);

            FlowLayoutPanel buttons = new FlowLayoutPanel();
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.WrapContents = false;
            buttons.AutoSize = true;
            buttons.BackColor = Color.Transparent;
            buttons.Margin = new Padding(0);
            layout.Controls.Add(buttons, 0, 5);

            ModernButton ok = new ModernButton();
            ok.Text = "Entrar";
            ok.Kind = ModernButtonKind.Primary;
            ok.Width = 104;
            ok.Height = 38;
            ok.SurfaceColor = Theme.Card;
            ok.Margin = new Padding(8, 0, 0, 0);
            ok.Click += delegate { Accept(); };
            buttons.Controls.Add(ok);

            ModernButton cancel = new ModernButton();
            cancel.Text = "Cancelar";
            cancel.Kind = ModernButtonKind.Secondary;
            cancel.Width = 104;
            cancel.Height = 38;
            cancel.SurfaceColor = Theme.Card;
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

        private static Control BuildField(string caption, Control input)
        {
            TableLayoutPanel field = new TableLayoutPanel();
            field.Dock = DockStyle.Top;
            field.AutoSize = true;
            field.ColumnCount = 1;
            field.RowCount = 2;
            field.BackColor = Color.Transparent;
            field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            field.Margin = new Padding(0, 0, 0, 10);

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

        private void Accept()
        {
            string user = (_txtUser.Text ?? "").Trim();
            string password = _txtPassword.Text ?? "";

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Informe usuário e senha do proxy.",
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
