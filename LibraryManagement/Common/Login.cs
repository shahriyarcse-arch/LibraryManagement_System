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

namespace LibraryManagement
{
    public partial class Login : Form
    {

        


        SqlConnection con = new SqlConnection(
            @"Data Source=LAPTOP-EQS4RFSM\SQLEXPRESS;
              Initial Catalog=Library_Management_System;
              Integrated Security=True;
              TrustServerCertificate=True");



        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            passtxtbox.PasswordChar = '*';

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(emailtxtbox.Text))
            {
                MessageBox.Show("Email is required");
                emailtxtbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(passtxtbox.Text))
            {
                MessageBox.Show("Password is required");
                passtxtbox.Focus();
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT Role 
              FROM dbo.Persons 
              WHERE Email=@Email 
              AND Password=@Password 
              AND Status=1", con);

                cmd.Parameters.AddWithValue("@Email", emailtxtbox.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", passtxtbox.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string role = dr["Role"].ToString();

                    Form dashboard = null;

                    if (role == "Admin")
                        dashboard = new AdminDashboard();
                    else if (role == "Student")
                        dashboard = new StudentDashboard();
                    else if (role == "Librarian")
                        dashboard = new LibrarianDashboard();
                    else
                    {
                        MessageBox.Show("Invalid user role");
                        return;
                    }

                    // 🔑 CRITICAL PART
                    this.Hide();       // hide login
                    dashboard.Show();  // open dashboard non-modally

                }
                else
                {
                    MessageBox.Show("Invalid email or password",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        private void picboxlogin_Click(object sender, EventArgs e)
        {

        }

        private void lbllogintitle_Click(object sender, EventArgs e)
        {

        }

        private void lblemail_Click(object sender, EventArgs e)
        {

        }

        private void lblpass_Click(object sender, EventArgs e)
        {

        }

        private void emailtxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passtxtbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
