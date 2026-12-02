#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmDanhMuc
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private FlowLayoutPanel pnlTimKiem;
    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Button btnTimKiem;
    private Button btnLamMoi;
    private TableLayoutPanel layoutNoiDung;
    private Panel pnlThongTin;
    private Label lblThongTin;
    private Label lblMaDanhMuc;
    private TextBox txtMaDanhMuc;
    private Label lblTenDanhMuc;
    private TextBox txtTenDanhMuc;
    private CheckBox chkTrangThai;
    private FlowLayoutPanel pnlThaoTac;
    private Button btnThem;
    private Button btnSua;
    private Button btnXoa;
    private DataGridView dgvDanhMuc;
    private DataGridViewTextBoxColumn colMaDanhMuc;
    private DataGridViewTextBoxColumn colTenDanhMuc;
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
        layoutNoiDung = new TableLayoutPanel();
        pnlThongTin = new Panel();
        lblThongTin = new Label();
        lblMaDanhMuc = new Label();
        txtMaDanhMuc = new TextBox();
        lblTenDanhMuc = new Label();
        txtTenDanhMuc = new TextBox();
        chkTrangThai = new CheckBox();
        pnlThaoTac = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        dgvDanhMuc = new DataGridView();
        colMaDanhMuc = new DataGridViewTextBoxColumn();
        colTenDanhMuc = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewCheckBoxColumn();
        layoutMain.SuspendLayout();
        pnlTimKiem.SuspendLayout();
        layoutNoiDung.SuspendLayout();
        pnlThongTin.SuspendLayout();
        pnlThaoTac.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).BeginInit();
        SuspendLayout();
        // 
        // layoutMain
        // 
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(pnlTimKiem, 0, 1);
        layoutMain.Controls.Add(layoutNoiDung, 0, 2);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.RowCount = 3;
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.Name = "layoutMain";
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Quản lý danh mục đồ uống";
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
        pnlTimKiem.Padding = new Padding(0, 7, 0, 5);
        pnlTimKiem.WrapContents = false;
        // 
        // lblTimKiem
        // 
        lblTimKiem.AutoSize = false;
        lblTimKiem.Margin = new Padding(0, 5, 8, 0);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.Size = new Size(115, 28);
        lblTimKiem.Text = "Tìm danh mục:";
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
        // layoutNoiDung
        // 
        layoutNoiDung.ColumnCount = 2;
        layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        layoutNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutNoiDung.Controls.Add(pnlThongTin, 0, 0);
        layoutNoiDung.Controls.Add(dgvDanhMuc, 1, 0);
        layoutNoiDung.Dock = DockStyle.Fill;
        layoutNoiDung.Margin = new Padding(0, 8, 0, 0);
        layoutNoiDung.RowCount = 1;
        layoutNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutNoiDung.Name = "layoutNoiDung";
        // 
        // pnlThongTin
        // 
        pnlThongTin.BackColor = Color.White;
        pnlThongTin.Controls.Add(lblThongTin);
        pnlThongTin.Controls.Add(lblMaDanhMuc);
        pnlThongTin.Controls.Add(txtMaDanhMuc);
        pnlThongTin.Controls.Add(lblTenDanhMuc);
        pnlThongTin.Controls.Add(txtTenDanhMuc);
        pnlThongTin.Controls.Add(chkTrangThai);
        pnlThongTin.Controls.Add(pnlThaoTac);
        pnlThongTin.Dock = DockStyle.Fill;
        pnlThongTin.Margin = new Padding(0, 0, 12, 0);
        pnlThongTin.Name = "pnlThongTin";
        pnlThongTin.Padding = new Padding(15);
        // 
        // lblThongTin
        // 
        lblThongTin.Dock = DockStyle.Top;
        lblThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblThongTin.Name = "lblThongTin";
        lblThongTin.Size = new Size(270, 38);
        lblThongTin.Text = "Thông tin danh mục";
        lblThongTin.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblMaDanhMuc
        // 
        lblMaDanhMuc.AutoSize = true;
        lblMaDanhMuc.Location = new Point(15, 70);
        lblMaDanhMuc.Name = "lblMaDanhMuc";
        lblMaDanhMuc.Text = "Mã danh mục:";
        // 
        // txtMaDanhMuc
        // 
        txtMaDanhMuc.Location = new Point(15, 92);
        txtMaDanhMuc.Name = "txtMaDanhMuc";
        txtMaDanhMuc.ReadOnly = true;
        txtMaDanhMuc.Size = new Size(270, 28);
        // 
        // lblTenDanhMuc
        // 
        lblTenDanhMuc.AutoSize = true;
        lblTenDanhMuc.Location = new Point(15, 137);
        lblTenDanhMuc.Name = "lblTenDanhMuc";
        lblTenDanhMuc.Text = "Tên danh mục:";
        // 
        // txtTenDanhMuc
        // 
        txtTenDanhMuc.Location = new Point(15, 159);
        txtTenDanhMuc.MaxLength = 100;
        txtTenDanhMuc.Name = "txtTenDanhMuc";
        txtTenDanhMuc.Size = new Size(270, 28);
        // 
        // chkTrangThai
        // 
        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.CheckState = CheckState.Checked;
        chkTrangThai.Location = new Point(15, 207);
        chkTrangThai.Name = "chkTrangThai";
        chkTrangThai.Text = "Đang hoạt động";
        // 
        // pnlThaoTac
        // 
        pnlThaoTac.Controls.Add(btnThem);
        pnlThaoTac.Controls.Add(btnSua);
        pnlThaoTac.Controls.Add(btnXoa);
        pnlThaoTac.Dock = DockStyle.Bottom;
        pnlThaoTac.Height = 45;
        pnlThaoTac.Margin = new Padding(0);
        pnlThaoTac.Name = "pnlThaoTac";
        pnlThaoTac.WrapContents = false;
        // 
        // btnThem
        // 
        btnThem.Margin = new Padding(0, 3, 5, 0);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(82, 34);
        btnThem.Text = "Thêm";
        btnThem.Click += btnThem_Click;
        // 
        // btnSua
        // 
        btnSua.Margin = new Padding(0, 3, 5, 0);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(82, 34);
        btnSua.Text = "Sửa";
        btnSua.Click += btnSua_Click;
        // 
        // btnXoa
        // 
        btnXoa.Margin = new Padding(0, 3, 0, 0);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(82, 34);
        btnXoa.Text = "Xóa";
        btnXoa.Click += btnXoa_Click;
        // 
        // dgvDanhMuc
        // 
        dgvDanhMuc.AllowUserToAddRows = false;
        dgvDanhMuc.AllowUserToDeleteRows = false;
        dgvDanhMuc.AllowUserToResizeRows = false;
        dgvDanhMuc.AutoGenerateColumns = false;
        dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDanhMuc.ColumnHeadersHeight = 42;
        dgvDanhMuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvDanhMuc.Columns.AddRange(new DataGridViewColumn[] { colMaDanhMuc, colTenDanhMuc, colTrangThai });
        dgvDanhMuc.Dock = DockStyle.Fill;
        dgvDanhMuc.MultiSelect = false;
        dgvDanhMuc.Name = "dgvDanhMuc";
        dgvDanhMuc.ReadOnly = true;
        dgvDanhMuc.RowHeadersVisible = false;
        dgvDanhMuc.RowTemplate.Height = 34;
        dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDanhMuc.SelectionChanged += dgvDanhMuc_SelectionChanged;
        // 
        // colMaDanhMuc
        // 
        colMaDanhMuc.DataPropertyName = "MaDanhMuc";
        colMaDanhMuc.FillWeight = 25F;
        colMaDanhMuc.HeaderText = "Mã";
        colMaDanhMuc.Name = "colMaDanhMuc";
        colMaDanhMuc.ReadOnly = true;
        // 
        // colTenDanhMuc
        // 
        colTenDanhMuc.DataPropertyName = "TenDanhMuc";
        colTenDanhMuc.FillWeight = 50F;
        colTenDanhMuc.HeaderText = "Tên danh mục";
        colTenDanhMuc.Name = "colTenDanhMuc";
        colTenDanhMuc.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 25F;
        colTrangThai.HeaderText = "Đang hoạt động";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // FrmDanhMuc
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(1000, 650);
        Controls.Add(layoutMain);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(850, 560);
        Name = "FrmDanhMuc";
        Padding = new Padding(20);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý danh mục";
        Load += FrmDanhMuc_Load;
        layoutMain.ResumeLayout(false);
        pnlTimKiem.ResumeLayout(false);
        pnlTimKiem.PerformLayout();
        layoutNoiDung.ResumeLayout(false);
        pnlThongTin.ResumeLayout(false);
        pnlThongTin.PerformLayout();
        pnlThaoTac.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).EndInit();
        ResumeLayout(false);
    }
}
