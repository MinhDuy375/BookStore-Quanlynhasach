using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhaSach.Models;
using QuanLyNhaSach.Services;
using QuanLyNhaSach.Utils;

namespace QuanLyNhaSach.Forms
{
    public partial class FrmBanHang : Form
    {
        private BanHangService _service = new BanHangService();
        private List<CartItem> _gioHang = new List<CartItem>(); // List lưu tạm giỏ hàng

        // Controls
        private SplitContainer splitContainer;
        private DataGridView dgvSach, dgvGioHang;
        private TextBox txtTimKiem;
        private Label lblTongTien;
        private Button btnThanhToan, btnXoaKhoiGio, btnTim;
        private ComboBox cboPhuongThuc; // Tiền mặt, Chuyển khoản...

        public FrmBanHang()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Bán Hàng - Thu Ngân";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // --- Layout Chính ---
            splitContainer = new SplitContainer();
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.SplitterDistance = 600; // Bên trái 600px

            // === BÊN TRÁI: DANH SÁCH SÁCH ===
            Panel pnlLeftTop = new Panel() { Dock = DockStyle.Top, Height = 60 };

            Label lblTim = new Label() { Text = "Tìm sách:", Location = new Point(10, 20), AutoSize = true };
            txtTimKiem = new TextBox() { Location = new Point(80, 18), Width = 300, Font = new Font("Arial", 11) };
            txtTimKiem.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchSach(); };

            btnTim = new Button() { Text = "Tìm", Location = new Point(390, 17), Width = 80, Height = 28 };
            btnTim.Click += (s, e) => SearchSach();

            pnlLeftTop.Controls.AddRange(new Control[] { lblTim, txtTimKiem, btnTim });

            dgvSach = new DataGridView();
            dgvSach.Dock = DockStyle.Fill;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.AllowUserToAddRows = false;
            dgvSach.ReadOnly = true;
            dgvSach.CellDoubleClick += DgvSach_CellDoubleClick; // Sự kiện chọn sách

            splitContainer.Panel1.Controls.Add(dgvSach);
            splitContainer.Panel1.Controls.Add(pnlLeftTop);


            // === BÊN PHẢI: GIỎ HÀNG ===
            Panel pnlRightTop = new Panel() { Dock = DockStyle.Top, Height = 40 };
            Label lblGioHang = new Label() { Text = "GIỎ HÀNG", Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.Blue, Location = new Point(10, 10) };
            pnlRightTop.Controls.Add(lblGioHang);

            dgvGioHang = new DataGridView();
            dgvGioHang.Dock = DockStyle.Fill; // Chiếm phần giữa
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.AllowUserToAddRows = false;

            Panel pnlRightBottom = new Panel() { Dock = DockStyle.Bottom, Height = 150, BackColor = Color.WhiteSmoke };

            Label lblSumTitle = new Label() { Text = "TỔNG TIỀN:", Location = new Point(20, 20), Font = new Font("Arial", 12, FontStyle.Bold) };
            lblTongTien = new Label() { Text = "0 VNĐ", Location = new Point(150, 20), Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true };

