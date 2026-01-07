using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class ReturnBook : Form
    {
        private TextBox _txtSearch;
        private DataGridView _dgvIssued;
        private Button _btnReturn;
        private Button _btnRefresh;
        private Button _btnBack;
        private Label _lblHint;

        public ReturnBook()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += delegate { LoadIssued(string.Empty); };
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Return Book - Library Management System");
            this.ClientSize = new Size(960, 560);
            this.MinimumSize = new Size(840, 480);

            Panel header = UiTheme.CreateHeader("Return Book", "Select an active loan to mark returned and calculate overdue fine (" + DatabaseHelper.FinePerDay.ToString("0.00") + "/day)");

            Label lblSearch = new Label();
            lblSearch.Text = "Search:";
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(24, 90);

            _txtSearch = new TextBox();
            _txtSearch.Location = new Point(88, 86);
            _txtSearch.Size = new Size(300, 26);
            _txtSearch.TextChanged += delegate { LoadIssued(_txtSearch.Text.Trim()); };

            _btnReturn = UiTheme.CreateButton("Mark Returned", UiTheme.Success, 140, 32);
            _btnReturn.Location = new Point(404, 83);
            _btnReturn.Click += BtnReturn_Click;

            _btnRefresh = UiTheme.CreateSecondaryButton("Refresh", 92, 32);
            _btnRefresh.Location = new Point(556, 83);
            _btnRefresh.Click += delegate { LoadIssued(_txtSearch.Text.Trim()); };

            _btnBack = UiTheme.CreateSecondaryButton("Back", 92, 32);
            _btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnBack.Location = new Point(844, 83);
            _btnBack.Click += delegate { this.Close(); };

            _dgvIssued = new DataGridView();
            _dgvIssued.Location = new Point(24, 128);
            _dgvIssued.Size = new Size(912, 376);
            _dgvIssued.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgvIssued);

            _lblHint = new Label();
            _lblHint.AutoSize = true;
            _lblHint.Font = UiTheme.SmallFont;
            _lblHint.ForeColor = UiTheme.TextMuted;
            _lblHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _lblHint.Location = new Point(24, 518);
            _lblHint.Text = "Select a row above and click Mark Returned.";

            this.Controls.Add(_lblHint);
            this.Controls.Add(_dgvIssued);
            this.Controls.Add(_btnBack);
            this.Controls.Add(_btnRefresh);
            this.Controls.Add(_btnReturn);
            this.Controls.Add(_txtSearch);
            this.Controls.Add(lblSearch);
            this.Controls.Add(header);
        }

        private void LoadIssued(string search)
        {
            try
            {
                string query = @"SELECT bi.IssueId AS [IssueID], bi.BookId, b.Title, p.FullName AS [Student],
                                        p.Email, bi.IssueDate AS [Issued], bi.DueDate AS [Due],
                                        CASE WHEN DATEDIFF(DAY, bi.DueDate, CAST(GETDATE() AS DATE)) > 0
                                             THEN DATEDIFF(DAY, bi.DueDate, CAST(GETDATE() AS DATE))
                                             ELSE 0 END AS [DaysOverdue],
                                        CASE WHEN DATEDIFF(DAY, bi.DueDate, CAST(GETDATE() AS DATE)) > 0
                                             THEN DATEDIFF(DAY, bi.DueDate, CAST(GETDATE() AS DATE)) * @FineRate
                                             ELSE 0 END AS [EstimatedFine]
                                 FROM dbo.BookIssues bi
                                 INNER JOIN dbo.Books b ON bi.BookId = b.BookId
                                 INNER JOIN dbo.Persons p ON bi.PersonId = p.PersonId
                                 WHERE bi.Status = 'Issued'
                                   AND (@Search = '' OR b.Title LIKE @Like OR p.FullName LIKE @Like OR p.Email LIKE @Like)
                                 ORDER BY bi.DueDate ASC";

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    query,
                    new SqlParameter("@FineRate", DatabaseHelper.FinePerDay),
                    new SqlParameter("@Search", search ?? string.Empty),
                    new SqlParameter("@Like", "%" + (search ?? string.Empty) + "%"));

                _dgvIssued.DataSource = dt;
                if (_dgvIssued.Columns.Contains("BookId"))
                {
                    _dgvIssued.Columns["BookId"].Visible = false;
                }
                _lblHint.Text = dt.Rows.Count + " active loan(s) awaiting return.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load issued books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (_dgvIssued.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an issued book row first.", "Select Loan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = _dgvIssued.SelectedRows[0];
            int issueId = Convert.ToInt32(row.Cells["IssueID"].Value);
            int bookId = Convert.ToInt32(row.Cells["BookId"].Value);
            string title = row.Cells["Title"].Value.ToString();
            decimal fine = Convert.ToDecimal(row.Cells["EstimatedFine"].Value);

            string confirmMsg = "Return \"" + title + "\"?";
            if (fine > 0)
            {
                confirmMsg += "\n\nOverdue fine to collect: " + fine.ToString("0.00");
            }

            if (MessageBox.Show(confirmMsg, "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.CreateConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        using (SqlCommand updIssue = new SqlCommand(
                            @"UPDATE dbo.BookIssues
                              SET Status = 'Returned', ReturnDate = CAST(GETDATE() AS DATE), FineAmount = @Fine
                              WHERE IssueId = @IssueId AND Status = 'Issued'", con, tx))
                        {
                            updIssue.Parameters.AddWithValue("@Fine", fine);
                            updIssue.Parameters.AddWithValue("@IssueId", issueId);
                            int rows = updIssue.ExecuteNonQuery();
                            if (rows == 0)
                            {
                                tx.Rollback();
                                MessageBox.Show("This loan was already returned.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadIssued(_txtSearch.Text.Trim());
                                return;
                            }
                        }

                        using (SqlCommand updBook = new SqlCommand(
                            @"UPDATE dbo.Books
                              SET AvailableCopies = CASE WHEN AvailableCopies < TotalCopies THEN AvailableCopies + 1 ELSE TotalCopies END
                              WHERE BookId = @BookId", con, tx))
                        {
                            updBook.Parameters.AddWithValue("@BookId", bookId);
                            updBook.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                MessageBox.Show("Book returned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadIssued(_txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to return book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
