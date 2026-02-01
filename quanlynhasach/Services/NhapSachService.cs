using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyNhaSach.Data;
using QuanLyNhaSach.Models;

namespace QuanLyNhaSach.Services
{
    public class NhapSachService
    {
        public DataTable GetListPhieuNhap(DateTime from, DateTime to, string search)
        {
            string sql = @"SELECT pn.MaPN, pn.NgayNhap, pn.NhaCungCap, pn.TongTien, pn.GhiChu, nv.HoTen 
                           FROM phieunhap pn
                           LEFT JOIN nhanvien nv ON pn.MaNV = nv.MaNV
                           WHERE pn.NgayNhap BETWEEN @From AND @To 
                           AND (pn.NhaCungCap LIKE @Search OR pn.MaPN LIKE @Search)
                           ORDER BY pn.MaPN DESC";

            return Database.Query(sql,
                new MySqlParameter("@From", from),
                new MySqlParameter("@To", to),
                new MySqlParameter("@Search", "%" + search + "%"));
        }

        public DataTable GetChiTietPhieuNhap(int maPN)
        {
            // --- ĐÃ SỬA: Lấy cột dongianhap từ DB ---
            string sql = @"SELECT ct.MaSach, s.TenSach, ct.SoLuong, ct.DonGiaNhap, ct.ThanhTien 
                           FROM chitietphieunhap ct
                           JOIN sach s ON ct.MaSach = s.MaSach
                           WHERE ct.MaPN = @MaPN";
            return Database.Query(sql, new MySqlParameter("@MaPN", maPN));
        }

        public bool NhapKho(PhieuNhap pn, List<ChiTietPhieuNhap> details, out int newID)
        {
            newID = -1;
            using (var conn = DbContext.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlPN = @"INSERT INTO phieunhap (NgayNhap, MaNV, NhaCungCap, TongTien, GhiChu, TrangThai) 
                                         VALUES (NOW(), @MaNV, @NCC, @Tong, @Note, 1);
                                         SELECT LAST_INSERT_ID();";

                        MySqlCommand cmd = new MySqlCommand(sqlPN, conn, trans);
                        cmd.Parameters.AddWithValue("@MaNV", pn.MaNV);
                        cmd.Parameters.AddWithValue("@NCC", pn.NhaCungCap);
                        cmd.Parameters.AddWithValue("@Tong", pn.TongTien);
                        cmd.Parameters.AddWithValue("@Note", pn.GhiChu);

                        newID = Convert.ToInt32(cmd.ExecuteScalar());

                        foreach (var item in details)
                        {
                            int currentMaSach = item.MaSach;

                            if (item.IsNewBook)
                            {
                                string maVach = "MV" + DateTime.Now.Ticks.ToString().Substring(10);
                                string sqlNewBook = @"INSERT INTO sach (MaVach, TenSach, MaTL, MaTG, SoLuongTon, GiaBan, GiaNhap, TrangThai, NamXB)
                                                      VALUES (@MV, @Ten, @TL, @TG, 0, 0, @GiaNhap, 1, YEAR(NOW()));
                                                      SELECT LAST_INSERT_ID();";

                                MySqlCommand cmdBook = new MySqlCommand(sqlNewBook, conn, trans);
                                cmdBook.Parameters.AddWithValue("@MV", maVach);
                                cmdBook.Parameters.AddWithValue("@Ten", item.TenSach);
                                cmdBook.Parameters.AddWithValue("@TL", item.MaTL);
                                cmdBook.Parameters.AddWithValue("@TG", item.MaTG);
                                // --- ĐÃ SỬA: Dùng DonGiaNhap ---
                                cmdBook.Parameters.AddWithValue("@GiaNhap", item.DonGiaNhap);

                                currentMaSach = Convert.ToInt32(cmdBook.ExecuteScalar());
                            }

                            // --- ĐÃ SỬA: Insert vào cột DonGiaNhap ---
                            string sqlCT = @"INSERT INTO chitietphieunhap (MaPN, MaSach, SoLuong, DonGiaNhap, ThanhTien) 
                                             VALUES (@MaPN, @MaSach, @SL, @Gia, @ThanhTien)";
                            MySqlCommand cmdCT = new MySqlCommand(sqlCT, conn, trans);
                            cmdCT.Parameters.AddWithValue("@MaPN", newID);
                            cmdCT.Parameters.AddWithValue("@MaSach", currentMaSach);
                            cmdCT.Parameters.AddWithValue("@SL", item.SoLuong);
                            cmdCT.Parameters.AddWithValue("@Gia", item.DonGiaNhap); // Sửa parameter
                            cmdCT.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                            cmdCT.ExecuteNonQuery();

                            // Cập nhật kho
                            string sqlGet = "SELECT SoLuongTon, GiaNhap FROM sach WHERE MaSach = @ID";
                            MySqlCommand cmdGet = new MySqlCommand(sqlGet, conn, trans);
                            cmdGet.Parameters.AddWithValue("@ID", currentMaSach);

                            int tonCu = 0;
                            decimal giaVonCu = 0;
                            using (var dr = cmdGet.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    tonCu = Convert.ToInt32(dr["SoLuongTon"]);
                                    if (dr["GiaNhap"] != DBNull.Value)
                                        giaVonCu = Convert.ToDecimal(dr["GiaNhap"]);
                                }
                            }

                            int tonMoi = tonCu + item.SoLuong;
                            decimal giaVonMoi = giaVonCu;

                            if (tonMoi > 0)
                                // --- ĐÃ SỬA: Tính toán với DonGiaNhap ---
                                giaVonMoi = ((tonCu * giaVonCu) + (item.SoLuong * item.DonGiaNhap)) / tonMoi;

                            string sqlUpd = "UPDATE sach SET SoLuongTon = @Ton, GiaNhap = @GiaVon WHERE MaSach = @ID";
                            MySqlCommand cmdUpd = new MySqlCommand(sqlUpd, conn, trans);
                            cmdUpd.Parameters.AddWithValue("@Ton", tonMoi);
                            cmdUpd.Parameters.AddWithValue("@GiaVon", giaVonMoi);
                            cmdUpd.Parameters.AddWithValue("@ID", currentMaSach);
                            cmdUpd.ExecuteNonQuery();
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