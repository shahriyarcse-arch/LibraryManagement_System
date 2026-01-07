using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class OverdueBooks : Form
    {
        private DataGridView _dgv;
        private Label _lblSummary;

        public OverdueBooks()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += delegate { LoadOverdue(); };
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Overdue Books - Library Management System");
            this.ClientSize = new Size(960, 560);
            this.MinimumSize = new Size(840, 480);

            Panel header = UiTheme.CreateHeader("Overdue Books", "Loans past their due date (fine rate: " + DatabaseHelper.FinePerDay.ToString("0.00") + " per day)");

            Button btnReturn = UiTheme.CreateButton("Mark Returned", UiTheme.Success, 140, 34);
            btnReturn.Location = new Point(24, 84);
            btnReturn.Click += BtnReturn_Click;

            Button btnRefresh = UiTheme.CreateSecondaryButton("Refresh", 96, 34);
            btnRefresh.Location = new Point(176, 84);
            btnRefresh.Click += delegate { LoadOverdue(); };

            Button btnBack = UiTheme.CreateSecondaryButton("Back", 92, 34);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.Location = new Point(844, 84);
            btnBack.Click += delegate { this.Close(); };

            _dgv = new DataGridView();
            _dgv.Location = new Point(24, 132);
            _dgv.Size = new Size(912, 376);
            _dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgv);

            _lblSummary = new Label();
            _lblSummary.AutoSize = true;
            _lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSummary.ForeColor = UiTheme.Danger;
            _lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _lblSummary.Location = new Point(24, 520);

            this.Controls.Add(_lblSummary);
            this.Controls.Add(_dgv);
            this.Controls.Add(btnBack);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnReturn);
            this.Controls.Add(header);
        }

        private void LoadOverdue()
        {
            try
            {
                string query = @"SELECT bi.IssueId AS [IssueID], bi.BookId, b.Title, p.FullName AS [Student],
                                        p.Email, bi.IssueDate AS [Issued], bi.DueDate AS [Due],
                                        DATEDIFF(DAY, bi.DueDate, CAST(GETDATE() AS DATE)) AS [DaysOverdue],
                                        DATEDIFF(DAY, bi.DueDate, CAST(GETDATE() AS DATE)) * @FineRate AS [Fine]
                                 FROM dbo.BookIssues bi
                                 INNER JOIN dbo.Books b ON bi.BookId = b.BookId
                                 INNER JOIN dbo.Persons p ON bi.PersonId = p.PersonId
                                 WHERE bi.Status = 'Issued'
                                   AND bi.DueDate < CAST(GETDATE() AS DATE)
                                 ORDER BY bi.DueDate ASC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query, new SqlParameter("@FineRate", DatabaseHelper.FinePerDay));
                _dgv.DataSource = dt;
                if (_dgv.Columns.Contains("BookId")) _dgv.Columns["BookId"].Visible = false;

                decimal totalFine = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    totalFine += Convert.ToDecimal(dr["Fine"]);
                }

                _lblSummary.Text = dt.Rows.Count + " overdue book(s)  |  Total estimated fine: " + totalFine.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load overdue books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReturn_Click(object sender, EventArgs e)
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an overdue book row first.", "Select Loan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = _dgv.SelectedRows[0];
            int issueId = Convert.ToInt32(row.Cells["IssueID"].Value);
            int bookId = Convert.ToInt32(row.Cells["BookId"].Value);
            decimal fine = Convert.ToDecimal(row.Cells["Fine"].Value);

            if (MessageBox.Show("Mark returned with fine " + fine.ToString("0.00") + "?", "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                            updIssue.ExecuteNonQuery();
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

                MessageBox.Show("Overdue book returned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOverdue();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to return overdue book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
