using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Data;
using System.Linq;
using System;

namespace quanlynhasach
{
    public class InvoiceDocument : IDocument
    {
        private DataTable _dtChiTiet;
        private DataRow _infoHoaDon;

        // Nhận dữ liệu vào
        public InvoiceDocument(DataRow infoHoaDon, DataTable dtChiTiet)
        {
            _infoHoaDon = infoHoaDon;
            _dtChiTiet = dtChiTiet;
        }

        public void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.Margin(1, Unit.Centimetre);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial")); // Chỉnh Font ở đây

                    // 1. Phần Đầu (Header)
                    page.Header().Element(ComposeHeader);

                    // 2. Phần Nội dung (Table)
                    page.Content().Element(ComposeContent);

                    // 3. Phần Chân trang (Ký tên)
                    page.Footer().Element(ComposeFooter);
                });
        }

        void ComposeHeader(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(18).SemiBold().FontColor(Colors.Red.Medium);

            container.Row(row =>
            {
                // Bên trái: Logo và Thông tin công ty
                row.RelativeItem().Column(column =>
                {
                    // column.Item().Image("logo.png"); // Nếu có ảnh logo thì bỏ comment dòng này
                    column.Item().Text("CÔNG TY CP ĐẦU TƯ CÔNG NGHỆ").SemiBold().FontSize(11).FontColor(Colors.Blue.Medium);
                    column.Item().Text("VÀ THƯƠNG MẠI MỘT MÌNH TÔI").SemiBold().FontSize(11).FontColor(Colors.Blue.Medium);
                    column.Item().Text("Mã số thuế: 012345689-999");
                    column.Item().Text("Địa chỉ: 27 phường Phan Chu Trinh, quận Hoàn Kiếm, thành phố Hà Nội");
                });

                // Bên phải: Tên Hóa Đơn
                row.ConstantItem(250).Column(column =>
                {
                    column.Item().AlignRight().Text("HÓA ĐƠN BÁN HÀNG").Style(titleStyle);
                    column.Item().AlignRight().Text($"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}").Italic();
                    column.Item().AlignRight().Text($"Số: {_infoHoaDon["MaHD"]}").SemiBold().FontColor(Colors.Red.Medium);
                });
            });
        }

        void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(column =>
            {
                // Thông tin khách hàng (Kẻ khung ngang)
                column.Item().LineHorizontal(0.5f);
                column.Item().PaddingVertical(5).Column(col =>
                {
                    col.Item().Text(t => { t.Span("Họ tên người mua hàng: ").Bold(); t.Span(_infoHoaDon["KhachHang"].ToString()); });
                    col.Item().Text(t => { t.Span("Hình thức thanh toán: ").Bold(); t.Span("Tiền mặt/Chuyển khoản"); });
                    col.Item().Text(t => { t.Span("Ghi chú: ").Bold(); t.Span(_infoHoaDon["GhiChu"]?.ToString() ?? "..."); });
                });
                column.Item().LineHorizontal(0.5f);

                // Bảng danh sách hàng hóa
                column.Item().PaddingTop(10).Table(table =>
                {
                    // Định nghĩa cột
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(30);  // STT
                        columns.RelativeColumn(4);   // Tên hàng
                        columns.RelativeColumn(1);   // ĐVT
                        columns.RelativeColumn(1);   // Số lượng
                        columns.RelativeColumn(1.5f); // Đơn giá
                        columns.RelativeColumn(1.5f); // Thành tiền
                    });

                    // Tiêu đề bảng
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("STT");
                        header.Cell().Element(CellStyle).Text("Tên hàng hóa, dịch vụ");
                        header.Cell().Element(CellStyle).Text("ĐVT");
                        header.Cell().Element(CellStyle).AlignRight().Text("Số lượng");
                        header.Cell().Element(CellStyle).AlignRight().Text("Đơn giá");
                        header.Cell().Element(CellStyle).AlignRight().Text("Thành tiền");

                        static IContainer CellStyle(IContainer container)
                        {
                            return container.Border(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter();
                        }
                    });

                    // Dữ liệu bảng
                    int stt = 1;
                    decimal tongTien = 0;
                    foreach (DataRow item in _dtChiTiet.Rows)
                    {
                        decimal thanhTien = Convert.ToDecimal(item["ThanhTien"]);
                        tongTien += thanhTien;

                        table.Cell().Element(CellStyle).Text(stt++.ToString());
                        table.Cell().Element(CellStyle).Text(item["TenSach"].ToString());
                        table.Cell().Element(CellStyle).AlignCenter().Text("Cuốn");
                        table.Cell().Element(CellStyle).AlignRight().Text(item["SoLuong"].ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text($"{Convert.ToDecimal(item["DonGia"]):N0}");
                        table.Cell().Element(CellStyle).AlignRight().Text($"{thanhTien:N0}");

                        static IContainer CellStyle(IContainer container) => container.Border(1).BorderColor(Colors.Black).Padding(2);
                    }

                    // Dòng Tổng cộng
                    table.Footer(footer =>
                    {
                        footer.Cell().ColumnSpan(5).Border(1).Padding(2).AlignRight().Text("Cộng tiền hàng hóa: ").Bold();
                        footer.Cell().Border(1).Padding(2).AlignRight().Text($"{tongTien:N0}").Bold();
                    });
                });

                // Số tiền bằng chữ
                column.Item().PaddingTop(5).Text(t => { t.Span("Số tiền viết bằng chữ: ").Italic(); t.Span("......................................................").Bold(); });
            });
        }

        void ComposeFooter(IContainer container)
        {
            container.PaddingTop(20).Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().AlignCenter().Text("Người mua hàng").Bold();
                    column.Item().AlignCenter().Text("(Ký, ghi rõ họ tên)").Italic();
                });

                row.RelativeItem().Column(column =>
                {
                    column.Item().AlignCenter().Text("Người bán hàng").Bold();
                    column.Item().AlignCenter().Text("(Ký, ghi rõ họ tên)").Italic();
                    column.Item().PaddingTop(50).AlignCenter().Text("Giám Đốc SoftDreams").Bold();
                });
            });
        }
    }
}