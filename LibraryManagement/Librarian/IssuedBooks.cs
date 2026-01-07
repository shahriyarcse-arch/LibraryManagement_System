using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class IssuedBooks : Form
    {
        private ComboBox _cboFilter;
        private TextBox _txtSearch;
        private DataGridView _dgv;
        private Label _lblCount;

        public IssuedBooks()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += delegate { LoadData(); };
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Issued Books - Library Management System");
            this.ClientSize = new Size(980, 560);
            this.MinimumSize = new Size(860, 480);

            Panel header = UiTheme.CreateHeader("Issued Books", "View currently active loans and complete return history");

            Label lblFilter = new Label();
            lblFilter.Text = "Status:";
            lblFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(24, 90);

            _cboFilter = new ComboBox();
            _cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboFilter.Items.AddRange(new object[] { "All", "Issued", "Returned" });
            _cboFilter.SelectedIndex = 0;
            _cboFilter.Location = new Point(82, 86);
            _cboFilter.Size = new Size(130, 26);
            _cboFilter.SelectedIndexChanged += delegate { LoadData(); };

            Label lblSearch = new Label();
            lblSearch.Text = "Search:";
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(232, 90);

            _txtSearch = new TextBox();
            _txtSearch.Location = new Point(292, 86);
            _txtSearch.Size = new Size(260, 26);
            _txtSearch.TextChanged += delegate { LoadData(); };

            Button btnRefresh = UiTheme.CreateButton("Refresh", UiTheme.Accent, 92, 30);
            btnRefresh.Location = new Point(568, 84);
            btnRefresh.Click += delegate { LoadData(); };

            Button btnBack = UiTheme.CreateSecondaryButton("Back", 92, 30);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBack.Location = new Point(864, 84);
            btnBack.Click += delegate { this.Close(); };

            _dgv = new DataGridView();
            _dgv.Location = new Point(24, 128);
            _dgv.Size = new Size(932, 380);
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
            this.Controls.Add(_txtSearch);
            this.Controls.Add(lblSearch);
            this.Controls.Add(_cboFilter);
            this.Controls.Add(lblFilter);
            this.Controls.Add(header);
        }

        private void LoadData()
        {
            try
            {
                string status = _cboFilter.SelectedItem == null ? "All" : _cboFilter.SelectedItem.ToString();
                string search = _txtSearch.Text.Trim();

                string query = @"SELECT bi.IssueId AS [ID], b.Title, p.FullName AS [Student], p.Email,
                                        bi.IssueDate AS [Issued], bi.DueDate AS [Due],
                                        bi.ReturnDate AS [Returned], bi.Status, bi.FineAmount AS [Fine]
                                 FROM dbo.BookIssues bi
                                 INNER JOIN dbo.Books b ON bi.BookId = b.BookId
                                 INNER JOIN dbo.Persons p ON bi.PersonId = p.PersonId
                                 WHERE (@Status = 'All' OR bi.Status = @Status)
                                   AND (@Search = '' OR b.Title LIKE @Like OR p.FullName LIKE @Like OR p.Email LIKE @Like)
                                 ORDER BY bi.IssueId DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    query,
                    new SqlParameter("@Status", status),
                    new SqlParameter("@Search", search),
                    new SqlParameter("@Like", "%" + search + "%"));

                _dgv.DataSource = dt;
                _lblCount.Text = dt.Rows.Count + " record(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load issued books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
