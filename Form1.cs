using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hospital_Project
{
    public partial class Form1 : Form
    {
        TextBox txtUsername;
        TextBox txtPassword;
        Button btnLogin;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
        }

        private void CreateUI()
        {
            // إعداد الفورم
            this.Text = "Hospital Login";
            this.Size = new Size(800, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // 🟦 Panel الشمال
            Panel panelLeft = new Panel();
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Width = 250;
            panelLeft.BackColor = Color.FromArgb(44, 62, 80);
            this.Controls.Add(panelLeft);

            // 🏥 عنوان
            Label lblTitle = new Label();
            lblTitle.Text = "Hospital System";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 150);
            lblTitle.AutoSize = true;
            panelLeft.Controls.Add(lblTitle);

            // 👋 Welcome
            Label lblWelcome = new Label();
            lblWelcome.Text = "Welcome Back!";
            lblWelcome.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblWelcome.Location = new Point(320, 50);
            lblWelcome.AutoSize = true;
            this.Controls.Add(lblWelcome);

            // 👤 Username
            txtUsername = new TextBox();
            txtUsername.Location = new Point(320, 120);
            txtUsername.Width = 250;
            this.Controls.Add(txtUsername);

            // Placeholder Username
            txtUsername.Text = "Username";
            txtUsername.ForeColor = Color.Gray;

            txtUsername.Enter += (s, e) =>
            {
                if (txtUsername.Text == "Username")
                {
                    txtUsername.Text = "";
                    txtUsername.ForeColor = Color.Black;
                }
            };

            txtUsername.Leave += (s, e) =>
            {
                if (txtUsername.Text == "")
                {
                    txtUsername.Text = "Username";
                    txtUsername.ForeColor = Color.Gray;
                }
            };

            // 🔒 Password
            txtPassword = new TextBox();
            txtPassword.Location = new Point(320, 170);
            txtPassword.Width = 250;
            this.Controls.Add(txtPassword);

            // Placeholder Password
            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;

            txtPassword.Enter += (s, e) =>
            {
                if (txtPassword.Text == "Password")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.PasswordChar = '*';
                }
            };

            txtPassword.Leave += (s, e) =>
            {
                if (txtPassword.Text == "")
                {
                    txtPassword.Text = "Password";
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.PasswordChar = '\0';
                }
            };

            // 🔵 زر Login
            btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Location = new Point(320, 230);
            btnLogin.Width = 250;
            btnLogin.Height = 40;
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);

            // Hover Effect 🔥
            btnLogin.MouseEnter += (s, e) =>
            {
                btnLogin.BackColor = Color.FromArgb(41, 128, 185);
            };

            btnLogin.MouseLeave += (s, e) =>
            {
                btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            };
        }

        // 🔐 Login Logic
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                Home obj = new Home();
                obj.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // اتركها فارغة أو ضع كود البداية هنا
        }
    }
}