#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmSanPham
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private FlowLayoutPanel pnlTimKiem;
    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Button btnTimKiem;
    private Button btnLamMoi;
    private Panel pnlThongTin;
    private Label lblThongTin;
    private Label lblMaSanPham;
    private TextBox txtMaSanPham;
    private Label lblTenSanPham;
    private TextBox txtTenSanPham;
    private Label lblDanhMuc;
    private ComboBox cboDanhMuc;
    private Label lblDonGia;
    private NumericUpDown numDonGia;
    private Label lblHinhAnh;
    private TextBox txtHinhAnh;
    private Button btnChonHinhAnh;
    private PictureBox picHinhAnh;
    private OpenFileDialog ofdHinhAnh;
    private CheckBox chkTrangThai;
    private FlowLayoutPanel pnlThaoTac;
    private Button btnThem;
    private Button btnSua;
    private Button btnXoa;
    private DataGridView dgvSanPham;
    private DataGridViewTextBoxColumn colMaSanPham;
    private DataGridViewTextBoxColumn colTenSanPham;
    private DataGridViewTextBoxColumn colTenDanhMuc;
    private DataGridViewTextBoxColumn colDonGia;
    private DataGridViewCheckBoxColumn colTrangThai;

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
        pnlTimKiem = new FlowLayoutPanel();
        lblTimKiem = new Label();
        txtTimKiem = new TextBox();
        btnTimKiem = new Button();
        btnLamMoi = new Button();
        pnlThongTin = new Panel();
        lblThongTin = new Label();
        lblMaSanPham = new Label();
        txtMaSanPham = new TextBox();
        lblTenSanPham = new Label();
        txtTenSanPham = new TextBox();
        lblDanhMuc = new Label();
        cboDanhMuc = new ComboBox();
        lblDonGia = new Label();
        numDonGia = new NumericUpDown();
        lblHinhAnh = new Label();
        txtHinhAnh = new TextBox();
        btnChonHinhAnh = new Button();
        picHinhAnh = new PictureBox();
        ofdHinhAnh = new OpenFileDialog();
        chkTrangThai = new CheckBox();
        pnlThaoTac = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        dgvSanPham = new DataGridView();
        colMaSanPham = new DataGridViewTextBoxColumn();
        colTenSanPham = new DataGridViewTextBoxColumn();
        colTenDanhMuc = new DataGridViewTextBoxColumn();
        colDonGia = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewCheckBoxColumn();
        layoutMain.SuspendLayout();
        pnlTimKiem.SuspendLayout();
        pnlThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
        pnlThaoTac.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
        SuspendLayout();
        // 
        // layoutMain
        // 
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(pnlTimKiem, 0, 1);
        layoutMain.Controls.Add(pnlThongTin, 0, 2);
        layoutMain.Controls.Add(dgvSanPham, 0, 3);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.RowCount = 4;
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.Name = "layoutMain";
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Quản lý sản phẩm đồ uống";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlTimKiem
        // 
        pnlTimKiem.Controls.Add(lblTimKiem);
        pnlTimKiem.Controls.Add(txtTimKiem);
        pnlTimKiem.Controls.Add(btnTimKiem);
        pnlTimKiem.Controls.Add(btnLamMoi);
        pnlTimKiem.Dock = DockStyle.Fill;
        pnlTimKiem.Margin = new Padding(0);
        pnlTimKiem.Name = "pnlTimKiem";
        pnlTimKiem.Padding = new Padding(0, 6, 0, 4);
        pnlTimKiem.WrapContents = false;
        // 
        // lblTimKiem
        // 
        lblTimKiem.AutoSize = false;
        lblTimKiem.Margin = new Padding(0, 5, 8, 0);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.Size = new Size(115, 28);
        lblTimKiem.Text = "Tìm sản phẩm:";
        lblTimKiem.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTimKiem
        // 
        txtTimKiem.Margin = new Padding(0, 2, 8, 0);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.Size = new Size(300, 28);
        // 
        // btnTimKiem
        // 
        btnTimKiem.Margin = new Padding(0, 1, 8, 0);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(100, 32);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnLamMoi
        // 
        btnLamMoi.Margin = new Padding(0, 1, 0, 0);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(90, 32);
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // pnlThongTin
        // 
        pnlThongTin.BackColor = Color.White;
        pnlThongTin.Controls.Add(lblThongTin);
        pnlThongTin.Controls.Add(lblMaSanPham);
        pnlThongTin.Controls.Add(txtMaSanPham);
        pnlThongTin.Controls.Add(lblTenSanPham);
        pnlThongTin.Controls.Add(txtTenSanPham);
        pnlThongTin.Controls.Add(lblDanhMuc);
        pnlThongTin.Controls.Add(cboDanhMuc);
        pnlThongTin.Controls.Add(lblDonGia);
        pnlThongTin.Controls.Add(numDonGia);
        pnlThongTin.Controls.Add(lblHinhAnh);
        pnlThongTin.Controls.Add(txtHinhAnh);
        pnlThongTin.Controls.Add(btnChonHinhAnh);
        pnlThongTin.Controls.Add(picHinhAnh);
        pnlThongTin.Controls.Add(chkTrangThai);
        pnlThongTin.Controls.Add(pnlThaoTac);
        pnlThongTin.Dock = DockStyle.Fill;
        pnlThongTin.Margin = new Padding(0, 6, 0, 10);
        pnlThongTin.Name = "pnlThongTin";
        pnlThongTin.Padding = new Padding(15);
        // 
        // lblThongTin
        // 
        lblThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblThongTin.Location = new Point(15, 10);
        lblThongTin.Name = "lblThongTin";
        lblThongTin.Size = new Size(250, 28);
        lblThongTin.Text = "Thông tin sản phẩm";
        lblThongTin.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblMaSanPham
        // 
        lblMaSanPham.AutoSize = true;
        lblMaSanPham.Location = new Point(15, 48);
        lblMaSanPham.Name = "lblMaSanPham";
        lblMaSanPham.Text = "Mã sản phẩm:";
        // 
        // txtMaSanPham
        // 
        txtMaSanPham.Location = new Point(15, 70);
        txtMaSanPham.Name = "txtMaSanPham";
        txtMaSanPham.ReadOnly = true;
        txtMaSanPham.Size = new Size(330, 28);
        // 
        // lblTenSanPham
        // 
        lblTenSanPham.AutoSize = true;
        lblTenSanPham.Location = new Point(365, 48);
        lblTenSanPham.Name = "lblTenSanPham";
        lblTenSanPham.Text = "Tên sản phẩm:";
        // 
        // txtTenSanPham
        // 
        txtTenSanPham.Location = new Point(365, 70);
        txtTenSanPham.MaxLength = 150;
        txtTenSanPham.Name = "txtTenSanPham";
        txtTenSanPham.Size = new Size(400, 28);
        // 
        // lblDanhMuc
        // 
        lblDanhMuc.AutoSize = true;
        lblDanhMuc.Location = new Point(15, 110);
        lblDanhMuc.Name = "lblDanhMuc";
        lblDanhMuc.Text = "Danh mục:";
        // 
        // cboDanhMuc
        // 
        cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDanhMuc.Location = new Point(15, 132);
        cboDanhMuc.Name = "cboDanhMuc";
        cboDanhMuc.Size = new Size(330, 28);
        // 
        // lblDonGia
        // 
        lblDonGia.AutoSize = true;
        lblDonGia.Location = new Point(365, 110);
        lblDonGia.Name = "lblDonGia";
        lblDonGia.Text = "Giá bán (đ):";
        // 
        // numDonGia
        // 
        numDonGia.DecimalPlaces = 0;
        numDonGia.Location = new Point(365, 132);
        numDonGia.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
        numDonGia.Name = "numDonGia";
        numDonGia.Size = new Size(200, 28);
        numDonGia.ThousandsSeparator = true;
        // 
        // lblHinhAnh
        // 
        lblHinhAnh.AutoSize = true;
        lblHinhAnh.Location = new Point(15, 172);
        lblHinhAnh.Name = "lblHinhAnh";
        lblHinhAnh.Text = "Đường dẫn hình ảnh:";
        // 
        // txtHinhAnh
        // 
        txtHinhAnh.Location = new Point(15, 194);
        txtHinhAnh.Name = "txtHinhAnh";
        txtHinhAnh.ReadOnly = true;
        txtHinhAnh.Size = new Size(475, 28);
        // 
        // btnChonHinhAnh
        // 
        btnChonHinhAnh.Location = new Point(500, 192);
        btnChonHinhAnh.Name = "btnChonHinhAnh";
        btnChonHinhAnh.Size = new Size(100, 32);
        btnChonHinhAnh.Text = "Chọn ảnh...";
        btnChonHinhAnh.Click += btnChonHinhAnh_Click;
        // 
        // picHinhAnh
        // 
        picHinhAnh.BackColor = Color.FromArgb(245, 247, 248);
        picHinhAnh.BorderStyle = BorderStyle.FixedSingle;
        picHinhAnh.Location = new Point(790, 48);
        picHinhAnh.Name = "picHinhAnh";
        picHinhAnh.Size = new Size(140, 140);
        picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
        picHinhAnh.TabStop = false;
        // 
        // ofdHinhAnh
        // 
        ofdHinhAnh.Filter = "Tệp hình ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tất cả tệp|*.*";
        ofdHinhAnh.Title = "Chọn hình ảnh sản phẩm";
        // 
        // chkTrangThai
        // 
        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.CheckState = CheckState.Checked;
        chkTrangThai.Location = new Point(625, 198);
        chkTrangThai.Name = "chkTrangThai";
        chkTrangThai.Text = "Đang kinh doanh";
        // 
        // pnlThaoTac
        // 
        pnlThaoTac.Controls.Add(btnThem);
        pnlThaoTac.Controls.Add(btnSua);
        pnlThaoTac.Controls.Add(btnXoa);
        pnlThaoTac.FlowDirection = FlowDirection.RightToLeft;
        pnlThaoTac.Location = new Point(650, 225);
        pnlThaoTac.Name = "pnlThaoTac";
        pnlThaoTac.Size = new Size(280, 38);
        pnlThaoTac.WrapContents = false;
        // 
        // btnThem
        // 
        btnThem.Margin = new Padding(5, 2, 0, 0);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(82, 32);
        btnThem.Text = "Thêm";
        btnThem.Click += btnThem_Click;
        // 
        // btnSua
        // 
        btnSua.Margin = new Padding(5, 2, 0, 0);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(82, 32);
        btnSua.Text = "Sửa";
        btnSua.Click += btnSua_Click;
        // 
        // btnXoa
        // 
        btnXoa.Margin = new Padding(5, 2, 0, 0);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(82, 32);
        btnXoa.Text = "Xóa";
        btnXoa.Click += btnXoa_Click;
        // 
        // dgvSanPham
        // 
        dgvSanPham.AllowUserToAddRows = false;
        dgvSanPham.AllowUserToDeleteRows = false;
        dgvSanPham.AllowUserToResizeRows = false;
        dgvSanPham.AutoGenerateColumns = false;
        dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSanPham.ColumnHeadersHeight = 42;
        dgvSanPham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvSanPham.Columns.AddRange(new DataGridViewColumn[] { colMaSanPham, colTenSanPham, colTenDanhMuc, colDonGia, colTrangThai });
        dgvSanPham.Dock = DockStyle.Fill;
        dgvSanPham.MultiSelect = false;
        dgvSanPham.Name = "dgvSanPham";
        dgvSanPham.ReadOnly = true;
        dgvSanPham.RowHeadersVisible = false;
        dgvSanPham.RowTemplate.Height = 34;
        dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
        // 
        // colMaSanPham
        // 
        colMaSanPham.DataPropertyName = "MaSanPham";
        colMaSanPham.FillWeight = 15F;
        colMaSanPham.HeaderText = "Mã";
        colMaSanPham.Name = "colMaSanPham";
        colMaSanPham.ReadOnly = true;
        // 
        // colTenSanPham
        // 
        colTenSanPham.DataPropertyName = "TenSanPham";
        colTenSanPham.FillWeight = 30F;
        colTenSanPham.HeaderText = "Tên sản phẩm";
        colTenSanPham.Name = "colTenSanPham";
        colTenSanPham.ReadOnly = true;
        // 
        // colTenDanhMuc
        // 
        colTenDanhMuc.DataPropertyName = "TenDanhMuc";
        colTenDanhMuc.FillWeight = 22F;
        colTenDanhMuc.HeaderText = "Danh mục";
        colTenDanhMuc.Name = "colTenDanhMuc";
        colTenDanhMuc.ReadOnly = true;
        // 
        // colDonGia
        // 
        colDonGia.DataPropertyName = "DonGia";
        colDonGia.DefaultCellStyle.Format = "N0";
        colDonGia.FillWeight = 18F;
        colDonGia.HeaderText = "Giá bán (đ)";
        colDonGia.Name = "colDonGia";
        colDonGia.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 15F;
        colTrangThai.HeaderText = "Đang kinh doanh";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // FrmSanPham
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(1100, 720);
        Controls.Add(layoutMain);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(950, 650);
        Name = "FrmSanPham";
        Padding = new Padding(20);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý sản phẩm";
        Load += FrmSanPham_Load;
        layoutMain.ResumeLayout(false);
        pnlTimKiem.ResumeLayout(false);
        pnlTimKiem.PerformLayout();
        pnlThongTin.ResumeLayout(false);
        pnlThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
        ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
        pnlThaoTac.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
        ResumeLayout(false);
    }
}
