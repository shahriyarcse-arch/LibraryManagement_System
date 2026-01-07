using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagement.Common
{
    public static class DatabaseHelper
    {
        public const decimal FinePerDay = 10.0m;
        public const int DefaultLoanDays = 14;

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["LibraryDb"];
                if (settings != null && !string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    return settings.ConnectionString;
                }

                return @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Library_Management_System;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=15;";
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static string HashPassword(string password)
        {
            byte[] saltBytes = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            string salt = Convert.ToBase64String(saltBytes);
            string hash = ComputeSha256(salt + ":" + password);
            return salt + ":" + hash;
        }

        public static bool VerifyPassword(string password, string storedValue)
        {
            if (string.IsNullOrEmpty(storedValue) || password == null)
            {
                return false;
            }

            int sepIndex = storedValue.IndexOf(':');
            if (sepIndex <= 0)
            {
                // Backward compatibility if a legacy plaintext password exists in DB
                return string.Equals(password, storedValue, StringComparison.Ordinal);
            }

            string salt = storedValue.Substring(0, sepIndex);
            string expectedHash = storedValue.Substring(sepIndex + 1);
            string actualHash = ComputeSha256(salt + ":" + password);
            return SlowEquals(expectedHash, actualHash);
        }

        private static string ComputeSha256(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private static bool SlowEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        public static void InitializeDatabase(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString);
                string targetDb = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                    ? "Library_Management_System"
                    : builder.InitialCatalog;

                builder.InitialCatalog = "master";

                using (SqlConnection masterCon = new SqlConnection(builder.ConnectionString))
                {
                    masterCon.Open();
                    string checkDbSql = "IF DB_ID(@DbName) IS NULL EXEC('CREATE DATABASE [' + @SafeDbName + ']')";
                    using (SqlCommand cmd = new SqlCommand(checkDbSql, masterCon))
                    {
                        cmd.Parameters.AddWithValue("@DbName", targetDb);
                        cmd.Parameters.AddWithValue("@SafeDbName", targetDb.Replace("]", "]]"));
                        cmd.ExecuteNonQuery();
                    }
                }

                CreateSchema();
                SeedDefaultData();
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }
        }

        private static void CreateSchema()
        {
            string[] statements = new string[]
            {
                @"IF OBJECT_ID('dbo.Persons', 'U') IS NULL
                  CREATE TABLE dbo.Persons (
                      PersonId INT IDENTITY(1,1) PRIMARY KEY,
                      FullName NVARCHAR(120) NOT NULL,
                      Email NVARCHAR(150) NOT NULL UNIQUE,
                      PasswordHash NVARCHAR(128) NOT NULL,
                      Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Librarian', 'Student')),
                      Phone NVARCHAR(30) NULL,
                      Status BIT NOT NULL DEFAULT 1,
                      CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                  );",

                @"IF OBJECT_ID('dbo.Books', 'U') IS NULL
                  CREATE TABLE dbo.Books (
                      BookId INT IDENTITY(1,1) PRIMARY KEY,
                      Title NVARCHAR(200) NOT NULL,
                      Author NVARCHAR(150) NOT NULL,
                      ISBN NVARCHAR(40) NOT NULL UNIQUE,
                      Category NVARCHAR(80) NOT NULL DEFAULT 'General',
                      TotalCopies INT NOT NULL CHECK (TotalCopies >= 0),
                      AvailableCopies INT NOT NULL CHECK (AvailableCopies >= 0),
                      ShelfLocation NVARCHAR(40) NULL,
                      CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                      CONSTRAINT CK_Books_Copies CHECK (AvailableCopies <= TotalCopies)
                  );",

                @"IF OBJECT_ID('dbo.BookIssues', 'U') IS NULL
                  CREATE TABLE dbo.BookIssues (
                      IssueId INT IDENTITY(1,1) PRIMARY KEY,
                      BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(BookId),
                      PersonId INT NOT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
                      IssuedBy INT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
                      IssueDate DATE NOT NULL,
                      DueDate DATE NOT NULL,
                      ReturnDate DATE NULL,
                      Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Issued', 'Returned')) DEFAULT 'Issued',
                      FineAmount DECIMAL(10,2) NOT NULL DEFAULT 0
                  );",

                @"IF OBJECT_ID('dbo.IssueRequests', 'U') IS NULL
                  CREATE TABLE dbo.IssueRequests (
                      RequestId INT IDENTITY(1,1) PRIMARY KEY,
                      BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(BookId),
                      PersonId INT NOT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
                      RequestDate DATETIME NOT NULL DEFAULT GETDATE(),
                      Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Pending', 'Approved', 'Rejected')) DEFAULT 'Pending',
                      Notes NVARCHAR(250) NULL
                  );",

                @"IF OBJECT_ID('dbo.Reservations', 'U') IS NULL
                  CREATE TABLE dbo.Reservations (
                      ReservationId INT IDENTITY(1,1) PRIMARY KEY,
                      BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(BookId),
                      PersonId INT NOT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
                      ReserveDate DATETIME NOT NULL DEFAULT GETDATE(),
                      Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Active', 'Fulfilled', 'Cancelled')) DEFAULT 'Active'
                  );"
            };

            using (SqlConnection con = CreateConnection())
            {
                con.Open();
                for (int i = 0; i < statements.Length; i++)
                {
                    using (SqlCommand cmd = new SqlCommand(statements[i], con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static void SeedDefaultData()
        {
            object userCountObj = ExecuteScalar("SELECT COUNT(*) FROM dbo.Persons");
            int userCount = Convert.ToInt32(userCountObj);
            if (userCount == 0)
            {
                InsertSeedUser("Library Admin", "admin@library.local", "admin123", "Admin", null);
                InsertSeedUser("Head Librarian", "librarian@library.local", "lib123", "Librarian", null);
            }

            object bookCountObj = ExecuteScalar("SELECT COUNT(*) FROM dbo.Books");
            int bookCount = Convert.ToInt32(bookCountObj);
            if (bookCount == 0)
            {
                InsertSeedBook("Clean Code", "Robert C. Martin", "978-0132350884", "Computer Science", 5, "A-101");
                InsertSeedBook("Introduction to Algorithms", "Thomas H. Cormen", "978-0262033848", "Computer Science", 4, "A-102");
                InsertSeedBook("Design Patterns", "Erich Gamma et al.", "978-0201633610", "Software Engineering", 3, "A-105");
                InsertSeedBook("Database System Concepts", "Abraham Silberschatz", "978-0078022159", "Database", 6, "B-201");
                InsertSeedBook("Operating System Concepts", "Abraham Silberschatz", "978-1119800361", "Computer Science", 4, "B-204");
                InsertSeedBook("The Pragmatic Programmer", "David Thomas & Andrew Hunt", "978-0135957059", "Software Engineering", 5, "A-110");
                InsertSeedBook("Artificial Intelligence: A Modern Approach", "Stuart Russell", "978-0134610993", "AI & ML", 3, "C-301");
                InsertSeedBook("Computer Networking: A Top-Down Approach", "James F. Kurose", "978-0133594140", "Networking", 2, "B-210");
            }
        }

        private static void InsertSeedUser(string name, string email, string password, string role, string phone)
        {
            ExecuteNonQuery(
                @"INSERT INTO dbo.Persons (FullName, Email, PasswordHash, Role, Phone, Status)
                  VALUES (@FullName, @Email, @PasswordHash, @Role, @Phone, 1)",
                new SqlParameter("@FullName", name),
                new SqlParameter("@Email", email),
                new SqlParameter("@PasswordHash", HashPassword(password)),
                new SqlParameter("@Role", role),
                new SqlParameter("@Phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone));
        }

        private static void InsertSeedBook(string title, string author, string isbn, string category, int copies, string shelf)
        {
            ExecuteNonQuery(
                @"INSERT INTO dbo.Books (Title, Author, ISBN, Category, TotalCopies, AvailableCopies, ShelfLocation)
                  VALUES (@Title, @Author, @ISBN, @Category, @TotalCopies, @AvailableCopies, @ShelfLocation)",
                new SqlParameter("@Title", title),
                new SqlParameter("@Author", author),
                new SqlParameter("@ISBN", isbn),
                new SqlParameter("@Category", category),
                new SqlParameter("@TotalCopies", copies),
                new SqlParameter("@AvailableCopies", copies),
                new SqlParameter("@ShelfLocation", shelf));
        }
    }
}
