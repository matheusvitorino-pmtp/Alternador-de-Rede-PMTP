using System.Drawing;
using System.Windows.Forms;

namespace AlternadorRedePMTP.UI
{
    public class SectionPanel : ModernCard
    {
        private readonly Label _title;
        private readonly Label _subtitle;

        public SectionPanel(string title, string subtitle)
        {
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Radius = 12;
            Padding = new Padding(18);
            FillColor = Theme.Card;
            BorderColor = Theme.Border;
            CornerColor = Theme.Background;

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Top;
            layout.AutoSize = true;
            layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.BackColor = Color.Transparent;
            layout.Margin = new Padding(0);
            layout.Padding = new Padding(0);
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _title = new Label();
            _title.Text = title;
            _title.Font = Theme.SectionTitle;
            _title.ForeColor = Theme.Text;
            _title.AutoSize = true;
            _title.BackColor = Color.Transparent;
            _title.Margin = new Padding(0, 0, 0, 3);
            layout.Controls.Add(_title, 0, 0);

            _subtitle = new Label();
            _subtitle.Text = subtitle ?? "";
            _subtitle.Font = Theme.Small;
            _subtitle.ForeColor = Theme.Muted;
            _subtitle.AutoSize = true;
            _subtitle.BackColor = Color.Transparent;
            _subtitle.Margin = new Padding(0);
            _subtitle.Visible = !string.IsNullOrEmpty(subtitle);
            layout.Controls.Add(_subtitle, 0, 1);

            Body = new Panel();
            Body.Dock = DockStyle.Top;
            Body.AutoSize = true;
            Body.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Body.BackColor = Theme.Card;
            Body.Margin = new Padding(0, 14, 0, 0);
            Body.Padding = new Padding(0);
            layout.Controls.Add(Body, 0, 2);

            Controls.Add(layout);
        }

        public Panel Body { get; private set; }
    }
}
