using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Data;
using System.Linq;

namespace quanlynhasach
{
    public class InvoiceDocument : IDocument
    {
        private DataTable _dtChiTiet;
        private DataRow _infoHoaDon;

        public InvoiceDocument(DataRow infoHoaDon, DataTable dtChiTiet)
        {
            _infoHoaDon = infoHoaDon;
            _dtChiTiet = dtChiTiet;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(1, Unit.Centimetre);
                page.Size(PageSizes.A5); // Hóa đơn lẻ thường in A5 cho tiết kiệm
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        void ComposeHeader(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(16).SemiBold().FontColor(Colors.Red.Medium);

            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("NHÀ SÁCH BOOKSTORE").SemiBold().FontSize(12).FontColor(Colors.Blue.Medium);
                    column.Item().Text("ĐC: 123 Nguyễn Văn Cừ, Q.5, TP.HCM").FontSize(9);
                });

                row.ConstantItem(180).Column(column =>
                {
                    column.Item().AlignRight().Text("HÓA ĐƠN BÁN HÀNG").Style(titleStyle);
                    column.Item().AlignRight().Text($"Số: {_infoHoaDon["MaHD"]}").Bold();
                    column.Item().AlignRight().Text($"{Convert.ToDateTime(_infoHoaDon["NgayLap"]):dd/MM/yyyy HH:mm}").Italic();
                });
            });
        }

        void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Item().LineHorizontal(0.5f);
                column.Item().PaddingVertical(5).Text(t =>
                {
                    t.Span("Khách hàng: ").Bold();
                    t.Span(_infoHoaDon["KhachHang"] != DBNull.Value ? _infoHoaDon["KhachHang"].ToString() : "Khách lẻ");
                });
                column.Item().LineHorizontal(0.5f);

                // Bảng dữ liệu
                column.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(25);
                        columns.RelativeColumn(4);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(1.5f);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("STT");
                        header.Cell().Element(CellStyle).Text("Tên Sách");
                        header.Cell().Element(CellStyle).AlignRight().Text("SL");
                        header.Cell().Element(CellStyle).AlignRight().Text("Đơn Giá");
                        header.Cell().Element(CellStyle).AlignRight().Text("Thành Tiền");
                        static IContainer CellStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Black).Padding(2).DefaultTextStyle(x => x.Bold());
                    });

                    decimal tongTien = 0;
                    int stt = 1;

                    foreach (DataRow item in _dtChiTiet.Rows)
                    {
                        decimal thanhTien = Convert.ToDecimal(item["ThanhTien"]);
                        tongTien += thanhTien;

                        table.Cell().Element(CellStyle).Text(stt++);
                        table.Cell().Element(CellStyle).Text(item["TenSach"].ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text(item["SoLuong"].ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text($"{Convert.ToDecimal(item["DonGia"]):N0}");
                        table.Cell().Element(CellStyle).AlignRight().Text($"{thanhTien:N0}");
                        static IContainer CellStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(2);
                    }

                    // Tổng cộng số
                    table.Footer(footer =>
                    {
                        footer.Cell().ColumnSpan(5).PaddingTop(5).AlignRight().Text($"Tổng cộng: {tongTien:N0} đ").FontSize(12).Bold();
                    });

                    // Hàm đọc số tiền
                    // Lưu lại biến tongTien để dùng bên dưới
                    _tongTienCanDoc = tongTien;
                });

                // Hiển thị dòng chữ đọc tiền
                column.Item().PaddingTop(5).Text(t =>
                {
                    t.Span("Số tiền bằng chữ: ").Italic();
                    // Gọi hàm đọc tiền tại đây
                    t.Span(DocTienBangChu(_tongTienCanDoc)).Bold().Italic();
                });
            });
        }

        // Biến tạm để lưu tổng tiền từ vòng lặp
        private decimal _tongTienCanDoc = 0;

        void ComposeFooter(IContainer container)
        {
            container.PaddingTop(20).AlignCenter().Text("Cảm ơn quý khách và hẹn gặp lại!");
        }

        private string DocTienBangChu(decimal soTien)
        {
            if (soTien == 0) return "Không đồng";
            string[] donVi = { "", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ" };
            string chuoiTien = "";
            int i = 0;
            long so = (long)soTien;

            while (so > 0)
            {
                int baSo = (int)(so % 1000);
                if (baSo > 0)
                {
                    string chuoiBaSo = DocBaSo(baSo);
                    chuoiTien = chuoiBaSo + " " + donVi[i] + " " + chuoiTien;
                }
                so /= 1000;
                i++;
            }
            chuoiTien = chuoiTien.Trim();
            // Viết hoa chữ cái đầu tiên
            return chuoiTien.Substring(0, 1).ToUpper() + chuoiTien.Substring(1) + " đồng";
        }

        private string DocBaSo(int baSo)
        {
            string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string ketQua = "";
            int tram = baSo / 100;
            int chuc = (baSo % 100) / 10;
            int donVi = baSo % 10;

            if (tram > 0 || (tram == 0 && ketQua != "")) ketQua += chuSo[tram] + " trăm";
            if (chuc > 0)
            {
                if (chuc == 1) ketQua += " mười";
                else ketQua += " " + chuSo[chuc] + " mươi";
            }
            else if (tram > 0 && donVi > 0) ketQua += " lẻ";

            if (donVi > 0)
            {
                if (donVi == 1 && chuc > 1) ketQua += " mốt";
                else if (donVi == 5 && chuc > 0) ketQua += " lăm";
                else ketQua += " " + chuSo[donVi];
            }
            return ketQua;
        }
    }
}