using QuanLyNhaSach.Models;

namespace QuanLyNhaSach.Utils
{
    public static class Session
    {
        // Biến này sẽ lưu thông tin người dùng sau khi đăng nhập thành công
        public static NhanVien CurrentUser { get; set; } = null;

        // Kiểm tra xem có phải Admin không (Dùng để check quyền nhanh)
        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.QuyenAdmin == 1;
        }
    }
}