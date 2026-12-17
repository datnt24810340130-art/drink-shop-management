#nullable disable

namespace DrinkShop.GUI.Forms.Transactions;

partial class FrmBanHang
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel tblMain;
    private Panel pnlBan;
    private Label lblSoDoBan;
    private FlowLayoutPanel flpBan;
    private Panel pnlThucDon;
    private Label lblThucDon;
    private Panel pnlTimKiem;
    private ComboBox cboDanhMuc;
    private TextBox txtTimMon;
    private FlowLayoutPanel flpThucDon;
    private Panel pnlGioHang;
    private Label lblBanDangChon;
    private DataGridView dgvGioHang;
    private Panel pnlGhiChu;
    private TextBox txtGhiChuMon;
    private Button btnCapNhatGhiChu;
    private Button btnXoaMon;
    private Panel pnlChuyenGop;
    private ComboBox cboBanChuyenGop;
    private Button btnChuyenBan;
    private Button btnGopBan;
    private Panel pnlThanhToan;
    private TableLayoutPanel tblThanhToan;
    private Label lblTongTien;
    private TextBox txtTongTien;
    private Label lblGiamGia;
    private NumericUpDown numGiamGia;
    private Label lblKhachCanTra;
    private TextBox txtKhachCanTra;
    private Label lblTienKhachDua;
    private TextBox txtTienKhachDua;
    private Label lblTienThoi;
    private TextBox txtTienThoi;
    private TableLayoutPanel tblPaymentButtons;
    private Button btnLuuOrder;
    private Button btnThanhToan;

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
        tblMain = new TableLayoutPanel();
        pnlBan = new Panel();
        flpBan = new FlowLayoutPanel();
        lblSoDoBan = new Label();
        pnlThucDon = new Panel();
        flpThucDon = new FlowLayoutPanel();
        pnlTimKiem = new Panel();
        txtTimMon = new TextBox();
        cboDanhMuc = new ComboBox();
        lblThucDon = new Label();
        pnlGioHang = new Panel();
        dgvGioHang = new DataGridView();
        pnlGhiChu = new Panel();
        txtGhiChuMon = new TextBox();
        btnCapNhatGhiChu = new Button();
        btnXoaMon = new Button();
        pnlChuyenGop = new Panel();
        cboBanChuyenGop = new ComboBox();
        btnChuyenBan = new Button();
        btnGopBan = new Button();
        pnlThanhToan = new Panel();
        tblThanhToan = new TableLayoutPanel();
        lblTongTien = new Label();
        txtTongTien = new TextBox();
        lblGiamGia = new Label();
        numGiamGia = new NumericUpDown();
        lblKhachCanTra = new Label();
        txtKhachCanTra = new TextBox();
        lblTienKhachDua = new Label();
        txtTienKhachDua = new TextBox();
        lblTienThoi = new Label();
        txtTienThoi = new TextBox();
        tblPaymentButtons = new TableLayoutPanel();
        btnLuuOrder = new Button();
        btnThanhToan = new Button();
        lblBanDangChon = new Label();
        tblMain.SuspendLayout();
        pnlBan.SuspendLayout();
        pnlThucDon.SuspendLayout();
        pnlTimKiem.SuspendLayout();
        pnlGioHang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
        pnlGhiChu.SuspendLayout();
        pnlChuyenGop.SuspendLayout();
        pnlThanhToan.SuspendLayout();
        tblThanhToan.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numGiamGia).BeginInit();
        tblPaymentButtons.SuspendLayout();
        SuspendLayout();
        // 
        // tblMain
        // 
        tblMain.ColumnCount = 3;
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        tblMain.Controls.Add(pnlBan, 0, 0);
        tblMain.Controls.Add(pnlThucDon, 1, 0);
        tblMain.Controls.Add(pnlGioHang, 2, 0);
        tblMain.Dock = DockStyle.Fill;
        tblMain.Location = new Point(9, 10);
        tblMain.Name = "tblMain";
        tblMain.RowCount = 1;
        tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMain.Size = new Size(1004, 628);
        tblMain.TabIndex = 0;
        // 
        // pnlBan
        // 
        pnlBan.Controls.Add(flpBan);
        pnlBan.Controls.Add(lblSoDoBan);
        pnlBan.Dock = DockStyle.Fill;
        pnlBan.Location = new Point(0, 0);
        pnlBan.Margin = new Padding(0, 0, 5, 0);
        pnlBan.Name = "pnlBan";
        pnlBan.Padding = new Padding(7, 8, 7, 8);
        pnlBan.Size = new Size(256, 628);
        pnlBan.TabIndex = 0;
        // 
        // flpBan
        // 
        flpBan.AutoScroll = true;
        flpBan.Dock = DockStyle.Fill;
        flpBan.Location = new Point(7, 42);
        flpBan.Name = "flpBan";
        flpBan.Padding = new Padding(4);
        flpBan.Size = new Size(242, 578);
        flpBan.TabIndex = 1;
        // 
        // lblSoDoBan
        // 
        lblSoDoBan.Dock = DockStyle.Top;
        lblSoDoBan.Location = new Point(7, 8);
        lblSoDoBan.Name = "lblSoDoBan";
        lblSoDoBan.Size = new Size(242, 34);
        lblSoDoBan.TabIndex = 0;
        lblSoDoBan.Tag = "SectionHeader";
        lblSoDoBan.Text = "SƠ ĐỒ BÀN";
        lblSoDoBan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlThucDon
        // 
        pnlThucDon.Controls.Add(flpThucDon);
        pnlThucDon.Controls.Add(pnlTimKiem);
        pnlThucDon.Controls.Add(lblThucDon);
        pnlThucDon.Dock = DockStyle.Fill;
        pnlThucDon.Location = new Point(264, 0);
        pnlThucDon.Margin = new Padding(3, 0, 3, 0);
        pnlThucDon.Name = "pnlThucDon";
        pnlThucDon.Padding = new Padding(7, 8, 7, 8);
        pnlThucDon.Size = new Size(365, 628);
        pnlThucDon.TabIndex = 1;
        // 
        // flpThucDon
        // 
        flpThucDon.AutoScroll = true;
        flpThucDon.Dock = DockStyle.Fill;
        flpThucDon.Location = new Point(7, 82);
        flpThucDon.Name = "flpThucDon";
        flpThucDon.Padding = new Padding(4);
        flpThucDon.Size = new Size(351, 538);
        flpThucDon.TabIndex = 2;
        // 
        // pnlTimKiem
        // 
        pnlTimKiem.Controls.Add(txtTimMon);
        pnlTimKiem.Controls.Add(cboDanhMuc);
        pnlTimKiem.Dock = DockStyle.Top;
        pnlTimKiem.Location = new Point(7, 42);
        pnlTimKiem.Name = "pnlTimKiem";
        pnlTimKiem.Padding = new Padding(4);
        pnlTimKiem.Size = new Size(351, 40);
        pnlTimKiem.TabIndex = 1;
        // 
        // txtTimMon
        // 
        txtTimMon.Dock = DockStyle.Fill;
        txtTimMon.Location = new Point(116, 4);
        txtTimMon.Name = "txtTimMon";
        txtTimMon.PlaceholderText = "Tìm tên món...";
        txtTimMon.Size = new Size(231, 27);
        txtTimMon.TabIndex = 1;
        txtTimMon.TextChanged += txtTimMon_TextChanged;
        // 
        // cboDanhMuc
        // 
        cboDanhMuc.Dock = DockStyle.Left;
        cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDanhMuc.FormattingEnabled = true;
        cboDanhMuc.Location = new Point(4, 4);
        cboDanhMuc.Name = "cboDanhMuc";
        cboDanhMuc.Size = new Size(112, 28);
        cboDanhMuc.TabIndex = 0;
        cboDanhMuc.SelectedIndexChanged += cboDanhMuc_SelectedIndexChanged;
        // 
        // lblThucDon
        // 
        lblThucDon.Dock = DockStyle.Top;
        lblThucDon.Location = new Point(7, 8);
        lblThucDon.Name = "lblThucDon";
        lblThucDon.Size = new Size(351, 34);
        lblThucDon.TabIndex = 0;
        lblThucDon.Tag = "SectionHeader";
        lblThucDon.Text = "THỰC ĐƠN ĐỒ UỐNG";
        lblThucDon.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlGioHang
        // 
        pnlGioHang.Controls.Add(dgvGioHang);
        pnlGioHang.Controls.Add(pnlGhiChu);
        pnlGioHang.Controls.Add(pnlChuyenGop);
        pnlGioHang.Controls.Add(pnlThanhToan);
        pnlGioHang.Controls.Add(lblBanDangChon);
        pnlGioHang.Dock = DockStyle.Fill;
        pnlGioHang.Location = new Point(637, 0);
        pnlGioHang.Margin = new Padding(5, 0, 0, 0);
        pnlGioHang.Name = "pnlGioHang";
        pnlGioHang.Padding = new Padding(7, 8, 7, 8);
        pnlGioHang.Size = new Size(367, 628);
        pnlGioHang.TabIndex = 2;
        // 
        // dgvGioHang
        // 
        dgvGioHang.AllowUserToAddRows = false;
        dgvGioHang.AllowUserToDeleteRows = false;
        dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGioHang.ColumnHeadersHeight = 36;
        dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvGioHang.Dock = DockStyle.Fill;
        dgvGioHang.Location = new Point(7, 42);
        dgvGioHang.MultiSelect = false;
        dgvGioHang.Name = "dgvGioHang";
        dgvGioHang.ReadOnly = true;
        dgvGioHang.RowHeadersVisible = false;
        dgvGioHang.RowHeadersWidth = 51;
        dgvGioHang.RowTemplate.Height = 34;
        dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGioHang.Size = new Size(353, 303);
        dgvGioHang.TabIndex = 1;
        // 
        // pnlGhiChu
        // 
        pnlGhiChu.Controls.Add(txtGhiChuMon);
        pnlGhiChu.Controls.Add(btnCapNhatGhiChu);
        pnlGhiChu.Controls.Add(btnXoaMon);
        pnlGhiChu.Dock = DockStyle.Bottom;
        pnlGhiChu.Location = new Point(7, 345);
        pnlGhiChu.Name = "pnlGhiChu";
        pnlGhiChu.Padding = new Padding(4);
        pnlGhiChu.Size = new Size(353, 40);
        pnlGhiChu.TabIndex = 2;
        // 
        // txtGhiChuMon
        // 
        txtGhiChuMon.Dock = DockStyle.Fill;
        txtGhiChuMon.Location = new Point(4, 4);
        txtGhiChuMon.Name = "txtGhiChuMon";
        txtGhiChuMon.PlaceholderText = "70% đường, 50% đá...";
        txtGhiChuMon.Size = new Size(345, 27);
        txtGhiChuMon.TabIndex = 0;
        // 
        // btnCapNhatGhiChu
        // 
        btnCapNhatGhiChu.Location = new Point(0, 0);
        btnCapNhatGhiChu.Name = "btnCapNhatGhiChu";
        btnCapNhatGhiChu.Size = new Size(64, 32);
        btnCapNhatGhiChu.TabIndex = 1;
        btnCapNhatGhiChu.Text = "Cập nhật ghi chú";
        btnCapNhatGhiChu.Click += btnCapNhatGhiChu_Click;
        // 
        // btnXoaMon
        // 
        btnXoaMon.Location = new Point(0, 0);
        btnXoaMon.Name = "btnXoaMon";
        btnXoaMon.Size = new Size(68, 32);
        btnXoaMon.TabIndex = 2;
        btnXoaMon.Text = "Xóa món";
        btnXoaMon.Click += btnXoaMon_Click;
        // 
        // pnlChuyenGop
        // 
        pnlChuyenGop.Controls.Add(cboBanChuyenGop);
        pnlChuyenGop.Controls.Add(btnChuyenBan);
        pnlChuyenGop.Controls.Add(btnGopBan);
        pnlChuyenGop.Dock = DockStyle.Bottom;
        pnlChuyenGop.Location = new Point(7, 385);
        pnlChuyenGop.Name = "pnlChuyenGop";
        pnlChuyenGop.Padding = new Padding(4);
        pnlChuyenGop.Size = new Size(353, 40);
        pnlChuyenGop.TabIndex = 3;
        // 
        // cboBanChuyenGop
        // 
        cboBanChuyenGop.Dock = DockStyle.Fill;
        cboBanChuyenGop.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBanChuyenGop.FormattingEnabled = true;
        cboBanChuyenGop.Location = new Point(4, 4);
        cboBanChuyenGop.Name = "cboBanChuyenGop";
        cboBanChuyenGop.Size = new Size(345, 28);
        cboBanChuyenGop.TabIndex = 0;
        // 
        // btnChuyenBan
        // 
        btnChuyenBan.Location = new Point(0, 0);
        btnChuyenBan.Name = "btnChuyenBan";
        btnChuyenBan.Size = new Size(78, 32);
        btnChuyenBan.TabIndex = 1;
        btnChuyenBan.Text = "Chuyển bàn";
        btnChuyenBan.Click += btnChuyenBan_Click;
        // 
        // btnGopBan
        // 
        btnGopBan.Location = new Point(0, 0);
        btnGopBan.Name = "btnGopBan";
        btnGopBan.Size = new Size(68, 32);
        btnGopBan.TabIndex = 2;
        btnGopBan.Text = "Gộp bàn";
        btnGopBan.Click += btnGopBan_Click;
        // 
        // pnlThanhToan
        // 
        pnlThanhToan.Controls.Add(tblThanhToan);
        pnlThanhToan.Dock = DockStyle.Bottom;
        pnlThanhToan.Location = new Point(7, 425);
        pnlThanhToan.Name = "pnlThanhToan";
        pnlThanhToan.Padding = new Padding(7, 8, 7, 8);
        pnlThanhToan.Size = new Size(353, 195);
        pnlThanhToan.TabIndex = 4;
        // 
        // tblThanhToan
        // 
        tblThanhToan.ColumnCount = 2;
        tblThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        tblThanhToan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        tblThanhToan.Controls.Add(lblTongTien, 0, 0);
        tblThanhToan.Controls.Add(txtTongTien, 1, 0);
        tblThanhToan.Controls.Add(lblGiamGia, 0, 1);
        tblThanhToan.Controls.Add(numGiamGia, 1, 1);
        tblThanhToan.Controls.Add(lblKhachCanTra, 0, 2);
        tblThanhToan.Controls.Add(txtKhachCanTra, 1, 2);
        tblThanhToan.Controls.Add(lblTienKhachDua, 0, 3);
        tblThanhToan.Controls.Add(txtTienKhachDua, 1, 3);
        tblThanhToan.Controls.Add(lblTienThoi, 0, 4);
        tblThanhToan.Controls.Add(txtTienThoi, 1, 4);
        tblThanhToan.Controls.Add(tblPaymentButtons, 0, 5);
        tblThanhToan.Dock = DockStyle.Fill;
        tblThanhToan.Location = new Point(7, 8);
        tblThanhToan.Name = "tblThanhToan";
        tblThanhToan.RowCount = 6;
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblThanhToan.Size = new Size(339, 179);
        tblThanhToan.TabIndex = 0;
        // 
        // lblTongTien
        // 
        lblTongTien.Dock = DockStyle.Fill;
        lblTongTien.Location = new Point(3, 0);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.Size = new Size(136, 26);
        lblTongTien.TabIndex = 0;
        lblTongTien.Text = "Tổng tiền:";
        lblTongTien.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTongTien
        // 
        txtTongTien.Dock = DockStyle.Fill;
        txtTongTien.Location = new Point(145, 3);
        txtTongTien.Name = "txtTongTien";
        txtTongTien.ReadOnly = true;
        txtTongTien.Size = new Size(191, 27);
        txtTongTien.TabIndex = 1;
        txtTongTien.TextAlign = HorizontalAlignment.Right;
        // 
        // lblGiamGia
        // 
        lblGiamGia.Dock = DockStyle.Fill;
        lblGiamGia.Location = new Point(3, 26);
        lblGiamGia.Name = "lblGiamGia";
        lblGiamGia.Size = new Size(136, 26);
        lblGiamGia.TabIndex = 2;
        lblGiamGia.Text = "Giảm giá (%):";
        lblGiamGia.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // numGiamGia
        // 
        numGiamGia.Dock = DockStyle.Fill;
        numGiamGia.Location = new Point(145, 29);
        numGiamGia.Name = "numGiamGia";
        numGiamGia.Size = new Size(191, 27);
        numGiamGia.TabIndex = 1;
        numGiamGia.TextAlign = HorizontalAlignment.Right;
        numGiamGia.ValueChanged += numGiamGia_ValueChanged;
        // 
        // lblKhachCanTra
        // 
        lblKhachCanTra.Dock = DockStyle.Fill;
        lblKhachCanTra.Location = new Point(3, 52);
        lblKhachCanTra.Name = "lblKhachCanTra";
        lblKhachCanTra.Size = new Size(136, 26);
        lblKhachCanTra.TabIndex = 3;
        lblKhachCanTra.Text = "Khách cần trả:";
        lblKhachCanTra.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtKhachCanTra
        // 
        txtKhachCanTra.Dock = DockStyle.Fill;
        txtKhachCanTra.Location = new Point(145, 55);
        txtKhachCanTra.Name = "txtKhachCanTra";
        txtKhachCanTra.ReadOnly = true;
        txtKhachCanTra.Size = new Size(191, 27);
        txtKhachCanTra.TabIndex = 4;
        txtKhachCanTra.TextAlign = HorizontalAlignment.Right;
        // 
        // lblTienKhachDua
        // 
        lblTienKhachDua.Dock = DockStyle.Fill;
        lblTienKhachDua.Location = new Point(3, 78);
        lblTienKhachDua.Name = "lblTienKhachDua";
        lblTienKhachDua.Size = new Size(136, 26);
        lblTienKhachDua.TabIndex = 5;
        lblTienKhachDua.Text = "Tiền khách đưa:";
        lblTienKhachDua.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTienKhachDua
        // 
        txtTienKhachDua.Dock = DockStyle.Fill;
        txtTienKhachDua.Location = new Point(145, 81);
        txtTienKhachDua.Name = "txtTienKhachDua";
        txtTienKhachDua.Size = new Size(191, 27);
        txtTienKhachDua.TabIndex = 6;
        txtTienKhachDua.TextAlign = HorizontalAlignment.Right;
        txtTienKhachDua.TextChanged += txtTienKhachDua_TextChanged;
        // 
        // lblTienThoi
        // 
        lblTienThoi.Dock = DockStyle.Fill;
        lblTienThoi.Location = new Point(3, 104);
        lblTienThoi.Name = "lblTienThoi";
        lblTienThoi.Size = new Size(136, 26);
        lblTienThoi.TabIndex = 7;
        lblTienThoi.Text = "Tiền thừa:";
        lblTienThoi.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTienThoi
        // 
        txtTienThoi.Dock = DockStyle.Fill;
        txtTienThoi.Location = new Point(145, 107);
        txtTienThoi.Name = "txtTienThoi";
        txtTienThoi.ReadOnly = true;
        txtTienThoi.Size = new Size(191, 27);
        txtTienThoi.TabIndex = 8;
        txtTienThoi.TextAlign = HorizontalAlignment.Right;
        // 
        // tblPaymentButtons
        // 
        tblPaymentButtons.ColumnCount = 2;
        tblThanhToan.SetColumnSpan(tblPaymentButtons, 2);
        tblPaymentButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblPaymentButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblPaymentButtons.Controls.Add(btnLuuOrder, 0, 0);
        tblPaymentButtons.Controls.Add(btnThanhToan, 1, 0);
        tblPaymentButtons.Dock = DockStyle.Fill;
        tblPaymentButtons.Location = new Point(3, 133);
        tblPaymentButtons.Name = "tblPaymentButtons";
        tblPaymentButtons.RowCount = 1;
        tblPaymentButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblPaymentButtons.Size = new Size(333, 43);
        tblPaymentButtons.TabIndex = 6;
        // 
        // btnLuuOrder
        // 
        btnLuuOrder.Dock = DockStyle.Fill;
        btnLuuOrder.Location = new Point(2, 4);
        btnLuuOrder.Margin = new Padding(2, 4, 3, 2);
        btnLuuOrder.Name = "btnLuuOrder";
        btnLuuOrder.Size = new Size(161, 37);
        btnLuuOrder.TabIndex = 0;
        btnLuuOrder.Text = "Lưu order";
        btnLuuOrder.Click += btnLuuOrder_Click;
        // 
        // btnThanhToan
        // 
        btnThanhToan.Dock = DockStyle.Fill;
        btnThanhToan.Location = new Point(169, 4);
        btnThanhToan.Margin = new Padding(3, 4, 2, 2);
        btnThanhToan.Name = "btnThanhToan";
        btnThanhToan.Size = new Size(162, 37);
        btnThanhToan.TabIndex = 1;
        btnThanhToan.Text = "Thanh toán";
        btnThanhToan.Click += btnThanhToan_Click;
        // 
        // lblBanDangChon
        // 
        lblBanDangChon.Dock = DockStyle.Top;
        lblBanDangChon.Location = new Point(7, 8);
        lblBanDangChon.Name = "lblBanDangChon";
        lblBanDangChon.Size = new Size(353, 34);
        lblBanDangChon.TabIndex = 0;
        lblBanDangChon.Tag = "SectionHeader";
        lblBanDangChon.Text = "Chưa chọn bàn";
        lblBanDangChon.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // FrmBanHang
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1022, 648);
        Controls.Add(tblMain);
        MinimumSize = new Size(891, 593);
        Name = "FrmBanHang";
        Padding = new Padding(9, 10, 9, 10);
        Text = "Bán hàng POS";
        Load += FrmBanHang_Load;
        tblMain.ResumeLayout(false);
        pnlBan.ResumeLayout(false);
        pnlThucDon.ResumeLayout(false);
        pnlTimKiem.ResumeLayout(false);
        pnlTimKiem.PerformLayout();
        pnlGioHang.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
        pnlGhiChu.ResumeLayout(false);
        pnlGhiChu.PerformLayout();
        pnlChuyenGop.ResumeLayout(false);
        pnlThanhToan.ResumeLayout(false);
        tblThanhToan.ResumeLayout(false);
        tblThanhToan.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numGiamGia).EndInit();
        tblPaymentButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}
