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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmQuanLyHoaDon));
            dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            cboPayment = new Guna.UI2.WinForms.Guna2ComboBox();
            label1 = new Label();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            dgvInvoices = new Guna.UI2.WinForms.Guna2DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            btnSearch = new Guna.UI2.WinForms.Guna2Button();
            btnExportExcel = new Guna.UI2.WinForms.Guna2Button();
            btnPrintPDF = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)dgvInvoices).BeginInit();
            SuspendLayout();
            // 
            // dtpFrom
            // 
            dtpFrom.BorderRadius = 3;
            dtpFrom.Checked = true;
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
            cboPayment.Size = new Size(192, 36);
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
            txtSearch.BorderRadius = 3;
            txtSearch.CustomizableEdges = customizableEdges7;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Location = new Point(528, 12);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập từ khóa...";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtSearch.Size = new Size(243, 36);
            txtSearch.TabIndex = 4;
            // 
            // dgvInvoices
            // 
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvInvoices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvInvoices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoices.ColumnHeadersHeight = 40;
            dgvInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvInvoices.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8 });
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
            dgvInvoices.RowHeadersVisible = false;
            dgvInvoices.RowHeadersWidth = 51;
            dgvInvoices.Size = new Size(866, 357);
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
            dgvInvoices.ThemeStyle.ReadOnly = false;
            dgvInvoices.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvInvoices.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoices.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvInvoices.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvInvoices.ThemeStyle.RowsStyle.Height = 29;
            dgvInvoices.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvInvoices.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // Column1
            // 
            Column1.DataPropertyName = "MaHD";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.NullValue = null;
            Column1.DefaultCellStyle = dataGridViewCellStyle3;
            Column1.FillWeight = 30F;
            Column1.HeaderText = "Mã HĐ";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.DataPropertyName = "NgayLap";
            dataGridViewCellStyle4.Format = "g";
            dataGridViewCellStyle4.NullValue = null;
            Column2.DefaultCellStyle = dataGridViewCellStyle4;
            Column2.FillWeight = 95.95112F;
            Column2.HeaderText = "Ngày Lập";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.DataPropertyName = "KhachHang";
            Column3.FillWeight = 150F;
            Column3.HeaderText = "Khách Hàng";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.DataPropertyName = "NhanVien";
            Column4.FillWeight = 95.95112F;
            Column4.HeaderText = "Nhân Viên";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.DataPropertyName = "TongTien";
            dataGridViewCellStyle5.Format = "C0";
            dataGridViewCellStyle5.NullValue = null;
            Column5.DefaultCellStyle = dataGridViewCellStyle5;
            Column5.FillWeight = 95.95112F;
            Column5.HeaderText = "Tổng Tiền";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.DataPropertyName = "PhuongThucThanhToan";
            Column6.FillWeight = 95.95112F;
            Column6.HeaderText = "Thanh Toán";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.DataPropertyName = "TrangThai";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Column7.DefaultCellStyle = dataGridViewCellStyle6;
            Column7.FillWeight = 30F;
            Column7.HeaderText = "Trạng Thái";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.DataPropertyName = "GhiChu";
            Column8.FillWeight = 95.95112F;
            Column8.HeaderText = "Ghi Chú";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            // 
            // btnSearch
            // 
            btnSearch.BorderRadius = 5;
            btnSearch.CustomizableEdges = customizableEdges9;
            btnSearch.DisabledState.BorderColor = Color.DarkGray;
            btnSearch.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSearch.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSearch.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSearch.Font = new Font("Segoe UI", 9F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(777, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnSearch.Size = new Size(101, 36);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BorderRadius = 5;
            btnExportExcel.CustomizableEdges = customizableEdges11;
            btnExportExcel.DisabledState.BorderColor = Color.DarkGray;
            btnExportExcel.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExportExcel.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExportExcel.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExportExcel.FillColor = Color.FromArgb(0, 192, 0);
            btnExportExcel.Font = new Font("Segoe UI", 9F);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Location = new Point(635, 439);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnExportExcel.Size = new Size(102, 41);
            btnExportExcel.TabIndex = 7;
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnPrintPDF
            // 
            btnPrintPDF.BorderRadius = 5;
            btnPrintPDF.CustomizableEdges = customizableEdges13;
            btnPrintPDF.DisabledState.BorderColor = Color.DarkGray;
            btnPrintPDF.DisabledState.CustomBorderColor = Color.DarkGray;
            btnPrintPDF.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnPrintPDF.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnPrintPDF.FillColor = Color.FromArgb(255, 128, 0);
            btnPrintPDF.Font = new Font("Segoe UI", 9F);
            btnPrintPDF.ForeColor = Color.White;
            btnPrintPDF.Location = new Point(752, 439);
            btnPrintPDF.Name = "btnPrintPDF";
            btnPrintPDF.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnPrintPDF.Size = new Size(102, 41);
            btnPrintPDF.TabIndex = 8;
            btnPrintPDF.Text = "In PDF";
            btnPrintPDF.Click += btnPrintPDF_Click;
            // 
            // FrmQuanLyHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 492);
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
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
    }
}