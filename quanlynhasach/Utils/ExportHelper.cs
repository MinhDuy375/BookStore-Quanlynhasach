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
        public static void ExportListPdf(DataTable dt, string filePath, string title)
        {
            if (IsFileLocked(filePath)) throw new Exception("File PDF đang mở. Vui lòng đóng lại!");

            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Xuất danh sách nên để khổ A4 nằm ngang (Landscape) cho rộng rãi
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(1, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    // 1. Tiêu đề (Giống Excel A1)
                    page.Header().Column(col =>
                    {
                        col.Item().AlignCenter().Text(title.ToUpper()).FontSize(16).Bold().FontColor(Colors.Blue.Medium);
                        col.Item().AlignCenter().Text($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}").Italic().FontSize(9);
                        col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                    });

                    // 2. Nội dung bảng (Đổ dữ liệu từ DataTable)
                    page.Content().Table(table =>
                    {
                        int columnCount = dt.Columns.Count;

                        // Tự động định nghĩa số cột dựa trên DataTable
                        table.ColumnsDefinition(columns =>
                        {
                            for (int i = 0; i < columnCount; i++)
                            {
                                // Cột STT cho nhỏ, các cột khác chia đều
                                if (i == 0) columns.ConstantColumn(30);
                                else columns.RelativeColumn();
                            }
                        });

                        // 3. Tạo Header bảng (Giống hàng 3 trong Excel)
                        table.Header(header =>
                        {
                            foreach (DataColumn col in dt.Columns)
                            {
                                header.Cell().Element(HeaderStyle).Text(col.ColumnName).Bold();
                            }

                            static IContainer HeaderStyle(IContainer c) =>
                                c.Background(Colors.LightBlue.Lighten2).Border(1).BorderColor(Colors.Grey.Lighten1).AlignCenter().Padding(5);
                        });

                        // 4. Đổ dữ liệu Rows
                        foreach (DataRow row in dt.Rows)
                        {
                            foreach (DataColumn col in dt.Columns)
                            {
                                var cell = table.Cell().Element(CellStyle);
                                string value = "";

                                // Xử lý định dạng theo tên cột (Giống logic Excel của bạn)
                                if (col.ColumnName == "NgayLap" && row[col] != DBNull.Value)
                                {
                                    value = Convert.ToDateTime(row[col]).ToString("dd/MM/yyyy HH:mm");
                                    cell.AlignCenter().Text(value);
                                }
                                else if (col.ColumnName == "TongTien" && row[col] != DBNull.Value)
                                {
                                    value = string.Format("{0:N0}", row[col]);
                                    cell.AlignRight().Text(value);
                                }
                                else
                                {
                                    value = row[col]?.ToString() ?? "";
                                    cell.Text(value);
                                }
                            }

                            static IContainer CellStyle(IContainer c) =>
                                c.Border(1).BorderColor(Colors.Grey.Lighten3).PaddingHorizontal(5).PaddingVertical(2).AlignMiddle();
                        }
                    });

                    // 5. Chân trang
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Trang ");
                        x.CurrentPageNumber();
                    });
                });
            })
            .GeneratePdf(filePath);

            // Mở file sau khi xuất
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