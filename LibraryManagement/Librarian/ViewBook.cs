using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class ViewBook : Form
    {
        private Button _btnRefresh;
        private Button _btnClose;
        private Label _lblCount;

        public ViewBook()
        {
            InitializeComponent();
            ApplyModernLayout();
        }

        private void ApplyModernLayout()
        {
            UiTheme.StyleForm(this, "Book Catalog - Library Management System");
            this.ClientSize = new Size(980, 580);
            this.MinimumSize = new Size(860, 500);

            Panel header = UiTheme.CreateHeader("Book Catalog", "Search by title, author, ISBN, or category");
            this.Controls.Add(header);

            label1.Text = "Search:";
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.ForeColor = UiTheme.TextPrimary;
            label1.Location = new Point(24, 88);

            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(88, 84);
            txtSearch.Size = new Size(340, 26);

            _btnRefresh = UiTheme.CreateButton("Refresh", UiTheme.Accent, 96, 30);
            _btnRefresh.Location = new Point(440, 82);
            _btnRefresh.Click += delegate { LoadBooks(txtSearch.Text.Trim()); };

            _lblCount = new Label();
            _lblCount.AutoSize = true;
            _lblCount.Font = UiTheme.SmallFont;
            _lblCount.ForeColor = UiTheme.TextMuted;
            _lblCount.Location = new Point(552, 90);

            _btnClose = UiTheme.CreateSecondaryButton("Back", 92, 30);
            _btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnClose.Location = new Point(864, 82);
            _btnClose.Click += delegate { this.Close(); };

            dgvBooks.Location = new Point(24, 126);
            dgvBooks.Size = new Size(932, 426);
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UiTheme.StyleDataGrid(dgvBooks);

            this.Controls.Add(_btnRefresh);
            this.Controls.Add(_lblCount);
            this.Controls.Add(_btnClose);
        }

        private void LoadBooks(string search)
        {
            try
            {
                string query = @"SELECT BookId AS [ID], Title, Author, ISBN, Category,
                                        TotalCopies AS [Total], AvailableCopies AS [Available],
                                        ShelfLocation AS [Shelf]
                                 FROM dbo.Books
                                 WHERE (@Search = ''
                                        OR Title LIKE @Like
                                        OR Author LIKE @Like
                                        OR ISBN LIKE @Like
                                        OR Category LIKE @Like)
                                 ORDER BY Title";

                DataTable dt = DatabaseHelper.ExecuteQuery(
                    query,
                    new SqlParameter("@Search", search ?? string.Empty),
                    new SqlParameter("@Like", "%" + (search ?? string.Empty) + "%"));

                dgvBooks.DataSource = dt;
                _lblCount.Text = dt.Rows.Count + " book(s) found";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ViewBook_Load(object sender, EventArgs e)
        {
            LoadBooks(string.Empty);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text.Trim());
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
