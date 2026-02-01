using System;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyNhaSach.Data;

namespace QuanLyNhaSach.Services
{
    public class ReportService
    {
        // 1. Lấy Doanh thu & Lợi nhuận theo thời gian (Line Chart)
        public DataTable GetRevenueAndProfit(DateTime from, DateTime to)
        {
            // Lợi nhuận ước tính = (Giá Bán - Giá Nhập TB từ bảng Sách) * Số lượng
            string sql = @"
                SELECT 
                    DATE(hd.NgayLap) as Ngay, 
                    COUNT(hd.MaHD) as SoDonHang,
                    SUM(hd.TongTien) as DoanhThu,
                    SUM(ct.SoLuong * (ct.DonGia - IFNULL(s.GiaNhap, 0))) as LoiNhuan
                FROM hoadon hd
                JOIN chitiethoadon ct ON hd.MaHD = ct.MaHD
                JOIN sach s ON ct.MaSach = s.MaSach
                WHERE hd.NgayLap BETWEEN @From AND @To
                GROUP BY DATE(hd.NgayLap)
                ORDER BY Ngay ASC";

            return Database.Query(sql,
                new MySqlParameter("@From", from),
                new MySqlParameter("@To", to));
        }

        // 2. Top Sách bán chạy (Bar Chart)
        public DataTable GetTopSellingBooks(DateTime from, DateTime to, int limit = 10)
        {
            string sql = @"
                SELECT s.TenSach, SUM(ct.SoLuong) as SoLuongBan, SUM(ct.ThanhTien) as DoanhSo
                FROM chitiethoadon ct
                JOIN hoadon hd ON ct.MaHD = hd.MaHD
                JOIN sach s ON ct.MaSach = s.MaSach
                WHERE hd.NgayLap BETWEEN @From AND @To
                GROUP BY s.MaSach
                ORDER BY SoLuongBan DESC
                LIMIT @Limit";

            return Database.Query(sql,
                new MySqlParameter("@From", from),
                new MySqlParameter("@To", to),
                new MySqlParameter("@Limit", limit));
        }

        // 3. Thống kê theo Thể loại (Pie Chart - Tỷ trọng doanh thu)
        public DataTable GetRevenueByGenre(DateTime from, DateTime to)
        {
            string sql = @"
                SELECT tl.TenTL, SUM(ct.ThanhTien) as DoanhThu
                FROM chitiethoadon ct
                JOIN hoadon hd ON ct.MaHD = hd.MaHD
                JOIN sach s ON ct.MaSach = s.MaSach
                JOIN theloai tl ON s.MaTL = tl.MaTL
                WHERE hd.NgayLap BETWEEN @From AND @To
                GROUP BY tl.MaTL";
            return Database.Query(sql, new MySqlParameter("@From", from), new MySqlParameter("@To", to));
        }

        // 4. Thống kê Tồn kho theo Thể loại (Pie Chart - Tỷ trọng kho)
        public DataTable GetInventoryByGenre()
        {
            string sql = @"
                SELECT tl.TenTL, SUM(s.SoLuongTon) as TongTon
                FROM sach s
                JOIN theloai tl ON s.MaTL = tl.MaTL
                GROUP BY tl.MaTL";
            return Database.Query(sql);
        }

        // 5. Cảnh báo: Sách sắp hết hàng (Số lượng < 10)
        public DataTable GetLowStockBooks(int threshold = 10)
        {
            string sql = @"SELECT MaSach, TenSach, SoLuongTon, GiaNhap FROM sach WHERE SoLuongTon <= @HanMuc ORDER BY SoLuongTon ASC";
            return Database.Query(sql, new MySqlParameter("@HanMuc", threshold));
        }

        // 6. Sách tồn kho lâu (Ví dụ: Nhập về nhưng không bán được cái nào trong khoảng thời gian chọn)
        // Logic: Sách có tồn > 0 VÀ Không xuất hiện trong hóa đơn nào trong khoảng thời gian này
        public DataTable GetStagnantBooks(DateTime from, DateTime to)
        {
            string sql = @"
                SELECT s.MaSach, s.TenSach, s.SoLuongTon, s.GiaNhap
                FROM sach s
                WHERE s.SoLuongTon > 0 
                AND s.MaSach NOT IN (
                    SELECT DISTINCT ct.MaSach 
                    FROM chitiethoadon ct 
                    JOIN hoadon hd ON ct.MaHD = hd.MaHD 
                    WHERE hd.NgayLap BETWEEN @From AND @To
                )";
            return Database.Query(sql, new MySqlParameter("@From", from), new MySqlParameter("@To", to));
        }

        // 7. Tổng hợp 3 chỉ số Dashboard
        public void GetDashboardStats(DateTime from, DateTime to, out decimal revenue, out decimal profit, out int orders)
        {
            DataTable dt = GetRevenueAndProfit(from, to);
            revenue = 0; profit = 0; orders = 0;
            if (dt.Rows.Count > 0)
            {
                // Dùng Compute của DataTable để tính tổng cột
                object sumRev = dt.Compute("SUM(DoanhThu)", "");
                object sumPro = dt.Compute("SUM(LoiNhuan)", "");
                object sumOrd = dt.Compute("SUM(SoDonHang)", "");

                revenue = sumRev != DBNull.Value ? Convert.ToDecimal(sumRev) : 0;
                profit = sumPro != DBNull.Value ? Convert.ToDecimal(sumPro) : 0;
                orders = sumOrd != DBNull.Value ? Convert.ToInt32(sumOrd) : 0;
            }
        }
    }
}