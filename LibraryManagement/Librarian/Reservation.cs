using LibraryManagement.Common;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class Reservation : Form
    {
        private DataGridView _dgv;
        private Label _lblCount;

        public Reservation()
        {
            InitializeComponent();
            BuildLayout();
            this.Load += delegate { LoadReservations(); };
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Reservations - Library Management System");
            this.ClientSize = new Size(960, 560);
            this.MinimumSize = new Size(840, 480);

            Panel header = UiTheme.CreateHeader("Book Reservations", "Track and fulfill student reservations");

            Button btnFulfill = UiTheme.CreateButton("Mark Fulfilled", UiTheme.Success, 136, 34);
            btnFulfill.Location = new Point(24, 84);
            btnFulfill.Click += delegate { UpdateSelectedStatus("Fulfilled"); };

            Button btnCancel = UiTheme.CreateButton("Cancel Reservation", UiTheme.Danger, 152, 34);
            btnCancel.Location = new Point(172, 84);
            btnCancel.Click += delegate { UpdateSelectedStatus("Cancelled"); };

            Button btnRefresh = UiTheme.CreateSecondaryButton("Refresh", 96, 34);
            btnRefresh.Location = new Point(336, 84);
            btnRefresh.Click += delegate { LoadReservations(); };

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
            this.Controls.Add(btnCancel);
            this.Controls.Add(btnFulfill);
            this.Controls.Add(header);
        }

        private void LoadReservations()
        {
            try
            {
                string query = @"SELECT r.ReservationId AS [ID], b.Title, b.AvailableCopies AS [Available],
                                        p.FullName AS [Student], p.Email, r.ReserveDate AS [Reserved], r.Status
                                 FROM dbo.Reservations r
                                 INNER JOIN dbo.Books b ON r.BookId = b.BookId
                                 INNER JOIN dbo.Persons p ON r.PersonId = p.PersonId
                                 ORDER BY CASE WHEN r.Status = 'Active' THEN 0 ELSE 1 END, r.ReservationId DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                _dgv.DataSource = dt;
                _lblCount.Text = dt.Rows.Count + " reservation(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load reservations: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSelectedStatus(string newStatus)
        {
            if (_dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a reservation first.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = _dgv.SelectedRows[0];
            if (row.Cells["Status"].Value.ToString() != "Active")
            {
                MessageBox.Show("Only active reservations can be updated.", "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE dbo.Reservations SET Status = @Status WHERE ReservationId = @Id",
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@Id", id));
                LoadReservations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update reservation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
