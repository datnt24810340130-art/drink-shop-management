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
        tblMain.Location = new Point(10, 10);
        tblMain.Name = "tblMain";
        tblMain.RowCount = 1;
        tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMain.Size = new Size(1130, 660);
        tblMain.TabIndex = 0;
        // 
        // pnlBan
        // 
        pnlBan.BackColor = Color.White;
        pnlBan.BorderStyle = BorderStyle.FixedSingle;
        pnlBan.Controls.Add(flpBan);
        pnlBan.Controls.Add(lblSoDoBan);
        pnlBan.Dock = DockStyle.Fill;
        pnlBan.Location = new Point(0, 0);
        pnlBan.Margin = new Padding(0, 0, 6, 0);
        pnlBan.Name = "pnlBan";
        pnlBan.Padding = new Padding(8);
        pnlBan.Size = new Size(287, 660);
        pnlBan.TabIndex = 0;
        // 
        // flpBan
        // 
        flpBan.AutoScroll = true;
        flpBan.BackColor = Color.White;
        flpBan.Dock = DockStyle.Fill;
        flpBan.Location = new Point(8, 44);
        flpBan.Name = "flpBan";
        flpBan.Padding = new Padding(4);
        flpBan.Size = new Size(269, 606);
        flpBan.TabIndex = 1;
        // 
        // lblSoDoBan
        // 
        lblSoDoBan.BackColor = Color.FromArgb(44, 62, 80);
        lblSoDoBan.Dock = DockStyle.Top;
        lblSoDoBan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblSoDoBan.ForeColor = Color.White;
        lblSoDoBan.Location = new Point(8, 8);
        lblSoDoBan.Name = "lblSoDoBan";
        lblSoDoBan.Size = new Size(269, 36);
        lblSoDoBan.TabIndex = 0;
        lblSoDoBan.Text = "SƠ ĐỒ BÀN";
        lblSoDoBan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlThucDon
        // 
        pnlThucDon.BackColor = Color.White;
        pnlThucDon.BorderStyle = BorderStyle.FixedSingle;
        pnlThucDon.Controls.Add(flpThucDon);
        pnlThucDon.Controls.Add(pnlTimKiem);
        pnlThucDon.Controls.Add(lblThucDon);
        pnlThucDon.Dock = DockStyle.Fill;
        pnlThucDon.Location = new Point(296, 0);
        pnlThucDon.Margin = new Padding(3, 0, 3, 0);
        pnlThucDon.Name = "pnlThucDon";
        pnlThucDon.Padding = new Padding(8);
        pnlThucDon.Size = new Size(412, 660);
        pnlThucDon.TabIndex = 1;
        // 
        // flpThucDon
        // 
        flpThucDon.AutoScroll = true;
        flpThucDon.BackColor = Color.White;
        flpThucDon.Dock = DockStyle.Fill;
        flpThucDon.Location = new Point(8, 86);
        flpThucDon.Name = "flpThucDon";
        flpThucDon.Padding = new Padding(4);
        flpThucDon.Size = new Size(394, 564);
        flpThucDon.TabIndex = 2;
        // 
        // pnlTimKiem
        // 
        pnlTimKiem.BackColor = Color.FromArgb(244, 246, 249);
        pnlTimKiem.Controls.Add(txtTimMon);
        pnlTimKiem.Controls.Add(cboDanhMuc);
        pnlTimKiem.Dock = DockStyle.Top;
        pnlTimKiem.Location = new Point(8, 44);
        pnlTimKiem.Name = "pnlTimKiem";
        pnlTimKiem.Padding = new Padding(4);
        pnlTimKiem.Size = new Size(394, 42);
        pnlTimKiem.TabIndex = 1;
        // 
        // txtTimMon
        // 
        txtTimMon.Dock = DockStyle.Fill;
        txtTimMon.Location = new Point(130, 4);
        txtTimMon.Name = "txtTimMon";
        txtTimMon.PlaceholderText = "Tìm tên món...";
        txtTimMon.Size = new Size(260, 29);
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
        cboDanhMuc.Size = new Size(126, 29);
        cboDanhMuc.TabIndex = 0;
        cboDanhMuc.SelectedIndexChanged += cboDanhMuc_SelectedIndexChanged;
        // 
        // lblThucDon
        // 
        lblThucDon.BackColor = Color.FromArgb(44, 62, 80);
        lblThucDon.Dock = DockStyle.Top;
        lblThucDon.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblThucDon.ForeColor = Color.White;
        lblThucDon.Location = new Point(8, 8);
        lblThucDon.Name = "lblThucDon";
        lblThucDon.Size = new Size(394, 36);
        lblThucDon.TabIndex = 0;
        lblThucDon.Text = "THỰC ĐƠN ĐỒ UỐNG";
        lblThucDon.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlGioHang
        // 
        pnlGioHang.BackColor = Color.White;
        pnlGioHang.BorderStyle = BorderStyle.FixedSingle;
        pnlGioHang.Controls.Add(dgvGioHang);
        pnlGioHang.Controls.Add(pnlGhiChu);
        pnlGioHang.Controls.Add(pnlChuyenGop);
        pnlGioHang.Controls.Add(pnlThanhToan);
        pnlGioHang.Controls.Add(lblBanDangChon);
        pnlGioHang.Dock = DockStyle.Fill;
        pnlGioHang.Location = new Point(717, 0);
        pnlGioHang.Margin = new Padding(6, 0, 0, 0);
        pnlGioHang.Name = "pnlGioHang";
        pnlGioHang.Padding = new Padding(8);
        pnlGioHang.Size = new Size(413, 660);
        pnlGioHang.TabIndex = 2;
        // 
        // dgvGioHang
        // 
        dgvGioHang.AllowUserToAddRows = false;
        dgvGioHang.AllowUserToDeleteRows = false;
        dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGioHang.BackgroundColor = Color.White;
        dgvGioHang.BorderStyle = BorderStyle.None;
        dgvGioHang.ColumnHeadersHeight = 36;
        dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvGioHang.Dock = DockStyle.Fill;
        dgvGioHang.EnableHeadersVisualStyles = false;
        dgvGioHang.Location = new Point(8, 44);
        dgvGioHang.MultiSelect = false;
        dgvGioHang.Name = "dgvGioHang";
        dgvGioHang.ReadOnly = true;
        dgvGioHang.RowHeadersVisible = false;
        dgvGioHang.RowHeadersWidth = 51;
        dgvGioHang.RowTemplate.Height = 34;
        dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGioHang.Size = new Size(395, 317);
        dgvGioHang.TabIndex = 1;
        // 
        // pnlGhiChu
        // 
        pnlGhiChu.BackColor = Color.White;
        pnlGhiChu.Controls.Add(txtGhiChuMon);
        pnlGhiChu.Controls.Add(btnCapNhatGhiChu);
        pnlGhiChu.Controls.Add(btnXoaMon);
        pnlGhiChu.Dock = DockStyle.Bottom;
        pnlGhiChu.Location = new Point(8, 361);
        pnlGhiChu.Name = "pnlGhiChu";
        pnlGhiChu.Padding = new Padding(4);
        pnlGhiChu.Size = new Size(395, 42);
        pnlGhiChu.TabIndex = 2;
        // 
        // txtGhiChuMon
        // 
        txtGhiChuMon.Dock = DockStyle.Fill;
        txtGhiChuMon.Location = new Point(4, 4);
        txtGhiChuMon.Name = "txtGhiChuMon";
        txtGhiChuMon.PlaceholderText = "70% đường, 50% đá...";
        txtGhiChuMon.Size = new Size(387, 29);
        txtGhiChuMon.TabIndex = 0;
        // 
        // btnCapNhatGhiChu
        // 
        btnCapNhatGhiChu.BackColor = Color.FromArgb(26, 188, 156);
        btnCapNhatGhiChu.Cursor = Cursors.Hand;
        btnCapNhatGhiChu.FlatAppearance.BorderSize = 0;
        btnCapNhatGhiChu.FlatStyle = FlatStyle.Flat;
        btnCapNhatGhiChu.ForeColor = Color.White;
        btnCapNhatGhiChu.Location = new Point(0, 0);
        btnCapNhatGhiChu.Name = "btnCapNhatGhiChu";
        btnCapNhatGhiChu.Size = new Size(72, 34);
        btnCapNhatGhiChu.TabIndex = 1;
        btnCapNhatGhiChu.Text = "Ghi chú";
        btnCapNhatGhiChu.UseVisualStyleBackColor = false;
        btnCapNhatGhiChu.Click += btnCapNhatGhiChu_Click;
        // 
        // btnXoaMon
        // 
        btnXoaMon.BackColor = Color.FromArgb(192, 57, 43);
        btnXoaMon.Cursor = Cursors.Hand;
        btnXoaMon.FlatAppearance.BorderSize = 0;
        btnXoaMon.FlatStyle = FlatStyle.Flat;
        btnXoaMon.ForeColor = Color.White;
        btnXoaMon.Location = new Point(0, 0);
        btnXoaMon.Name = "btnXoaMon";
        btnXoaMon.Size = new Size(76, 34);
        btnXoaMon.TabIndex = 2;
        btnXoaMon.Text = "Xóa món";
        btnXoaMon.UseVisualStyleBackColor = false;
        btnXoaMon.Click += btnXoaMon_Click;
        // 
        // pnlChuyenGop
        // 
        pnlChuyenGop.BackColor = Color.White;
        pnlChuyenGop.Controls.Add(cboBanChuyenGop);
        pnlChuyenGop.Controls.Add(btnChuyenBan);
        pnlChuyenGop.Controls.Add(btnGopBan);
        pnlChuyenGop.Dock = DockStyle.Bottom;
        pnlChuyenGop.Location = new Point(8, 403);
        pnlChuyenGop.Name = "pnlChuyenGop";
        pnlChuyenGop.Padding = new Padding(4);
        pnlChuyenGop.Size = new Size(395, 42);
        pnlChuyenGop.TabIndex = 3;
        // 
        // cboBanChuyenGop
        // 
        cboBanChuyenGop.Dock = DockStyle.Fill;
        cboBanChuyenGop.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBanChuyenGop.FormattingEnabled = true;
        cboBanChuyenGop.Location = new Point(4, 4);
        cboBanChuyenGop.Name = "cboBanChuyenGop";
        cboBanChuyenGop.Size = new Size(387, 29);
        cboBanChuyenGop.TabIndex = 0;
        // 
        // btnChuyenBan
        // 
        btnChuyenBan.BackColor = Color.FromArgb(41, 128, 185);
        btnChuyenBan.Cursor = Cursors.Hand;
        btnChuyenBan.FlatAppearance.BorderSize = 0;
        btnChuyenBan.FlatStyle = FlatStyle.Flat;
        btnChuyenBan.ForeColor = Color.White;
        btnChuyenBan.Location = new Point(0, 0);
        btnChuyenBan.Name = "btnChuyenBan";
        btnChuyenBan.Size = new Size(88, 34);
        btnChuyenBan.TabIndex = 1;
        btnChuyenBan.Text = "Chuyển bàn";
        btnChuyenBan.UseVisualStyleBackColor = false;
        btnChuyenBan.Click += btnChuyenBan_Click;
        // 
        // btnGopBan
        // 
        btnGopBan.BackColor = Color.FromArgb(142, 68, 173);
        btnGopBan.Cursor = Cursors.Hand;
        btnGopBan.FlatAppearance.BorderSize = 0;
        btnGopBan.FlatStyle = FlatStyle.Flat;
        btnGopBan.ForeColor = Color.White;
        btnGopBan.Location = new Point(0, 0);
        btnGopBan.Name = "btnGopBan";
        btnGopBan.Size = new Size(76, 34);
        btnGopBan.TabIndex = 2;
        btnGopBan.Text = "Gộp bàn";
        btnGopBan.UseVisualStyleBackColor = false;
        btnGopBan.Click += btnGopBan_Click;
        // 
        // pnlThanhToan
        // 
        pnlThanhToan.BackColor = Color.FromArgb(244, 246, 249);
        pnlThanhToan.Controls.Add(tblThanhToan);
        pnlThanhToan.Dock = DockStyle.Bottom;
        pnlThanhToan.Location = new Point(8, 445);
        pnlThanhToan.Name = "pnlThanhToan";
        pnlThanhToan.Padding = new Padding(8);
        pnlThanhToan.Size = new Size(395, 205);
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
        tblThanhToan.Location = new Point(8, 8);
        tblThanhToan.Name = "tblThanhToan";
        tblThanhToan.RowCount = 6;
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
        tblThanhToan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblThanhToan.Size = new Size(379, 189);
        tblThanhToan.TabIndex = 0;
        // 
        // lblTongTien
        // 
        lblTongTien.Dock = DockStyle.Fill;
        lblTongTien.Location = new Point(3, 0);
        lblTongTien.Name = "lblTongTien";
        lblTongTien.Size = new Size(153, 27);
        lblTongTien.TabIndex = 0;
        lblTongTien.Text = "Tổng tiền:";
        lblTongTien.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTongTien
        // 
        txtTongTien.Dock = DockStyle.Fill;
        txtTongTien.Location = new Point(162, 3);
        txtTongTien.Name = "txtTongTien";
        txtTongTien.ReadOnly = true;
        txtTongTien.Size = new Size(214, 29);
        txtTongTien.TabIndex = 1;
        txtTongTien.TextAlign = HorizontalAlignment.Right;
        // 
        // lblGiamGia
        // 
        lblGiamGia.Dock = DockStyle.Fill;
        lblGiamGia.Location = new Point(3, 27);
        lblGiamGia.Name = "lblGiamGia";
        lblGiamGia.Size = new Size(153, 27);
        lblGiamGia.TabIndex = 2;
        lblGiamGia.Text = "Giảm giá (%):";
        lblGiamGia.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // numGiamGia
        // 
        numGiamGia.Dock = DockStyle.Fill;
        numGiamGia.Location = new Point(162, 30);
        numGiamGia.Name = "numGiamGia";
        numGiamGia.Size = new Size(214, 29);
        numGiamGia.TabIndex = 1;
        numGiamGia.TextAlign = HorizontalAlignment.Right;
        numGiamGia.ValueChanged += numGiamGia_ValueChanged;
        // 
        // lblKhachCanTra
        // 
        lblKhachCanTra.Dock = DockStyle.Fill;
        lblKhachCanTra.Location = new Point(3, 54);
        lblKhachCanTra.Name = "lblKhachCanTra";
        lblKhachCanTra.Size = new Size(153, 27);
        lblKhachCanTra.TabIndex = 3;
        lblKhachCanTra.Text = "Khách cần trả:";
        lblKhachCanTra.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtKhachCanTra
        // 
        txtKhachCanTra.Dock = DockStyle.Fill;
        txtKhachCanTra.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        txtKhachCanTra.ForeColor = Color.FromArgb(192, 57, 43);
        txtKhachCanTra.Location = new Point(162, 57);
        txtKhachCanTra.Name = "txtKhachCanTra";
        txtKhachCanTra.ReadOnly = true;
        txtKhachCanTra.Size = new Size(214, 29);
        txtKhachCanTra.TabIndex = 4;
        txtKhachCanTra.TextAlign = HorizontalAlignment.Right;
        // 
        // lblTienKhachDua
        // 
        lblTienKhachDua.Dock = DockStyle.Fill;
        lblTienKhachDua.Location = new Point(3, 81);
        lblTienKhachDua.Name = "lblTienKhachDua";
        lblTienKhachDua.Size = new Size(153, 27);
        lblTienKhachDua.TabIndex = 5;
        lblTienKhachDua.Text = "Tiền khách đưa:";
        lblTienKhachDua.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTienKhachDua
        // 
        txtTienKhachDua.Dock = DockStyle.Fill;
        txtTienKhachDua.Location = new Point(162, 84);
        txtTienKhachDua.Name = "txtTienKhachDua";
        txtTienKhachDua.Size = new Size(214, 29);
        txtTienKhachDua.TabIndex = 6;
        txtTienKhachDua.TextAlign = HorizontalAlignment.Right;
        txtTienKhachDua.TextChanged += txtTienKhachDua_TextChanged;
        // 
        // lblTienThoi
        // 
        lblTienThoi.Dock = DockStyle.Fill;
        lblTienThoi.Location = new Point(3, 108);
        lblTienThoi.Name = "lblTienThoi";
        lblTienThoi.Size = new Size(153, 27);
        lblTienThoi.TabIndex = 7;
        lblTienThoi.Text = "Tiền thừa:";
        lblTienThoi.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTienThoi
        // 
        txtTienThoi.Dock = DockStyle.Fill;
        txtTienThoi.Location = new Point(162, 111);
        txtTienThoi.Name = "txtTienThoi";
        txtTienThoi.ReadOnly = true;
        txtTienThoi.Size = new Size(214, 29);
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
        tblPaymentButtons.Location = new Point(3, 138);
        tblPaymentButtons.Name = "tblPaymentButtons";
        tblPaymentButtons.RowCount = 1;
        tblPaymentButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblPaymentButtons.Size = new Size(373, 48);
        tblPaymentButtons.TabIndex = 6;
        // 
        // btnLuuOrder
        // 
        btnLuuOrder.BackColor = Color.FromArgb(230, 126, 34);
        btnLuuOrder.Cursor = Cursors.Hand;
        btnLuuOrder.Dock = DockStyle.Fill;
        btnLuuOrder.FlatAppearance.BorderSize = 0;
        btnLuuOrder.FlatStyle = FlatStyle.Flat;
        btnLuuOrder.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        btnLuuOrder.ForeColor = Color.White;
        btnLuuOrder.Location = new Point(2, 4);
        btnLuuOrder.Margin = new Padding(2, 4, 3, 2);
        btnLuuOrder.Name = "btnLuuOrder";
        btnLuuOrder.Size = new Size(181, 42);
        btnLuuOrder.TabIndex = 0;
        btnLuuOrder.Text = "LƯU ORDER";
        btnLuuOrder.UseVisualStyleBackColor = false;
        btnLuuOrder.Click += btnLuuOrder_Click;
        // 
        // btnThanhToan
        // 
        btnThanhToan.BackColor = Color.FromArgb(39, 174, 96);
        btnThanhToan.Cursor = Cursors.Hand;
        btnThanhToan.Dock = DockStyle.Fill;
        btnThanhToan.FlatAppearance.BorderSize = 0;
        btnThanhToan.FlatStyle = FlatStyle.Flat;
        btnThanhToan.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        btnThanhToan.ForeColor = Color.White;
        btnThanhToan.Location = new Point(189, 4);
        btnThanhToan.Margin = new Padding(3, 4, 2, 2);
        btnThanhToan.Name = "btnThanhToan";
        btnThanhToan.Size = new Size(182, 42);
        btnThanhToan.TabIndex = 1;
        btnThanhToan.Text = "THANH TOÁN";
        btnThanhToan.UseVisualStyleBackColor = false;
        btnThanhToan.Click += btnThanhToan_Click;
        // 
        // lblBanDangChon
        // 
        lblBanDangChon.BackColor = Color.FromArgb(0, 128, 128);
        lblBanDangChon.Dock = DockStyle.Top;
        lblBanDangChon.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblBanDangChon.ForeColor = Color.White;
        lblBanDangChon.Location = new Point(8, 8);
        lblBanDangChon.Name = "lblBanDangChon";
        lblBanDangChon.Size = new Size(395, 36);
        lblBanDangChon.TabIndex = 0;
        lblBanDangChon.Text = "Chưa chọn bàn";
        lblBanDangChon.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // FrmBanHang
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 246, 249);
        ClientSize = new Size(1150, 680);
        Controls.Add(tblMain);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(1000, 620);
        Name = "FrmBanHang";
        Padding = new Padding(10);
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
