using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Windows.Forms;

namespace quanlynhasach.Forms
{
    public partial class FrmXemHoaDon : Form
    {
        private string _filePath;

        // Constructor nhận đường dẫn file PDF
        public FrmXemHoaDon(string filePath)
        {
            InitializeComponent();
            _filePath = filePath;

            // Cấu hình Form xem trước
            this.Text = "XEM TRƯỚC HÓA ĐƠN (PDF)";
            this.WindowState = FormWindowState.Maximized; // Tự phóng to toàn màn hình
        }

        // Sự kiện Form Load (Kích đúp vào tiêu đề Form ở Design để tạo hàm này)
        private async void FrmXemHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Khởi động trình duyệt ngầm (Bắt buộc với WebView2)
                await webViewPreview.EnsureCoreWebView2Async();

                // 2. Kiểm tra file có tồn tại không
                if (File.Exists(_filePath))
                {
                    // 3. Hiển thị file PDF
                    // WebView2 cần đường dẫn dạng file:///C:/Folder/File.pdf
                    webViewPreview.CoreWebView2.Navigate(_filePath);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy file PDF: " + _filePath);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị: " + ex.Message + "\n\n(Hãy đảm bảo máy tính đã cài 'Edge WebView2 Runtime')");
            }
        }
    }
}