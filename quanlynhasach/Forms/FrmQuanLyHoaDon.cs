using System;
using System.Data;
using System.Windows.Forms;
using QuanLyNhaSach.Services;
using QuanLyNhaSach.Utils;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.IO;

namespace quanlynhasach.Forms
{
    public partial class FrmQuanLyHoaDon : Form
    {
        // Service và biến dữ liệu
        private readonly InvoiceService _service = new InvoiceService();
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
        // Hàm phụ trợ: Đọc số tiền thành chữ tiếng Việt
        private string DocTienBangChu(decimal soTien)
        {
            if (soTien == 0) return "Không đồng";
            string[] donVi = { "", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ" };
            string chuoiTien = "";
            int i = 0;
            long so = (long)soTien;

            while (so > 0)
            {
                int baSo = (int)(so % 1000);
                if (baSo > 0)
                {
                    string chuoiBaSo = DocBaSo(baSo);
                    chuoiTien = chuoiBaSo + " " + donVi[i] + " " + chuoiTien;
                }
                so /= 1000;
                i++;
            }
            // Xóa khoảng trắng thừa và viết hoa chữ cái đầu
            chuoiTien = chuoiTien.Trim();
            return chuoiTien.Substring(0, 1).ToUpper() + chuoiTien.Substring(1) + " đồng chẵn";
        }

        // Hàm con của hàm đọc tiền
        private string DocBaSo(int baSo)
        {
            string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string ketQua = "";
            int tram = baSo / 100;
            int chuc = (baSo % 100) / 10;
            int donVi = baSo % 10;

            if (tram > 0 || (tram == 0 && ketQua != "")) ketQua += chuSo[tram] + " trăm";
            if (chuc > 0)
            {
                if (chuc == 1) ketQua += " mười";
                else ketQua += " " + chuSo[chuc] + " mươi";
            }
            else if (tram > 0 && donVi > 0) ketQua += " lẻ";

            if (donVi > 0)
            {
                if (donVi == 1 && chuc > 1) ketQua += " mốt";
                else if (donVi == 5 && chuc > 0) ketQua += " lăm";
                else ketQua += " " + chuSo[donVi];
            }
            return ketQua;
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

                // (Tùy chọn) Xóa file sau khi xem xong nếu muốn tiết kiệm ổ cứng
                // Nhưng thường thì cứ để đó cũng không sao vì là thư mục Temp
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}