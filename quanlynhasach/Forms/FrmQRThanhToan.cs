using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Net;

namespace QuanLyNhaSach.Forms
{
    public class FrmQRThanhToan : Form
    {
        private Button btnXacNhan;
        private PictureBox picQR;
        private Label lblHuongDan;

        public FrmQRThanhToan(decimal amount, string method)
        {
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cổng thanh toán: " + method;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblHuongDan = new Label()
            {
                Text = method == "Chuyển khoản" ? "Vui lòng quét mã QR bên dưới:" : "Vui lòng quẹt thẻ qua máy POS",
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12)
            };

            picQR = new PictureBox()
            {
                Size = new Size(300, 300),
                Location = new Point(40, 50),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Logic hiển thị ảnh
            if (method == "Chuyển khoản")
            {
                try
                {
                    // Sử dụng API VietQR để tạo mã giả lập (Thay số tài khoản của bạn vào nếu thích)
                    string url = $"https://img.vietqr.io/image/vietinbank-113366668888-compact.png?amount={amount}&addInfo=Thanh toan sach";
                    picQR.Load(url); // Load ảnh từ mạng
                }
                catch
                {
                    // Nếu không có mạng thì hiện khung trắng
                    picQR.BackColor = Color.White;
                }
            }
            else
            {
                // Giả lập thẻ tín dụng
                // Bạn có thể tải một ảnh icon thẻ về project resource
                picQR.BackColor = Color.LightGray; // Tạm để màu xám
                Label lblThe = new Label() { Text = "MÔ PHỎNG QUẸT THẺ", Parent = picQR, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            }

            btnXacNhan = new Button()
            {
                Text = "Đã nhận tiền / Giao dịch thành công",
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                Font = new Font("Arial", 11, FontStyle.Bold),
                DialogResult = DialogResult.OK // Bấm nút này sẽ trả về OK cho Form cha
            };

            this.Controls.Add(picQR);
            this.Controls.Add(lblHuongDan);
            this.Controls.Add(btnXacNhan);
        }
    }
}