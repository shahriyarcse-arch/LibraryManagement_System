namespace LibraryManagement
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.pnllogin = new System.Windows.Forms.Panel();
            this.btnlogin = new System.Windows.Forms.Button();
            this.passtxtbox = new System.Windows.Forms.TextBox();
            this.emailtxtbox = new System.Windows.Forms.TextBox();
            this.lblpass = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.lbllogintitle = new System.Windows.Forms.Label();
            this.picboxlogin = new System.Windows.Forms.PictureBox();
            this.pnllogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picboxlogin)).BeginInit();
            this.SuspendLayout();
            // 
            // pnllogin
            // 
            this.pnllogin.Controls.Add(this.btnlogin);
            this.pnllogin.Controls.Add(this.passtxtbox);
            this.pnllogin.Controls.Add(this.emailtxtbox);
            this.pnllogin.Controls.Add(this.lblpass);
            this.pnllogin.Controls.Add(this.lblemail);
            this.pnllogin.Controls.Add(this.lbllogintitle);
            this.pnllogin.Controls.Add(this.picboxlogin);
            this.pnllogin.Location = new System.Drawing.Point(49, 56);
            this.pnllogin.Name = "pnllogin";
            this.pnllogin.Size = new System.Drawing.Size(679, 341);
            this.pnllogin.TabIndex = 0;
            this.pnllogin.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnlogin
            // 
            this.btnlogin.Location = new System.Drawing.Point(510, 253);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(75, 23);
            this.btnlogin.TabIndex = 6;
            this.btnlogin.Text = "Submit";
            this.btnlogin.UseVisualStyleBackColor = true;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // passtxtbox
            // 
            this.passtxtbox.Location = new System.Drawing.Point(541, 184);
            this.passtxtbox.Name = "passtxtbox";
            this.passtxtbox.Size = new System.Drawing.Size(100, 22);
            this.passtxtbox.TabIndex = 5;
            this.passtxtbox.TextChanged += new System.EventHandler(this.passtxtbox_TextChanged);
            // 
            // emailtxtbox
            // 
            this.emailtxtbox.Location = new System.Drawing.Point(541, 113);
            this.emailtxtbox.Name = "emailtxtbox";
            this.emailtxtbox.Size = new System.Drawing.Size(100, 22);
            this.emailtxtbox.TabIndex = 4;
            this.emailtxtbox.TextChanged += new System.EventHandler(this.emailtxtbox_TextChanged);
            // 
            // lblpass
            // 
            this.lblpass.AutoSize = true;
            this.lblpass.Location = new System.Drawing.Point(416, 187);
            this.lblpass.Name = "lblpass";
            this.lblpass.Size = new System.Drawing.Size(67, 16);
            this.lblpass.TabIndex = 3;
            this.lblpass.Text = "Password";
            this.lblpass.Click += new System.EventHandler(this.lblpass_Click);
            // 
            // lblemail
            // 
            this.lblemail.AutoSize = true;
            this.lblemail.Location = new System.Drawing.Point(416, 113);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(41, 16);
            this.lblemail.TabIndex = 2;
            this.lblemail.Text = "Email";
            this.lblemail.Click += new System.EventHandler(this.lblemail_Click);
            // 
            // lbllogintitle
            // 
            this.lbllogintitle.AutoSize = true;
            this.lbllogintitle.Location = new System.Drawing.Point(416, 51);
            this.lbllogintitle.Name = "lbllogintitle";
            this.lbllogintitle.Size = new System.Drawing.Size(178, 16);
            this.lbllogintitle.TabIndex = 1;
            this.lbllogintitle.Text = "Library Management System";
            this.lbllogintitle.Click += new System.EventHandler(this.lbllogintitle_Click);
            // 
            // picboxlogin
            // 
            this.picboxlogin.Image = ((System.Drawing.Image)(resources.GetObject("picboxlogin.Image")));
            this.picboxlogin.Location = new System.Drawing.Point(39, 51);
            this.picboxlogin.Name = "picboxlogin";
            this.picboxlogin.Size = new System.Drawing.Size(204, 246);
            this.picboxlogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picboxlogin.TabIndex = 0;
            this.picboxlogin.TabStop = false;
            this.picboxlogin.Click += new System.EventHandler(this.picboxlogin_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnllogin);
            this.Name = "Login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.pnllogin.ResumeLayout(false);
            this.pnllogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picboxlogin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnllogin;
        private System.Windows.Forms.Label lbllogintitle;
        private System.Windows.Forms.PictureBox picboxlogin;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.TextBox passtxtbox;
        private System.Windows.Forms.TextBox emailtxtbox;
        private System.Windows.Forms.Label lblpass;
    }
}

