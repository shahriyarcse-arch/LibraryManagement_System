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
    public partial class ViewBook : Form
    {


        SqlConnection con = new SqlConnection(
            @"Data Source=LAPTOP-EQS4RFSM\SQLEXPRESS;
              Initial Catalog=Library_Management_System;
              Integrated Security=True;
              TrustServerCertificate=True");





        public ViewBook()
        {
            InitializeComponent();
        }

        private void LoadBooks()
        {
            con.Open();

            string query = "SELECT * FROM Books";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adp = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            adp.Fill(ds);

            DataTable dt = ds.Tables[0];
            dgvBooks.DataSource = dt;
            dgvBooks.AutoGenerateColumns = true;

            con.Close();
        }


        private void ViewBook_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }
       


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            //if (string.IsNullOrWhiteSpace(txtSearch.Text))
            //{
            //    LoadBooks();
            //    return;
            //}

            //con.Open();

            //string query = @"SELECT * FROM Books
            //         WHERE title LIKE @search
            //         OR author LIKE @search
            //         OR isbn LIKE @search";

            //SqlCommand cmd = new SqlCommand(query, con);
            //cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

            //SqlDataAdapter adp = new SqlDataAdapter(cmd);
            //DataSet ds = new DataSet();
            //adp.Fill(ds);

            //DataTable dt = ds.Tables[0];
            //dgvBooks.DataSource = dt;

            //con.Close();
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
