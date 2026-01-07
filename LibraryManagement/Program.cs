using LibraryManagement.Common;
using System;
using System.Windows.Forms;

namespace LibraryManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string dbError;
            DatabaseHelper.InitializeDatabase(out dbError);
            if (!string.IsNullOrEmpty(dbError))
            {
                MessageBox.Show(
                    "Could not initialize the database automatically.\n\n" +
                    "Details: " + dbError + "\n\n" +
                    "Please make sure SQL Server LocalDB (MSSQLLocalDB) is running, " +
                    "or update the 'LibraryDb' connection string in App.config.",
                    "Database Connection Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new Login());
        }
    }
}
