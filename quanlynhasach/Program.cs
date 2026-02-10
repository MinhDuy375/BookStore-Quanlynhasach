using OfficeOpenXml;
using QuanLyNhaSach.Forms;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace quanlynhasach
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 1. Cấu hình Excel (EPPlus) - Miễn phí phi thương mại
            ExcelPackage.License.SetNonCommercialPersonal("HocTap");

            // 2. Cấu hình PDF (QuestPDF) - Miễn phí cộng đồng
            QuestPDF.Settings.License = LicenseType.Community;

            CultureInfo culture = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}