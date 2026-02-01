using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; // QUAN TRỌNG
using QuanLyNhaSach.Services;

namespace QuanLyNhaSach.Forms
{
    public partial class FrmBaoCao : Form
    {
        private ReportService _reportService = new ReportService();

        // Controls
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnFilter;
        private Label lblTotalRevenue, lblTotalProfit, lblTotalOrders;

        // Charts
        private Chart chartRevenue; // Line: Doanh thu & Lợi nhuận
        private Chart chartOrders;  // Column: Số đơn hàng
        private Chart chartTopBooks; // Bar: Sách bán chạy
        private Chart chartInventory; // Pie: Tỷ lệ tồn kho

        // Grids
        private DataGridView dgvTopBooks, dgvLowStock, dgvStagnant;

        public FrmBaoCao()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Báo Cáo Thống Kê Tổng Quan";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. PANEL FILTER (Đã căn chỉnh khoảng cách rộng hơn)
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.WhiteSmoke }; // Tăng Height lên 70 cho thoáng

            // Cụm "Từ ngày"
            Label lblFrom = new Label
            {
                Text = "Từ ngày:",
                Location = new Point(20, 25), // Căn giữa theo chiều dọc (Y=25)
                AutoSize = true,
                Font = new Font("Segoe UI", 10F)
            };
            dtpFrom = new DateTimePicker
            {
                Location = new Point(90, 22), // Cách label 70px
                Width = 130,                  // Đặt chiều rộng cố định để không bị lấn
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now.AddDays(-30),
                Font = new Font("Segoe UI", 10F)
            };

            // Cụm "Đến ngày" - Đẩy xa ra (X bắt đầu từ 260 thay vì 200)
            Label lblTo = new Label
            {
                Text = "Đến ngày:",
                Location = new Point(260, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F)
            };
            dtpTo = new DateTimePicker
            {
                Location = new Point(340, 22), // Cách label 80px
                Width = 130,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Now,
                Font = new Font("Segoe UI", 10F)
            };

            // Nút Xem Báo Cáo - Đẩy ra X = 500 để tách biệt hẳn
            btnFilter = new Button
            {
                Text = "Xem Báo Cáo",
                Location = new Point(500, 18),
                Height = 35,
                Width = 140,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += (s, e) => LoadData();

            pnlTop.Controls.AddRange(new Control[] { lblFrom, dtpFrom, lblTo, dtpTo, btnFilter });
            // 2. PANEL DASHBOARD (Thẻ tổng quan)
            Panel pnlDash = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.AliceBlue };
            lblTotalRevenue = CreateMetricLabel("Doanh thu: 0đ", 20, Color.DarkGreen);
            lblTotalProfit = CreateMetricLabel("Lợi nhuận: 0đ", 300, Color.DarkBlue);
            lblTotalOrders = CreateMetricLabel("Tổng đơn: 0", 580, Color.DarkRed);
            pnlDash.Controls.AddRange(new Control[] { lblTotalRevenue, lblTotalProfit, lblTotalOrders });

            // 3. TAB CONTROL (Nội dung chính)
            TabControl tabMain = new TabControl { Dock = DockStyle.Fill, Padding = new Point(10, 5) };

            // --- TAB 1: HIỆU QUẢ KINH DOANH ---
            TabPage tabBiz = new TabPage("Hiệu Quả Kinh Doanh");
            TableLayoutPanel tblBiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            tblBiz.RowStyles.Add(new RowStyle(SizeType.Percent, 60)); // Chart Doanh thu to hơn
            tblBiz.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            chartRevenue = CreateChart("Biểu đồ Doanh thu & Lợi nhuận (VNĐ)");
            chartOrders = CreateChart("Biểu đồ Số lượng Đơn hàng theo ngày");

            tblBiz.Controls.Add(chartRevenue, 0, 0);
            tblBiz.Controls.Add(chartOrders, 0, 1);
            tabBiz.Controls.Add(tblBiz);

