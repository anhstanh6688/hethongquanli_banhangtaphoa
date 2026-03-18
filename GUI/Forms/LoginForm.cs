using System;
using System.Drawing;
using System.Windows.Forms;
using GroceryStore.BLL.Services;

namespace GroceryStore.GUI.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblError;
        private AuthService _authService;

        public bool IsAuthenticated { get; private set; } = false;

        public LoginForm()
        {
            _authService = new AuthService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Đăng nhập hệ thống";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label
            {
                Text = "CỬA HÀNG QUANG THỦY",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 87, 154),
                TextAlign = ContentAlignment.MiddleCenter,
                Top = 30,
                Width = this.Width,
                Left = 0
            };

            Label lblUsername = new Label { Text = "Tên đăng nhập:", Top = 90, Left = 50, Width = 100, Font = new Font("Segoe UI", 10) };
            txtUsername = new TextBox { Top = 90, Left = 160, Width = 180, Font = new Font("Segoe UI", 10) };

            Label lblPassword = new Label { Text = "Mật khẩu:", Top = 130, Left = 50, Width = 100, Font = new Font("Segoe UI", 10) };
            txtPassword = new TextBox { Top = 130, Left = 160, Width = 180, PasswordChar = '*', Font = new Font("Segoe UI", 10) };

            lblError = new Label { Text = "", Top = 165, Left = 50, Width = 300, ForeColor = Color.Red, Font = new Font("Segoe UI", 9) };

            btnLogin = new Button
            {
                Text = "Đăng nhập",
                Top = 190,
                Left = 160,
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(43, 87, 154),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            this.AcceptButton = btnLogin; // Enter key to login

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblError);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            try
            {
                if (_authService.Login(username, password))
                {
                    IsAuthenticated = true;
                    this.Close();
                }
                else
                {
                    lblError.Text = "Sai tên đăng nhập hoặc mật khẩu, hoặc tài khoản bị khóa.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
