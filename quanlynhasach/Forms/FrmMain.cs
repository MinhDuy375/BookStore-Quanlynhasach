using System;
using System.Windows.Forms;
using QuanLyNhaSach.Utils;

namespace QuanLyNhaSach.Forms
{
    public partial class FrmMain : Form
    {
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;

        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuSach;
        private ToolStripMenuItem mnuTheLoai;
        private ToolStripMenuItem mnuTacGia;
        private ToolStripMenuItem mnuNhanVien;

        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem mnuNhapSach;
        private ToolStripMenuItem mnuBanSach;

        private ToolStripMenuItem mnuBaoCao;

        public FrmMain()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTheLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTacGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhanVien = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuNghiepVu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhapSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBanSach = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();

            // 
            // MenuStrip
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuNghiepVu,
            this.mnuBaoCao});

            // 1. Hệ thống
            this.mnuHeThong.Text = "Hệ thống";
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuDangXuat, this.mnuThoat });

            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += MnuDangXuat_Click;

            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += (s, e) => Application.Exit();

            // 2. Danh mục
            this.mnuDanhMuc.Text = "Quản lý Danh mục";
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSach, this.mnuTheLoai, this.mnuTacGia, this.mnuNhanVien });

            this.mnuSach.Text = "Sách";
            this.mnuSach.Click += MnuSach_Click; // Sự kiện mở form Sách

            this.mnuTheLoai.Text = "Thể loại";
            this.mnuTacGia.Text = "Tác giả";
            this.mnuNhanVien.Text = "Nhân viên";

            // 3. Nghiệp vụ
            this.mnuNghiepVu.Text = "Nghiệp vụ";
            this.mnuNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuNhapSach, this.mnuBanSach });

            this.mnuNhapSach.Text = "Nhập sách";
            this.mnuNhapSach.Click += MnuNhapSach_Click;

            this.mnuBanSach.Click += MnuBanSach_Click;
            this.mnuBanSach.Text = "Bán sách";

            // 4. Báo cáo
            this.mnuBaoCao.Text = "Báo cáo - Thống kê";
            this.mnuBaoCao.Click += MnuBaoCao_Click;
            // Form Settings
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Phần mềm Quản lý Nhà sách";
            this.Load += FrmMain_Load;
        }
        private void MnuDangXuat_Click(object sender, EventArgs e)
        {
            Session.CurrentUser = null;
            this.Close();
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (Session.CurrentUser != null)
            {
                this.Text = "Nhà Sách - Xin chào: " + Session.CurrentUser.HoTen;
                PhanQuyen();
            }
        }

        private void PhanQuyen()
        {
            // Nếu không phải Admin thì ẩn nút Quản lý Nhân viên
            if (!Session.IsAdmin())
            {
                mnuNhanVien.Enabled = false;
                mnuBaoCao.Enabled = false;
            }
        }

        private void MnuSach_Click(object sender, EventArgs e)
        {
            // Mở form Sách
            FrmSach frm = new FrmSach();
            frm.ShowDialog();
        }

        private void MnuBanSach_Click(object sender, EventArgs e)
        {
            FrmBanHang frm = new FrmBanHang();
            frm.ShowDialog();
        }

        private void MnuNhapSach_Click(object sender, EventArgs e)
        {
            FrmNhapSach frm = new FrmNhapSach();
            frm.ShowDialog();
        }

        private void MnuBaoCao_Click(object sender, EventArgs e)
        {
            FrmBaoCao frm = new FrmBaoCao();
            frm.ShowDialog();
        }
    }
}
