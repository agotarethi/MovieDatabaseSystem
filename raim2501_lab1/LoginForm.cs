using raim2501_lab1.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace raim2501_lab1
{
    public partial class LoginForm : Form
    {
        private readonly DataAccess dataAccess;

        public LoginForm()
        {
            InitializeComponent();
            string connectionString = "Data Source=DESKTOP-ILI4VEV\\MSSQLSERVER01;Initial Catalog=Filmkolcsonzo;Integrated Security=True";
            dataAccess = new DataAccess(connectionString);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            DataRow user = dataAccess.Authenticate(username, password);
            if (user != null)
            {
                string role = user["CsoportNev"].ToString();
                int csoportID = Convert.ToInt32(user["CsoportID"]);
                Form1 mainForm = new Form1(username, csoportID, role);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hibás felhasználónév vagy jelszó!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationForm regForm = new RegistrationForm();
            var res = regForm.ShowDialog();
            if (res == DialogResult.OK)
            {
                txtUsername.Text = regForm.RegisteredUsername;
                txtPassword.Clear();
                MessageBox.Show("Regisztráció sikeres. Próbálj bejelentkezni.");
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            Form1 mainForm = new Form1("guest", 0, "guest");
            mainForm.Show();
            this.Hide();
        }

        private void InitializeComponent()
        {
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblUsername = new Label();
            lblPassword = new Label();
            btnRegister = new Button();
            btnGuest = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(12, 49);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(100, 23);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 93);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(12, 122);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(12, 31);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(90, 15);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Felhasználónév:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(12, 75);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(40, 15);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Jelszó:";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(109, 122);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(88, 23);
            btnRegister.TabIndex = 6;
            btnRegister.Text = "Regisztráció";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnGuest
            // 
            btnGuest.Location = new Point(158, 168);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(141, 23);
            btnGuest.TabIndex = 7;
            btnGuest.Text = "Lépj be vendégként";
            btnGuest.UseVisualStyleBackColor = true;
            btnGuest.Click += btnGuest_Click;
            // 
            // LoginForm
            // 
            ClientSize = new Size(311, 203);
            Controls.Add(btnGuest);
            Controls.Add(btnRegister);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "LoginForm";
            ResumeLayout(false);
            PerformLayout();

        }

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblUsername;
        private Label lblPassword;
        private Button btnRegister;
        private Button btnLogin;
        private Button btnGuest;
    }
}
