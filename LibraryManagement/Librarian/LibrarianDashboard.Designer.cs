namespace LibraryManagement.Librarian
{
    partial class LibrarianDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.btnViewBooks = new System.Windows.Forms.Button();
            this.btnIssueBook = new System.Windows.Forms.Button();
            this.btnReturnBook = new System.Windows.Forms.Button();
            this.btnIssueRequests = new System.Windows.Forms.Button();
            this.btnIssuedBooks = new System.Windows.Forms.Button();
            this.btnOverdueBooks = new System.Windows.Forms.Button();
            this.btnReservations = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(517, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(195, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "NAVIGATION BUTTONS:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btnViewBooks
            // 
            this.btnViewBooks.Location = new System.Drawing.Point(367, 77);
            this.btnViewBooks.Name = "btnViewBooks";
            this.btnViewBooks.Size = new System.Drawing.Size(210, 62);
            this.btnViewBooks.TabIndex = 9;
            this.btnViewBooks.Text = "View Books";
            this.btnViewBooks.UseVisualStyleBackColor = true;
            this.btnViewBooks.Click += new System.EventHandler(this.btnViewBooks_Click);
            // 
            // btnIssueBook
            // 
            this.btnIssueBook.Location = new System.Drawing.Point(662, 77);
            this.btnIssueBook.Name = "btnIssueBook";
            this.btnIssueBook.Size = new System.Drawing.Size(207, 62);
            this.btnIssueBook.TabIndex = 10;
            this.btnIssueBook.Text = "Issue Book";
            this.btnIssueBook.UseVisualStyleBackColor = true;
            this.btnIssueBook.Click += new System.EventHandler(this.btnIssueBook_Click);
            // 
            // btnReturnBook
            // 
            this.btnReturnBook.Location = new System.Drawing.Point(367, 180);
            this.btnReturnBook.Name = "btnReturnBook";
            this.btnReturnBook.Size = new System.Drawing.Size(210, 54);
            this.btnReturnBook.TabIndex = 11;
            this.btnReturnBook.Text = "Return Book";
            this.btnReturnBook.UseVisualStyleBackColor = true;
            this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);
            // 
            // btnIssueRequests
            // 
            this.btnIssueRequests.Location = new System.Drawing.Point(662, 180);
            this.btnIssueRequests.Name = "btnIssueRequests";
            this.btnIssueRequests.Size = new System.Drawing.Size(207, 54);
            this.btnIssueRequests.TabIndex = 12;
            this.btnIssueRequests.Text = "Issue Requests";
            this.btnIssueRequests.UseVisualStyleBackColor = true;
            this.btnIssueRequests.Click += new System.EventHandler(this.btnIssueRequests_Click);
            // 
            // btnIssuedBooks
            // 
            this.btnIssuedBooks.Location = new System.Drawing.Point(367, 264);
            this.btnIssuedBooks.Name = "btnIssuedBooks";
            this.btnIssuedBooks.Size = new System.Drawing.Size(210, 51);
            this.btnIssuedBooks.TabIndex = 13;
            this.btnIssuedBooks.Text = "Issued Books";
            this.btnIssuedBooks.UseVisualStyleBackColor = true;
            this.btnIssuedBooks.Click += new System.EventHandler(this.btnIssuedBooks_Click);
            // 
            // btnOverdueBooks
            // 
            this.btnOverdueBooks.Location = new System.Drawing.Point(662, 264);
            this.btnOverdueBooks.Name = "btnOverdueBooks";
            this.btnOverdueBooks.Size = new System.Drawing.Size(207, 51);
            this.btnOverdueBooks.TabIndex = 14;
            this.btnOverdueBooks.Text = "Overdue Books";
            this.btnOverdueBooks.UseVisualStyleBackColor = true;
            this.btnOverdueBooks.Click += new System.EventHandler(this.btnOverdueBooks_Click);
            // 
            // btnReservations
            // 
            this.btnReservations.Location = new System.Drawing.Point(507, 361);
            this.btnReservations.Name = "btnReservations";
            this.btnReservations.Size = new System.Drawing.Size(205, 52);
            this.btnReservations.TabIndex = 15;
            this.btnReservations.Text = "Reservations";
            this.btnReservations.UseVisualStyleBackColor = true;
            this.btnReservations.Click += new System.EventHandler(this.btnReservations_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(507, 456);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(205, 56);
            this.btnLogout.TabIndex = 16;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // LibrarianDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(973, 630);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnReservations);
            this.Controls.Add(this.btnOverdueBooks);
            this.Controls.Add(this.btnIssuedBooks);
            this.Controls.Add(this.btnIssueRequests);
            this.Controls.Add(this.btnReturnBook);
            this.Controls.Add(this.btnIssueBook);
            this.Controls.Add(this.btnViewBooks);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Name = "LibrarianDashboard";
            this.Text = "LibrarianDashboard";
            this.Load += new System.EventHandler(this.LibrarianDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnViewBooks;
        private System.Windows.Forms.Button btnIssueBook;
        private System.Windows.Forms.Button btnReturnBook;
        private System.Windows.Forms.Button btnIssueRequests;
        private System.Windows.Forms.Button btnIssuedBooks;
        private System.Windows.Forms.Button btnOverdueBooks;
        private System.Windows.Forms.Button btnReservations;
        private System.Windows.Forms.Button btnLogout;
    }
}