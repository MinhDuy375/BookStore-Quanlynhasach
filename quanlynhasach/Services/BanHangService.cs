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
        public DataTable GetSachBan()
        {
            string sql = @"
                SELECT MaSach, TenSach, GiaBan, SoLuongTon, TheLoai.TenTL 
                FROM Sach 
                JOIN TheLoai ON Sach.MaTL = TheLoai.MaTL
                WHERE Sach.TrangThai = 1 AND Sach.SoLuongTon > 0";
            return Database.Query(sql);
        }

        public DataTable SearchSach(string keyword)
        {
            string sql = @"
                SELECT MaSach, TenSach, GiaBan, SoLuongTon, TheLoai.TenTL 
                FROM Sach 
                JOIN TheLoai ON Sach.MaTL = TheLoai.MaTL
                WHERE Sach.TrangThai = 1 
                  AND (TenSach LIKE @Key OR MaVach LIKE @Key)";
            return Database.Query(sql, new MySqlParameter("@Key", "%" + keyword + "%"));
        }

        // 3. Xử lý Thanh toán (Transaction quan trọng)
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
                        // B1: Tạo Hóa Đơn
                        string sqlHD = @"INSERT INTO HoaDon(NgayLap, MaNV, TongTien, GhiChu) 
                                         VALUES(NOW(), @MaNV, @TongTien, @GhiChu);
                                         SELECT LAST_INSERT_ID();"; // Lấy ID vừa tạo

                        MySqlCommand cmdHD = new MySqlCommand(sqlHD, conn, trans);
                        cmdHD.Parameters.AddWithValue("@MaNV", maNV);
                        cmdHD.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdHD.Parameters.AddWithValue("@GhiChu", "TT: " + hinhThucTT);

                        // ExecuteScalar trả về ID của hóa đơn mới
                        maHDMoi = Convert.ToInt32(cmdHD.ExecuteScalar());

                        // B2: Lưu Chi Tiết & Trừ Kho
                        foreach (var item in gioHang)
                        {
                            // Lưu chi tiết
                            string sqlCT = @"INSERT INTO ChiTietHoaDon(MaHD, MaSach, SoLuong, DonGia, ThanhTien)
                                             VALUES(@MaHD, @MaSach, @SL, @Gia, @ThanhTien)";
                            MySqlCommand cmdCT = new MySqlCommand(sqlCT, conn, trans);
                            cmdCT.Parameters.AddWithValue("@MaHD", maHDMoi);
                            cmdCT.Parameters.AddWithValue("@MaSach", item.MaSach);
                            cmdCT.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdCT.Parameters.AddWithValue("@Gia", item.DonGia);
                            cmdCT.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                            cmdCT.ExecuteNonQuery();

                            // Trừ tồn kho (Quan trọng)
                            string sqlUpdateKho = "UPDATE Sach SET SoLuongTon = SoLuongTon - @SL WHERE MaSach = @MaSach";
                            MySqlCommand cmdKho = new MySqlCommand(sqlUpdateKho, conn, trans);
                            cmdKho.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdKho.Parameters.AddWithValue("@MaSach", item.MaSach);
                            cmdKho.ExecuteNonQuery();
                        }

                        // Nếu chạy đến đây không lỗi thì Commit (Lưu thật)
                        trans.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        // Có lỗi thì Rollback (Hoàn tác sạch sẽ)
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
