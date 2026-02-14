using System.Drawing;
using System.Windows.Forms;

namespace quanlynhasach.Forms
{
    partial class FrmQuanLyHoaDon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmQuanLyHoaDon));
            dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            cboPayment = new Guna.UI2.WinForms.Guna2ComboBox();
            label1 = new Label();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            dgvInvoices = new Guna.UI2.WinForms.Guna2DataGridView();
            btnSearch = new Guna.UI2.WinForms.Guna2Button();
            btnExportExcel = new Guna.UI2.WinForms.Guna2Button();
            btnPrintPDF = new Guna.UI2.WinForms.Guna2Button();
            btnHuyHD = new Guna.UI2.WinForms.Guna2Button();
            MaHD = new DataGridViewTextBoxColumn();
            NgayLap = new DataGridViewTextBoxColumn();
            KhachHang = new DataGridViewTextBoxColumn();
            NhanVien = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            PhuongThucThanhToan = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            SuspendLayout();
            // 
            // dtpFrom
            // 
            dtpFrom.BorderRadius = 3;
            dtpFrom.Checked = true;
            dtpFrom.Cursor = Cursors.Hand;
            dtpFrom.CustomizableEdges = customizableEdges1;
            dtpFrom.FillColor = Color.FromArgb(0, 192, 0);
            dtpFrom.Font = new Font("Segoe UI", 9F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(12, 12);
            dtpFrom.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpFrom.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.ShadowDecoration.CustomizableEdges = customizableEdges2;
            dtpFrom.Size = new Size(136, 36);
            dtpFrom.TabIndex = 0;
            dtpFrom.Value = new DateTime(2026, 2, 10, 14, 55, 49, 322);
            // 
            // dtpTo
            // 
            dtpTo.BorderRadius = 3;
            dtpTo.Checked = true;
            dtpTo.Cursor = Cursors.Hand;
            dtpTo.CustomizableEdges = customizableEdges3;
            dtpTo.FillColor = Color.FromArgb(0, 192, 0);
            dtpTo.Font = new Font("Segoe UI", 9F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(186, 12);
            dtpTo.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpTo.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.ShadowDecoration.CustomizableEdges = customizableEdges4;
            dtpTo.Size = new Size(138, 36);
            dtpTo.TabIndex = 1;
            dtpTo.Value = new DateTime(2026, 2, 10, 14, 55, 49, 341);
            // 
            // cboPayment
            // 
            cboPayment.BackColor = Color.Transparent;
            cboPayment.BorderRadius = 3;
            cboPayment.Cursor = Cursors.Hand;
            cboPayment.CustomizableEdges = customizableEdges5;
            cboPayment.DrawMode = DrawMode.OwnerDrawFixed;
            cboPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayment.FocusedColor = Color.FromArgb(94, 148, 255);
            cboPayment.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cboPayment.Font = new Font("Segoe UI", 10F);
            cboPayment.ForeColor = Color.FromArgb(68, 88, 112);
            cboPayment.ItemHeight = 30;
            cboPayment.Items.AddRange(new object[] { "Tất cả", "TienMat", "ChuyenKhoan" });
            cboPayment.Location = new Point(330, 12);
            cboPayment.Name = "cboPayment";
            cboPayment.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cboPayment.Size = new Size(208, 36);
            cboPayment.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(154, 18);
            label1.Name = "label1";
            label1.Size = new Size(31, 25);
            label1.TabIndex = 3;
            label1.Text = "⮕";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderRadius = 3;
            txtSearch.Cursor = Cursors.IBeam;
            txtSearch.CustomizableEdges = customizableEdges7;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Location = new Point(544, 12);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập từ khóa...";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtSearch.Size = new Size(502, 36);
            txtSearch.TabIndex = 4;
            // 
            // dgvInvoices
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvInvoices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInvoices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoices.ColumnHeadersHeight = 40;
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvInvoices.Columns.AddRange(new DataGridViewColumn[] { MaHD, NgayLap, KhachHang, NhanVien, TongTien, PhuongThucThanhToan, TrangThai, GhiChu });
            dgvInvoices.Cursor = Cursors.Hand;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvInvoices.DefaultCellStyle = dataGridViewCellStyle7;
            dgvInvoices.GridColor = Color.FromArgb(231, 229, 255);
            dgvInvoices.Location = new Point(12, 55);
            dgvInvoices.Name = "dgvInvoices";
            dgvInvoices.ReadOnly = true;
            dgvInvoices.RowHeadersVisible = false;
            dgvInvoices.RowHeadersWidth = 51;
            dgvInvoices.Size = new Size(1156, 463);
            dgvInvoices.TabIndex = 5;
            dgvInvoices.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvInvoices.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvInvoices.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvInvoices.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvInvoices.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvInvoices.ThemeStyle.BackColor = Color.White;
            dgvInvoices.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgvInvoices.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvInvoices.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvInvoices.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvInvoices.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvInvoices.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvInvoices.ThemeStyle.HeaderStyle.Height = 40;
            dgvInvoices.ThemeStyle.ReadOnly = true;
            dgvInvoices.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvInvoices.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoices.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvInvoices.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvInvoices.ThemeStyle.RowsStyle.Height = 29;
            dgvInvoices.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvInvoices.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgvInvoices.CellDoubleClick += dgvInvoices_CellDoubleClick;
            dgvInvoices.CellFormatting += dgvInvoices_CellFormatting;
            dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BorderRadius = 5;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.CustomizableEdges = customizableEdges9;
            btnSearch.DisabledState.BorderColor = Color.DarkGray;
            btnSearch.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSearch.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSearch.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSearch.Font = new Font("Segoe UI", 9F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1067, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnSearch.Size = new Size(101, 36);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExportExcel.BorderRadius = 5;
            btnExportExcel.Cursor = Cursors.Hand;
            btnExportExcel.CustomizableEdges = customizableEdges11;
            btnExportExcel.DisabledState.BorderColor = Color.DarkGray;
            btnExportExcel.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExportExcel.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExportExcel.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExportExcel.FillColor = Color.FromArgb(0, 192, 0);
            btnExportExcel.Font = new Font("Segoe UI", 9F);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(937, 524);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnExportExcel.Size = new Size(102, 41);
            btnExportExcel.TabIndex = 7;
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnPrintPDF
            // 
            btnPrintPDF.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPrintPDF.BorderRadius = 5;
            btnPrintPDF.Cursor = Cursors.Hand;
            btnPrintPDF.CustomizableEdges = customizableEdges13;
            btnPrintPDF.DisabledState.BorderColor = Color.DarkGray;
            btnPrintPDF.DisabledState.CustomBorderColor = Color.DarkGray;
            btnPrintPDF.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnPrintPDF.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnPrintPDF.FillColor = Color.FromArgb(255, 128, 0);
            btnPrintPDF.Font = new Font("Segoe UI", 9F);
            btnPrintPDF.ForeColor = Color.White;
            btnPrintPDF.Location = new Point(1054, 524);
            btnPrintPDF.Name = "btnPrintPDF";
            btnPrintPDF.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnPrintPDF.Size = new Size(102, 41);
            btnPrintPDF.TabIndex = 8;
            btnPrintPDF.Text = "In PDF";
            btnPrintPDF.Click += btnPrintPDF_Click;
            // 
            // btnHuyHD
            // 
            btnHuyHD.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHuyHD.BorderRadius = 5;
            btnHuyHD.Cursor = Cursors.Hand;
            btnHuyHD.CustomizableEdges = customizableEdges15;
            btnHuyHD.DisabledState.BorderColor = Color.DarkGray;
            btnHuyHD.DisabledState.CustomBorderColor = Color.DarkGray;
            btnHuyHD.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnHuyHD.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnHuyHD.FillColor = Color.FromArgb(192, 0, 0);
            btnHuyHD.Font = new Font("Segoe UI", 9F);
            btnHuyHD.ForeColor = Color.White;
            btnHuyHD.Location = new Point(22, 524);
            btnHuyHD.Name = "btnHuyHD";
            btnHuyHD.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnHuyHD.Size = new Size(94, 41);
            btnHuyHD.TabIndex = 9;
            btnHuyHD.Text = "Hủy HD";
            btnHuyHD.Click += btnHuyHD_Click;
            // 
            // MaHD
            // 
            MaHD.DataPropertyName = "MaHD";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.NullValue = null;
            MaHD.DefaultCellStyle = dataGridViewCellStyle3;
            MaHD.FillWeight = 30F;
            MaHD.HeaderText = "Mã HĐ";
            MaHD.MinimumWidth = 6;
            MaHD.Name = "MaHD";
            MaHD.ReadOnly = true;
            // 
            // NgayLap
            // 
            NgayLap.DataPropertyName = "NgayLap";
            dataGridViewCellStyle4.Format = "g";
            dataGridViewCellStyle4.NullValue = null;
            NgayLap.DefaultCellStyle = dataGridViewCellStyle4;
            NgayLap.FillWeight = 95.95112F;
            NgayLap.HeaderText = "Ngày Lập";
            NgayLap.MinimumWidth = 6;
            NgayLap.Name = "NgayLap";
            NgayLap.ReadOnly = true;
            // 
            // KhachHang
            // 
            KhachHang.DataPropertyName = "KhachHang";
            KhachHang.FillWeight = 150F;
            KhachHang.HeaderText = "Khách Hàng";
            KhachHang.MinimumWidth = 6;
            KhachHang.Name = "KhachHang";
            KhachHang.ReadOnly = true;
            // 
            // NhanVien
            // 
            NhanVien.DataPropertyName = "NhanVien";
            NhanVien.FillWeight = 95.95112F;
            NhanVien.HeaderText = "Nhân Viên";
            NhanVien.MinimumWidth = 6;
            NhanVien.Name = "NhanVien";
            NhanVien.ReadOnly = true;
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle5.Format = "C0";
            dataGridViewCellStyle5.NullValue = null;
            TongTien.DefaultCellStyle = dataGridViewCellStyle5;
            TongTien.FillWeight = 95.95112F;
            TongTien.HeaderText = "Tổng Tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            TongTien.ReadOnly = true;
            // 
            // PhuongThucThanhToan
            // 
            PhuongThucThanhToan.DataPropertyName = "PhuongThucThanhToan";
            PhuongThucThanhToan.FillWeight = 90F;
            PhuongThucThanhToan.HeaderText = "Thanh Toán";
            PhuongThucThanhToan.MinimumWidth = 6;
            PhuongThucThanhToan.Name = "PhuongThucThanhToan";
            PhuongThucThanhToan.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TrangThai.DefaultCellStyle = dataGridViewCellStyle6;
            TrangThai.FillWeight = 50F;
            TrangThai.HeaderText = "Trạng Thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.FillWeight = 120F;
            GhiChu.HeaderText = "Ghi Chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            GhiChu.ReadOnly = true;
            // 
            // FrmQuanLyHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 574);
            Controls.Add(btnHuyHD);
            Controls.Add(btnPrintPDF);
            Controls.Add(btnExportExcel);
            Controls.Add(btnSearch);
            Controls.Add(dgvInvoices);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(cboPayment);
            Controls.Add(dtpTo);
            Controls.Add(dtpFrom);
            Font = new Font("Segoe UI", 9F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmQuanLyHoaDon";
            Text = "Quản Lý Hóa Đơn";
            Load += FrmQuanLyHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFrom;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTo;
        private Guna.UI2.WinForms.Guna2ComboBox cboPayment;
        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2DataGridView dgvInvoices;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private Guna.UI2.WinForms.Guna2Button btnExportExcel;
        private Guna.UI2.WinForms.Guna2Button btnPrintPDF;
        private Guna.UI2.WinForms.Guna2Button btnHuyHD;
        private DataGridViewTextBoxColumn MaHD;
        private DataGridViewTextBoxColumn NgayLap;
        private DataGridViewTextBoxColumn KhachHang;
        private DataGridViewTextBoxColumn NhanVien;
        private DataGridViewTextBoxColumn TongTien;
        private DataGridViewTextBoxColumn PhuongThucThanhToan;
        private DataGridViewTextBoxColumn TrangThai;
        private DataGridViewTextBoxColumn GhiChu;
    }
}