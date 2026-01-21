using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhaSach.Services;

namespace QuanLyNhaSach.Forms
{
    public partial class FrmSach : Form
    {
        // Service
        private SachService _service = new SachService();

        // Controls
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuQuayLai;

        private DataGridView dgvSach;
        private TextBox txtTenSach, txtGia, txtID;
        private ComboBox cboTheLoai, cboTacGia;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private Label lblTen, lblTL, lblTG, lblGia;

        public FrmSach()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Setup Form
            this.Size = new Size(900, 650);
            this.Text = "Quản lý Sách";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.KeyPreview = true; // Cho phép Form nhận phím trước các control con
            this.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Escape) this.Close();
            };

            // --- 2. MENU ---
            this.menuStrip1 = new MenuStrip();
            this.mnuHeThong = new ToolStripMenuItem() { Text = "Chức năng" };

            this.mnuQuayLai = new ToolStripMenuItem() { Text = "Quay lại trang chủ (Esc)" };
            this.mnuQuayLai.Click += (s, e) => this.Close();

            this.mnuHeThong.DropDownItems.Add(this.mnuQuayLai);
            this.menuStrip1.Items.Add(this.mnuHeThong);


            // Hàng 1
            lblTen = new Label() { Text = "Tên Sách:", Location = new Point(20, 50), AutoSize = true };
            txtTenSach = new TextBox() { Location = new Point(100, 50), Width = 300 };

            lblGia = new Label() { Text = "Giá bán:", Location = new Point(450, 50), AutoSize = true };
            txtGia = new TextBox() { Location = new Point(520, 50), Width = 150 };

            // Hàng 2
            lblTL = new Label() { Text = "Thể loại:", Location = new Point(20, 90), AutoSize = true };
            cboTheLoai = new ComboBox() { Location = new Point(100, 90), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            lblTG = new Label() { Text = "Tác giả:", Location = new Point(450, 90), AutoSize = true };
            cboTacGia = new ComboBox() { Location = new Point(520, 90), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            txtID = new TextBox() { Visible = false };

            // Buttons
            btnThem = new Button() { Text = "Thêm", Location = new Point(100, 140), Width = 80, BackColor = Color.LightBlue };
            btnSua = new Button() { Text = "Sửa", Location = new Point(190, 140), Width = 80, BackColor = Color.LightYellow };
            btnXoa = new Button() { Text = "Xóa", Location = new Point(280, 140), Width = 80, BackColor = Color.LightPink };
            btnLamMoi = new Button() { Text = "Làm mới", Location = new Point(370, 140), Width = 80 };

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => ResetForm();

            // DataGridView
            dgvSach = new DataGridView();
            dgvSach.Location = new Point(20, 190);
            dgvSach.Size = new Size(840, 380);
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.AllowUserToAddRows = false;
            dgvSach.ReadOnly = true;
            dgvSach.MultiSelect = false;
            dgvSach.CellClick += DgvSach_CellClick;

            this.Controls.AddRange(new Control[] {
                menuStrip1,
                lblTen, txtTenSach, lblGia, txtGia, lblTL, cboTheLoai, lblTG, cboTacGia,
                btnThem, btnSua, btnXoa, btnLamMoi, dgvSach, txtID
            });

            this.MainMenuStrip = this.menuStrip1;
            this.Load += FrmSach_Load;
        }

        private void FrmSach_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
            LoadGridData();
        }

        private void LoadComboBoxData()
        {
            cboTheLoai.DataSource = _service.GetTheLoai();
            cboTheLoai.DisplayMember = "TenTL";
            cboTheLoai.ValueMember = "MaTL";
            cboTheLoai.SelectedIndex = -1;

            cboTacGia.DataSource = _service.GetTacGia();
            cboTacGia.DisplayMember = "TenTG";
            cboTacGia.ValueMember = "MaTG";
            cboTacGia.SelectedIndex = -1;
        }

        private void LoadGridData()
        {
            dgvSach.DataSource = _service.GetAll();
            if (dgvSach.Columns.Count > 0)
            {
                string[] colsToHide = { "MaSach", "MaTL", "MaTG", "MaNXB", "MaVach", "NamXB", "GiaNhap", "AnhBia", "MoTa", "TrangThai" };
                foreach (string colName in colsToHide)
                {
                    if (dgvSach.Columns[colName] != null) dgvSach.Columns[colName].Visible = false;
                }

                if (dgvSach.Columns["TenSach"] != null) dgvSach.Columns["TenSach"].HeaderText = "Tên Sách";
                if (dgvSach.Columns["GiaBan"] != null)
                {
                    dgvSach.Columns["GiaBan"].HeaderText = "Giá Bán";
                    dgvSach.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                }
                if (dgvSach.Columns["SoLuongTon"] != null) dgvSach.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
                if (dgvSach.Columns["TenTL"] != null) dgvSach.Columns["TenTL"].HeaderText = "Thể Loại";
                if (dgvSach.Columns["TenTG"] != null) dgvSach.Columns["TenTG"].HeaderText = "Tác Giả";
            }
        }

        private void DgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSach.Rows.Count)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtID.Text = row.Cells["MaSach"].Value?.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value?.ToString();

                if (row.Cells["GiaBan"].Value != null)
                {
                    decimal gia = Convert.ToDecimal(row.Cells["GiaBan"].Value);
                    txtGia.Text = gia.ToString("0");
                }

                if (row.Cells["MaTL"].Value != DBNull.Value)
                    cboTheLoai.SelectedValue = row.Cells["MaTL"].Value;

                if (row.Cells["MaTG"].Value != DBNull.Value)
                    cboTacGia.SelectedValue = row.Cells["MaTG"].Value;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    _service.Add(txtTenSach.Text.Trim(), Convert.ToInt32(cboTheLoai.SelectedValue), Convert.ToInt32(cboTacGia.SelectedValue), decimal.Parse(txtGia.Text));
                    MessageBox.Show("Thêm thành công!"); LoadGridData(); ResetForm();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Chưa chọn sách!"); return; }
            try
            {
                if (ValidateInput())
                {
                    _service.Update(int.Parse(txtID.Text), txtTenSach.Text.Trim(), Convert.ToInt32(cboTheLoai.SelectedValue), Convert.ToInt32(cboTacGia.SelectedValue), decimal.Parse(txtGia.Text));
                    MessageBox.Show("Sửa thành công!"); LoadGridData(); ResetForm();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text)) { MessageBox.Show("Chưa chọn sách!"); return; }
            if (MessageBox.Show("Xóa sách này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.Delete(int.Parse(txtID.Text)); LoadGridData(); ResetForm();
            }
        }

        private void ResetForm()
        {
            txtID.Clear(); txtTenSach.Clear(); txtGia.Clear();
            cboTheLoai.SelectedIndex = -1; cboTacGia.SelectedIndex = -1; txtTenSach.Focus();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTenSach.Text)) { MessageBox.Show("Nhập tên sách!"); return false; }
            if (cboTheLoai.SelectedValue == null) { MessageBox.Show("Chọn thể loại!"); return false; }
            if (cboTacGia.SelectedValue == null) { MessageBox.Show("Chọn tác giả!"); return false; }
            if (!decimal.TryParse(txtGia.Text, out decimal g) || g < 0) { MessageBox.Show("Giá sai!"); return false; }
            return true;
        }
    }
}