#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmThongKe
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private FlowLayoutPanel pnlLocNgay;
    private Label lblTuNgay;
    private DateTimePicker dtpTuNgay;
    private Label lblDenNgay;
    private DateTimePicker dtpDenNgay;
    private Button btnThongKe;
    private TableLayoutPanel layoutKpi;
    private Panel pnlDoanhThu;
    private Label lblTongDoanhThuTitle;
    private Label lblTongDoanhThu;
    private Panel pnlSoHoaDon;
    private Label lblSoHoaDonTitle;
    private Label lblSoHoaDon;
    private Panel pnlTrungBinh;
    private Label lblTrungBinhTitle;
    private Label lblGiaTriTrungBinhHoaDon;
    private TableLayoutPanel layoutDuLieu;
    private Panel pnlBieuDoKhung;
    private Label lblBieuDo;
    private Panel pnlBieuDo;
    private Panel pnlTopSanPhamKhung;
    private Label lblTopSanPham;
    private DataGridView dgvTopSanPham;
    private DataGridViewTextBoxColumn colTopMaSanPham;
    private DataGridViewTextBoxColumn colTopTenSanPham;
    private DataGridViewTextBoxColumn colSoLuongDaBan;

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
        layoutMain = new TableLayoutPanel();
        lblTitle = new Label();
        pnlLocNgay = new FlowLayoutPanel();
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        btnThongKe = new Button();
        layoutKpi = new TableLayoutPanel();
        pnlDoanhThu = new Panel();
        lblTongDoanhThuTitle = new Label();
        lblTongDoanhThu = new Label();
        pnlSoHoaDon = new Panel();
        lblSoHoaDonTitle = new Label();
        lblSoHoaDon = new Label();
        pnlTrungBinh = new Panel();
        lblTrungBinhTitle = new Label();
        lblGiaTriTrungBinhHoaDon = new Label();
        layoutDuLieu = new TableLayoutPanel();
        pnlBieuDoKhung = new Panel();
        lblBieuDo = new Label();
        pnlBieuDo = new Panel();
        pnlTopSanPhamKhung = new Panel();
        lblTopSanPham = new Label();
        dgvTopSanPham = new DataGridView();
        colTopMaSanPham = new DataGridViewTextBoxColumn();
        colTopTenSanPham = new DataGridViewTextBoxColumn();
        colSoLuongDaBan = new DataGridViewTextBoxColumn();
        layoutMain.SuspendLayout();
        pnlLocNgay.SuspendLayout();
        layoutKpi.SuspendLayout();
        pnlDoanhThu.SuspendLayout();
        pnlSoHoaDon.SuspendLayout();
        pnlTrungBinh.SuspendLayout();
        layoutDuLieu.SuspendLayout();
        pnlBieuDoKhung.SuspendLayout();
        pnlTopSanPhamKhung.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTopSanPham).BeginInit();
        SuspendLayout();
        // 
        // layoutMain
        // 
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(pnlLocNgay, 0, 1);
        layoutMain.Controls.Add(layoutKpi, 0, 2);
        layoutMain.Controls.Add(layoutDuLieu, 0, 3);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.RowCount = 4;
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.Name = "layoutMain";
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Báo cáo thống kê & Doanh thu";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlLocNgay
        // 
        pnlLocNgay.Controls.Add(lblTuNgay);
        pnlLocNgay.Controls.Add(dtpTuNgay);
        pnlLocNgay.Controls.Add(lblDenNgay);
        pnlLocNgay.Controls.Add(dtpDenNgay);
        pnlLocNgay.Controls.Add(btnThongKe);
        pnlLocNgay.Dock = DockStyle.Fill;
        pnlLocNgay.Margin = new Padding(0);
        pnlLocNgay.Name = "pnlLocNgay";
        pnlLocNgay.Padding = new Padding(0, 7, 0, 5);
        pnlLocNgay.WrapContents = false;
        // 
        // lblTuNgay
        // 
        lblTuNgay.AutoSize = false;
        lblTuNgay.Margin = new Padding(0, 5, 6, 0);
        lblTuNgay.Name = "lblTuNgay";
        lblTuNgay.Size = new Size(60, 28);
        lblTuNgay.Text = "Từ ngày:";
        lblTuNgay.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.Format = DateTimePickerFormat.Short;
        dtpTuNgay.Margin = new Padding(0, 2, 18, 0);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(135, 28);
        // 
        // lblDenNgay
        // 
        lblDenNgay.AutoSize = false;
        lblDenNgay.Margin = new Padding(0, 5, 6, 0);
        lblDenNgay.Name = "lblDenNgay";
        lblDenNgay.Size = new Size(65, 28);
        lblDenNgay.Text = "Đến ngày:";
        lblDenNgay.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.Format = DateTimePickerFormat.Short;
        dtpDenNgay.Margin = new Padding(0, 2, 12, 0);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(135, 28);
        // 
        // btnThongKe
        // 
        btnThongKe.Margin = new Padding(0, 1, 0, 0);
        btnThongKe.Name = "btnThongKe";
        btnThongKe.Size = new Size(110, 32);
        btnThongKe.Text = "Thống kê";
        btnThongKe.Click += btnThongKe_Click;
        // 
        // layoutKpi
        // 
        layoutKpi.ColumnCount = 3;
        layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        layoutKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        layoutKpi.Controls.Add(pnlDoanhThu, 0, 0);
        layoutKpi.Controls.Add(pnlSoHoaDon, 1, 0);
        layoutKpi.Controls.Add(pnlTrungBinh, 2, 0);
        layoutKpi.Dock = DockStyle.Fill;
        layoutKpi.Margin = new Padding(0, 3, 0, 8);
        layoutKpi.Name = "layoutKpi";
        layoutKpi.RowCount = 1;
        layoutKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // pnlDoanhThu
        // 
        pnlDoanhThu.BackColor = Color.White;
        pnlDoanhThu.Controls.Add(lblTongDoanhThuTitle);
        pnlDoanhThu.Controls.Add(lblTongDoanhThu);
        pnlDoanhThu.Dock = DockStyle.Fill;
        pnlDoanhThu.Margin = new Padding(0, 0, 8, 0);
        pnlDoanhThu.Name = "pnlDoanhThu";
        // 
        // lblTongDoanhThuTitle
        // 
        lblTongDoanhThuTitle.ForeColor = Color.FromArgb(100, 112, 121);
        lblTongDoanhThuTitle.Location = new Point(15, 10);
        lblTongDoanhThuTitle.Name = "lblTongDoanhThuTitle";
        lblTongDoanhThuTitle.Size = new Size(250, 25);
        lblTongDoanhThuTitle.Text = "TỔNG DOANH THU";
        // 
        // lblTongDoanhThu
        // 
        lblTongDoanhThu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTongDoanhThu.Location = new Point(15, 38);
        lblTongDoanhThu.Name = "lblTongDoanhThu";
        lblTongDoanhThu.Size = new Size(290, 42);
        lblTongDoanhThu.Text = "0 đ";
        lblTongDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlSoHoaDon
        // 
        pnlSoHoaDon.BackColor = Color.White;
        pnlSoHoaDon.Controls.Add(lblSoHoaDonTitle);
        pnlSoHoaDon.Controls.Add(lblSoHoaDon);
        pnlSoHoaDon.Dock = DockStyle.Fill;
        pnlSoHoaDon.Margin = new Padding(4, 0, 4, 0);
        pnlSoHoaDon.Name = "pnlSoHoaDon";
        // 
        // lblSoHoaDonTitle
        // 
        lblSoHoaDonTitle.ForeColor = Color.FromArgb(100, 112, 121);
        lblSoHoaDonTitle.Location = new Point(15, 10);
        lblSoHoaDonTitle.Name = "lblSoHoaDonTitle";
        lblSoHoaDonTitle.Size = new Size(250, 25);
        lblSoHoaDonTitle.Text = "SỐ HÓA ĐƠN ĐÃ THANH TOÁN";
        // 
        // lblSoHoaDon
        // 
        lblSoHoaDon.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblSoHoaDon.Location = new Point(15, 38);
        lblSoHoaDon.Name = "lblSoHoaDon";
        lblSoHoaDon.Size = new Size(290, 42);
        lblSoHoaDon.Text = "0";
        lblSoHoaDon.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlTrungBinh
        // 
        pnlTrungBinh.BackColor = Color.White;
        pnlTrungBinh.Controls.Add(lblTrungBinhTitle);
        pnlTrungBinh.Controls.Add(lblGiaTriTrungBinhHoaDon);
        pnlTrungBinh.Dock = DockStyle.Fill;
        pnlTrungBinh.Margin = new Padding(8, 0, 0, 0);
        pnlTrungBinh.Name = "pnlTrungBinh";
        // 
        // lblTrungBinhTitle
        // 
        lblTrungBinhTitle.ForeColor = Color.FromArgb(100, 112, 121);
        lblTrungBinhTitle.Location = new Point(15, 10);
        lblTrungBinhTitle.Name = "lblTrungBinhTitle";
        lblTrungBinhTitle.Size = new Size(250, 25);
        lblTrungBinhTitle.Text = "GIÁ TRỊ TRUNG BÌNH HÓA ĐƠN";
        // 
        // lblGiaTriTrungBinhHoaDon
        // 
        lblGiaTriTrungBinhHoaDon.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblGiaTriTrungBinhHoaDon.Location = new Point(15, 38);
        lblGiaTriTrungBinhHoaDon.Name = "lblGiaTriTrungBinhHoaDon";
        lblGiaTriTrungBinhHoaDon.Size = new Size(290, 42);
        lblGiaTriTrungBinhHoaDon.Text = "0 đ";
        lblGiaTriTrungBinhHoaDon.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // layoutDuLieu
        // 
        layoutDuLieu.ColumnCount = 2;
        layoutDuLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        layoutDuLieu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        layoutDuLieu.Controls.Add(pnlBieuDoKhung, 0, 0);
        layoutDuLieu.Controls.Add(pnlTopSanPhamKhung, 1, 0);
        layoutDuLieu.Dock = DockStyle.Fill;
        layoutDuLieu.Margin = new Padding(0, 4, 0, 0);
        layoutDuLieu.Name = "layoutDuLieu";
        layoutDuLieu.RowCount = 1;
        layoutDuLieu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // pnlBieuDoKhung
        // 
        pnlBieuDoKhung.BackColor = Color.White;
        pnlBieuDoKhung.Controls.Add(pnlBieuDo);
        pnlBieuDoKhung.Controls.Add(lblBieuDo);
        pnlBieuDoKhung.Dock = DockStyle.Fill;
        pnlBieuDoKhung.Margin = new Padding(0, 0, 8, 0);
        pnlBieuDoKhung.Name = "pnlBieuDoKhung";
        pnlBieuDoKhung.Padding = new Padding(12);
        // 
        // lblBieuDo
        // 
        lblBieuDo.Dock = DockStyle.Top;
        lblBieuDo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBieuDo.Name = "lblBieuDo";
        lblBieuDo.Size = new Size(600, 35);
        lblBieuDo.Text = "Doanh thu theo ngày";
        lblBieuDo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlBieuDo
        // 
        pnlBieuDo.BackColor = Color.White;
        pnlBieuDo.Dock = DockStyle.Fill;
        pnlBieuDo.Name = "pnlBieuDo";
        pnlBieuDo.Paint += pnlBieuDo_Paint;
        // 
        // pnlTopSanPhamKhung
        // 
        pnlTopSanPhamKhung.BackColor = Color.White;
        pnlTopSanPhamKhung.Controls.Add(dgvTopSanPham);
        pnlTopSanPhamKhung.Controls.Add(lblTopSanPham);
        pnlTopSanPhamKhung.Dock = DockStyle.Fill;
        pnlTopSanPhamKhung.Margin = new Padding(8, 0, 0, 0);
        pnlTopSanPhamKhung.Name = "pnlTopSanPhamKhung";
        pnlTopSanPhamKhung.Padding = new Padding(12);
        // 
        // lblTopSanPham
        // 
        lblTopSanPham.Dock = DockStyle.Top;
        lblTopSanPham.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTopSanPham.Name = "lblTopSanPham";
        lblTopSanPham.Size = new Size(300, 35);
        lblTopSanPham.Text = "Top 10 sản phẩm bán chạy";
        lblTopSanPham.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvTopSanPham
        // 
        dgvTopSanPham.AllowUserToAddRows = false;
        dgvTopSanPham.AllowUserToDeleteRows = false;
        dgvTopSanPham.AllowUserToResizeRows = false;
        dgvTopSanPham.AutoGenerateColumns = false;
        dgvTopSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTopSanPham.ColumnHeadersHeight = 42;
        dgvTopSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvTopSanPham.Columns.AddRange(new DataGridViewColumn[] { colTopMaSanPham, colTopTenSanPham, colSoLuongDaBan });
        dgvTopSanPham.Dock = DockStyle.Fill;
        dgvTopSanPham.MultiSelect = false;
        dgvTopSanPham.Name = "dgvTopSanPham";
        dgvTopSanPham.ReadOnly = true;
        dgvTopSanPham.RowHeadersVisible = false;
        dgvTopSanPham.RowTemplate.Height = 34;
        dgvTopSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // colTopMaSanPham
        // 
        colTopMaSanPham.DataPropertyName = "MaSanPham";
        colTopMaSanPham.FillWeight = 22F;
        colTopMaSanPham.HeaderText = "Mã";
        colTopMaSanPham.Name = "colTopMaSanPham";
        colTopMaSanPham.ReadOnly = true;
        // 
        // colTopTenSanPham
        // 
        colTopTenSanPham.DataPropertyName = "TenSanPham";
        colTopTenSanPham.FillWeight = 53F;
        colTopTenSanPham.HeaderText = "Sản phẩm";
        colTopTenSanPham.Name = "colTopTenSanPham";
        colTopTenSanPham.ReadOnly = true;
        // 
        // colSoLuongDaBan
        // 
        colSoLuongDaBan.DataPropertyName = "SoLuongDaBan";
        colSoLuongDaBan.FillWeight = 25F;
        colSoLuongDaBan.HeaderText = "Đã bán";
        colSoLuongDaBan.Name = "colSoLuongDaBan";
        colSoLuongDaBan.ReadOnly = true;
        // 
        // FrmThongKe
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(1100, 700);
        Controls.Add(layoutMain);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(950, 620);
        Name = "FrmThongKe";
        Padding = new Padding(20);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thống kê";
        Load += FrmThongKe_Load;
        layoutMain.ResumeLayout(false);
        pnlLocNgay.ResumeLayout(false);
        pnlLocNgay.PerformLayout();
        layoutKpi.ResumeLayout(false);
        pnlDoanhThu.ResumeLayout(false);
        pnlSoHoaDon.ResumeLayout(false);
        pnlTrungBinh.ResumeLayout(false);
        layoutDuLieu.ResumeLayout(false);
        pnlBieuDoKhung.ResumeLayout(false);
        pnlTopSanPhamKhung.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTopSanPham).EndInit();
        ResumeLayout(false);
    }
}
