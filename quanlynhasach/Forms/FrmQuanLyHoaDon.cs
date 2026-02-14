using quanlynhasach.Services;
using QuanLyNhaSach.Services;
using QuanLyNhaSach.Utils;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace quanlynhasach.Forms
{
    public partial class FrmQuanLyHoaDon : Form
    {
        // Service và biến dữ liệu
        private readonly InvoiceService _service = new InvoiceService();
        private readonly HoaDonService _hoaDonService = new HoaDonService();    
        private DataTable _currentData;

        public FrmQuanLyHoaDon()
        {
            InitializeComponent();
        }

        // Sự kiện Load Form
        private void FrmQuanLyHoaDon_Load(object sender, EventArgs e)
        {
            // Cài đặt ngày mặc định (Đầu tháng đến hiện tại)
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpTo.Value = DateTime.Now;

            // Chọn mặc định cái đầu tiên
            cboPayment.SelectedIndex = 0;

            // Tải dữ liệu lên lưới
            LoadData();
        }

        // Sự kiện nút Tìm kiếm
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // Hàm xử lý tải dữ liệu chung
        private void LoadData()
        {
            try
            {
                // Kiểm tra an toàn để tránh lỗi khi Form chưa load xong
                if (cboPayment.SelectedItem == null) return;

                string method = cboPayment.SelectedItem.ToString();
                if (string.IsNullOrEmpty(method)) method = "Tất cả";

                // Gọi Service lấy dữ liệu
                _currentData = _service.GetInvoices(dtpFrom.Value, dtpTo.Value, txtSearch.Text, method);
                dgvInvoices.DataSource = _currentData;
            }
            catch (Exception ex)
            {
                // MessageBox.Show("Lỗi: " + ex.Message); 
            }
        }

        // Sự kiện nút Xuất Excel
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = $"DS_HoaDon_{DateTime.Now:ddMMyyyy}.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string title = $"DANH SÁCH HÓA ĐƠN ({dtpFrom.Value:dd/MM} - {dtpTo.Value:dd/MM})";
                    ExportHelper.ExportToExcel(_currentData, sfd.FileName, title);
                    MessageBox.Show("Xuất Excel thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message);
                }
            }
        }

        // Sự kiện nút In PDF
        private void btnPrintPDF_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy DataTable đang hiển thị trên Grid (đã lọc theo ngày tháng/từ khóa)
                DataTable dt = (DataTable)dgvInvoices.DataSource;

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!");
                    return;
                }

                // 2. Chọn nơi lưu
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF Files|*.pdf";
                sfd.FileName = "DanhSachHoaDon.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // 3. Gọi hàm xuất PDF danh sách
                    ExportHelper.ExportListPdf(dt, sfd.FileName, "Danh Sách Hóa Đơn Bán Hàng");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvInvoices.Rows.Count) return;

            try
            {
                // 1. Lấy dữ liệu (Như cũ)
                int maHD = Convert.ToInt32(dgvInvoices.Rows[e.RowIndex].Cells["MaHD"].Value);
                var dtChiTiet = _service.GetInvoiceDetail(maHD);
                DataRow rHoaDon = ((DataRowView)dgvInvoices.Rows[e.RowIndex].DataBoundItem).Row;

                // 2. Tạo Document QuestPDF (Như cũ)
                var document = new InvoiceDocument(rHoaDon, dtChiTiet);

                // 3. Tạo đường dẫn file tạm
                // Mẹo: Lưu vào thư mục Temp của máy tính để không làm rác thư mục dự án
                string fileName = $"HoaDon_{maHD}_{DateTime.Now.Ticks}.pdf";
                string filePath = Path.Combine(Path.GetTempPath(), fileName);

                // 4. Xuất ra file PDF
                document.GeneratePdf(filePath);

                // 5. MỞ FORM PREVIEW (Thay thế QuestPDF.Previewer)
                FrmXemHoaDon frmPreview = new FrmXemHoaDon(filePath);
                frmPreview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            // Kiểm tra dòng hiện tại có hợp lệ và có dữ liệu không
            if (dgvInvoices.CurrentRow != null && dgvInvoices.CurrentRow.Cells["TrangThai"].Value != DBNull.Value)
            {
                try
                {
                    // Lấy trạng thái an toàn
                    int trangThai = Convert.ToInt32(dgvInvoices.CurrentRow.Cells["TrangThai"].Value);

                    // Chỉ bật nút Hủy nếu hóa đơn đang là 1 (Hoàn thành)
                    btnHuyHD.Enabled = (trangThai == 1);
                }
                catch
                {
                    btnHuyHD.Enabled = false;
                }
            }
            else
            {
                btnHuyHD.Enabled = false; // Tắt nút nếu click vào dòng trống
            }
        }
        private void dgvInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // 1. Kiểm tra dòng hợp lệ
            if (e.RowIndex < 0) return;

            // 2. Lấy giá trị cột "TrangThai" của dòng hiện tại
            var cellValue = dgvInvoices.Rows[e.RowIndex].Cells["TrangThai"].Value;

            // 3. Kiểm tra an toàn (tránh lỗi Null hoặc DBNull)
            if (cellValue != null && cellValue != DBNull.Value)
            {
                try
                {
                    int trangThai = Convert.ToInt32(cellValue);

                    // 4. Nếu trạng thái là 0 (Đã hủy)
                    if (trangThai == 0)
                    {
                        e.CellStyle.ForeColor = System.Drawing.Color.Red;
                        e.CellStyle.SelectionForeColor = System.Drawing.Color.Red;
                        e.CellStyle.Font = new System.Drawing.Font(dgvInvoices.Font, System.Drawing.FontStyle.Strikeout);
                    }

                    if (dgvInvoices.Columns[e.ColumnIndex].Name == "TrangThai")
                    {
                        if (trangThai == 0)
                        {
                            e.Value = "Đã Hủy";
                        }
                        else if (trangThai == 1)
                        {
                            e.Value = "Hoàn thành";
                        }
                        e.FormattingApplied = true;
                    }
                }
                catch
                {
                    // Nếu có lỗi ép kiểu thì bỏ qua
                }
            }
        }
        private void btnHuyHD_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra chọn dòng
            if (dgvInvoices.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để hủy!");
                return;
            }

            // 2. Lấy dữ liệu an toàn
            var row = dgvInvoices.CurrentRow;

            // Kiểm tra DBNull trước khi ép kiểu để tránh lỗi
            if (row.Cells["TrangThai"].Value == DBNull.Value) return;

            int maHD = Convert.ToInt32(row.Cells["MaHD"].Value);
            int trangThai = Convert.ToInt32(row.Cells["TrangThai"].Value);

            // 3. Logic nghiệp vụ
            if (trangThai == 0)
            {
                MessageBox.Show("Hóa đơn này đã được hủy rồi!");
                return;
            }

            // 4. Xác nhận
            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn HỦY hóa đơn #{maHD}?\nThao tác này sẽ hoàn trả số lượng sách vào kho và không thể hoàn tác!",
                                         "Xác nhận hủy hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // 5. Gọi Service
                    if (_hoaDonService.HuyHoaDon(maHD))
                    {
                        MessageBox.Show("Hủy hóa đơn và hoàn trả kho thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
    }
}