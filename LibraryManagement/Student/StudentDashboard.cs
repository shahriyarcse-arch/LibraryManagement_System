using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Student
{
    public partial class StudentDashboard : Form
    {
        private TabControl _tabs;
        private TextBox _txtSearch;
        private ComboBox _cboCategory;
        private DataGridView _dgvCatalog;
        private DataGridView _dgvMyBooks;
        private DataGridView _dgvRequests;
        private DataGridView _dgvReservations;
        private Label _lblSummary;
        private Label _lblCatalogInfo;

        public StudentDashboard()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += delegate
            {
                LoadCategories();
                LoadAll();
            };
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Library - Student Portal");
            this.ClientSize = new Size(960, 620);
            this.MinimumSize = new Size(840, 520);

            string userText = string.IsNullOrEmpty(UserSession.FullName)
                ? "Student Portal"
                : UserSession.FullName + " (" + UserSession.Email + ")";
            Panel header = UiTheme.CreateHeader("Student Library", userText);

            Button btnLogout = UiTheme.CreateButton("Sign Out", UiTheme.Danger, 96, 32);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(header.Width - 120, 18);
            btnLogout.Click += BtnLogout_Click;
            header.Controls.Add(btnLogout);

            Panel summaryBar = new Panel();
            summaryBar.Dock = DockStyle.Top;
            summaryBar.Height = 36;
            summaryBar.BackColor = Color.White;
            summaryBar.BorderStyle = BorderStyle.FixedSingle;

            _lblSummary = new Label();
            _lblSummary.AutoSize = true;
            _lblSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            _lblSummary.ForeColor = UiTheme.TextPrimary;
            _lblSummary.Location = new Point(20, 8);
            _lblSummary.Text = "Loading your library summary...";
            summaryBar.Controls.Add(_lblSummary);

            _tabs = new TabControl();
            _tabs.Dock = DockStyle.Fill;
            _tabs.Padding = new Point(16, 6);

            TabPage tabCatalog = new TabPage("Find Books");
            tabCatalog.BackColor = UiTheme.Surface;
            BuildCatalogTab(tabCatalog);

            TabPage tabMyBooks = new TabPage("My Borrowed Books");
            tabMyBooks.BackColor = UiTheme.Surface;
            BuildMyBooksTab(tabMyBooks);

            TabPage tabActivity = new TabPage("My Requests & Reservations");
            tabActivity.BackColor = UiTheme.Surface;
            BuildActivityTab(tabActivity);

            _tabs.TabPages.Add(tabCatalog);
            _tabs.TabPages.Add(tabMyBooks);
            _tabs.TabPages.Add(tabActivity);
            _tabs.SelectedIndexChanged += delegate { LoadAll(); };

            this.Controls.Add(_tabs);
            this.Controls.Add(summaryBar);
            this.Controls.Add(header);
        }

        private void BuildCatalogTab(TabPage tab)
        {
            _txtSearch = new TextBox();
            _txtSearch.Font = new Font("Segoe UI", 10F);
            _txtSearch.Location = new Point(20, 18);
            _txtSearch.Size = new Size(270, 26);
            _txtSearch.TextChanged += delegate { LoadCatalog(); };

            Label lblSearchHint = new Label();
            lblSearchHint.Text = "Search title, author, or ISBN";
            lblSearchHint.Font = UiTheme.SmallFont;
            lblSearchHint.ForeColor = UiTheme.TextMuted;
            lblSearchHint.AutoSize = true;
            lblSearchHint.Location = new Point(20, 46);

            _cboCategory = new ComboBox();
            _cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboCategory.Location = new Point(304, 19);
            _cboCategory.Size = new Size(165, 26);
            _cboCategory.SelectedIndexChanged += delegate { LoadCatalog(); };

            Button btnRequest = UiTheme.CreateButton("Request Issue", UiTheme.Accent, 128, 32);
            btnRequest.Location = new Point(484, 16);
            btnRequest.Click += BtnRequestBook_Click;

            Button btnReserve = UiTheme.CreateSecondaryButton("Reserve", 96, 32);
            btnReserve.Location = new Point(622, 16);
            btnReserve.Click += BtnReserveBook_Click;

            Button btnRefresh = UiTheme.CreateSecondaryButton("Refresh", 86, 32);
            btnRefresh.Location = new Point(728, 16);
            btnRefresh.Click += delegate
            {
                LoadCategories();
                LoadCatalog();
            };

            _lblCatalogInfo = new Label();
            _lblCatalogInfo.AutoSize = true;
            _lblCatalogInfo.Font = UiTheme.SmallFont;
            _lblCatalogInfo.ForeColor = UiTheme.TextMuted;
            _lblCatalogInfo.Location = new Point(304, 46);

            _dgvCatalog = new DataGridView();
            _dgvCatalog.Location = new Point(20, 72);
            _dgvCatalog.Size = new Size(910, 412);
            _dgvCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvCatalog);

            tab.Controls.Add(_dgvCatalog);
            tab.Controls.Add(_lblCatalogInfo);
            tab.Controls.Add(lblSearchHint);
            tab.Controls.Add(btnRefresh);
            tab.Controls.Add(btnReserve);
            tab.Controls.Add(btnRequest);
            tab.Controls.Add(_cboCategory);
            tab.Controls.Add(_txtSearch);
        }

        private void BuildMyBooksTab(TabPage tab)
        {
            Button btnRefresh = UiTheme.CreateSecondaryButton("Refresh", 96, 32);
            btnRefresh.Location = new Point(20, 16);
            btnRefresh.Click += delegate { LoadMyBooks(); };

            _dgvMyBooks = new DataGridView();
            _dgvMyBooks.Location = new Point(20, 58);
            _dgvMyBooks.Size = new Size(910, 426);
            _dgvMyBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvMyBooks);

            tab.Controls.Add(_dgvMyBooks);
            tab.Controls.Add(btnRefresh);
        }

        private void BuildActivityTab(TabPage tab)
        {
            Label lblReq = new Label();
            lblReq.Text = "Issue Requests";
            lblReq.Font = UiTheme.SubtitleFont;
            lblReq.AutoSize = true;
            lblReq.Location = new Point(20, 16);

            _dgvRequests = new DataGridView();
            _dgvRequests.Location = new Point(20, 44);
            _dgvRequests.Size = new Size(910, 190);
            _dgvRequests.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvRequests);

            Label lblRes = new Label();
            lblRes.Text = "Reservations";
            lblRes.Font = UiTheme.SubtitleFont;
            lblRes.AutoSize = true;
            lblRes.Location = new Point(20, 250);

            Button btnCancelRes = UiTheme.CreateButton("Cancel Reservation", UiTheme.Danger, 156, 30);
            btnCancelRes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelRes.Location = new Point(774, 244);
            btnCancelRes.Click += BtnCancelReservation_Click;

            _dgvReservations = new DataGridView();
            _dgvReservations.Location = new Point(20, 282);
            _dgvReservations.Size = new Size(910, 202);
            _dgvReservations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvReservations);

            tab.Controls.Add(_dgvReservations);
            tab.Controls.Add(btnCancelRes);
            tab.Controls.Add(lblRes);
            tab.Controls.Add(_dgvRequests);
            tab.Controls.Add(lblReq);
        }

        private void LoadCategories()
        {
            try
            {
                string previous = _cboCategory.SelectedItem != null ? _cboCategory.SelectedItem.ToString() : "All Categories";
                DataTable cats = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Category FROM dbo.Books ORDER BY Category");
                _cboCategory.Items.Clear();
                _cboCategory.Items.Add("All Categories");
                foreach (DataRow row in cats.Rows)
                {
                    _cboCategory.Items.Add(row["Category"].ToString());
                }

                int idx = _cboCategory.Items.IndexOf(previous);
                _cboCategory.SelectedIndex = idx >= 0 ? idx : 0;
            }
            catch
            {
                if (_cboCategory.Items.Count == 0)
                {
                    _cboCategory.Items.Add("All Categories");
                    _cboCategory.SelectedIndex = 0;
                }
            }
        }

        private void LoadAll()
        {
            LoadSummary();
            LoadCatalog();
            LoadMyBooks();
            LoadActivity();
        }

        private void LoadSummary()
        {
            try
            {
                int borrowed = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.BookIssues WHERE PersonId = @PersonId AND Status = 'Issued'",
                    new SqlParameter("@PersonId", UserSession.PersonId)));
                int overdue = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.BookIssues WHERE PersonId = @PersonId AND Status = 'Issued' AND DueDate < CAST(GETDATE() AS DATE)",
                    new SqlParameter("@PersonId", UserSession.PersonId)));
                int pending = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.IssueRequests WHERE PersonId = @PersonId AND Status = 'Pending'",
                    new SqlParameter("@PersonId", UserSession.PersonId)));
                int reserved = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Reservations WHERE PersonId = @PersonId AND Status = 'Active'",
                    new SqlParameter("@PersonId", UserSession.PersonId)));

                _lblSummary.Text = string.Format(
                    "Borrowed: {0}    |    Overdue: {1}    |    Pending Requests: {2}    |    Active Reservations: {3}",
                    borrowed, overdue, pending, reserved);
            }
            catch
            {
                _lblSummary.Text = "Unable to load summary.";
            }
        }

        private void LoadCatalog()
        {
            try
            {
                string search = _txtSearch.Text.Trim();
                string category = _cboCategory.SelectedItem == null ? "All Categories" : _cboCategory.SelectedItem.ToString();

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT BookId AS [ID], Title, Author, ISBN, Category,
                             AvailableCopies AS [Available], TotalCopies AS [Total], ShelfLocation AS [Shelf]
                      FROM dbo.Books
                      WHERE (@Search = '' OR Title LIKE @Like OR Author LIKE @Like OR ISBN LIKE @Like)
                        AND (@Category = 'All Categories' OR Category = @Category)
                      ORDER BY Title",
                    new SqlParameter("@Search", search),
                    new SqlParameter("@Like", "%" + search + "%"),
                    new SqlParameter("@Category", category));

                _dgvCatalog.DataSource = dt;
                _lblCatalogInfo.Text = dt.Rows.Count + " book(s) shown";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load catalog: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMyBooks()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT bi.IssueId AS [ID], b.Title, b.Author,
                             bi.IssueDate AS [Issued], bi.DueDate AS [Due],
                             bi.ReturnDate AS [Returned], bi.Status, bi.FineAmount AS [Fine]
                      FROM dbo.BookIssues bi
                      INNER JOIN dbo.Books b ON bi.BookId = b.BookId
                      WHERE bi.PersonId = @PersonId
                      ORDER BY bi.IssueId DESC",
                    new SqlParameter("@PersonId", UserSession.PersonId));
                _dgvMyBooks.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load your books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActivity()
        {
            try
            {
                DataTable req = DatabaseHelper.ExecuteQuery(
                    @"SELECT r.RequestId AS [ID], b.Title, r.RequestDate AS [Requested], r.Status
                      FROM dbo.IssueRequests r
                      INNER JOIN dbo.Books b ON r.BookId = b.BookId
                      WHERE r.PersonId = @PersonId
                      ORDER BY r.RequestId DESC",
                    new SqlParameter("@PersonId", UserSession.PersonId));
                _dgvRequests.DataSource = req;

                DataTable res = DatabaseHelper.ExecuteQuery(
                    @"SELECT r.ReservationId AS [ID], b.Title, r.ReserveDate AS [Reserved], r.Status
                      FROM dbo.Reservations r
                      INNER JOIN dbo.Books b ON r.BookId = b.BookId
                      WHERE r.PersonId = @PersonId
                      ORDER BY r.ReservationId DESC",
                    new SqlParameter("@PersonId", UserSession.PersonId));
                _dgvReservations.DataSource = res;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load activity: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRequestBook_Click(object sender, EventArgs e)
        {
            if (_dgvCatalog.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book first.", "Select Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookId = Convert.ToInt32(_dgvCatalog.SelectedRows[0].Cells["ID"].Value);
            string title = _dgvCatalog.SelectedRows[0].Cells["Title"].Value.ToString();

            try
            {
                object alreadyBorrowed = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.BookIssues WHERE BookId = @BookId AND PersonId = @PersonId AND Status = 'Issued'",
                    new SqlParameter("@BookId", bookId),
                    new SqlParameter("@PersonId", UserSession.PersonId));
                if (Convert.ToInt32(alreadyBorrowed) > 0)
                {
                    MessageBox.Show("You currently have \"" + title + "\" borrowed.", "Already Borrowed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                object existing = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.IssueRequests WHERE BookId = @BookId AND PersonId = @PersonId AND Status = 'Pending'",
                    new SqlParameter("@BookId", bookId),
                    new SqlParameter("@PersonId", UserSession.PersonId));
                if (Convert.ToInt32(existing) > 0)
                {
                    MessageBox.Show("You already have a pending request for \"" + title + "\".", "Already Requested", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.IssueRequests (BookId, PersonId, Status, Notes)
                      VALUES (@BookId, @PersonId, 'Pending', 'Student request')",
                    new SqlParameter("@BookId", bookId),
                    new SqlParameter("@PersonId", UserSession.PersonId));

                MessageBox.Show("Issue request sent for \"" + title + "\".", "Requested", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit request: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReserveBook_Click(object sender, EventArgs e)
        {
            if (_dgvCatalog.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book first.", "Select Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int bookId = Convert.ToInt32(_dgvCatalog.SelectedRows[0].Cells["ID"].Value);
            string title = _dgvCatalog.SelectedRows[0].Cells["Title"].Value.ToString();

            try
            {
                object existing = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Reservations WHERE BookId = @BookId AND PersonId = @PersonId AND Status = 'Active'",
                    new SqlParameter("@BookId", bookId),
                    new SqlParameter("@PersonId", UserSession.PersonId));
                if (Convert.ToInt32(existing) > 0)
                {
                    MessageBox.Show("You already have an active reservation for \"" + title + "\".", "Already Reserved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.Reservations (BookId, PersonId, Status)
                      VALUES (@BookId, @PersonId, 'Active')",
                    new SqlParameter("@BookId", bookId),
                    new SqlParameter("@PersonId", UserSession.PersonId));

                MessageBox.Show("Book reserved: \"" + title + "\".", "Reserved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reserve book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelReservation_Click(object sender, EventArgs e)
        {
            if (_dgvReservations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a reservation first.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = _dgvReservations.SelectedRows[0];
            if (row.Cells["Status"].Value.ToString() != "Active")
            {
                MessageBox.Show("Only active reservations can be cancelled.", "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE dbo.Reservations SET Status = 'Cancelled' WHERE ReservationId = @Id AND PersonId = @PersonId",
                    new SqlParameter("@Id", id),
                    new SqlParameter("@PersonId", UserSession.PersonId));
                LoadAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to cancel reservation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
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
    }
}
