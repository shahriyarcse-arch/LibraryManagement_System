using LibraryManagement.Admin;
using LibraryManagement.Librarian;
using LibraryManagement.Student;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagement.Librarian
{
    public partial class LibrarianDashboard : Form
    {



        SqlConnection con = new SqlConnection(
          @"Data Source=LAPTOP-EQS4RFSM\SQLEXPRESS;
              Initial Catalog=Library_Management_System;
              Integrated Security=True;
              TrustServerCertificate=True");




        public LibrarianDashboard()
        {
            InitializeComponent();
        }

        

        private void LibrarianDashboard_Load(object sender, EventArgs e)
        {

        }

        

        // 🔑 ONE METHOD CONTROLS ALL NAVIGATION
        private void OpenChildForm(Form childForm)
        {
            this.Hide();               // Hide dashboard
            childForm.ShowDialog();    // Open child form (modal)
            this.Show();               // Show dashboard again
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
            Login login = new Login();
            login.Show();
            this.Close();   // Close dashboard on logout
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
