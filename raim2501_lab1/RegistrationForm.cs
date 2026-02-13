using raim2501_lab1.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace raim2501_lab1
{
    public partial class RegistrationForm : Form
    {
        private readonly DataAccess dataAccess;

        public string RegisteredUsername { get; private set; }
        public RegistrationForm()
        {
            InitializeComponent();
            string connectionString = "Data Source=DESKTOP-ILI4VEV\\MSSQLSERVER01;Initial Catalog=Filmkolcsonzo;Integrated Security=True";
            dataAccess = new DataAccess(connectionString);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string confirmPassword = txtPasswordConfirm.Text;
            int groupID = 2; //alapertelmezett user

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                lblError.Text = "Tölts ki minden kötelező mezőt (Név, Felhasználónév, Jelszó).";
                return;
            }

            if (password != confirmPassword)
            {
                lblError.Text = "A jelszavak nem egyeznek.";
                return;
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    lblError.Text = "Érvénytelen e-mail formátum.";
                    return;
                }
            }
            if (dataAccess.UserExists(username))
            {
                lblError.Text = "A felhasználónév már foglalt.";
                return;
            }
            bool success = dataAccess.RegisterUser(username, password, fullName, email, groupID);
            if (success)
            {
                RegisteredUsername = username;
                MessageBox.Show("Sikeres regisztráció!", "Siker", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("A regisztráció sikertelen!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private TextBox txtPassword;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtFullName;
        private Label lblFullName;
        private Label lblEmail;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtPasswordConfirm;
        private Label lblConfirmPassword;
        private Label lblError;
        private Button btnRegister;

        private void InitializeComponent()
        {
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            txtEmail = new TextBox();
            txtFullName = new TextBox();
            lblFullName = new Label();
            lblEmail = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            btnRegister = new Button();
            txtPasswordConfirm = new TextBox();
            lblConfirmPassword = new Label();
            lblError = new Label();
            SuspendLayout();
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 204);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(12, 146);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(100, 23);
            txtUsername.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 88);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 3;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(12, 33);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(100, 23);
            txtFullName.TabIndex = 4;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(12, 15);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(61, 15);
            lblFullName.TabIndex = 5;
            lblFullName.Text = "Teljes név:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 70);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(67, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "E-mail cim:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(12, 128);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(90, 15);
            lblUsername.TabIndex = 7;
            lblUsername.Text = "Felhasználónév:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(12, 186);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(43, 15);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Jelszó: ";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(142, 319);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(93, 23);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "Regisztráció";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.Location = new Point(12, 267);
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PasswordChar = '*';
            txtPasswordConfirm.Size = new Size(100, 23);
            txtPasswordConfirm.TabIndex = 10;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(17, 249);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(63, 15);
            lblConfirmPassword.TabIndex = 11;
            lblConfirmPassword.Text = "Jelszó újra:";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Location = new Point(172, 128);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 12;
            // 
            // RegistrationForm
            // 
            ClientSize = new Size(256, 354);
            Controls.Add(lblError);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtPasswordConfirm);
            Controls.Add(btnRegister);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblEmail);
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(txtEmail);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Name = "RegistrationForm";
            ResumeLayout(false);
            PerformLayout();

        }


    }
}
