using LibraryManagement.Admin;
using LibraryManagement.Common;
using LibraryManagement.Librarian;
using LibraryManagement.Student;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class Login : Form
    {
        private bool _isLoggingOut;

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            passtxtbox.UseSystemPasswordChar = true;
            lblStatus.Text = string.Empty;
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            passtxtbox.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            lblStatus.ForeColor = UiTheme.Danger;
            lblStatus.Text = string.Empty;

            string email = emailtxtbox.Text.Trim();
            string password = passtxtbox.Text;

            if (string.IsNullOrWhiteSpace(email))
            {
                lblStatus.Text = "Please enter your email address.";
                emailtxtbox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Please enter your password.";
                passtxtbox.Focus();
                return;
            }

            btnlogin.Enabled = false;
            btnlogin.Text = "Signing in...";

            try
            {
                using (SqlConnection con = DatabaseHelper.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT PersonId, FullName, Email, PasswordHash, Role
                      FROM dbo.Persons
                      WHERE Email = @Email AND Status = 1", con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string storedHash = dr["PasswordHash"].ToString();
                            if (!DatabaseHelper.VerifyPassword(password, storedHash))
                            {
                                lblStatus.Text = "Invalid email or password.";
                                passtxtbox.Clear();
                                passtxtbox.Focus();
                                return;
                            }

                            int personId = Convert.ToInt32(dr["PersonId"]);
                            string fullName = dr["FullName"].ToString();
                            string userEmail = dr["Email"].ToString();
                            string role = dr["Role"].ToString();

                            UserSession.Set(personId, fullName, userEmail, role);

                            Form dashboard = CreateDashboardForRole(role);
                            if (dashboard == null)
                            {
                                UserSession.Clear();
                                lblStatus.Text = "Unknown user role: " + role;
                                return;
                            }

                            _isLoggingOut = false;
                            dashboard.Tag = this;
                            dashboard.FormClosed += Dashboard_FormClosed;
                            this.Hide();
                            dashboard.Show();
                        }
                        else
                        {
                            lblStatus.Text = "Invalid email or password.";
                            passtxtbox.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnlogin.Enabled = true;
                btnlogin.Text = "Sign In";
            }
        }

        private Form CreateDashboardForRole(string role)
        {
            if (role == "Admin")
                return new AdminDashboard();
            if (role == "Librarian")
                return new LibrarianDashboard();
            if (role == "Student")
                return new StudentDashboard();
            return null;
        }

        public void ReturnToLogin()
        {
            _isLoggingOut = true;
            UserSession.Clear();
            passtxtbox.Clear();
            lblStatus.Text = string.Empty;
            this.Show();
            emailtxtbox.Focus();
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isLoggingOut)
            {
                this.Close();
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm form = new RegisterForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(form.RegisteredEmail))
                {
                    emailtxtbox.Text = form.RegisteredEmail;
                    passtxtbox.Clear();
                    lblStatus.ForeColor = UiTheme.Success;
                    lblStatus.Text = "Account created. Sign in with your password.";
                    passtxtbox.Focus();
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void picboxlogin_Click(object sender, EventArgs e) { }
        private void lbllogintitle_Click(object sender, EventArgs e) { }
        private void lblemail_Click(object sender, EventArgs e) { }
        private void lblpass_Click(object sender, EventArgs e) { }
        private void emailtxtbox_TextChanged(object sender, EventArgs e) { }
        private void passtxtbox_TextChanged(object sender, EventArgs e) { }
    }
}
