namespace QuanLyNhaSach.Models
{
    public class NhanVien
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int QuyenAdmin { get; set; } // 1: Admin, 0: Nhân viên
        public int TrangThai { get; set; }
    }
}
