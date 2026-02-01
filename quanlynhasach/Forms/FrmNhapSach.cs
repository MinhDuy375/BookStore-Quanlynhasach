using MySql.Data.MySqlClient;
using QuanLyNhaSach.Models;
using QuanLyNhaSach.Services;
using QuanLyNhaSach.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using QuanLyNhaSach.Data;
namespace QuanLyNhaSach.Forms
{
    public partial class FrmNhapSach : Form
    {
        private NhapSachService _nhapService = new NhapSachService();
        private SachService _sachService = new SachService();
        private List<ChiTietPhieuNhap> _cart = new List<ChiTietPhieuNhap>();

        // Controls Tab Lịch Sử
        private SplitContainer splitHistory;
        private DataGridView dgvLichSu, dgvChiTietLichSu;
        private Button btnExportExcel;

        // Controls Tab Nhập Mới
        private DataGridView dgvNhap;
        private TabControl tabSource;

        // Tab Con 1: Sách cũ
        private ComboBox cboSachExist;
        private NumericUpDown numSLExist, numGiaExist;
        private Button btnAddExist;

        // Tab Con 2: Sách mới
        private TextBox txtTenSachNew;
        private ComboBox cboTLNew, cboTGNew;
        private NumericUpDown numSLNew, numGiaNew;
        private Button btnAddNew;

        private TextBox txtNCC, txtNote;
        private Label lblTongTien;

        public FrmNhapSach()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Quản Lý Nhập Kho & Hàng Hóa";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tabMain = new TabControl { Dock = DockStyle.Fill };

            // ============================================
            // TAB 1: LỊCH SỬ NHẬP KHO
            // ============================================
            TabPage tabList = new TabPage("Lịch sử nhập kho");

            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 50 };
            Button btnRefresh = new Button { Text = "Tải lại", Location = new Point(10, 10) };
            btnRefresh.Click += (s, e) => LoadLichSu();

            btnExportExcel = new Button { Text = "Xuất Excel (CSV)", Location = new Point(100, 10), Width = 120, BackColor = Color.LightGreen };
            btnExportExcel.Click += BtnExportExcel_Click;

            pnlFilter.Controls.AddRange(new Control[] { btnRefresh, btnExportExcel });

