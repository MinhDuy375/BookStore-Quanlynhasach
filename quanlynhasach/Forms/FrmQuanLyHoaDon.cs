using System;
using System.Data;
using System.Windows.Forms;
using QuanLyNhaSach.Services;
using QuanLyNhaSach.Utils;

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
            if (dgvInvoices.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!");
                return;
            }

            // Lấy thông tin dòng hiện tại an toàn
            if (dgvInvoices.CurrentRow.DataBoundItem is DataRowView rowView)
            {
                int maHD = Convert.ToInt32(rowView["MaHD"]);

                // Lấy chi tiết hóa đơn từ Database
                var dtDetails = _service.GetInvoiceDetail(maHD);

                SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF Files|*.pdf", FileName = $"HoaDon_{maHD}.pdf" };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportHelper.ExportInvoicePdf(rowView.Row, dtDetails, sfd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi tạo PDF: " + ex.Message);
                    }
                }
            }
        }
    }
}