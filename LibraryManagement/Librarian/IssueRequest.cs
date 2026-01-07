using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class IssueRequest : Form
    {
        private DataGridView _dgv;
        private Label _lblCount;

        public IssueRequest()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += delegate { LoadRequests(); };
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Issue Requests - Library Management System");
            this.ClientSize = new Size(960, 560);
            this.MinimumSize = new Size(840, 480);

            Panel header = UiTheme.CreateHeader("Student Issue Requests", "Approve requests to issue books or reject unavailable requests");

            Button btnApprove = UiTheme.CreateButton("Approve & Issue", UiTheme.Success, 148, 34);
            btnApprove.Location = new Point(24, 84);
            btnApprove.Click += BtnApprove_Click;

            Button btnReject = UiTheme.CreateButton("Reject", UiTheme.Danger, 110, 34);
            btnReject.Location = new Point(184, 84);
            btnReject.Click += BtnReject_Click;

            Button btnRefresh = UiTheme.CreateSecondaryButton("Refresh", 96, 34);
            btnRefresh.Location = new Point(306, 84);
            btnRefresh.Click += delegate { LoadRequests(); };

            Button btnBack = UiTheme.CreateSecondaryButton("Back", 92, 34);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.Location = new Point(844, 84);
            btnBack.Click += delegate { this.Close(); };

            _dgv = new DataGridView();
            _dgv.Location = new Point(24, 132);
            _dgv.Size = new Size(912, 376);
            _dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(_dgv);

            _lblCount = new Label();
            _lblCount.AutoSize = true;
            _lblCount.Font = UiTheme.SmallFont;
            _lblCount.ForeColor = UiTheme.TextMuted;
            _lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _lblCount.Location = new Point(24, 520);

            this.Controls.Add(_lblCount);
            this.Controls.Add(_dgv);
            this.Controls.Add(btnBack);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnReject);
            this.Controls.Add(btnApprove);
            this.Controls.Add(header);
        }

        private void LoadRequests()
        {
            try
            {
                string query = @"SELECT r.RequestId AS [RequestID], r.BookId, r.PersonId,
                                        b.Title, b.AvailableCopies AS [Available],
                                        p.FullName AS [Student], p.Email,
                                        r.RequestDate AS [Requested], r.Status, r.Notes
                                 FROM dbo.IssueRequests r
                                 INNER JOIN dbo.Books b ON r.BookId = b.BookId
                                 INNER JOIN dbo.Persons p ON r.PersonId = p.PersonId
                                 ORDER BY CASE WHEN r.Status = 'Pending' THEN 0 ELSE 1 END, r.RequestId DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                _dgv.DataSource = dt;
                if (_dgv.Columns.Contains("BookId")) _dgv.Columns["BookId"].Visible = false;
                if (_dgv.Columns.Contains("PersonId")) _dgv.Columns["PersonId"].Visible = false;
                _lblCount.Text = dt.Rows.Count + " request(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load requests: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a pending request first.", "Select Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = _dgv.SelectedRows[0];
            if (row.Cells["Status"].Value.ToString() != "Pending")
            {
                MessageBox.Show("Only pending requests can be approved.", "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            int bookId = Convert.ToInt32(row.Cells["BookId"].Value);
            int personId = Convert.ToInt32(row.Cells["PersonId"].Value);

            try
            {
                using (SqlConnection con = DatabaseHelper.CreateConnection())
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        using (SqlCommand decBook = new SqlCommand(
                            @"UPDATE dbo.Books
                              SET AvailableCopies = AvailableCopies - 1
                              WHERE BookId = @BookId AND AvailableCopies > 0", con, tx))
                        {
                            decBook.Parameters.AddWithValue("@BookId", bookId);
                            if (decBook.ExecuteNonQuery() == 0)
                            {
                                tx.Rollback();
                                MessageBox.Show("No copies available to approve this request.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        using (SqlCommand updReq = new SqlCommand(
                            @"UPDATE dbo.IssueRequests SET Status = 'Approved' WHERE RequestId = @RequestId AND Status = 'Pending'", con, tx))
                        {
                            updReq.Parameters.AddWithValue("@RequestId", requestId);
                            if (updReq.ExecuteNonQuery() == 0)
                            {
                                tx.Rollback();
                                LoadRequests();
                                return;
                            }
                        }

                        using (SqlCommand insIssue = new SqlCommand(
                            @"INSERT INTO dbo.BookIssues (BookId, PersonId, IssuedBy, IssueDate, DueDate, Status, FineAmount)
                              VALUES (@BookId, @PersonId, @IssuedBy, CAST(GETDATE() AS DATE), DATEADD(DAY, @Days, CAST(GETDATE() AS DATE)), 'Issued', 0)", con, tx))
                        {
                            insIssue.Parameters.AddWithValue("@BookId", bookId);
                            insIssue.Parameters.AddWithValue("@PersonId", personId);
                            insIssue.Parameters.AddWithValue("@IssuedBy", UserSession.PersonId > 0 ? (object)UserSession.PersonId : DBNull.Value);
                            insIssue.Parameters.AddWithValue("@Days", DatabaseHelper.DefaultLoanDays);
                            insIssue.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }

                MessageBox.Show("Request approved and book issued!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to approve request: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a pending request first.", "Select Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = _dgv.SelectedRows[0];
            if (row.Cells["Status"].Value.ToString() != "Pending")
            {
                MessageBox.Show("Only pending requests can be rejected.", "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(row.Cells["RequestID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE dbo.IssueRequests SET Status = 'Rejected' WHERE RequestId = @RequestId",
                    new SqlParameter("@RequestId", requestId));
                MessageBox.Show("Request rejected.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to reject request: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
