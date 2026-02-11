using System;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyNhaSach.Data;

namespace QuanLyNhaSach.Services
{
    public class InvoiceService
    {
        // Lấy danh sách hóa đơn có lọc
        public DataTable GetInvoices(DateTime fromDate, DateTime toDate, string keyword, string paymentMethod)
        {
            string sql = @"SELECT h.MaHD, h.NgayLap, nv.HoTen AS NhanVien, kh.HoTen AS KhachHang, 
                                  h.TongTien, h.PhuongThucThanhToan, h.TrangThai, h.GhiChu
                           FROM hoadon h
                           LEFT JOIN nhanvien nv ON h.MaNV = nv.MaNV
                           LEFT JOIN khachhang kh ON h.MaKH = kh.MaKH
                           WHERE (h.NgayLap BETWEEN @From AND @To)";

            if (!string.IsNullOrEmpty(keyword))
            {
                sql += " AND (h.MaHD LIKE @Key OR kh.HoTen LIKE @Key)";
            }

            if (paymentMethod != "Tất cả")
            {
                sql += " AND h.PhuongThucThanhToan = @Method";
            }

            sql += " ORDER BY h.NgayLap DESC";

            return Database.Query(sql,
                new MySqlParameter("@From", fromDate.Date), // Đầu ngày
                new MySqlParameter("@To", toDate.Date.AddDays(1).AddTicks(-1)), // Cuối ngày
                new MySqlParameter("@Key", "%" + keyword + "%"),
                new MySqlParameter("@Method", paymentMethod)
            );
        }

        // Lấy chi tiết của 1 hóa đơn cụ thể (để in/xem)
        public DataTable GetInvoiceDetail(int maHD)
        {
            string sql = @"SELECT s.TenSach, c.SoLuong, c.DonGia, c.ThanhTien 
                           FROM chitiethoadon c
                           JOIN sach s ON c.MaSach = s.MaSach
                           WHERE c.MaHD = @MaHD";
            return Database.Query(sql, new MySqlParameter("@MaHD", maHD));
        }
    }
}