            // --- TAB 2: SẢN PHẨM & BÁN CHẠY ---
            TabPage tabProd = new TabPage("Sách Bán Chạy & Xu Hướng");
            SplitContainer splitProd = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 600 };

            chartTopBooks = CreateChart("Top 10 Sách Bán Chạy Nhất");
            dgvTopBooks = CreateGrid();

            splitProd.Panel1.Controls.Add(chartTopBooks); // Trái: Biểu đồ
            splitProd.Panel2.Controls.Add(dgvTopBooks);   // Phải: Số liệu chi tiết
            tabProd.Controls.Add(splitProd);

            // --- TAB 3: KHO HÀNG (Tồn kho, Sắp hết, Tồn lâu) ---
            TabPage tabInv = new TabPage("Cảnh Báo Kho Hàng");
            TableLayoutPanel tblInv = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };

            // Ô 1: Biểu đồ tròn tỷ lệ tồn kho theo thể loại
            chartInventory = CreateChart("Tỷ trọng Tồn kho theo Thể loại");

            // Ô 2: Grid Sách sắp hết
            GroupBox grpLow = new GroupBox { Text = "Sách sắp hết hàng (<10)", Dock = DockStyle.Fill };
            dgvLowStock = CreateGrid();
            grpLow.Controls.Add(dgvLowStock);

            // Ô 3: Grid Sách tồn kho lâu (Không bán được trong kỳ)
            GroupBox grpStag = new GroupBox { Text = "Sách tồn kho lâu (Không phát sinh số trong kỳ)", Dock = DockStyle.Fill };
            dgvStagnant = CreateGrid();
            grpStag.Controls.Add(dgvStagnant);

            tblInv.Controls.Add(chartInventory, 0, 0); // Row 0, Col 0
            tblInv.SetRowSpan(chartInventory, 2);      // Chart chiếm hết cột trái
            tblInv.Controls.Add(grpLow, 1, 0);         // Row 0, Col 1
            tblInv.Controls.Add(grpStag, 1, 1);        // Row 1, Col 1

            tabInv.Controls.Add(tblInv);

            // Add tabs
            tabMain.Controls.AddRange(new Control[] { tabBiz, tabProd, tabInv });

            this.Controls.Add(tabMain);
            this.Controls.Add(pnlDash);
            this.Controls.Add(pnlTop);

            this.Load += (s, e) => LoadData();
        }

        // --- HÀM HELPER TẠO CONTROL NHANH ---
        private Label CreateMetricLabel(string text, int x, Color color)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, 25),
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true
            };
        }

        private Chart CreateChart(string titleText)
        {
            Chart c = new Chart { Dock = DockStyle.Fill };
            ChartArea ca = new ChartArea();
            c.ChartAreas.Add(ca);
            Legend lg = new Legend { Docking = Docking.Top };
            c.Legends.Add(lg);
            c.Titles.Add(titleText).Font = new Font("Arial", 12, FontStyle.Bold);
            return c;
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
                AllowUserToAddRows = false
            };
        }

        // --- LOGIC LOAD DỮ LIỆU ---
        private void LoadData()
        {
            DateTime from = dtpFrom.Value;
            DateTime to = dtpTo.Value;

            // 1. Dashboard tổng quan
            decimal rev, prof;
            int orders;
            _reportService.GetDashboardStats(from, to, out rev, out prof, out orders);
            lblTotalRevenue.Text = $"Doanh thu: {rev:N0} đ";
            lblTotalProfit.Text = $"Lợi nhuận: {prof:N0} đ";
            lblTotalOrders.Text = $"Tổng đơn: {orders}";

            // 2. Chart Doanh thu & Lợi nhuận (Line Chart)
            DataTable dtRev = _reportService.GetRevenueAndProfit(from, to);
            chartRevenue.Series.Clear();

            Series serRev = new Series("Doanh Thu") { ChartType = SeriesChartType.Line, BorderWidth = 3, Color = Color.Green };
            Series serProf = new Series("Lợi Nhuận") { ChartType = SeriesChartType.Line, BorderWidth = 3, Color = Color.Blue };

            foreach (DataRow row in dtRev.Rows)
            {
                string date = Convert.ToDateTime(row["Ngay"]).ToString("dd/MM");
                serRev.Points.AddXY(date, row["DoanhThu"]);
                serProf.Points.AddXY(date, row["LoiNhuan"]);
            }
            chartRevenue.Series.Add(serRev);
            chartRevenue.Series.Add(serProf);

            // 3. Chart Số đơn hàng (Column Chart)
            chartOrders.Series.Clear();
            Series serOrd = new Series("Số Đơn Hàng") { ChartType = SeriesChartType.Column, Color = Color.OrangeRed };
            foreach (DataRow row in dtRev.Rows)
            {
                serOrd.Points.AddXY(Convert.ToDateTime(row["Ngay"]).ToString("dd/MM"), row["SoDonHang"]);
            }
            chartOrders.Series.Add(serOrd);

            // 4. Chart & Grid Sách Bán Chạy (Bar Chart)
            DataTable dtTop = _reportService.GetTopSellingBooks(from, to);
            dgvTopBooks.DataSource = dtTop;
            if (dgvTopBooks.Columns["DoanhSo"] != null) dgvTopBooks.Columns["DoanhSo"].DefaultCellStyle.Format = "N0";

            chartTopBooks.Series.Clear();
            Series serTop = new Series("Số Lượng Bán") { ChartType = SeriesChartType.Bar, Color = Color.Teal };
            foreach (DataRow row in dtTop.Rows)
            {
                serTop.Points.AddXY(row["TenSach"].ToString(), row["SoLuongBan"]);
            }
            chartTopBooks.Series.Add(serTop);

            // 5. Chart Tồn kho theo thể loại (Pie Chart)
            DataTable dtInv = _reportService.GetInventoryByGenre();
            chartInventory.Series.Clear();
            Series serPie = new Series("Kho") { ChartType = SeriesChartType.Pie };
            serPie.IsValueShownAsLabel = true; // Hiện số trên miếng bánh
            foreach (DataRow row in dtInv.Rows)
            {
                serPie.Points.AddXY(row["TenTL"].ToString(), row["TongTon"]);
            }
            chartInventory.Series.Add(serPie);

            // 6. Grid Cảnh báo
            dgvLowStock.DataSource = _reportService.GetLowStockBooks(10); // Dưới 10 cuốn
            dgvStagnant.DataSource = _reportService.GetStagnantBooks(from, to);
        }
    }
}