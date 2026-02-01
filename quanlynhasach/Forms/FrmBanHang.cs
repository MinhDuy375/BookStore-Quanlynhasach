using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        private List<CartItem> _gioHang = new List<CartItem>();
        private bool _isUpdatingSelection = false; // Flag để tránh recursive events

        private SplitContainer splitContainer;
        private DataGridView dgvSach, dgvGioHang;
        private TextBox txtTimKiem;
        private ComboBox cboLocTheLoai;
        private Label lblTongTien;
        private Button btnThanhToan, btnXoaKhoiGio, btnRefresh;
        private ComboBox cboPhuongThuc;
        private NumericUpDown numSoLuongEdit;

        public FrmBanHang()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Bán Hàng - Thu Ngân";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(240, 240, 245);

            // ========== SPLIT CONTAINER: 70% - 30% ==========
            splitContainer = new SplitContainer();
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Orientation = Orientation.Vertical;
            splitContainer.SplitterDistance = (int)(this.ClientSize.Width * 0.7);
            splitContainer.IsSplitterFixed = true; // Lock splitter
            splitContainer.SplitterWidth = 3;
            splitContainer.BackColor = Color.FromArgb(200, 200, 210);
            splitContainer.Panel1.Padding = new Padding(5);
            splitContainer.Panel2.Padding = new Padding(5);

            // ========== PANEL TRÁI: DANH SÁCH SÁCH ==========
            Panel pnlLeftTop = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10)
            };

            // Tạo border cho panel top
            pnlLeftTop.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, pnlLeftTop.ClientRectangle,
                    Color.FromArgb(220, 220, 230), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 230), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 230), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 230), 1, ButtonBorderStyle.Solid);
            };

            Label lblTim = new Label()
            {
                Text = "🔍 Tìm kiếm:",
                Location = new Point(15, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            txtTimKiem = new TextBox()
            {
                Location = new Point(120, 18),
                Width = 280,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtTimKiem.TextChanged += (s, e) => SearchSach();

            Label lblLoc = new Label()
            {
                Text = "📚 Danh mục:",
                Location = new Point(420, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            cboLocTheLoai = new ComboBox()
            {
                Location = new Point(540, 18),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat
            };
            cboLocTheLoai.SelectedIndexChanged += (s, e) => SearchSach();

            // Nút Refresh
            btnRefresh = new Button()
            {
                Text = "🔄 Làm mới",
                Location = new Point(780, 16),
                Width = 110,
                Height = 35,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += BtnRefresh_Click;

            pnlLeftTop.Controls.AddRange(new Control[] { lblTim, txtTimKiem, lblLoc, cboLocTheLoai, btnRefresh });

            // DataGridView Sách
            dgvSach = new DataGridView();
            dgvSach.Dock = DockStyle.Fill;
            dgvSach.BackgroundColor = Color.White;
            dgvSach.BorderStyle = BorderStyle.None;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.AllowUserToAddRows = false;
            dgvSach.AllowUserToDeleteRows = false;
            dgvSach.ReadOnly = true;
            dgvSach.RowHeadersVisible = false;
            dgvSach.GridColor = Color.FromArgb(230, 230, 240);
            dgvSach.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 252);
            dgvSach.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvSach.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvSach.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvSach.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSach.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvSach.ColumnHeadersHeight = 40;
            dgvSach.RowTemplate.Height = 35;
            dgvSach.EnableHeadersVisualStyles = false;
            dgvSach.CellDoubleClick += DgvSach_CellDoubleClick;

            Panel pnlLeftContainer = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White };
            pnlLeftContainer.Controls.Add(dgvSach);

            splitContainer.Panel1.BackColor = Color.FromArgb(240, 240, 245);
            splitContainer.Panel1.Controls.Add(pnlLeftContainer);
            splitContainer.Panel1.Controls.Add(pnlLeftTop);

            // ========== PANEL PHẢI: GIỎ HÀNG ==========
            Panel pnlRightTop = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(46, 204, 113)
            };

            Label lblGioHang = new Label()
            {
                Text = "🛒 GIỎ HÀNG",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlRightTop.Controls.Add(lblGioHang);

            dgvGioHang = new DataGridView();
            dgvGioHang.Dock = DockStyle.Fill;
            dgvGioHang.BackgroundColor = Color.White;
            dgvGioHang.BorderStyle = BorderStyle.None;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.AllowUserToDeleteRows = false;
            dgvGioHang.ReadOnly = true;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.MultiSelect = false;
            dgvGioHang.RowHeadersVisible = false;
            dgvGioHang.GridColor = Color.FromArgb(230, 230, 240);
            dgvGioHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 252);
            dgvGioHang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113);
            dgvGioHang.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvGioHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
            dgvGioHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvGioHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvGioHang.ColumnHeadersHeight = 30;
            dgvGioHang.RowTemplate.Height = 30;
            dgvGioHang.EnableHeadersVisualStyles = false;
            dgvGioHang.SelectionChanged += DgvGioHang_SelectionChanged;
            dgvGioHang.DataError += DgvGioHang_DataError;

            Panel pnlRightBottom = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 250,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };

            // Border cho panel bottom
            pnlRightBottom.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, pnlRightBottom.ClientRectangle,
                    Color.FromArgb(220, 220, 230), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 230), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 230), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(220, 220, 230), 1, ButtonBorderStyle.Solid);
            };

            GroupBox grpEdit = new GroupBox()
            {
                Text = " ⚙️ Điều chỉnh mục đã chọn ",
                Location = new Point(10, 8),
                Size = new Size(360, 80),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            Label lblSL = new Label()
            {
                Text = "Số lượng:",
                Location = new Point(15, 35),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F)
            };

            numSoLuongEdit = new NumericUpDown()
            {
                Location = new Point(90, 32),
                Width = 90,
                Minimum = 1,
                Maximum = 9999,
                TextAlign = HorizontalAlignment.Center,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };
            numSoLuongEdit.ValueChanged += NumSoLuongEdit_ValueChanged;

            btnXoaKhoiGio = new Button()
            {
                Text = "🗑️ Xóa",
                Location = new Point(200, 30),
                Width = 120,
                Height = 25,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnXoaKhoiGio.FlatAppearance.BorderSize = 0;
            btnXoaKhoiGio.Click += BtnXoaKhoiGio_Click;

            grpEdit.Controls.AddRange(new Control[] { lblSL, numSoLuongEdit, btnXoaKhoiGio });

            // Tổng tiền
            Panel pnlTotal = new Panel()
            {
                Location = new Point(10, 95),
                Size = new Size(360, 50),
                BackColor = Color.FromArgb(250, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSumTitle = new Label()
            {
                Text = "TỔNG CỘNG:",
                Location = new Point(15, 13),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                AutoSize = true
            };

            lblTongTien = new Label()
            {
                Text = "0 VNĐ",
                Location = new Point(150, 10),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43),
                AutoSize = true
            };

            pnlTotal.Controls.AddRange(new Control[] { lblSumTitle, lblTongTien });

            Label lblPT = new Label()
            {
                Text = "💳 Hình thức:",
                Location = new Point(15, 158),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            cboPhuongThuc = new ComboBox()
            {
                Location = new Point(130, 155),
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat
            };
            cboPhuongThuc.Items.AddRange(new string[] { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" });
            cboPhuongThuc.SelectedIndex = 0;

            btnThanhToan = new Button()
            {
                Text = "✓ THANH TOÁN (F9)",
                Location = new Point(10, 195),
                Width = 360,
                Height = 40,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.Click += BtnThanhToan_Click;

            // Hover effect
            btnThanhToan.MouseEnter += (s, e) => btnThanhToan.BackColor = Color.FromArgb(46, 204, 113);
            btnThanhToan.MouseLeave += (s, e) => btnThanhToan.BackColor = Color.FromArgb(39, 174, 96);

            pnlRightBottom.Controls.AddRange(new Control[] { grpEdit, pnlTotal, lblPT, cboPhuongThuc, btnThanhToan });

            Panel pnlGioHangContainer = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White };
            pnlGioHangContainer.Controls.Add(dgvGioHang);

            splitContainer.Panel2.BackColor = Color.FromArgb(240, 240, 245);
            splitContainer.Panel2.Controls.Add(pnlGioHangContainer);
            splitContainer.Panel2.Controls.Add(pnlRightTop);
            splitContainer.Panel2.Controls.Add(pnlRightBottom);

            this.Controls.Add(splitContainer);
            this.Load += FrmBanHang_Load;

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F9)
                    BtnThanhToan_Click(null, null);
                else if (e.KeyCode == Keys.F5)
                    BtnRefresh_Click(null, null);
            };
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            LoadComboboxTheLoai();
            SearchSach();
            RefreshGioHang();

            // Recalculate after maximize
            this.BeginInvoke((Action)(() =>
            {
                splitContainer.SplitterDistance = (int)(this.ClientSize.Width * 0.7);
            }));
        }

        private void DgvGioHang_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Chặn lỗi "Index 0 does not have a value"
            e.Cancel = true;
        }

        private void LoadComboboxTheLoai()
        {
            try
            {
                DataTable dtTL = _service.GetTheLoai();
                DataRow drAll = dtTL.NewRow();
                drAll["MaTL"] = -1;
                drAll["TenTL"] = "--- Tất cả ---";
                dtTL.Rows.InsertAt(drAll, 0);

                cboLocTheLoai.DisplayMember = "TenTL";
                cboLocTheLoai.ValueMember = "MaTL";
                cboLocTheLoai.DataSource = dtTL;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            if (cboLocTheLoai.Items.Count > 0)
                cboLocTheLoai.SelectedIndex = 0;
            SearchSach();
        }

        private void SearchSach()
        {
            try
            {
                string key = txtTimKiem.Text.Trim();
                int maTL = cboLocTheLoai.SelectedValue != null ? Convert.ToInt32(cboLocTheLoai.SelectedValue) : -1;

                dgvSach.DataSource = _service.SearchSach(key, maTL);

                if (dgvSach.Columns["MaSach"] != null)
                    dgvSach.Columns["MaSach"].Visible = false;

                if (dgvSach.Columns["TenSach"] != null)
                    dgvSach.Columns["TenSach"].HeaderText = "Tên Sách";

                if (dgvSach.Columns["GiaBan"] != null)
                {
                    dgvSach.Columns["GiaBan"].HeaderText = "Giá Bán";
                    dgvSach.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
                    dgvSach.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (dgvSach.Columns["SoLuongTon"] != null)
                {
                    dgvSach.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
                    dgvSach.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (dgvSach.Columns["TenTL"] != null)
                    dgvSach.Columns["TenTL"].HeaderText = "Thể Loại";

                if (dgvSach.Columns["TenTG"] != null)
                    dgvSach.Columns["TenTG"].HeaderText = "Tác Giả";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSach_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];

                int maSach = Convert.ToInt32(row.Cells["MaSach"].Value);
                string tenSach = row.Cells["TenSach"].Value?.ToString() ?? "";
                decimal giaBan = Convert.ToDecimal(row.Cells["GiaBan"].Value);
                int tonKho = Convert.ToInt32(row.Cells["SoLuongTon"].Value);

                if (tonKho <= 0)
                {
                    MessageBox.Show("Sách này hiện đã hết hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var item = _gioHang.FirstOrDefault(x => x.MaSach == maSach);
                if (item != null)
                {
                    if (item.SoLuong < tonKho)
                    {
                        item.SoLuong++;
                    }
                    else
                    {
                        MessageBox.Show("Số lượng trong giỏ đã đạt mức tối đa kho có.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    _gioHang.Add(new CartItem()
                    {
                        MaSach = maSach,
                        TenSach = tenSach,
                        DonGia = giaBan,
                        SoLuong = 1
                    });
                }

                RefreshGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm vào giỏ hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvGioHang_SelectionChanged(object sender, EventArgs e)
        {
            // Tránh recursive calls
            if (_isUpdatingSelection) return;

            try
            {
                // Kiểm tra giỏ hàng trống
                if (_gioHang.Count == 0)
                {
                    numSoLuongEdit.Value = 1;
                    return;
                }

                // Kiểm tra có dòng được chọn không
                if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.Index < 0)
                {
                    numSoLuongEdit.Value = 1;
                    return;
                }

                int currentIndex = dgvGioHang.CurrentRow.Index;

                // Kiểm tra index hợp lệ
                if (currentIndex >= 0 && currentIndex < _gioHang.Count)
                {
                    _isUpdatingSelection = true;

                    numSoLuongEdit.ValueChanged -= NumSoLuongEdit_ValueChanged;
                    numSoLuongEdit.Value = _gioHang[currentIndex].SoLuong;
                    numSoLuongEdit.ValueChanged += NumSoLuongEdit_ValueChanged;

                    _isUpdatingSelection = false;
                }
            }
            catch
            {
                // Bỏ qua lỗi binding tạm thời
            }
        }

        private void NumSoLuongEdit_ValueChanged(object sender, EventArgs e)
        {
            // Tránh recursive calls
            if (_isUpdatingSelection) return;

            // Kiểm tra giỏ hàng trống
            if (_gioHang.Count == 0)
                return;

            // Kiểm tra có dòng được chọn không
            if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.Index < 0)
                return;

            int index = dgvGioHang.CurrentRow.Index;

            // Kiểm tra index hợp lệ
            if (index < 0 || index >= _gioHang.Count)
                return;

            try
            {
                _isUpdatingSelection = true;

                int newQty = (int)numSoLuongEdit.Value;
                _gioHang[index].SoLuong = newQty;

                RefreshGioHang();
            }
            finally
            {
                _isUpdatingSelection = false;
            }
        }

        private void BtnXoaKhoiGio_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvGioHang.CurrentRow == null || dgvGioHang.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa khỏi giỏ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvGioHang.CurrentRow.Index;

            if (index >= 0 && index < _gioHang.Count)
            {
                try
                {
                    string tenSach = _gioHang[index].TenSach;
                    var confirmResult = MessageBox.Show(
                        $"Bạn có chắc muốn xóa \"{tenSach}\" khỏi giỏ hàng?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirmResult == DialogResult.Yes)
                    {
                        _isUpdatingSelection = true;
                        _gioHang.RemoveAt(index);
                        RefreshGioHang();
                        _isUpdatingSelection = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _isUpdatingSelection = false;
                }
            }
        }

        private void RefreshGioHang()
        {
            try
            {
                _isUpdatingSelection = true;

                // Gỡ bỏ event handler tạm thời
                dgvGioHang.SelectionChanged -= DgvGioHang_SelectionChanged;

                int savedIndex = -1;
                if (dgvGioHang.CurrentRow != null && dgvGioHang.CurrentRow.Index >= 0)
                {
                    savedIndex = dgvGioHang.CurrentRow.Index;
                }

                // Clear và rebind
                dgvGioHang.DataSource = null;

                if (_gioHang.Count > 0)
                {
                    var bindingList = new BindingList<CartItem>(_gioHang);
                    dgvGioHang.DataSource = bindingList;
                    FormatGridGioHang();

                    // *** QUAN TRỌNG: Đợi DataGridView render xong ***
                    dgvGioHang.Refresh();

                    // Chọn lại dòng an toàn hơn
                    int toSelect = 0;
                    if (savedIndex >= 0 && savedIndex < _gioHang.Count)
                    {
                        toSelect = savedIndex;
                    }
                    else if (savedIndex >= _gioHang.Count && _gioHang.Count > 0)
                    {
                        toSelect = _gioHang.Count - 1;
                    }

                    // Đảm bảo index hợp lệ và có cột visible trước khi set
                    if (toSelect >= 0 && toSelect < dgvGioHang.Rows.Count && dgvGioHang.Columns.Count > 0)
                    {
                        dgvGioHang.ClearSelection();

                        // Tìm cột visible đầu tiên
                        int visibleColIndex = 0;
                        for (int i = 0; i < dgvGioHang.Columns.Count; i++)
                        {
                            if (dgvGioHang.Columns[i].Visible)
                            {
                                visibleColIndex = i;
                                break;
                            }
                        }

                        // Set CurrentCell vào cột visible
                        dgvGioHang.CurrentCell = dgvGioHang.Rows[toSelect].Cells[visibleColIndex];
                        dgvGioHang.Rows[toSelect].Selected = true;

                        // Cập nhật NumericUpDown
                        numSoLuongEdit.ValueChanged -= NumSoLuongEdit_ValueChanged;
                        numSoLuongEdit.Value = _gioHang[toSelect].SoLuong;
                        numSoLuongEdit.ValueChanged += NumSoLuongEdit_ValueChanged;
                    }
                }
                else
                {
                    // Giỏ hàng trống - reset về mặc định
                    dgvGioHang.ClearSelection();
                    numSoLuongEdit.ValueChanged -= NumSoLuongEdit_ValueChanged;
                    numSoLuongEdit.Value = 1;
                    numSoLuongEdit.ValueChanged += NumSoLuongEdit_ValueChanged;
                }

                // Cập nhật tổng tiền
                decimal tongTien = _gioHang.Sum(x => x.ThanhTien);
                lblTongTien.Text = tongTien.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                // Bỏ qua lỗi không quan trọng về UI binding
                System.Diagnostics.Debug.WriteLine("RefreshGioHang error: " + ex.Message);
            }
            finally
            {
                // Gắn lại event handler
                dgvGioHang.SelectionChanged += DgvGioHang_SelectionChanged;
                _isUpdatingSelection = false;
            }
        }

        private void FormatGridGioHang()
        {
            if (dgvGioHang.Columns["MaSach"] != null)
                dgvGioHang.Columns["MaSach"].Visible = false;

            if (dgvGioHang.Columns["TenSach"] != null)
            {
                dgvGioHang.Columns["TenSach"].HeaderText = "Tên Sách";
                dgvGioHang.Columns["TenSach"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dgvGioHang.Columns["SoLuong"] != null)
            {
                dgvGioHang.Columns["SoLuong"].HeaderText = "SL";
                dgvGioHang.Columns["SoLuong"].Width = 60;
                dgvGioHang.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvGioHang.Columns["DonGia"] != null)
            {
                dgvGioHang.Columns["DonGia"].HeaderText = "Đơn Giá";
                dgvGioHang.Columns["DonGia"].Width = 120;
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvGioHang.Columns["ThanhTien"] != null)
            {
                dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                dgvGioHang.Columns["ThanhTien"].Width = 130;
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống, vui lòng chọn sách trước khi thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Phiên đăng nhập không hợp lệ hoặc đã hết hạn. Vui lòng đăng nhập lại.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal tongTien = _gioHang.Sum(x => x.ThanhTien);
            string phuongThuc = cboPhuongThuc.SelectedItem?.ToString() ?? "Tiền mặt";

            // Xác nhận thanh toán
            var confirmResult = MessageBox.Show(
                $"Xác nhận thanh toán?\n\nTổng tiền: {tongTien:N0} VNĐ\nPhương thức: {phuongThuc}",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult != DialogResult.Yes)
                return;

            if (phuongThuc == "Chuyển khoản" || phuongThuc == "Thẻ tín dụng")
            {
                FrmQRThanhToan frmQR = new FrmQRThanhToan(tongTien, phuongThuc);
                if (frmQR.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            try
            {
                int maNV = Session.CurrentUser.MaNV;
                int newID;
                bool result = _service.ThanhToan(maNV, _gioHang, phuongThuc, tongTien, out newID);

                if (result)
                {
                    MessageBox.Show(
                        $"✓ Thanh toán thành công!\n\nMã hóa đơn: #{newID}\nTổng tiền: {tongTien:N0} VNĐ\nPhương thức: {phuongThuc}",
                        "Hoàn tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    _isUpdatingSelection = true;
                    _gioHang.Clear();
                    RefreshGioHang();
                    SearchSach();
                    _isUpdatingSelection = false;
                }
                else
                {
                    MessageBox.Show("Có lỗi xảy ra trong quá trình lưu hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}