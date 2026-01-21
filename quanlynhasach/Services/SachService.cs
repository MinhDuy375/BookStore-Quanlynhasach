using System;
using System.Data;
using MySql.Data.MySqlClient;
using QuanLyNhaSach.Data;

namespace QuanLyNhaSach.Services
{
    public class SachService
    {
        // 1. Lấy danh sách sách (Full cột theo bảng)
        public DataTable GetAll()
        {
            string sql = @"
                SELECT s.MaSach, s.MaVach, s.TenSach, 
                       s.GiaBan, s.SoLuongTon, s.NamXB,
                       tl.TenTL, tg.TenTG, 
                       s.MaTL, s.MaTG, s.MaNXB
                FROM sach s
                LEFT JOIN theloai tl ON s.MaTL = tl.MaTL
                LEFT JOIN tacgia tg ON s.MaTG = tg.MaTG
                -- Nếu có bảng NXB thì bỏ comment dòng dưới
                -- LEFT JOIN nhaxuatban nxb ON s.MaNXB = nxb.MaNXB
                WHERE s.TrangThai = 1";

            return Database.Query(sql);
        }

        public DataTable GetTheLoai()
        {
            return Database.Query("SELECT * FROM theloai");
        }

        public DataTable GetTacGia()
        {
            return Database.Query("SELECT * FROM tacgia");
        }

        // 2. Thêm sách mới
        public bool Add(string ten, int maTL, int maTG, decimal gia)
        {
            // Tự sinh Mã vạch ngẫu nhiên (hoặc dùng mã sách sau này) để tránh lỗi nếu trường này bắt buộc
            string maVachAuto = "MV" + DateTime.Now.ToString("ddMMyyHHmm");

            string sql = @"
                INSERT INTO sach(
                    MaVach, TenSach, MaTL, MaTG, 
                    MaNXB, NamXB, 
                    GiaBan, GiaNhap, SoLuongTon, 
                    TrangThai, MoTa, AnhBia
                ) 
                VALUES(
                    @MaVach, @Ten, @MaTL, @MaTG, 
                    1, 2024, -- Mặc định Mã NXB = 1, Năm = 2024 (Sửa lại UI sau)
                    @Gia, 0, 0, -- Giá nhập = 0, Tồn = 0
                    1, '', '' -- Mặc định đang kinh doanh, không mô tả/ảnh
                )";

            int rows = Database.Execute(sql,
                new MySqlParameter("@MaVach", maVachAuto),
                new MySqlParameter("@Ten", ten),
                new MySqlParameter("@MaTL", maTL),
                new MySqlParameter("@MaTG", maTG),
                new MySqlParameter("@Gia", gia)
            );
            return rows > 0;
        }

        // 3. Cập nhật sách
        public bool Update(int maSach, string ten, int maTL, int maTG, decimal gia)
        {
            // Chỉ cập nhật các thông tin cơ bản mà Form đang có
            string sql = @"UPDATE sach SET 
                            TenSach = @Ten, 
                            MaTL = @MaTL, 
                            MaTG = @MaTG, 
                            GiaBan = @Gia 
                           WHERE MaSach = @MaSach";

            int rows = Database.Execute(sql,
                new MySqlParameter("@MaSach", maSach),
                new MySqlParameter("@Ten", ten),
                new MySqlParameter("@MaTL", maTL),
                new MySqlParameter("@MaTG", maTG),
                new MySqlParameter("@Gia", gia)
            );
            return rows > 0;
        }

        // 4. Xóa sách (Xóa mềm - Chuyển trạng thái)
        public bool Delete(int maSach)
        {
            string sql = "UPDATE sach SET TrangThai = 0 WHERE MaSach = @MaSach";
            int rows = Database.Execute(sql, new MySqlParameter("@MaSach", maSach));
            return rows > 0;
        }
    }
}