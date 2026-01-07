using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagement.Common
{
    public class RegisterForm : Form
    {
        private TextBox _txtName;
        private TextBox _txtEmail;
        private TextBox _txtPhone;
        private TextBox _txtPass;
        private TextBox _txtConfirm;
        private Label _lblStatus;
        private Button _btnRegister;

        public string RegisteredEmail { get; private set; }

        public RegisterForm()
        {
            BuildLayout();
        }

        private void BuildLayout()
        {
            UiTheme.StyleForm(this, "Create Student Account");
            this.ClientSize = new Size(420, 470);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "Student Sign Up";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(32, 24);

            Label lblSub = new Label();
            lblSub.Text = "Create your account to browse and borrow books.";
            lblSub.Font = UiTheme.SmallFont;
            lblSub.ForeColor = UiTheme.TextMuted;
            lblSub.AutoSize = true;
            lblSub.Location = new Point(34, 56);

            int y = 92;
            this.Controls.Add(MakeLabel("Full Name", 34, y));
            _txtName = MakeInput(34, y + 20, 352, false);
            this.Controls.Add(_txtName);

            y += 62;
            this.Controls.Add(MakeLabel("Email", 34, y));
            _txtEmail = MakeInput(34, y + 20, 352, false);
            this.Controls.Add(_txtEmail);

            y += 62;
            this.Controls.Add(MakeLabel("Phone (optional)", 34, y));
            _txtPhone = MakeInput(34, y + 20, 352, false);
            this.Controls.Add(_txtPhone);

            y += 62;
            this.Controls.Add(MakeLabel("Password (min 6 chars)", 34, y));
            _txtPass = MakeInput(34, y + 20, 352, true);
            this.Controls.Add(_txtPass);

            y += 62;
            this.Controls.Add(MakeLabel("Confirm Password", 34, y));
            _txtConfirm = MakeInput(34, y + 20, 352, true);
            this.Controls.Add(_txtConfirm);

            _lblStatus = new Label();
            _lblStatus.Font = UiTheme.SmallFont;
            _lblStatus.ForeColor = UiTheme.Danger;
            _lblStatus.Location = new Point(34, 396);
            _lblStatus.Size = new Size(352, 20);

            _btnRegister = UiTheme.CreateButton("Create Account", UiTheme.Accent, 232, 38);
            _btnRegister.Location = new Point(34, 418);
            _btnRegister.Click += BtnRegister_Click;

            Button btnCancel = UiTheme.CreateSecondaryButton("Cancel", 110, 38);
            btnCancel.Location = new Point(276, 418);
            btnCancel.Click += delegate { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.AcceptButton = _btnRegister;
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSub);
            this.Controls.Add(_lblStatus);
            this.Controls.Add(_btnRegister);
            this.Controls.Add(btnCancel);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.ForeColor = UiTheme.TextPrimary;
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            return lbl;
        }

        private TextBox MakeInput(int x, int y, int width, bool isPassword)
        {
            TextBox tb = new TextBox();
            tb.Font = new Font("Segoe UI", 10F);
            tb.Location = new Point(x, y);
            tb.Size = new Size(width, 26);
            tb.UseSystemPasswordChar = isPassword;
            return tb;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            _lblStatus.Text = string.Empty;

            string name = _txtName.Text.Trim();
            string email = _txtEmail.Text.Trim();
            string phone = _txtPhone.Text.Trim();
            string pass = _txtPass.Text;
            string confirm = _txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                _lblStatus.Text = "Full name is required.";
                _txtName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                _lblStatus.Text = "Enter a valid email address.";
                _txtEmail.Focus();
                return;
            }
            if (pass.Length < 6)
            {
                _lblStatus.Text = "Password must be at least 6 characters.";
                _txtPass.Focus();
                return;
            }
            if (pass != confirm)
            {
                _lblStatus.Text = "Passwords do not match.";
                _txtConfirm.Focus();
                return;
            }

            try
            {
                object exists = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Persons WHERE Email = @Email",
                    new SqlParameter("@Email", email));
                if (Convert.ToInt32(exists) > 0)
                {
                    _lblStatus.Text = "An account with this email already exists.";
                    _txtEmail.Focus();
                    return;
                }

                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO dbo.Persons (FullName, Email, PasswordHash, Role, Phone, Status)
                      VALUES (@Name, @Email, @Hash, 'Student', @Phone, 1)",
                    new SqlParameter("@Name", name),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Hash", DatabaseHelper.HashPassword(pass)),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone));

                RegisteredEmail = email;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                _lblStatus.Text = "Could not create account: " + ex.Message;
            }
        }
    }
}
