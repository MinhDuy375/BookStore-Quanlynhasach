using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuanLyNhaSach.Utils
{
    public static class ExportHelper
    {
        // --- PHẦN 1: XUẤT EXCEL (ĐÃ SỬA LỖI NGÀY THÁNG) ---
        public static void ExportToExcel(DataTable dt, string filePath, string title)
        {
            if (IsFileLocked(filePath)) throw new Exception("File đang mở. Vui lòng đóng lại!");
            if (File.Exists(filePath)) File.Delete(filePath);

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var sheet = package.Workbook.Worksheets.Add("Data");

                // 1. Tiêu đề
                sheet.Cells["A1"].Value = title.ToUpper();
                sheet.Cells["A1:H1"].Merge = true;
                sheet.Cells["A1"].Style.Font.Size = 14;
                sheet.Cells["A1"].Style.Font.Bold = true;
                sheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                if (dt != null && dt.Rows.Count > 0)
                {
                    // 2. Đổ dữ liệu
                    sheet.Cells["A3"].LoadFromDataTable(dt, true);

                    // 3. Format Header (Hàng 3)
                    var headerRange = sheet.Cells[3, 1, 3, dt.Columns.Count];
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSkyBlue);

                    // 4. --- QUAN TRỌNG: FORMAT CỘT NGÀY THÁNG ---
                    // Tìm xem cột "NgayLap" nằm ở vị trí nào (index bắt đầu từ 0 trong DataTable, nhưng Excel bắt đầu từ 1)
                    int colIndex = -1;
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        // Kiểm tra tên cột (NgayLap)
                        if (dt.Columns[i].ColumnName == "NgayLap")
                        {
                            colIndex = i + 1; // Excel index = C# index + 1
                            break;
                        }
                    }

                    // Nếu tìm thấy cột Ngày Lập, format nó
                    if (colIndex != -1)
                    {
                        // Format toàn bộ cột đó thành dd/mm/yyyy hh:mm
                        sheet.Column(colIndex).Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                    }

                    // Format cột Tổng tiền (nếu có)
                    int moneyIndex = -1;
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        if (dt.Columns[i].ColumnName == "TongTien")
                        {
                            moneyIndex = i + 1;
                            break;
                        }
                    }
                    if (moneyIndex != -1)
                    {
                        sheet.Column(moneyIndex).Style.Numberformat.Format = "#,##0";
                    }
                }

                sheet.Cells.AutoFitColumns();
                package.Save();
            }
        }

        // --- PHẦN 2: XUẤT PDF (Giữ nguyên) ---
        public static void ExportInvoicePdf(DataRow invoiceInfo, DataTable cartItems, string filePath)
        {
            if (IsFileLocked(filePath)) throw new Exception("File PDF đang mở. Vui lòng đóng lại!");

            int maHD = Convert.ToInt32(invoiceInfo["MaHD"]);
            DateTime ngayLap = Convert.ToDateTime(invoiceInfo["NgayLap"]);
            string tenKH = invoiceInfo["KhachHang"] != DBNull.Value ? invoiceInfo["KhachHang"].ToString() : "Khách lẻ";
            double tongTien = Convert.ToDouble(invoiceInfo["TongTien"]);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(1, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("NHÀ SÁCH BOOKSTORE").SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);
                            col.Item().Text("Địa chỉ: 123 Đường Nguyễn Văn Cừ, Q.5, TP.HCM");
                        });
                        row.ConstantItem(120).AlignRight().Column(col =>
                        {
                            col.Item().Text($"HÓA ĐƠN #{maHD}").Bold().FontSize(12);
                            col.Item().Text($"{ngayLap:dd/MM/yyyy HH:mm}").FontSize(9);
                        });
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().Text(text => { text.Span("Khách hàng: ").Bold(); text.Span(tenKH); });
                        col.Item().PaddingVertical(5);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(30);
                                columns.RelativeColumn(4);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("#").Bold();
                                header.Cell().Element(CellStyle).Text("Tên Sách").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("SL").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Đơn Giá").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Thành Tiền").Bold();
                                static IContainer CellStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Black).Padding(2);
                            });

                            int stt = 1;
                            foreach (DataRow item in cartItems.Rows)
                            {
                                table.Cell().Element(ItemStyle).Text(stt++);
                                table.Cell().Element(ItemStyle).Text(item["TenSach"].ToString());
                                table.Cell().Element(ItemStyle).AlignRight().Text(item["SoLuong"].ToString());
                                table.Cell().Element(ItemStyle).AlignRight().Text($"{Convert.ToDouble(item["DonGia"]):N0}");
                                table.Cell().Element(ItemStyle).AlignRight().Text($"{Convert.ToDouble(item["ThanhTien"]):N0}");
                                static IContainer ItemStyle(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(2);
                            }
                        });

                        col.Item().PaddingTop(10).AlignRight().Text($"Tổng cộng: {tongTien:N0} VNĐ").Bold().FontSize(14).FontColor(Colors.Red.Medium);
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Cảm ơn quý khách!");
                    });
                });
            })
            .GeneratePdf(filePath);

            Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
        }

        private static bool IsFileLocked(string filePath)
        {
            if (!File.Exists(filePath)) return false;
            try
            {
                using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException) { return true; }
            return false;
        }
    }
}