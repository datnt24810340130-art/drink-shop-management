#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmThongKe
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Panel pnlFilter;
    private Label lblNgayBatDau;
    private DateTimePicker dtpNgayBatDau;
    private Label lblNgayKetThuc;
    private DateTimePicker dtpNgayKetThuc;
    private Button btnLoc;
    private Panel pnlSummary;
    private Label lblTongDoanhThuTitle;
    private Label lblTongDoanhThu;
    private Label lblSoHoaDonTitle;
    private Label lblSoHoaDon;
    private Label lblBinhQuanTitle;
    private Label lblBinhQuan;
    private Panel pnlDaily;
    private Label lblDailyTitle;
    private DataGridView dgvDoanhThu;
    private Panel pnlProducts;
    private Label lblProductsTitle;
    private DataGridView dgvSanPhamBanChay;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dailyHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dailyRowStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle productHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle productRowStyle = new DataGridViewCellStyle();
        lblTitle = new Label();
        pnlFilter = new Panel();
        lblNgayBatDau = new Label();
        dtpNgayBatDau = new DateTimePicker();
        lblNgayKetThuc = new Label();
        dtpNgayKetThuc = new DateTimePicker();
        btnLoc = new Button();
        pnlSummary = new Panel();
        lblTongDoanhThuTitle = new Label();
        lblTongDoanhThu = new Label();
        lblSoHoaDonTitle = new Label();
        lblSoHoaDon = new Label();
        lblBinhQuanTitle = new Label();
        lblBinhQuan = new Label();
        pnlDaily = new Panel();
        lblDailyTitle = new Label();
        dgvDoanhThu = new DataGridView();
        pnlProducts = new Panel();
        lblProductsTitle = new Label();
        dgvSanPhamBanChay = new DataGridView();
        pnlFilter.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlDaily.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
        pnlProducts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPhamBanChay).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblTitle.Height = 59;
        lblTitle.Text = "Báo cáo thống kê & Doanh thu";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlFilter
        // 
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(lblNgayBatDau);
        pnlFilter.Controls.Add(dtpNgayBatDau);
        pnlFilter.Controls.Add(lblNgayKetThuc);
        pnlFilter.Controls.Add(dtpNgayKetThuc);
        pnlFilter.Controls.Add(btnLoc);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 70;
        pnlFilter.Padding = new Padding(12);
        // 
        // Date filters
        // 
        lblNgayBatDau.AutoSize = true;
        lblNgayBatDau.ForeColor = Color.FromArgb(70, 83, 92);
        lblNgayBatDau.Location = new Point(14, 10);
        lblNgayBatDau.Text = "Từ ngày";
        dtpNgayBatDau.Format = DateTimePickerFormat.Short;
        dtpNgayBatDau.Location = new Point(14, 34);
        dtpNgayBatDau.Size = new Size(150, 27);
        lblNgayKetThuc.AutoSize = true;
        lblNgayKetThuc.ForeColor = Color.FromArgb(70, 83, 92);
        lblNgayKetThuc.Location = new Point(185, 10);
        lblNgayKetThuc.Text = "Đến ngày";
        dtpNgayKetThuc.Format = DateTimePickerFormat.Short;
        dtpNgayKetThuc.Location = new Point(185, 34);
        dtpNgayKetThuc.Size = new Size(150, 27);
        btnLoc.BackColor = Color.FromArgb(26, 188, 156);
        btnLoc.Cursor = Cursors.Hand;
        btnLoc.FlatAppearance.BorderSize = 0;
        btnLoc.FlatStyle = FlatStyle.Flat;
        btnLoc.ForeColor = Color.White;
        btnLoc.Location = new Point(355, 29);
        btnLoc.Size = new Size(112, 45);
        btnLoc.Text = "Lọc báo cáo";
        btnLoc.UseVisualStyleBackColor = false;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.Transparent;
        pnlSummary.Controls.Add(lblTongDoanhThuTitle);
        pnlSummary.Controls.Add(lblTongDoanhThu);
        pnlSummary.Controls.Add(lblSoHoaDonTitle);
        pnlSummary.Controls.Add(lblSoHoaDon);
        pnlSummary.Controls.Add(lblBinhQuanTitle);
        pnlSummary.Controls.Add(lblBinhQuan);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Height = 94;
        // 
        // Summary labels
        // 
        ConfigureSummary(lblTongDoanhThuTitle, lblTongDoanhThu, "Tổng doanh thu", "—", 0);
        ConfigureSummary(lblSoHoaDonTitle, lblSoHoaDon, "Số hóa đơn", "—", 320);
        ConfigureSummary(lblBinhQuanTitle, lblBinhQuan, "Doanh thu / hóa đơn", "—", 640);
        // 
        // pnlDaily
        // 
        pnlDaily.BackColor = Color.White;
        pnlDaily.Controls.Add(dgvDoanhThu);
        pnlDaily.Controls.Add(lblDailyTitle);
        pnlDaily.Dock = DockStyle.Left;
        pnlDaily.Padding = new Padding(12);
        pnlDaily.Width = 475;
        lblDailyTitle.Dock = DockStyle.Top;
        lblDailyTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblDailyTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblDailyTitle.Height = 36;
        lblDailyTitle.Text = "Doanh thu theo ngày";
        lblDailyTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvDoanhThu
        // 
        ConfigureGrid(dgvDoanhThu, dailyHeaderStyle, dailyRowStyle);
        dgvDoanhThu.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Ngày", Name = "colNgay", FillWeight = 65 },
            new DataGridViewTextBoxColumn { HeaderText = "Số hóa đơn", Name = "colSoHoaDon", FillWeight = 55 },
            new DataGridViewTextBoxColumn { HeaderText = "Doanh thu", Name = "colDoanhThu", FillWeight = 80 });
        // 
        // pnlProducts
        // 
        pnlProducts.BackColor = Color.White;
        pnlProducts.Controls.Add(dgvSanPhamBanChay);
        pnlProducts.Controls.Add(lblProductsTitle);
        pnlProducts.Dock = DockStyle.Fill;
        pnlProducts.Padding = new Padding(12);
        lblProductsTitle.Dock = DockStyle.Top;
        lblProductsTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblProductsTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblProductsTitle.Height = 36;
        lblProductsTitle.Text = "Sản phẩm bán chạy";
        lblProductsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvSanPhamBanChay
        // 
        ConfigureGrid(dgvSanPhamBanChay, productHeaderStyle, productRowStyle);
        dgvSanPhamBanChay.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Sản phẩm", Name = "colTenSanPham", FillWeight = 100 },
            new DataGridViewTextBoxColumn { HeaderText = "Đã bán", Name = "colSoLuongDaBan", FillWeight = 55 },
            new DataGridViewTextBoxColumn { HeaderText = "Doanh thu", Name = "colDoanhThu", FillWeight = 80 });
        // 
        // FrmThongKe
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 248);
        ClientSize = new Size(1000, 650);
        Controls.Add(pnlProducts);
        Controls.Add(pnlDaily);
        Controls.Add(pnlSummary);
        Controls.Add(pnlFilter);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        Name = "FrmThongKe";
        Padding = new Padding(14, 16, 14, 16);
        Text = "Thống kê";
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlSummary.ResumeLayout(false);
        pnlDaily.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
        pnlProducts.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSanPhamBanChay).EndInit();
        ResumeLayout(false);
    }

    private static void ConfigureSummary(Label title, Label value, string caption, string initialValue, int left)
    {
        title.AutoSize = true;
        title.ForeColor = Color.FromArgb(70, 83, 92);
        title.Location = new Point(left + 16, 10);
        title.Text = caption;
        value.AutoSize = true;
        value.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        value.ForeColor = Color.FromArgb(44, 62, 80);
        value.Location = new Point(left + 16, 36);
        value.Text = initialValue;
    }

    private static void ConfigureGrid(DataGridView grid, DataGridViewCellStyle headerStyle, DataGridViewCellStyle rowStyle)
    {
        grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(44, 62, 80);
        headerStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        headerStyle.ForeColor = Color.White;
        headerStyle.SelectionBackColor = SystemColors.Highlight;
        headerStyle.SelectionForeColor = SystemColors.HighlightText;
        headerStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle = headerStyle;
        grid.ColumnHeadersHeight = 38;
        rowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        rowStyle.BackColor = SystemColors.Window;
        rowStyle.Font = new Font("Segoe UI", 9F);
        rowStyle.ForeColor = SystemColors.ControlText;
        rowStyle.SelectionBackColor = Color.FromArgb(204, 239, 232);
        rowStyle.SelectionForeColor = Color.FromArgb(30, 39, 44);
        grid.DefaultCellStyle = rowStyle;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 34;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }
}
