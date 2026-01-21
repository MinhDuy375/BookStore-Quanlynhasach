using System.Data;
using MySql.Data.MySqlClient;
using QuanLyNhaSach.Models;
using QuanLyNhaSach.Utils;
using QuanLyNhaSach.Data;

namespace QuanLyNhaSach.Services
{
    public class AuthService
    {
        // 1. Hàm Đăng nhập
        public NhanVien Login(string username, string password)
        {
            // Lưu ý: Nếu dữ liệu cũ trong DB chưa mã hóa thì  bỏ hàm HashPassword đi
            // string passHash = PasswordHelper.HashPassword(password); 
            string passHash = password; // Tạm thời để pass thô theo dữ liệu mẫu của bạn

            string sql = "SELECT * FROM nhanvien WHERE TenDangNhap = @User AND MatKhau = @Pass AND TrangThai = 1";

            DataTable dt = Database.Query(sql,
                new MySqlParameter("@User", username),
                new MySqlParameter("@Pass", passHash)
            );

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new NhanVien()
                {
                    MaNV = Convert.ToInt32(row["MaNV"]),
                    HoTen = row["HoTen"].ToString(),
                    TenDangNhap = row["TenDangNhap"].ToString(),
                    QuyenAdmin = Convert.ToInt32(row["QuyenAdmin"])
                };
            }
            return null;
        }

        public void RegisterUser(string hoTen, string username, string password, int isAdmin)
        {
            string passHash = PasswordHelper.HashPassword(password);

            string sql = "INSERT INTO nhanvien (HoTen, TenDangNhap, MatKhau, QuyenAdmin, TrangThai) VALUES (@Ten, @User, @Pass, @Role, 1)";

            Database.Execute(sql,
                new MySqlParameter("@Ten", hoTen),
                new MySqlParameter("@User", username),
                new MySqlParameter("@Pass", passHash),
                new MySqlParameter("@Role", isAdmin)
            );
        }
    }
}