            splitHistory = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 400 };

            dgvLichSu = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false };
            dgvLichSu.CellClick += DgvLichSu_CellClick;

            GroupBox grpDetail = new GroupBox { Dock = DockStyle.Fill, Text = "Chi tiết phiếu nhập đang chọn" };
            dgvChiTietLichSu = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            grpDetail.Controls.Add(dgvChiTietLichSu);

            splitHistory.Panel1.Controls.Add(dgvLichSu);
            splitHistory.Panel2.Controls.Add(grpDetail);

            tabList.Controls.Add(splitHistory);
            tabList.Controls.Add(pnlFilter);


            // ============================================
            // TAB 2: NHẬP HÀNG MỚI (ĐÃ CHỈNH GIAO DIỆN)
            // ============================================
            TabPage tabNew = new TabPage("Nhập hàng mới");
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 350, BackColor = Color.WhiteSmoke };
            // Thông tin chung (Khoảng cách rộng rãi hơn)
            Label lbl1 = new Label { Text = "Nhà Cung Cấp:", Location = new Point(20, 20), AutoSize = true };
            txtNCC = new TextBox { Location = new Point(130, 17), Width = 300 }; // Đẩy sang phải

            Label lbl2 = new Label { Text = "Ghi chú:", Location = new Point(480, 20), AutoSize = true };
            txtNote = new TextBox { Location = new Point(550, 17), Width = 300 };

            pnlTop.Controls.AddRange(new Control[] { lbl1, txtNCC, lbl2, txtNote });

            // --- TAB CON CHỌN SÁCH ---
            tabSource = new TabControl { Location = new Point(20, 60), Size = new Size(950, 260) };
            // >> SUB-TAB 1: SÁCH ĐÃ CÓ
            TabPage subTabExist = new TabPage("Chọn sách có sẵn");
            // Row 1
            Label lblE1 = new Label { Text = "Tìm sách:", Location = new Point(20, 30), AutoSize = true };
            cboSachExist = new ComboBox { Location = new Point(100, 27), Width = 350, DropDownStyle = ComboBoxStyle.DropDown };
            cboSachExist.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboSachExist.AutoCompleteSource = AutoCompleteSource.ListItems;

            // Row 1 continued
            Label lblE3 = new Label { Text = "Giá nhập:", Location = new Point(480, 30), AutoSize = true };
            numGiaExist = new NumericUpDown { Location = new Point(560, 27), Width = 120, Maximum = 100000000, Increment = 1000 };

            // Row 2
            Label lblE2 = new Label { Text = "Số lượng:", Location = new Point(20, 70), AutoSize = true };
            numSLExist = new NumericUpDown { Location = new Point(100, 67), Width = 100, Minimum = 1, Maximum = 9999 };

            btnAddExist = new Button { Text = "Thêm vào phiếu", Location = new Point(250, 65), Width = 150, Height = 30, BackColor = Color.AliceBlue };
            btnAddExist.Click += BtnAddExist_Click;

            subTabExist.Controls.AddRange(new Control[] { lblE1, cboSachExist, lblE2, numSLExist, lblE3, numGiaExist, btnAddExist });

            // >> SUB-TAB 2: NHẬP SÁCH MỚI TINH (FIX LAYOUT)
            TabPage subTabNew = new TabPage("Nhập thông tin Sách Mới");

            // Dòng 1: Tên Sách và Giá Nhập (Giãn cách X)
            Label lblN1 = new Label { Text = "Tên sách:", Location = new Point(20, 30), AutoSize = true };
            txtTenSachNew = new TextBox { Location = new Point(100, 27), Width = 300 }; // Cách label 80px

            Label lblN5 = new Label { Text = "Giá nhập:", Location = new Point(450, 30), AutoSize = true };
            numGiaNew = new NumericUpDown { Location = new Point(530, 27), Width = 120, Maximum = 100000000, Increment = 1000 };

            // Dòng 2: Thể loại, Tác giả, Số lượng (Giãn cách Y = 40px)
            Label lblN2 = new Label { Text = "Thể loại:", Location = new Point(20, 75), AutoSize = true };
            cboTLNew = new ComboBox { Location = new Point(100, 72), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblN3 = new Label { Text = "Tác giả:", Location = new Point(330, 80), AutoSize = true };
            cboTGNew = new ComboBox { Location = new Point(400, 77), Width = 200 };
            // Cho phép nhập liệu (DropDown) thay vì chỉ chọn (DropDownList)
            cboTGNew.DropDownStyle = ComboBoxStyle.DropDown;
            cboTGNew.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboTGNew.AutoCompleteSource = AutoCompleteSource.ListItems;

            Label lblN4 = new Label { Text = "Số lượng:", Location = new Point(600, 75), AutoSize = true };
            numSLNew = new NumericUpDown { Location = new Point(680, 72), Width = 80, Minimum = 1, Maximum = 9999 };

            btnAddNew = new Button { Text = "Thêm Sách Mới", Location = new Point(780, 27), Width = 120, Height = 70, BackColor = Color.LightYellow };
            btnAddNew.Click += BtnAddNew_Click;

            subTabNew.Controls.AddRange(new Control[] { lblN1, txtTenSachNew, lblN2, cboTLNew, lblN3, cboTGNew, lblN4, numSLNew, lblN5, numGiaNew, btnAddNew });

            tabSource.Controls.Add(subTabExist);
            tabSource.Controls.Add(subTabNew);
            pnlTop.Controls.Add(tabSource);

            dgvNhap = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false, AllowUserToAddRows = false };

            Panel pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 60 };
            lblTongTien = new Label { Text = "Tổng: 0 đ", Location = new Point(20, 20), Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.Red, AutoSize = true };
            Button btnSave = new Button { Text = "LƯU & NHẬP KHO", Location = new Point(800, 10), Width = 200, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White };
            btnSave.Click += BtnSave_Click;
            Button btnDel = new Button { Text = "Xóa dòng", Location = new Point(300, 20) };
            btnDel.Click += BtnXoaDong_Click;

            pnlBot.Controls.AddRange(new Control[] { lblTongTien, btnSave, btnDel });

            tabNew.Controls.Add(dgvNhap);
            tabNew.Controls.Add(pnlTop);
            tabNew.Controls.Add(pnlBot);

            tabMain.Controls.Add(tabList);
            tabMain.Controls.Add(tabNew);
            this.Controls.Add(tabMain);

            this.Load += FrmNhapSach_Load;
        }

        private void FrmNhapSach_Load(object sender, EventArgs e)
        {
            LoadLichSu();
            LoadDataComboboxes();
        }

        private void LoadLichSu()
        {
            dgvLichSu.DataSource = _nhapService.GetListPhieuNhap(DateTime.Now.AddDays(-365), DateTime.Now, "");
            if (dgvLichSu.Columns["TongTien"] != null) dgvLichSu.Columns["TongTien"].DefaultCellStyle.Format = "N0";
        }

        private void LoadDataComboboxes()
        {
            DataTable dtSach = _sachService.GetAll();
            cboSachExist.DataSource = dtSach;
            cboSachExist.DisplayMember = "TenSach";
            cboSachExist.ValueMember = "MaSach";
            cboSachExist.SelectedIndex = -1;

            cboTLNew.DataSource = _sachService.GetTheLoai();
            cboTLNew.DisplayMember = "TenTL";
            cboTLNew.ValueMember = "MaTL";

            cboTGNew.DataSource = _sachService.GetTacGia();
            cboTGNew.DisplayMember = "TenTG";
            cboTGNew.ValueMember = "MaTG";
        }

        private void DgvLichSu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int maPN = Convert.ToInt32(dgvLichSu.Rows[e.RowIndex].Cells["MaPN"].Value);
                dgvChiTietLichSu.DataSource = _nhapService.GetChiTietPhieuNhap(maPN);

                if (dgvChiTietLichSu.Columns["ThanhTien"] != null)
                    dgvChiTietLichSu.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                // --- ĐÃ SỬA: Bind cột DonGiaNhap ---
                if (dgvChiTietLichSu.Columns["DonGiaNhap"] != null)
                    dgvChiTietLichSu.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
            }
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvLichSu.Rows.Count == 0) return;

            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "LichSuNhapKho.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    string[] columnNames = dgvLichSu.Columns.Cast<DataGridViewColumn>().Select(column => column.HeaderText).ToArray();
                    sb.AppendLine(string.Join(",", columnNames));

                    foreach (DataGridViewRow row in dgvLichSu.Rows)
                    {
                        string[] fields = row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value?.ToString() ?? "").ToArray();
                        sb.AppendLine(string.Join(",", fields));
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message);
                }
            }
        }

        private void BtnAddExist_Click(object sender, EventArgs e)
        {
            if (cboSachExist.SelectedValue == null) return;

            int maSach = (int)cboSachExist.SelectedValue;
            var exist = _cart.FirstOrDefault(x => x.MaSach == maSach && !x.IsNewBook);

            if (exist != null)
            {
                exist.SoLuong += (int)numSLExist.Value;
                exist.DonGiaNhap = numGiaExist.Value; // --- ĐÃ SỬA ---
            }
            else
            {
                DataRowView row = cboSachExist.SelectedItem as DataRowView;
                _cart.Add(new ChiTietPhieuNhap
                {
                    MaSach = maSach,
                    TenSach = row["TenSach"].ToString(),
                    SoLuong = (int)numSLExist.Value,
                    DonGiaNhap = numGiaExist.Value, // --- ĐÃ SỬA ---
                    IsNewBook = false
                });
            }
            RefreshCart();
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSachNew.Text)) { MessageBox.Show("Nhập tên sách mới!"); return; }
            if (cboTLNew.SelectedValue == null) { MessageBox.Show("Vui lòng chọn Thể loại!"); return; }
            if (string.IsNullOrWhiteSpace(cboTGNew.Text)) { MessageBox.Show("Vui lòng chọn hoặc nhập tên Tác giả!"); return; }

            // XỬ LÝ TÁC GIẢ (CHỌN CŨ HOẶC THÊM MỚI)
            int maTG = -1;
            string tenTG = cboTGNew.Text.Trim();

            if (cboTGNew.SelectedValue != null)
            {
                // Trường hợp 1: Chọn từ danh sách có sẵn
                maTG = (int)cboTGNew.SelectedValue;
            }
            else
            {
                // Trường hợp 2: Nhập tên mới -> Tự động thêm vào CSDL bảng 'tacgia'
                try
                {
                    // Insert và lấy ID vừa tạo
                    string sqlAddTG = "INSERT INTO tacgia (TenTG) VALUES (@Ten); SELECT LAST_INSERT_ID();";
                    object res = null;

                    // Dùng code thuần ADO.NET tại đây để lấy ID nhanh gọn
                    using (var conn = DbContext.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(sqlAddTG, conn);
                        cmd.Parameters.AddWithValue("@Ten", tenTG);
                        res = cmd.ExecuteScalar();
                    }

                    if (res != null)
                    {
                        maTG = Convert.ToInt32(res);
                        // Load lại combobox để cập nhật tên vừa thêm (cho lần sau)
                        LoadDataComboboxes();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm tác giả mới: " + ex.Message);
                    return;
                }
            }

            // THÊM VÀO GIỎ HÀNG (Cart)
            _cart.Add(new ChiTietPhieuNhap
            {
                MaSach = 0, // Sách mới chưa có ID
                TenSach =  txtTenSachNew.Text.Trim(),
                SoLuong = (int)numSLNew.Value,
                DonGiaNhap = numGiaNew.Value,
                IsNewBook = true,

                // Thông tin để Insert Sách sau này
                MaTL = (int)cboTLNew.SelectedValue,
                MaTG = maTG, // Dùng ID tác giả vừa xử lý ở trên
                TenTL = cboTLNew.Text,
                TenTG = tenTG
            });

            // Reset form nhập
            txtTenSachNew.Clear();
            numSLNew.Value = 1;
            cboTGNew.Text = ""; // Reset ô tác giả

            RefreshCart();
        }
        private void BtnXoaDong_Click(object sender, EventArgs e)
        {
            if (dgvNhap.CurrentRow != null)
            {
                _cart.RemoveAt(dgvNhap.CurrentRow.Index);
                RefreshCart();
            }
        }

        private void RefreshCart()
        {
            dgvNhap.DataSource = null;
            dgvNhap.DataSource = _cart;

            string[] hideCols = { "MaPN", "MaSach", "IsNewBook", "MaTL", "MaTG", "TenTL", "TenTG" };
            foreach (string col in hideCols)
                if (dgvNhap.Columns[col] != null) dgvNhap.Columns[col].Visible = false;

            // --- ĐÃ SỬA: Hiển thị cột DonGiaNhap ---
            if (dgvNhap.Columns["DonGiaNhap"] != null)
            {
                dgvNhap.Columns["DonGiaNhap"].HeaderText = "Giá Nhập";
                dgvNhap.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
            }

            if (dgvNhap.Columns["ThanhTien"] != null) dgvNhap.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            lblTongTien.Text = "Tổng: " + _cart.Sum(x => x.ThanhTien).ToString("N0") + " VNĐ";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) { MessageBox.Show("Giỏ hàng trống!"); return; }
            if (string.IsNullOrWhiteSpace(txtNCC.Text)) { MessageBox.Show("Nhập NCC!"); return; }

            try
            {
                PhieuNhap pn = new PhieuNhap
                {
                    MaNV = Session.CurrentUser.MaNV,
                    NhaCungCap = txtNCC.Text,
                    GhiChu = txtNote.Text,
                    TongTien = _cart.Sum(x => x.ThanhTien)
                };

                int newID;
                if (_nhapService.NhapKho(pn, _cart, out newID))
                {
                    MessageBox.Show($"Nhập kho thành công! Mã phiếu: {newID}");

                    _cart.Clear();
                    RefreshCart();
                    txtNCC.Clear();
                    txtNote.Clear();

                    LoadLichSu();
                    LoadDataComboboxes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}