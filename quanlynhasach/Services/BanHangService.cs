using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyNhaSach.Models;
using QuanLyNhaSach.Data;

namespace QuanLyNhaSach.Services
{
    public class BanHangService
    {
        // Lấy danh sách thể loại để đổ vào ComboBox lọc
        public DataTable GetTheLoai()
        {
            return Database.Query("SELECT * FROM TheLoai");
        }

        // Tìm kiếm kết hợp từ khóa và mã thể loại
        public DataTable SearchSach(string keyword, int maTL = -1)
        {
            string sql = @"
                SELECT MaSach, TenSach, GiaBan, SoLuongTon, TheLoai.TenTL 
                FROM Sach 
                JOIN TheLoai ON Sach.MaTL = TheLoai.MaTL
                WHERE Sach.TrangThai = 1 
                  AND (TenSach LIKE @Key OR MaVach LIKE @Key)";

            List<MySqlParameter> parameters = new List<MySqlParameter>();
            parameters.Add(new MySqlParameter("@Key", "%" + keyword + "%"));

            // Nếu maTL > 0 tức là có chọn lọc theo thể loại
            if (maTL > 0)
            {
                sql += " AND Sach.MaTL = @MaTL";
                parameters.Add(new MySqlParameter("@MaTL", maTL));
            }

            return Database.Query(sql, parameters.ToArray());
        }

        // Giữ nguyên hàm ThanhToan (Lưu ý: Đã giữ lại code trừ kho trong C#, bạn nhớ xóa Trigger trong DB nhé)
        public bool ThanhToan(int maNV, List<CartItem> gioHang, string hinhThucTT, decimal tongTien, out int maHDMoi)
        {
            maHDMoi = -1;
            using (var conn = DbContext.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Tạo Hóa Đơn
                        string sqlHD = @"INSERT INTO HoaDon(NgayLap, MaNV, TongTien, GhiChu) 
                                         VALUES(NOW(), @MaNV, @TongTien, @GhiChu);
                                         SELECT LAST_INSERT_ID();";

                        MySqlCommand cmdHD = new MySqlCommand(sqlHD, conn, trans);
                        cmdHD.Parameters.AddWithValue("@MaNV", maNV);
                        cmdHD.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdHD.Parameters.AddWithValue("@GhiChu", "TT: " + hinhThucTT);

                        maHDMoi = Convert.ToInt32(cmdHD.ExecuteScalar());

                        // 2. Lưu Chi Tiết & Trừ Kho
                        foreach (var item in gioHang)
                        {
                            string sqlCT = @"INSERT INTO ChiTietHoaDon(MaHD, MaSach, SoLuong, DonGia, ThanhTien)
                                             VALUES(@MaHD, @MaSach, @SL, @Gia, @ThanhTien)";
                            MySqlCommand cmdCT = new MySqlCommand(sqlCT, conn, trans);
                            cmdCT.Parameters.AddWithValue("@MaHD", maHDMoi);
                            cmdCT.Parameters.AddWithValue("@MaSach", item.MaSach);
                            cmdCT.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdCT.Parameters.AddWithValue("@Gia", item.DonGia);
                            cmdCT.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                            cmdCT.ExecuteNonQuery();

                            // Trừ tồn kho tại đây
                            string sqlUpdateKho = "UPDATE Sach SET SoLuongTon = SoLuongTon - @SL WHERE MaSach = @MaSach";
                            MySqlCommand cmdKho = new MySqlCommand(sqlUpdateKho, conn, trans);
                            cmdKho.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdKho.Parameters.AddWithValue("@MaSach", item.MaSach);
                            cmdKho.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}