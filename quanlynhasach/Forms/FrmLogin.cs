using System;
using System.Windows.Forms;
using QuanLyNhaSach.Services;
using QuanLyNhaSach.Utils;
using QuanLyNhaSach.Models;

namespace QuanLyNhaSach.Forms
{
    public partial class FrmLogin : Form
    {
        private AuthService _authService = new AuthService();

        // Khai báo các control
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            txtUser.Location = new Point(50, 30);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(200, 23);
            txtUser.TabIndex = 0;

            txtPass.Location = new Point(50, 69);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(200, 23);
            txtPass.TabIndex = 1;

            btnLogin.Location = new Point(50, 110);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(200, 30);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập";
            btnLogin.Click += btnLogin_Click;

            ClientSize = new Size(300, 180);
            Controls.Add(txtUser);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            try
            {
                // Gọi Service để check DB
                NhanVien nv = _authService.Login(user, pass);

                if (nv != null)
                {
                    Session.CurrentUser = nv;
                    MessageBox.Show($"Xin chào {nv.HoTen}!", "Thành công");

                    // 2. Mở form chính (FrmMain)
                    FrmMain frmMain = new FrmMain();
                    this.Hide();
                    frmMain.ShowDialog();
                    this.Show();
                    txtPass.Text = "";
                    txtUser.Focus();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }
    }
}