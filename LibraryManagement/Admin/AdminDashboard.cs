using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Admin
{
    public partial class AdminDashboard : Form
    {
        private TabControl _tabs;
        private Panel _cardUsers;
        private Panel _cardBooks;
        private Panel _cardIssued;
        private Panel _cardOverdue;
        private Panel _cardRequests;

        // Books tab controls
        private DataGridView _dgvBooks;
        private TextBox _txtBookTitle;
        private TextBox _txtBookAuthor;
        private TextBox _txtBookIsbn;
        private TextBox _txtBookCategory;
        private NumericUpDown _numCopies;
        private TextBox _txtShelf;
        private int _selectedBookId;

        // Users tab controls
        private DataGridView _dgvUsers;
        private TextBox _txtUserName;
        private TextBox _txtUserEmail;
        private TextBox _txtUserPass;
        private TextBox _txtUserPhone;
        private ComboBox _cboRole;

        public AdminDashboard()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += AdminDashboard_Load;
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Admin Dashboard - Library Management System");
            this.ClientSize = new Size(1060, 680);
            this.MinimumSize = new Size(940, 600);

            string userText = string.IsNullOrEmpty(UserSession.FullName)
                ? "Administrator"
                : "Signed in as " + UserSession.FullName + " (" + UserSession.Email + ")";
            Panel header = UiTheme.CreateHeader("Admin Dashboard", userText);

            Button btnLogout = UiTheme.CreateButton("Logout", UiTheme.Danger, 100, 34);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(header.Width - 124, 17);
            btnLogout.Click += BtnLogout_Click;
            header.Controls.Add(btnLogout);

            _tabs = new TabControl();
            _tabs.Dock = DockStyle.Fill;
            _tabs.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            _tabs.Padding = new Point(16, 6);

            TabPage tabOverview = new TabPage("Overview");
            tabOverview.BackColor = UiTheme.Surface;
            BuildOverviewTab(tabOverview);

            TabPage tabBooks = new TabPage("Manage Books");
            tabBooks.BackColor = UiTheme.Surface;
            BuildBooksTab(tabBooks);

            TabPage tabUsers = new TabPage("Manage Users");
            tabUsers.BackColor = UiTheme.Surface;
            BuildUsersTab(tabUsers);

            _tabs.TabPages.Add(tabOverview);
            _tabs.TabPages.Add(tabBooks);
            _tabs.TabPages.Add(tabUsers);
            _tabs.SelectedIndexChanged += delegate
            {
                if (_tabs.SelectedIndex == 0) LoadOverview();
                else if (_tabs.SelectedIndex == 1) LoadBooks();
                else if (_tabs.SelectedIndex == 2) LoadUsers();
            };

            this.Controls.Add(_tabs);
            this.Controls.Add(header);
        }

        private void BuildOverviewTab(TabPage tab)
        {
            Label lblHeading = new Label();
            lblHeading.Text = "System Summary";
            lblHeading.Font = UiTheme.SubtitleFont;
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(28, 24);

            _cardUsers = UiTheme.CreateStatCard("Active Users", "0", UiTheme.Accent, 184, 86);
            _cardUsers.Location = new Point(28, 60);

            _cardBooks = UiTheme.CreateStatCard("Total Titles", "0", UiTheme.Success, 184, 86);
            _cardBooks.Location = new Point(228, 60);

            _cardIssued = UiTheme.CreateStatCard("Issued Books", "0", Color.FromArgb(14, 116, 144), 184, 86);
            _cardIssued.Location = new Point(428, 60);

            _cardOverdue = UiTheme.CreateStatCard("Overdue Loans", "0", UiTheme.Danger, 184, 86);
            _cardOverdue.Location = new Point(628, 60);

            _cardRequests = UiTheme.CreateStatCard("Pending Requests", "0", UiTheme.Warning, 184, 86);
            _cardRequests.Location = new Point(828, 60);

            Button btnRefresh = UiTheme.CreateButton("Refresh Summary", UiTheme.Accent, 160, 36);
            btnRefresh.Location = new Point(28, 174);
            btnRefresh.Click += delegate { LoadOverview(); };

            Button btnManageBooks = UiTheme.CreateSecondaryButton("Go to Books", 140, 36);
            btnManageBooks.Location = new Point(202, 174);
            btnManageBooks.Click += delegate { _tabs.SelectedIndex = 1; };

            Button btnManageUsers = UiTheme.CreateSecondaryButton("Go to Users", 140, 36);
            btnManageUsers.Location = new Point(356, 174);
            btnManageUsers.Click += delegate { _tabs.SelectedIndex = 2; };

            tab.Controls.Add(lblHeading);
            tab.Controls.Add(_cardUsers);
            tab.Controls.Add(_cardBooks);
            tab.Controls.Add(_cardIssued);
            tab.Controls.Add(_cardOverdue);
            tab.Controls.Add(_cardRequests);
            tab.Controls.Add(btnRefresh);
            tab.Controls.Add(btnManageBooks);
            tab.Controls.Add(btnManageUsers);
        }

        private void BuildBooksTab(TabPage tab)
        {
            Panel form = new Panel();
            form.BackColor = Color.White;
            form.BorderStyle = BorderStyle.FixedSingle;
            form.Location = new Point(20, 16);
            form.Size = new Size(1008, 142);
            form.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            form.Controls.Add(MakeLbl("Title *", 16, 14));
            _txtBookTitle = MakeTxt(16, 34, 240);
            form.Controls.Add(_txtBookTitle);

            form.Controls.Add(MakeLbl("Author *", 272, 14));
            _txtBookAuthor = MakeTxt(272, 34, 220);
            form.Controls.Add(_txtBookAuthor);

            form.Controls.Add(MakeLbl("ISBN *", 508, 14));
            _txtBookIsbn = MakeTxt(508, 34, 180);
            form.Controls.Add(_txtBookIsbn);

            form.Controls.Add(MakeLbl("Category", 704, 14));
            _txtBookCategory = MakeTxt(704, 34, 150);
            form.Controls.Add(_txtBookCategory);

            form.Controls.Add(MakeLbl("Total Copies", 870, 14));
            _numCopies = new NumericUpDown();
            _numCopies.Minimum = 1;
            _numCopies.Maximum = 500;
            _numCopies.Value = 1;
            _numCopies.Location = new Point(870, 34);
            _numCopies.Size = new Size(116, 25);
            form.Controls.Add(_numCopies);

            form.Controls.Add(MakeLbl("Shelf Location", 16, 74));
            _txtShelf = MakeTxt(16, 94, 160);
            form.Controls.Add(_txtShelf);

            Button btnAdd = UiTheme.CreateButton("Add Book", UiTheme.Success, 118, 34);
            btnAdd.Location = new Point(200, 88);
            btnAdd.Click += BtnAddBook_Click;

            Button btnUpdate = UiTheme.CreateButton("Update Selected", UiTheme.Accent, 140, 34);
            btnUpdate.Location = new Point(330, 88);
            btnUpdate.Click += BtnUpdateBook_Click;

            Button btnDelete = UiTheme.CreateButton("Delete Selected", UiTheme.Danger, 136, 34);
            btnDelete.Location = new Point(482, 88);
            btnDelete.Click += BtnDeleteBook_Click;

            Button btnClear = UiTheme.CreateSecondaryButton("Clear Form", 110, 34);
            btnClear.Location = new Point(630, 88);
            btnClear.Click += delegate { ClearBookForm(); };

            form.Controls.Add(btnAdd);
            form.Controls.Add(btnUpdate);
            form.Controls.Add(btnDelete);
            form.Controls.Add(btnClear);

            _dgvBooks = new DataGridView();
            _dgvBooks.Location = new Point(20, 174);
            _dgvBooks.Size = new Size(1008, 390);
            _dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvBooks);
            _dgvBooks.SelectionChanged += DgvBooks_SelectionChanged;

            tab.Controls.Add(_dgvBooks);
            tab.Controls.Add(form);
        }

        private void BuildUsersTab(TabPage tab)
        {
            Panel form = new Panel();
            form.BackColor = Color.White;
            form.BorderStyle = BorderStyle.FixedSingle;
            form.Location = new Point(20, 16);
            form.Size = new Size(1008, 142);
            form.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            form.Controls.Add(MakeLbl("Full Name *", 16, 14));
            _txtUserName = MakeTxt(16, 34, 210);
            form.Controls.Add(_txtUserName);

            form.Controls.Add(MakeLbl("Email *", 242, 14));
            _txtUserEmail = MakeTxt(242, 34, 230);
            form.Controls.Add(_txtUserEmail);

            form.Controls.Add(MakeLbl("Password *", 488, 14));
            _txtUserPass = MakeTxt(488, 34, 170);
            _txtUserPass.UseSystemPasswordChar = true;
            form.Controls.Add(_txtUserPass);

            form.Controls.Add(MakeLbl("Role", 674, 14));
            _cboRole = new ComboBox();
            _cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboRole.Items.AddRange(new object[] { "Student", "Librarian", "Admin" });
            _cboRole.SelectedIndex = 0;
            _cboRole.Location = new Point(674, 34);
            _cboRole.Size = new Size(140, 25);
            form.Controls.Add(_cboRole);

            form.Controls.Add(MakeLbl("Phone", 830, 14));
            _txtUserPhone = MakeTxt(830, 34, 156);
            form.Controls.Add(_txtUserPhone);

            Button btnAddUser = UiTheme.CreateButton("Add User", UiTheme.Success, 118, 34);
            btnAddUser.Location = new Point(16, 86);
            btnAddUser.Click += BtnAddUser_Click;

            Button btnToggle = UiTheme.CreateButton("Toggle Active/Inactive", UiTheme.Warning, 180, 34);
            btnToggle.Location = new Point(148, 86);
            btnToggle.Click += BtnToggleUser_Click;

            Button btnRefreshUsers = UiTheme.CreateSecondaryButton("Refresh", 104, 34);
            btnRefreshUsers.Location = new Point(342, 86);
            btnRefreshUsers.Click += delegate { LoadUsers(); };

            form.Controls.Add(btnAddUser);
            form.Controls.Add(btnToggle);
            form.Controls.Add(btnRefreshUsers);

            _dgvUsers = new DataGridView();
            _dgvUsers.Location = new Point(20, 174);
            _dgvUsers.Size = new Size(1008, 390);
            _dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvUsers);

            tab.Controls.Add(_dgvUsers);
            tab.Controls.Add(form);
        }

        private Label MakeLbl(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            l.ForeColor = UiTheme.TextPrimary;
            l.AutoSize = true;
            l.Location = new Point(x, y);
            return l;
        }

        private TextBox MakeTxt(int x, int y, int width)
        {
            TextBox t = new TextBox();
            t.Location = new Point(x, y);
            t.Size = new Size(width, 25);
            return t;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadOverview();
            LoadBooks();
            LoadUsers();
        }

        private void LoadOverview()
        {
            try
            {
                SetCard(_cardUsers, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Persons WHERE Status = 1"));
                SetCard(_cardBooks, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Books"));
                SetCard(_cardIssued, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.BookIssues WHERE Status = 'Issued'"));
                SetCard(_cardOverdue, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.BookIssues WHERE Status = 'Issued' AND DueDate < CAST(GETDATE() AS DATE)"));
                SetCard(_cardRequests, DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.IssueRequests WHERE Status = 'Pending'"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load overview: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetCard(Panel card, object val)
        {
            Control[] c = card.Controls.Find("lblValue", false);
            if (c.Length > 0) c[0].Text = val == null ? "0" : val.ToString();
        }

        private void LoadBooks()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT BookId AS [ID], Title, Author, ISBN, Category,
                             TotalCopies AS [Total], AvailableCopies AS [Available],
                             ShelfLocation AS [Shelf]
                      FROM dbo.Books
                      ORDER BY BookId DESC");
                _dgvBooks.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (_dgvBooks.SelectedRows.Count == 0) return;
            DataGridViewRow r = _dgvBooks.SelectedRows[0];
            _selectedBookId = Convert.ToInt32(r.Cells["ID"].Value);
            _txtBookTitle.Text = Convert.ToString(r.Cells["Title"].Value);
            _txtBookAuthor.Text = Convert.ToString(r.Cells["Author"].Value);
            _txtBookIsbn.Text = Convert.ToString(r.Cells["ISBN"].Value);
            _txtBookCategory.Text = Convert.ToString(r.Cells["Category"].Value);
            _txtShelf.Text = Convert.ToString(r.Cells["Shelf"].Value);
            int total = Convert.ToInt32(r.Cells["Total"].Value);
            if (total >= _numCopies.Minimum && total <= _numCopies.Maximum)
            {
                _numCopies.Value = total;
            }
        }

        private void ClearBookForm()
        {
            _selectedBookId = 0;
            _txtBookTitle.Clear();
            _txtBookAuthor.Clear();
            _txtBookIsbn.Clear();
            _txtBookCategory.Clear();
            _txtShelf.Clear();
            _numCopies.Value = 1;
        }

        private void BtnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtBookTitle.Text) ||
                string.IsNullOrWhiteSpace(_txtBookAuthor.Text) ||
                string.IsNullOrWhiteSpace(_txtBookIsbn.Text))
            {
                MessageBox.Show("Title, Author, and ISBN are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int copies = Convert.ToInt32(_numCopies.Value);
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.Books (Title, Author, ISBN, Category, TotalCopies, AvailableCopies, ShelfLocation)
                      VALUES (@Title, @Author, @ISBN, @Category, @Copies, @Copies, @Shelf)",
                    new SqlParameter("@Title", _txtBookTitle.Text.Trim()),
                    new SqlParameter("@Author", _txtBookAuthor.Text.Trim()),
                    new SqlParameter("@ISBN", _txtBookIsbn.Text.Trim()),
                    new SqlParameter("@Category", string.IsNullOrWhiteSpace(_txtBookCategory.Text) ? "General" : _txtBookCategory.Text.Trim()),
                    new SqlParameter("@Copies", copies),
                    new SqlParameter("@Shelf", string.IsNullOrWhiteSpace(_txtShelf.Text) ? (object)DBNull.Value : _txtShelf.Text.Trim()));

                MessageBox.Show("Book added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearBookForm();
                LoadBooks();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateBook_Click(object sender, EventArgs e)
        {
            if (_selectedBookId <= 0)
            {
                MessageBox.Show("Select a book row to update.", "Select Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int newTotal = Convert.ToInt32(_numCopies.Value);
                object issuedObj = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.BookIssues WHERE BookId = @BookId AND Status = 'Issued'",
                    new SqlParameter("@BookId", _selectedBookId));
                int currentlyIssued = Convert.ToInt32(issuedObj);
                if (newTotal < currentlyIssued)
                {
                    MessageBox.Show("Total copies cannot be less than currently issued copies (" + currentlyIssued + ").", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int newAvailable = newTotal - currentlyIssued;
                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE dbo.Books
                      SET Title = @Title, Author = @Author, ISBN = @ISBN,
                          Category = @Category, TotalCopies = @Total, AvailableCopies = @Avail,
                          ShelfLocation = @Shelf
                      WHERE BookId = @BookId",
                    new SqlParameter("@Title", _txtBookTitle.Text.Trim()),
                    new SqlParameter("@Author", _txtBookAuthor.Text.Trim()),
                    new SqlParameter("@ISBN", _txtBookIsbn.Text.Trim()),
                    new SqlParameter("@Category", string.IsNullOrWhiteSpace(_txtBookCategory.Text) ? "General" : _txtBookCategory.Text.Trim()),
                    new SqlParameter("@Total", newTotal),
                    new SqlParameter("@Avail", newAvailable),
                    new SqlParameter("@Shelf", string.IsNullOrWhiteSpace(_txtShelf.Text) ? (object)DBNull.Value : _txtShelf.Text.Trim()),
                    new SqlParameter("@BookId", _selectedBookId));

                MessageBox.Show("Book updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteBook_Click(object sender, EventArgs e)
        {
            if (_selectedBookId <= 0)
            {
                MessageBox.Show("Select a book row to delete.", "Select Book", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete the selected book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                object issuedCount = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.BookIssues WHERE BookId = @BookId",
                    new SqlParameter("@BookId", _selectedBookId));
                if (Convert.ToInt32(issuedCount) > 0)
                {
                    MessageBox.Show("Cannot delete a book that has issue history.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.IssueRequests WHERE BookId = @BookId", new SqlParameter("@BookId", _selectedBookId));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Reservations WHERE BookId = @BookId", new SqlParameter("@BookId", _selectedBookId));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM dbo.Books WHERE BookId = @BookId", new SqlParameter("@BookId", _selectedBookId));

                ClearBookForm();
                LoadBooks();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT PersonId AS [ID], FullName AS [Name], Email, Role, Phone,
                             CASE WHEN Status = 1 THEN 'Active' ELSE 'Inactive' END AS [Status],
                             CreatedAt AS [Created]
                      FROM dbo.Persons
                      ORDER BY PersonId DESC");
                _dgvUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load users: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtUserName.Text) ||
                string.IsNullOrWhiteSpace(_txtUserEmail.Text) ||
                string.IsNullOrWhiteSpace(_txtUserPass.Text))
            {
                MessageBox.Show("Name, Email, and Password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.Persons (FullName, Email, PasswordHash, Role, Phone, Status)
                      VALUES (@Name, @Email, @Hash, @Role, @Phone, 1)",
                    new SqlParameter("@Name", _txtUserName.Text.Trim()),
                    new SqlParameter("@Email", _txtUserEmail.Text.Trim()),
                    new SqlParameter("@Hash", DatabaseHelper.HashPassword(_txtUserPass.Text)),
                    new SqlParameter("@Role", _cboRole.SelectedItem.ToString()),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(_txtUserPhone.Text) ? (object)DBNull.Value : _txtUserPhone.Text.Trim()));

                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _txtUserName.Clear();
                _txtUserEmail.Clear();
                _txtUserPass.Clear();
                _txtUserPhone.Clear();
                LoadUsers();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add user: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnToggleUser_Click(object sender, EventArgs e)
        {
            if (_dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a user first.", "Select User", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int userId = Convert.ToInt32(_dgvUsers.SelectedRows[0].Cells["ID"].Value);
            if (userId == UserSession.PersonId)
            {
                MessageBox.Show("You cannot deactivate your own active admin account.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE dbo.Persons SET Status = CASE WHEN Status = 1 THEN 0 ELSE 1 END WHERE PersonId = @Id",
                    new SqlParameter("@Id", userId));
                LoadUsers();
                LoadOverview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update user status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
