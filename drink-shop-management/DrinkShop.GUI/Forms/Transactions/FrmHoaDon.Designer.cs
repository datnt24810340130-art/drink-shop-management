#nullable disable

namespace DrinkShop.GUI.Forms.Transactions;

partial class FrmHoaDon
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private DataGridViewTextBoxColumn colMaHoaDon;
    private DataGridViewTextBoxColumn colTenBan;
    private DataGridViewTextBoxColumn colTenNhanVien;
    private DataGridViewTextBoxColumn colNgayTao;
    private DataGridViewTextBoxColumn colTongTien;
    private DataGridViewTextBoxColumn colGiamGia;
    private DataGridViewTextBoxColumn colTienKhachDua;
    private DataGridViewTextBoxColumn colTienThoi;
    private DataGridViewTextBoxColumn colTrangThai;
    private DataGridViewTextBoxColumn colTenSanPham;
    private DataGridViewTextBoxColumn colSoLuong;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewTextBoxColumn colThanhTien;
    private DataGridViewTextBoxColumn colGhiChu;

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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHoaDon));
        lblTitle = new Label();
        panel1 = new Panel();
        btnLoc = new Button();
        btnInHoaDon = new Button();
        dtpDenNgay = new DateTimePicker();
        dtpTuNgay = new DateTimePicker();
        label2 = new Label();
        label1 = new Label();
        printDocHoaDon = new System.Drawing.Printing.PrintDocument();
        printPreviewHoaDon = new PrintPreviewDialog();
        splitContainer1 = new SplitContainer();
        lblSectionHoaDon = new Label();
        dgvHoaDon = new DataGridView();
        colMaHoaDon = new DataGridViewTextBoxColumn();
        colTenBan = new DataGridViewTextBoxColumn();
        colTenNhanVien = new DataGridViewTextBoxColumn();
        colNgayTao = new DataGridViewTextBoxColumn();
        colTongTien = new DataGridViewTextBoxColumn();
        colGiamGia = new DataGridViewTextBoxColumn();
        colTienKhachDua = new DataGridViewTextBoxColumn();
        colTienThoi = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        dgvChiTiet = new DataGridView();
        colTenSanPham = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colThanhTien = new DataGridViewTextBoxColumn();
        colGhiChu = new DataGridViewTextBoxColumn();
        lblSectionChiTiet = new Label();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
        splitContainer1.Panel1.SuspendLayout();
        splitContainer1.Panel2.SuspendLayout();
        splitContainer1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Location = new Point(20, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(960, 52);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Quản lý hóa đơn & phiếu tính tiền";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // panel1
        // 
        panel1.Controls.Add(btnLoc);
        panel1.Controls.Add(btnInHoaDon);
        panel1.Controls.Add(dtpDenNgay);
        panel1.Controls.Add(dtpTuNgay);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(label1);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(20, 65);
        panel1.Name = "panel1";
        panel1.Padding = new Padding(16);
        panel1.Size = new Size(960, 122);
        panel1.TabIndex = 1;
        // 
        // btnLoc
        // 
        btnLoc.Location = new Point(300, 16);
        btnLoc.Name = "btnLoc";
        btnLoc.Size = new Size(150, 36);
        btnLoc.TabIndex = 4;
        btnLoc.Text = "Lọc";
        btnLoc.Click += btnLoc_Click;
        // 
        // btnInHoaDon
        // 
        btnInHoaDon.Location = new Point(466, 16);
        btnInHoaDon.Name = "btnInHoaDon";
        btnInHoaDon.Size = new Size(180, 36);
        btnInHoaDon.TabIndex = 5;
        btnInHoaDon.Text = "In hóa đơn";
        btnInHoaDon.Click += btnInHoaDon_Click;
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.Location = new Point(103, 59);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(170, 29);
        dtpDenNgay.TabIndex = 3;
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.Location = new Point(103, 16);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(170, 29);
        dtpTuNgay.TabIndex = 2;
        // 
        // label2
        // 
        label2.AutoSize = false;
        label2.Location = new Point(18, 59);
        label2.Name = "label2";
        label2.Size = new Size(76, 29);
        label2.TabIndex = 1;
        label2.Text = "Đến ngày :";
        label2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label1
        // 
        label1.AutoSize = false;
        label1.Location = new Point(18, 16);
        label1.Name = "label1";
        label1.Size = new Size(76, 29);
        label1.TabIndex = 0;
        label1.Text = "Từ ngày :";
        label1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // printDocHoaDon
        // 
        printDocHoaDon.PrintPage += printDocHoaDon_PrintPage;
        // 
        // printPreviewHoaDon
        // 
        printPreviewHoaDon.AutoScrollMargin = new Size(0, 0);
        printPreviewHoaDon.AutoScrollMinSize = new Size(0, 0);
        printPreviewHoaDon.ClientSize = new Size(400, 300);
        printPreviewHoaDon.Enabled = true;
        printPreviewHoaDon.Icon = (Icon)resources.GetObject("printPreviewHoaDon.Icon");
        printPreviewHoaDon.Name = "printPreviewHoaDon";
        printPreviewHoaDon.Visible = false;
        // 
        // splitContainer1
        // 
        splitContainer1.Dock = DockStyle.Fill;
        splitContainer1.Location = new Point(20, 206);
        splitContainer1.Name = "splitContainer1";
        splitContainer1.Orientation = Orientation.Horizontal;
        // 
        // splitContainer1.Panel1
        // 
        splitContainer1.Panel1.Controls.Add(lblSectionHoaDon);
        splitContainer1.Panel1.Controls.Add(dgvHoaDon);
        splitContainer1.Panel1MinSize = 170;
        splitContainer1.Panel1.Padding = new Padding(0);
        // 
        // splitContainer1.Panel2
        // 
        splitContainer1.Panel2.Controls.Add(dgvChiTiet);
        splitContainer1.Panel2.Controls.Add(lblSectionChiTiet);
        splitContainer1.Panel2MinSize = 170;
        splitContainer1.Panel2.Padding = new Padding(0);
        splitContainer1.Size = new Size(960, 424);
        splitContainer1.SplitterDistance = 220;
        splitContainer1.SplitterWidth = 8;
        splitContainer1.TabIndex = 2;
        // 
        // lblSectionHoaDon
        //
        lblSectionHoaDon.AutoSize = false;
        lblSectionHoaDon.Dock = DockStyle.Top;
        lblSectionHoaDon.Location = new Point(0, 0);
        lblSectionHoaDon.Name = "lblSectionHoaDon";
        lblSectionHoaDon.Padding = new Padding(14, 0, 0, 0);
        lblSectionHoaDon.Size = new Size(960, 40);
        lblSectionHoaDon.TabIndex = 1;
        lblSectionHoaDon.Tag = "SectionHeader";
        lblSectionHoaDon.Text = "DANH SÁCH HÓA ĐƠN";
        lblSectionHoaDon.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvHoaDon
        // 
        dgvHoaDon.AllowUserToAddRows = false;
        dgvHoaDon.AllowUserToDeleteRows = false;
        dgvHoaDon.AllowUserToResizeRows = false;
        dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHoaDon.Dock = DockStyle.Fill;
        dgvHoaDon.Location = new Point(0, 0);
        dgvHoaDon.MultiSelect = false;
        dgvHoaDon.Name = "dgvHoaDon";
        dgvHoaDon.ReadOnly = true;
        dgvHoaDon.RowHeadersVisible = false;
        dgvHoaDon.RowHeadersWidth = 51;
        dgvHoaDon.RowTemplate.Height = 34;
        dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHoaDon.Size = new Size(320, 424);
        dgvHoaDon.TabIndex = 0;
        dgvHoaDon.AutoGenerateColumns = false;
        colMaHoaDon.DataPropertyName = "MaHoaDon";
        colMaHoaDon.HeaderText = "Mã hóa đơn";
        colMaHoaDon.Name = "MaHoaDon";
        colMaHoaDon.ReadOnly = true;
        colTenBan.DataPropertyName = "TenBan";
        colTenBan.HeaderText = "Tên bàn";
        colTenBan.Name = "TenBan";
        colTenBan.ReadOnly = true;
        colTenNhanVien.DataPropertyName = "TenNhanVien";
        colTenNhanVien.HeaderText = "Thu ngân";
        colTenNhanVien.Name = "TenNhanVien";
        colTenNhanVien.ReadOnly = true;
        colNgayTao.DataPropertyName = "NgayTao";
        colNgayTao.HeaderText = "Ngày/giờ tạo";
        colNgayTao.Name = "NgayTao";
        colNgayTao.ReadOnly = true;
        colTongTien.DataPropertyName = "TongTien";
        colTongTien.HeaderText = "Tổng tiền (VNĐ)";
        colTongTien.Name = "TongTien";
        colTongTien.ReadOnly = true;
        colGiamGia.DataPropertyName = "GiamGia";
        colGiamGia.HeaderText = "Giảm giá (%)";
        colGiamGia.Name = "GiamGia";
        colGiamGia.ReadOnly = true;
        colTienKhachDua.DataPropertyName = "TienKhachDua";
        colTienKhachDua.HeaderText = "Khách đưa (VNĐ)";
        colTienKhachDua.Name = "TienKhachDua";
        colTienKhachDua.ReadOnly = true;
        colTienThoi.DataPropertyName = "TienThoi";
        colTienThoi.HeaderText = "Tiền thối (VNĐ)";
        colTienThoi.Name = "TienThoi";
        colTienThoi.ReadOnly = true;
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "TrangThai";
        colTrangThai.ReadOnly = true;
        dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] {
            colMaHoaDon,
            colTenBan,
            colTenNhanVien,
            colNgayTao,
            colTongTien,
            colGiamGia,
            colTienKhachDua,
            colTienThoi,
            colTrangThai
        });
        dgvHoaDon.CellClick += dgvHoaDon_CellClick;
        // 
        // dgvChiTiet
        // 
        dgvChiTiet.AllowUserToAddRows = false;
        dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChiTiet.Dock = DockStyle.Fill;
        dgvChiTiet.Location = new Point(0, 21);
        dgvChiTiet.Name = "dgvChiTiet";
        dgvChiTiet.ReadOnly = true;
        dgvChiTiet.RowHeadersVisible = false;
        dgvChiTiet.RowHeadersWidth = 51;
        dgvChiTiet.Size = new Size(636, 403);
        dgvChiTiet.TabIndex = 1;
        dgvChiTiet.AutoGenerateColumns = false;
        colTenSanPham.DataPropertyName = "TenSanPham";
        colTenSanPham.HeaderText = "Tên đồ uống";
        colTenSanPham.Name = "TenSanPham";
        colTenSanPham.ReadOnly = true;
        colSoLuong.DataPropertyName = "SoLuong";
        colSoLuong.HeaderText = "Số lượng";
        colSoLuong.Name = "SoLuong";
        colSoLuong.ReadOnly = true;
        colDonGia.DataPropertyName = "DonGia";
        colDonGia.HeaderText = "Đơn giá (VNĐ)";
        colDonGia.Name = "DonGia";
        colDonGia.ReadOnly = true;
        colThanhTien.DataPropertyName = "ThanhTien";
        colThanhTien.HeaderText = "Thành tiền (VNĐ)";
        colThanhTien.Name = "ThanhTien";
        colThanhTien.ReadOnly = true;
        colGhiChu.DataPropertyName = "GhiChu";
        colGhiChu.HeaderText = "Ghi chú (Đường/Đá)";
        colGhiChu.Name = "GhiChu";
        colGhiChu.ReadOnly = true;
        dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] {
            colTenSanPham,
            colSoLuong,
            colDonGia,
            colThanhTien,
            colGhiChu
        });
        // 
        // lblSectionChiTiet
        //
        lblSectionChiTiet.AutoSize = false;
        lblSectionChiTiet.Dock = DockStyle.Top;
        lblSectionChiTiet.Location = new Point(0, 0);
        lblSectionChiTiet.Name = "lblSectionChiTiet";
        lblSectionChiTiet.Padding = new Padding(14, 0, 0, 0);
        lblSectionChiTiet.Size = new Size(636, 40);
        lblSectionChiTiet.TabIndex = 0;
        lblSectionChiTiet.Tag = "SectionHeader";
        lblSectionChiTiet.Text = "CHI TIẾT HÓA ĐƠN / MÓN ĐÃ GỌI";
        lblSectionChiTiet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // FrmHoaDon
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        Controls.Add(splitContainer1);
        Controls.Add(panel1);
        Controls.Add(lblTitle);
        Name = "FrmHoaDon";
        Padding = new Padding(20);
        Text = "Quản lý hóa đơn";
        Load += FrmHoaDon_Load;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        splitContainer1.Panel1.ResumeLayout(false);
        splitContainer1.Panel1.PerformLayout();
        splitContainer1.Panel2.ResumeLayout(false);
        splitContainer1.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
        splitContainer1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
        ResumeLayout(false);
    }

    private Panel panel1;
    private Button btnLoc;
    private Button btnInHoaDon;
    private DateTimePicker dtpDenNgay;
    private DateTimePicker dtpTuNgay;
    private Label label2;
    private Label label1;
    private System.Drawing.Printing.PrintDocument printDocHoaDon;
    private PrintPreviewDialog printPreviewHoaDon;
    private SplitContainer splitContainer1;
    private DataGridView dgvHoaDon;
    private DataGridView dgvChiTiet;
    private Label lblSectionChiTiet;
    private Label lblSectionHoaDon;
}
