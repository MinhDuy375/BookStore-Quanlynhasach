Bất cứ khi nào làm một chức năng nhạy cảm (ví dụ Xóa sách, Sửa giá), 
chỉ cần thêm dòng check này vào đầu hàm sự kiện:
private void btnXoaSach_Click(object sender, EventArgs e)
{
    // Check quyền ngay lập tức
    if (!Session.IsAdmin()) // check trong session
    {
        // các action 
        MessageBox.Show("Bạn không có quyền thực hiện chức năng này!", "Cảnh báo");
        return;
    }

}

Data/: Chứa class DbContext (Quản lý kết nối Database).
Models/: Chứa các class tương ứng vs bảng (Sach, NhanVien,...).
Services/: Chứa code xử lý nghiệp vụ và câu lệnh SQL (SachService,...).
Forms/: Chứa giao diện người dùng (GUI).
App.config: Lưu chuỗi kết nối Database (Connection String).
Ultils: Hàm dùng chung hỗ trợ
