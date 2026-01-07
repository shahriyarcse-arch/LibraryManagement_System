using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Common
{
    public static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(30, 41, 59);       // Slate 800
        public static readonly Color PrimaryDark = Color.FromArgb(15, 23, 42);   // Slate 900
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);       // Blue 600
        public static readonly Color AccentHover = Color.FromArgb(29, 78, 216);  // Blue 700
        public static readonly Color Success = Color.FromArgb(22, 163, 74);      // Green 600
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);      // Amber 600
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);       // Red 600
        public static readonly Color Surface = Color.FromArgb(248, 250, 252);    // Slate 50
        public static readonly Color Card = Color.White;
        public static readonly Color Border = Color.FromArgb(226, 232, 240);     // Slate 200
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);   // Slate 900
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);  // Slate 500

        public static Font TitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static Font SubtitleFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font SmallFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static Font StatNumberFont = new Font("Segoe UI", 20F, FontStyle.Bold);

        public static void StyleForm(Form form, string title)
        {
            form.Text = title;
            form.BackColor = Surface;
            form.Font = BodyFont;
            form.ForeColor = TextPrimary;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static Panel CreateHeader(string title, string subtitle)
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 68;
            header.BackColor = Primary;
            header.Padding = new Padding(24, 10, 24, 10);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = TitleFont;
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 10);

            Label lblSub = new Label();
            lblSub.Text = subtitle;
            lblSub.Font = SmallFont;
            lblSub.ForeColor = Color.FromArgb(203, 213, 225);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(26, 42);

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);
            return header;
        }

        public static Button CreateButton(string text, Color backColor, int width, int height)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = width;
            btn.Height = height;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            return btn;
        }

        public static Button CreateSecondaryButton(string text, int width, int height)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = width;
            btn.Height = height;
            btn.BackColor = Color.White;
            btn.ForeColor = TextPrimary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            return btn;
        }

        public static void StyleDataGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Border;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 32;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = BodyFont;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        public static Panel CreateStatCard(string label, string value, Color accentColor, int width, int height)
        {
            Panel card = new Panel();
            card.Size = new Size(width, height);
            card.BackColor = Card;
            card.BorderStyle = BorderStyle.FixedSingle;

            Panel bar = new Panel();
            bar.Dock = DockStyle.Left;
            bar.Width = 5;
            bar.BackColor = accentColor;

            Label lblValue = new Label();
            lblValue.Name = "lblValue";
            lblValue.Text = value;
            lblValue.Font = StatNumberFont;
            lblValue.ForeColor = TextPrimary;
            lblValue.AutoSize = true;
            lblValue.Location = new Point(18, 12);

            Label lblTitle = new Label();
            lblTitle.Text = label;
            lblTitle.Font = SmallFont;
            lblTitle.ForeColor = TextMuted;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 50);

            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            card.Controls.Add(bar);
            return card;
        }
    }
}
