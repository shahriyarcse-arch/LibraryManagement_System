using LibraryManagement.Common;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class LibrarianDashboard : Form
    {
        private Panel _cardTotalBooks;
        private Panel _cardIssued;
        private Panel _cardOverdue;
        private Panel _cardRequests;
        private Panel _cardReservations;

        public LibrarianDashboard()
        {
            InitializeComponent();
            BuildModernLayout();
        }

        private void BuildModernLayout()
        {
            this.Controls.Clear();
            UiTheme.StyleForm(this, "Librarian Dashboard - Library Management System");
            this.ClientSize = new Size(980, 620);
            this.MinimumSize = new Size(900, 580);

            string userText = string.IsNullOrEmpty(UserSession.FullName)
                ? "Welcome, Librarian"
                : "Signed in as " + UserSession.FullName + " (" + UserSession.Email + ")";
            Panel header = UiTheme.CreateHeader("Librarian Dashboard", userText);

            Button btnTopLogout = UiTheme.CreateButton("Logout", UiTheme.Danger, 100, 34);
            btnTopLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTopLogout.Location = new Point(header.Width - 124, 17);
            btnTopLogout.Click += btnLogout_Click;
            header.Controls.Add(btnTopLogout);

            Label lblStats = new Label();
            lblStats.Text = "Overview";
            lblStats.Font = UiTheme.SubtitleFont;
            lblStats.ForeColor = UiTheme.TextPrimary;
            lblStats.AutoSize = true;
            lblStats.Location = new Point(32, 92);

            _cardTotalBooks = UiTheme.CreateStatCard("Total Titles", "0", UiTheme.Accent, 172, 82);
            _cardTotalBooks.Location = new Point(32, 122);

            _cardIssued = UiTheme.CreateStatCard("Issued Books", "0", UiTheme.Success, 172, 82);
            _cardIssued.Location = new Point(218, 122);

            _cardOverdue = UiTheme.CreateStatCard("Overdue", "0", UiTheme.Danger, 172, 82);
            _cardOverdue.Location = new Point(404, 122);

            _cardRequests = UiTheme.CreateStatCard("Pending Requests", "0", UiTheme.Warning, 172, 82);
            _cardRequests.Location = new Point(590, 122);

            _cardReservations = UiTheme.CreateStatCard("Reservations", "0", Color.FromArgb(124, 58, 237), 172, 82);
            _cardReservations.Location = new Point(776, 122);

            Label lblActions = new Label();
            lblActions.Text = "Library Operations";
            lblActions.Font = UiTheme.SubtitleFont;
            lblActions.ForeColor = UiTheme.TextPrimary;
            lblActions.AutoSize = true;
            lblActions.Location = new Point(32, 234);

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Location = new Point(32, 268);
            grid.Size = new Size(916, 280);
            grid.ColumnCount = 3;
            grid.RowCount = 3;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));

            AddTile(grid, "View Books", "Browse, search & inspect catalog", UiTheme.Accent, btnViewBooks_Click, 0, 0);
            AddTile(grid, "Issue Book", "Assign an available copy to a student", UiTheme.Success, btnIssueBook_Click, 1, 0);
            AddTile(grid, "Return Book", "Process returns & calculate late fines", Color.FromArgb(14, 116, 144), btnReturnBook_Click, 2, 0);
            AddTile(grid, "Issue Requests", "Approve or reject student requests", UiTheme.Warning, btnIssueRequests_Click, 0, 1);
            AddTile(grid, "Issued Books", "Full loan history & active issues", UiTheme.Primary, btnIssuedBooks_Click, 1, 1);
            AddTile(grid, "Overdue Books", "Track late loans & outstanding fines", UiTheme.Danger, btnOverdueBooks_Click, 2, 1);
            AddTile(grid, "Reservations", "Manage active student reservations", Color.FromArgb(124, 58, 237), btnReservations_Click, 0, 2);
            AddTile(grid, "Refresh Stats", "Reload live database counters", Color.FromArgb(71, 85, 105), delegate { LoadStats(); }, 1, 2);
            AddTile(grid, "Sign Out", "Return to the login screen", Color.FromArgb(153, 27, 27), btnLogout_Click, 2, 2);

            this.Controls.Add(grid);
            this.Controls.Add(lblActions);
            this.Controls.Add(_cardReservations);
            this.Controls.Add(_cardRequests);
            this.Controls.Add(_cardOverdue);
            this.Controls.Add(_cardIssued);
            this.Controls.Add(_cardTotalBooks);
            this.Controls.Add(lblStats);
            this.Controls.Add(header);
        }

        private void AddTile(TableLayoutPanel grid, string title, string desc, Color accent, EventHandler onClick, int col, int row)
        {
            Panel tile = new Panel();
            tile.Dock = DockStyle.Fill;
            tile.Margin = new Padding(6);
            tile.BackColor = Color.White;
            tile.BorderStyle = BorderStyle.FixedSingle;
            tile.Cursor = Cursors.Hand;

            Panel topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 4;
            topBar.BackColor = accent;

            Label lblT = new Label();
            lblT.Text = title;
            lblT.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblT.ForeColor = UiTheme.TextPrimary;
            lblT.AutoSize = true;
            lblT.Location = new Point(16, 18);
            lblT.Cursor = Cursors.Hand;

            Label lblD = new Label();
            lblD.Text = desc;
            lblD.Font = UiTheme.SmallFont;
            lblD.ForeColor = UiTheme.TextMuted;
            lblD.AutoSize = false;
            lblD.Size = new Size(256, 34);
            lblD.Location = new Point(16, 44);
            lblD.Cursor = Cursors.Hand;

            tile.Click += onClick;
            lblT.Click += onClick;
            lblD.Click += onClick;
            topBar.Click += onClick;

            tile.Controls.Add(lblD);
            tile.Controls.Add(lblT);
            tile.Controls.Add(topBar);
            grid.Controls.Add(tile, col, row);
        }

        private void LibrarianDashboard_Load(object sender, EventArgs e)
        {
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                SetCardValue(_cardTotalBooks, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Books"));
                SetCardValue(_cardIssued, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.BookIssues WHERE Status = 'Issued'"));
                SetCardValue(_cardOverdue, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.BookIssues WHERE Status = 'Issued' AND DueDate < CAST(GETDATE() AS DATE)"));
                SetCardValue(_cardRequests, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.IssueRequests WHERE Status = 'Pending'"));
                SetCardValue(_cardReservations, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Reservations WHERE Status = 'Active'"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load dashboard metrics: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetCardValue(Panel card, object value)
        {
            Control[] matches = card.Controls.Find("lblValue", false);
            if (matches.Length > 0)
            {
                matches[0].Text = value == null ? "0" : value.ToString();
            }
        }

        private void OpenChildForm(Form childForm)
        {
            this.Hide();
            try
            {
                childForm.ShowDialog(this);
            }
            finally
            {
                this.Show();
                LoadStats();
            }
        }

        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ViewBook());
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            OpenChildForm(new IssueBook());
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ReturnBook());
        }

        private void btnIssueRequests_Click(object sender, EventArgs e)
        {
            OpenChildForm(new IssueRequest());
        }

        private void btnIssuedBooks_Click(object sender, EventArgs e)
        {
            OpenChildForm(new IssuedBooks());
        }

        private void btnOverdueBooks_Click(object sender, EventArgs e)
        {
            OpenChildForm(new OverdueBooks());
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Reservation());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login loginForm = this.Tag as Login;
            if (loginForm != null)
            {
                loginForm.ReturnToLogin();
            }
            else
            {
                new Login().Show();
            }
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e) { }
    }
}