            Label lblPT = new Label() { Text = "Thanh toán:", Location = new Point(20, 60) };
            cboPhuongThuc = new ComboBox() { Location = new Point(120, 58), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboPhuongThuc.Items.AddRange(new string[] { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" });
            cboPhuongThuc.SelectedIndex = 0;

            btnXoaKhoiGio = new Button() { Text = "Xóa món", Location = new Point(300, 58), Width = 80, BackColor = Color.LightPink };
            btnXoaKhoiGio.Click += BtnXoaKhoiGio_Click;

            btnThanhToan = new Button() { Text = "THANH TOÁN (F9)", Location = new Point(20, 95), Width = 360, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold) };
            btnThanhToan.Click += BtnThanhToan_Click;

            pnlRightBottom.Controls.AddRange(new Control[] { lblSumTitle, lblTongTien, lblPT, cboPhuongThuc, btnThanhToan, btnXoaKhoiGio });

            splitContainer.Panel2.Controls.Add(dgvGioHang);
            splitContainer.Panel2.Controls.Add(pnlRightTop);
            splitContainer.Panel2.Controls.Add(pnlRightBottom);

            this.Controls.Add(splitContainer);
            this.Load += FrmBanHang_Load;

            // Phím tắt F9 để thanh toán
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.F9) BtnThanhToan_Click(null, null); };
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            LoadSach();
            SetupGridGioHang();
        }

        private void LoadSach()
        {
            dgvSach.DataSource = _service.GetSachBan();
            // Format cột
            if (dgvSach.Columns["GiaBan"] != null) dgvSach.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            dgvSach.Columns["MaSach"].Visible = false; // Ẩn ID
        }

        private void SearchSach()
        {
            string key = txtTimKiem.Text.Trim();
            dgvSach.DataSource = _service.SearchSach(key);
        }

        private void SetupGridGioHang()
        {
            // Cấu hình cột cho Grid Giỏ hàng (Vì dùng List<CartItem> nên phải bind tay hoặc auto)
            dgvGioHang.DataSource = null;
        }

        // --- SỰ KIỆN: THÊM VÀO GIỎ ---
        private void DgvSach_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Lấy thông tin sách đang chọn
            DataGridViewRow row = dgvSach.Rows[e.RowIndex];
            int maSach = Convert.ToInt32(row.Cells["MaSach"].Value);
            string tenSach = row.Cells["TenSach"].Value.ToString();
            decimal giaBan = Convert.ToDecimal(row.Cells["GiaBan"].Value);
            int tonKho = Convert.ToInt32(row.Cells["SoLuongTon"].Value);

            // Kiểm tra tồn kho
            if (tonKho <= 0) { MessageBox.Show("Sách này đã hết hàng!"); return; }

            // Kiểm tra xem sách đã có trong giỏ chưa
            var item = _gioHang.FirstOrDefault(x => x.MaSach == maSach);
            if (item != null)
            {
                // Nếu có rồi thì tăng số lượng
                if (item.SoLuong < tonKho) item.SoLuong++;
                else MessageBox.Show("Đã thêm tối đa số lượng tồn kho!");
            }
            else
            {
                // Nếu chưa có thì thêm mới
                _gioHang.Add(new CartItem() { MaSach = maSach, TenSach = tenSach, DonGia = giaBan, SoLuong = 1 });
            }

            RefreshGioHang();
        }

        private void BtnXoaKhoiGio_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow != null)
            {
                int index = dgvGioHang.CurrentRow.Index;
                _gioHang.RemoveAt(index);
                RefreshGioHang();
            }
        }

        private void RefreshGioHang()
        {
            // Refresh lại DataGridView
            dgvGioHang.DataSource = null; // Reset binding
            dgvGioHang.DataSource = _gioHang;

            // Format cột
            dgvGioHang.Columns["MaSach"].Visible = false;
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";

            // Tính tổng tiền
            decimal total = _gioHang.Sum(x => x.ThanhTien);
            lblTongTien.Text = total.ToString("N0") + " VNĐ";
        }

        // --- SỰ KIỆN: THANH TOÁN ---
        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            if (MessageBox.Show("Xác nhận thanh toán?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    int maNV = Session.CurrentUser.MaNV;
                    decimal tongTien = _gioHang.Sum(x => x.ThanhTien);
                    string phuongThuc = cboPhuongThuc.SelectedItem.ToString();

                    int newID;
                    // Gọi Service thực hiện Transaction
                    bool result = _service.ThanhToan(maNV, _gioHang, phuongThuc, tongTien, out newID);

                    if (result)
                    {
                        MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {newID}\nTổng tiền: {tongTien:N0} VNĐ", "Thành công");

                        // Reset lại Form
                        _gioHang.Clear();
                        RefreshGioHang();
                        LoadSach(); // Load lại sách để cập nhật số lượng tồn mới
                        txtTimKiem.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thanh toán: " + ex.Message);
                }
            }
        }
    }
}