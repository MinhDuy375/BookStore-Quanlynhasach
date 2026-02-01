using System;

namespace QuanLyNhaSach.Models
{
    public class PhieuNhap
    {
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public int MaNV { get; set; }
        public string TenNV { get; set; }
        public string NhaCungCap { get; set; }
        public decimal TongTien { get; set; }
        public string GhiChu { get; set; }
    }

    public class ChiTietPhieuNhap
    {
        public int MaPN { get; set; }
        public int MaSach { get; set; }
        public string TenSach { get; set; }
        public int SoLuong { get; set; }

        // --- ĐÃ SỬA: Đổi DonGia -> DonGiaNhap ---
        public decimal DonGiaNhap { get; set; }

        public decimal ThanhTien => SoLuong * DonGiaNhap;

        public bool IsNewBook { get; set; } = false;

        public int MaTL { get; set; }
        public int MaTG { get; set; }
        public string TenTL { get; set; }
        public string TenTG { get; set; }
    }
}