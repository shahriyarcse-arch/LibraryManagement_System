using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class IssueBook : Form
    {
        private ComboBox _cboBooks;
        private ComboBox _cboStudents;
        private DateTimePicker _dtpIssueDate;
        private DateTimePicker _dtpDueDate;
        private DataGridView _dgvRecent;
        private Button _btnIssue;
        private Button _btnBack;

        public IssueBook()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += IssueBook_Load;
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Issue Book - Library Management System");
            this.ClientSize = new Size(920, 560);
            this.MinimumSize = new Size(820, 500);

            Panel header = UiTheme.CreateHeader("Issue Book", "Assign an available book copy to a student");

            Panel card = new Panel();
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Location = new Point(24, 88);
            card.Size = new Size(872, 164);
            card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Label lblBook = MakeLabel("Select Book", 24, 20);
            _cboBooks = new ComboBox();
            _cboBooks.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboBooks.Location = new Point(24, 42);
            _cboBooks.Size = new Size(400, 26);

            Label lblStudent = MakeLabel("Select Student", 448, 20);
            _cboStudents = new ComboBox();
            _cboStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboStudents.Location = new Point(448, 42);
            _cboStudents.Size = new Size(400, 26);

            Label lblIssueDate = MakeLabel("Issue Date", 24, 84);
            _dtpIssueDate = new DateTimePicker();
            _dtpIssueDate.Format = DateTimePickerFormat.Short;
            _dtpIssueDate.Location = new Point(24, 106);
            _dtpIssueDate.Size = new Size(200, 26);

            Label lblDueDate = MakeLabel("Due Date", 248, 84);
            _dtpDueDate = new DateTimePicker();
            _dtpDueDate.Format = DateTimePickerFormat.Short;
            _dtpDueDate.Location = new Point(248, 106);
            _dtpDueDate.Size = new Size(200, 26);

            _btnIssue = UiTheme.CreateButton("Issue Book", UiTheme.Success, 160, 36);
            _btnIssue.Location = new Point(564, 100);
            _btnIssue.Click += BtnIssue_Click;

            _btnBack = UiTheme.CreateSecondaryButton("Back", 110, 36);
            _btnBack.Location = new Point(738, 100);
            _btnBack.Click += delegate { this.Close(); };

            card.Controls.Add(lblBook);
            card.Controls.Add(_cboBooks);
            card.Controls.Add(lblStudent);
            card.Controls.Add(_cboStudents);
            card.Controls.Add(lblIssueDate);
            card.Controls.Add(_dtpIssueDate);
            card.Controls.Add(lblDueDate);
            card.Controls.Add(_dtpDueDate);
            card.Controls.Add(_btnIssue);
            card.Controls.Add(_btnBack);

            Label lblRecent = new Label();
            lblRecent.Text = "Recently Issued Books";
            lblRecent.Font = UiTheme.SubtitleFont;
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(24, 272);

            _dgvRecent = new DataGridView();
            _dgvRecent.Location = new Point(24, 302);
            _dgvRecent.Size = new Size(872, 232);
            _dgvRecent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvRecent);

            this.Controls.Add(_dgvRecent);
            this.Controls.Add(lblRecent);
            this.Controls.Add(card);
            this.Controls.Add(header);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.ForeColor = UiTheme.TextPrimary;
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            return lbl;
        }

        private void IssueBook_Load(object sender, EventArgs e)
        {
            _dtpIssueDate.Value = DateTime.Today;
            _dtpDueDate.Value = DateTime.Today.AddDays(DatabaseHelper.DefaultLoanDays);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DataTable books = DatabaseHelper.ExecuteQuery(
                    @"SELECT BookId, Title + ' (' + CAST(AvailableCopies AS VARCHAR(10)) + ' avail)' AS DisplayTitle
                      FROM dbo.Books
                      WHERE AvailableCopies > 0
                      ORDER BY Title");
                _cboBooks.DataSource = books;
                _cboBooks.DisplayMember = "DisplayTitle";
                _cboBooks.ValueMember = "BookId";

                DataTable students = DatabaseHelper.ExecuteQuery(
                    @"SELECT PersonId, FullName + ' - ' + Email AS DisplayName
                      FROM dbo.Persons
                      WHERE Role = 'Student' AND Status = 1
                      ORDER BY FullName");
                _cboStudents.DataSource = students;
                _cboStudents.DisplayMember = "DisplayName";
                _cboStudents.ValueMember = "PersonId";

                DataTable recent = DatabaseHelper.ExecuteQuery(
                    @"SELECT TOP 15 bi.IssueId AS [ID], b.Title, p.FullName AS [Student],
                             bi.IssueDate AS [Issued], bi.DueDate AS [Due], bi.Status
                      FROM dbo.BookIssues bi
                      INNER JOIN dbo.Books b ON bi.BookId = b.BookId
                      INNER JOIN dbo.Persons p ON bi.PersonId = p.PersonId
                      ORDER BY bi.IssueId DESC");
                _dgvRecent.DataSource = recent;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load issue data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIssue_Click(object sender, EventArgs e)
        {
            if (_cboBooks.SelectedValue == null)
            {
                MessageBox.Show("No available books to issue.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_cboStudents.SelectedValue == null)
            {
                MessageBox.Show("Please select a student.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_dtpDueDate.Value.Date < _dtpIssueDate.Value.Date)
            {
                MessageBox.Show("Due date cannot be earlier than issue date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = Convert.ToInt32(_cboBooks.SelectedValue);
            int studentId = Convert.ToInt32(_cboStudents.SelectedValue);

            try
            {
                using (SqlConnection con = DatabaseHelper.CreateConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        using (SqlCommand decCmd = new SqlCommand(
                            @"UPDATE dbo.Books
                              SET AvailableCopies = AvailableCopies - 1
                              WHERE BookId = @BookId AND AvailableCopies > 0", con, tx))
                        {
                            decCmd.Parameters.AddWithValue("@BookId", bookId);
                            int updated = decCmd.ExecuteNonQuery();
                            if (updated == 0)
                            {
                                tx.Rollback();
                                MessageBox.Show("This book is no longer available.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                LoadData();
                                return;
                            }
                        }

                        using (SqlCommand insCmd = new SqlCommand(
                            @"INSERT INTO dbo.BookIssues (BookId, PersonId, IssuedBy, IssueDate, DueDate, Status, FineAmount)
                              VALUES (@BookId, @PersonId, @IssuedBy, @IssueDate, @DueDate, 'Issued', 0)", con, tx))
                        {
                            insCmd.Parameters.AddWithValue("@BookId", bookId);
                            insCmd.Parameters.AddWithValue("@PersonId", studentId);
                            insCmd.Parameters.AddWithValue("@IssuedBy", UserSession.PersonId > 0 ? (object)UserSession.PersonId : DBNull.Value);
                            insCmd.Parameters.AddWithValue("@IssueDate", _dtpIssueDate.Value.Date);
                            insCmd.Parameters.AddWithValue("@DueDate", _dtpDueDate.Value.Date);
                            insCmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                MessageBox.Show("Book issued successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not issue book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
