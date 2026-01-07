namespace LibraryManagement
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.pnllogin = new System.Windows.Forms.Panel();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.picboxlogin = new System.Windows.Forms.PictureBox();
            this.lbllogintitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblemail = new System.Windows.Forms.Label();
            this.emailtxtbox = new System.Windows.Forms.TextBox();
            this.lblpass = new System.Windows.Forms.Label();
            this.passtxtbox = new System.Windows.Forms.TextBox();
            this.chkShowPass = new System.Windows.Forms.CheckBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lnkRegister = new System.Windows.Forms.LinkLabel();
            this.pnllogin.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picboxlogin)).BeginInit();
            this.SuspendLayout();
            //
            // pnllogin
            //
            this.pnllogin.BackColor = System.Drawing.Color.White;
            this.pnllogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnllogin.Controls.Add(this.lnkRegister);
            this.pnllogin.Controls.Add(this.lblStatus);
            this.pnllogin.Controls.Add(this.btnlogin);
            this.pnllogin.Controls.Add(this.chkShowPass);
            this.pnllogin.Controls.Add(this.passtxtbox);
            this.pnllogin.Controls.Add(this.lblpass);
            this.pnllogin.Controls.Add(this.emailtxtbox);
            this.pnllogin.Controls.Add(this.lblemail);
            this.pnllogin.Controls.Add(this.lblSubtitle);
            this.pnllogin.Controls.Add(this.lbllogintitle);
            this.pnllogin.Controls.Add(this.pnlBrand);
            this.pnllogin.Location = new System.Drawing.Point(40, 36);
            this.pnllogin.Name = "pnllogin";
            this.pnllogin.Size = new System.Drawing.Size(740, 428);
            this.pnllogin.TabIndex = 0;
            this.pnllogin.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            //
            // pnlBrand
            //
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.picboxlogin);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(300, 426);
            this.pnlBrand.TabIndex = 0;
            //
            // picboxlogin
            //
            this.picboxlogin.Image = ((System.Drawing.Image)(resources.GetObject("picboxlogin.Image")));
            this.picboxlogin.Location = new System.Drawing.Point(52, 52);
            this.picboxlogin.Name = "picboxlogin";
            this.picboxlogin.Size = new System.Drawing.Size(196, 226);
            this.picboxlogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picboxlogin.TabIndex = 0;
            this.picboxlogin.TabStop = false;
            this.picboxlogin.Click += new System.EventHandler(this.picboxlogin_Click);
            //
            // lblBrandTitle
            //
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(20, 300);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(260, 30);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Text = "Library";
            this.lblBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBrandSub
            //
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblBrandSub.Location = new System.Drawing.Point(24, 334);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(252, 42);
            this.lblBrandSub.TabIndex = 2;
            this.lblBrandSub.Text = "Find books. Borrow simply.";
            this.lblBrandSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // lbllogintitle
            //
            this.lbllogintitle.AutoSize = true;
            this.lbllogintitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllogintitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lbllogintitle.Location = new System.Drawing.Point(348, 56);
            this.lbllogintitle.Name = "lbllogintitle";
            this.lbllogintitle.Size = new System.Drawing.Size(92, 32);
            this.lbllogintitle.TabIndex = 1;
            this.lbllogintitle.Text = "Sign in";
            this.lbllogintitle.Click += new System.EventHandler(this.lbllogintitle_Click);
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(351, 92);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(186, 17);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Use your email and password";
            //
            // lblemail
            //
            this.lblemail.AutoSize = true;
            this.lblemail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblemail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblemail.Location = new System.Drawing.Point(351, 138);
            this.lblemail.Name = "lblemail";
            this.lblemail.Size = new System.Drawing.Size(39, 15);
            this.lblemail.TabIndex = 3;
            this.lblemail.Text = "Email";
            this.lblemail.Click += new System.EventHandler(this.lblemail_Click);
            //
            // emailtxtbox
            //
            this.emailtxtbox.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailtxtbox.Location = new System.Drawing.Point(354, 160);
            this.emailtxtbox.Name = "emailtxtbox";
            this.emailtxtbox.Size = new System.Drawing.Size(336, 26);
            this.emailtxtbox.TabIndex = 4;
            this.emailtxtbox.TextChanged += new System.EventHandler(this.emailtxtbox_TextChanged);
            //
            // lblpass
            //
            this.lblpass.AutoSize = true;
            this.lblpass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblpass.Location = new System.Drawing.Point(351, 204);
            this.lblpass.Name = "lblpass";
            this.lblpass.Size = new System.Drawing.Size(61, 15);
            this.lblpass.TabIndex = 5;
            this.lblpass.Text = "Password";
            this.lblpass.Click += new System.EventHandler(this.lblpass_Click);
            //
            // passtxtbox
            //
            this.passtxtbox.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passtxtbox.Location = new System.Drawing.Point(354, 226);
            this.passtxtbox.Name = "passtxtbox";
            this.passtxtbox.Size = new System.Drawing.Size(336, 26);
            this.passtxtbox.TabIndex = 6;
            this.passtxtbox.TextChanged += new System.EventHandler(this.passtxtbox_TextChanged);
            //
            // chkShowPass
            //
            this.chkShowPass.AutoSize = true;
            this.chkShowPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkShowPass.Location = new System.Drawing.Point(354, 262);
            this.chkShowPass.Name = "chkShowPass";
            this.chkShowPass.Size = new System.Drawing.Size(107, 19);
            this.chkShowPass.TabIndex = 7;
            this.chkShowPass.Text = "Show password";
            this.chkShowPass.UseVisualStyleBackColor = true;
            this.chkShowPass.CheckedChanged += new System.EventHandler(this.chkShowPass_CheckedChanged);
            //
            // btnlogin
            //
            this.btnlogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnlogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnlogin.FlatAppearance.BorderSize = 0;
            this.btnlogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.ForeColor = System.Drawing.Color.White;
            this.btnlogin.Location = new System.Drawing.Point(354, 298);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(336, 40);
            this.btnlogin.TabIndex = 8;
            this.btnlogin.Text = "Sign In";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblStatus.Location = new System.Drawing.Point(354, 346);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(336, 20);
            this.lblStatus.TabIndex = 9;
            //
            // lnkRegister
            //
            this.lnkRegister.AutoSize = true;
            this.lnkRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkRegister.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lnkRegister.Location = new System.Drawing.Point(354, 376);
            this.lnkRegister.Name = "lnkRegister";
            this.lnkRegister.Size = new System.Drawing.Size(192, 15);
            this.lnkRegister.TabIndex = 10;
            this.lnkRegister.TabStop = true;
            this.lnkRegister.Text = "New student? Create an account";
            this.lnkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegister_LinkClicked);
            //
            // Login
            //
            this.AcceptButton = this.btnlogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(820, 500);
            this.Controls.Add(this.pnllogin);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library - Sign In";
            this.Load += new System.EventHandler(this.Login_Load);
            this.pnllogin.ResumeLayout(false);
            this.pnllogin.PerformLayout();
            this.pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picboxlogin)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnllogin;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.PictureBox picboxlogin;
        private System.Windows.Forms.Label lbllogintitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblemail;
        private System.Windows.Forms.TextBox emailtxtbox;
        private System.Windows.Forms.Label lblpass;
        private System.Windows.Forms.TextBox passtxtbox;
        private System.Windows.Forms.CheckBox chkShowPass;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.LinkLabel lnkRegister;
    }
}
