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
        dgvHoaDon = new DataGridView();
        lblSectionHoaDon = new Label();
        dgvChiTiet = new DataGridView();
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
        lblTitle.Location = new Point(18, 19);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(853, 36);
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
        panel1.Location = new Point(18, 55);
        panel1.Name = "panel1";
        panel1.Padding = new Padding(14, 15, 14, 15);
        panel1.Size = new Size(853, 96);
        panel1.TabIndex = 1;
        // 
        // btnLoc
        // 
        btnLoc.Location = new Point(267, 15);
        btnLoc.Name = "btnLoc";
        btnLoc.Size = new Size(133, 34);
        btnLoc.TabIndex = 4;
        btnLoc.Text = "Lọc";
        btnLoc.Click += btnLoc_Click;
        // 
        // btnInHoaDon
        // 
        btnInHoaDon.Location = new Point(414, 15);
        btnInHoaDon.Name = "btnInHoaDon";
        btnInHoaDon.Size = new Size(160, 34);
        btnInHoaDon.TabIndex = 5;
        btnInHoaDon.Text = "In hóa đơn";
        btnInHoaDon.Click += btnInHoaDon_Click;
        // 
        // dtpDenNgay
        // 
        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.Location = new Point(92, 56);
        dtpDenNgay.Name = "dtpDenNgay";
        dtpDenNgay.Size = new Size(152, 27);
        dtpDenNgay.TabIndex = 3;
        // 
        // dtpTuNgay
        // 
        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.Location = new Point(92, 15);
        dtpTuNgay.Name = "dtpTuNgay";
        dtpTuNgay.Size = new Size(152, 27);
        dtpTuNgay.TabIndex = 2;
        // 
        // label2
        // 
        label2.Location = new Point(16, 56);
        label2.Name = "label2";
        label2.Size = new Size(68, 28);
        label2.TabIndex = 1;
        label2.Text = "Đến ngày :";
        label2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label1
        // 
        label1.Location = new Point(16, 15);
        label1.Name = "label1";
        label1.Size = new Size(68, 28);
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
        splitContainer1.Location = new Point(18, 151);
        splitContainer1.Name = "splitContainer1";
        splitContainer1.Orientation = Orientation.Horizontal;
        // 
        // splitContainer1.Panel1
        // 
        splitContainer1.Panel1.Controls.Add(dgvHoaDon);
        splitContainer1.Panel1.Controls.Add(lblSectionHoaDon);
        splitContainer1.Panel1MinSize = 170;
        // 
        // splitContainer1.Panel2
        // 
        splitContainer1.Panel2.Controls.Add(dgvChiTiet);
        splitContainer1.Panel2.Controls.Add(lblSectionChiTiet);
        splitContainer1.Panel2MinSize = 170;
        splitContainer1.Size = new Size(853, 449);
        splitContainer1.SplitterDistance = 232;
        splitContainer1.SplitterWidth = 8;
        splitContainer1.TabIndex = 2;
        // 
        // dgvHoaDon
        // 
        dgvHoaDon.AllowUserToAddRows = false;
        dgvHoaDon.AllowUserToDeleteRows = false;
        dgvHoaDon.AllowUserToResizeRows = false;
        dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHoaDon.Dock = DockStyle.Fill;
        dgvHoaDon.Location = new Point(0, 21);
        dgvHoaDon.MultiSelect = false;
        dgvHoaDon.Name = "dgvHoaDon";
        dgvHoaDon.ReadOnly = true;
        dgvHoaDon.RowHeadersVisible = false;
        dgvHoaDon.RowHeadersWidth = 51;
        dgvHoaDon.RowTemplate.Height = 34;
        dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHoaDon.Size = new Size(853, 211);
        dgvHoaDon.TabIndex = 0;
        dgvHoaDon.CellClick += dgvHoaDon_CellClick;
        dgvHoaDon.CellContentClick += dgvHoaDon_CellContentClick;
        // 
        // lblSectionHoaDon
        // 
        lblSectionHoaDon.Dock = DockStyle.Top;
        lblSectionHoaDon.Location = new Point(0, 0);
        lblSectionHoaDon.Name = "lblSectionHoaDon";
        lblSectionHoaDon.Padding = new Padding(12, 0, 0, 0);
        lblSectionHoaDon.Size = new Size(853, 21);
        lblSectionHoaDon.TabIndex = 1;
        lblSectionHoaDon.Tag = "SectionHeader";
        lblSectionHoaDon.Text = "DANH SÁCH HÓA ĐƠN";
        // 
        // dgvChiTiet
        // 
        dgvChiTiet.AllowUserToAddRows = false;
        dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChiTiet.Dock = DockStyle.Fill;
        dgvChiTiet.Location = new Point(0, 38);
        dgvChiTiet.Name = "dgvChiTiet";
        dgvChiTiet.ReadOnly = true;
        dgvChiTiet.RowHeadersVisible = false;
        dgvChiTiet.RowHeadersWidth = 51;
        dgvChiTiet.Size = new Size(853, 171);
        dgvChiTiet.TabIndex = 1;
        // 
        // lblSectionChiTiet
        // 
        lblSectionChiTiet.Dock = DockStyle.Top;
        lblSectionChiTiet.Location = new Point(0, 0);
        lblSectionChiTiet.Name = "lblSectionChiTiet";
        lblSectionChiTiet.Padding = new Padding(12, 0, 0, 0);
        lblSectionChiTiet.Size = new Size(853, 38);
        lblSectionChiTiet.TabIndex = 0;
        lblSectionChiTiet.Tag = "SectionHeader";
        lblSectionChiTiet.Text = "CHI TIẾT HÓA ĐƠN / MÓN ĐÃ GỌI";
        lblSectionChiTiet.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // FrmHoaDon
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(889, 619);
        Controls.Add(splitContainer1);
        Controls.Add(panel1);
        Controls.Add(lblTitle);
        Name = "FrmHoaDon";
        Padding = new Padding(18, 19, 18, 19);
        Text = "Quản lý hóa đơn";
        Load += FrmHoaDon_Load;
        panel1.ResumeLayout(false);
        splitContainer1.Panel1.ResumeLayout(false);
        splitContainer1.Panel2.ResumeLayout(false);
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
