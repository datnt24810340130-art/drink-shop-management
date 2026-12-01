#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmNhanVien
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlLeft = null!;
    private Panel pnlRight = null!;
    private Panel pnlSearch = null!;
    private Panel pnlEditor = null!;
    private Panel pnlActions = null!;
    private Label lblTitle = null!;
    private Label lblSearch = null!;
    private Label lblThongTinNhanVien = null!;
    private Label lblTaiKhoan = null!;
    private Label lblHoTen = null!;
    private Label lblSoDienThoai = null!;
    private Label lblEmail = null!;
    private Label lblTenDangNhap = null!;
    private Label lblMatKhau = null!;
    private Label lblQuyen = null!;
    private DataGridView dgvNhanVien = null!;
    private TextBox txtHoTen = null!;
    private TextBox txtSoDienThoai = null!;
    private TextBox txtEmail = null!;
    private TextBox txtTenDangNhap = null!;
    private TextBox txtMatKhau = null!;
    private ComboBox cboQuyen = null!;
    private CheckBox chkTrangThai = null!;
    private TextBox txtTimKiem = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnKhoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private Button btnLamMoi = null!;
    private Label lblMessage = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlLeft = new Panel();
        dgvNhanVien = new DataGridView();
        pnlSearch = new Panel();
        txtTimKiem = new TextBox();
        lblSearch = new Label();
        lblTitle = new Label();
        pnlRight = new Panel();
        pnlEditor = new Panel();
        lblThongTinNhanVien = new Label();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblSoDienThoai = new Label();
        txtSoDienThoai = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblTaiKhoan = new Label();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        lblQuyen = new Label();
        cboQuyen = new ComboBox();
        chkTrangThai = new CheckBox();
        lblMessage = new Label();
        pnlActions = new Panel();
        btnThem = new Button();
        btnSua = new Button();
        btnKhoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        btnLamMoi = new Button();
        pnlLeft.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
        pnlSearch.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlEditor.SuspendLayout();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // 
        // pnlLeft
        // 
        pnlLeft.Controls.Add(dgvNhanVien);
        pnlLeft.Controls.Add(pnlSearch);
        pnlLeft.Controls.Add(lblTitle);
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.Location = new Point(14, 16);
        pnlLeft.Margin = new Padding(3, 4, 3, 4);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 14, 0);
        pnlLeft.Size = new Size(909, 901);
        pnlLeft.TabIndex = 0;
        // 
        // dgvNhanVien
        // 
        dgvNhanVien.AllowUserToAddRows = false;
        dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvNhanVien.Dock = DockStyle.Fill;
        dgvNhanVien.Location = new Point(0, 123);
        dgvNhanVien.Margin = new Padding(3, 4, 3, 4);
        dgvNhanVien.MultiSelect = false;
        dgvNhanVien.Name = "dgvNhanVien";
        dgvNhanVien.ReadOnly = true;
        dgvNhanVien.RowHeadersVisible = false;
        dgvNhanVien.RowHeadersWidth = 51;
        dgvNhanVien.RowTemplate.Height = 34;
        dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvNhanVien.Size = new Size(895, 778);
        dgvNhanVien.TabIndex = 0;
        dgvNhanVien.CellClick += DgvNhanVien_CellClick;
        dgvNhanVien.DataError += DgvNhanVien_DataError;
        // 
        // pnlSearch
        // 
        pnlSearch.Controls.Add(txtTimKiem);
        pnlSearch.Controls.Add(lblSearch);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Location = new Point(0, 59);
        pnlSearch.Margin = new Padding(3, 4, 3, 4);
        pnlSearch.Name = "pnlSearch";
        pnlSearch.Padding = new Padding(0, 5, 0, 11);
        pnlSearch.Size = new Size(895, 64);
        pnlSearch.TabIndex = 1;
        // 
        // txtTimKiem
        // 
        txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTimKiem.Location = new Point(97, 7);
        txtTimKiem.Margin = new Padding(3, 4, 3, 4);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Họ tên, số điện thoại hoặc tên đăng nhập";
        txtTimKiem.Size = new Size(680, 27);
        txtTimKiem.TabIndex = 0;
        txtTimKiem.TextChanged += txtTimKiem_TextChanged;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(2, 15);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(70, 20);
        lblSearch.TabIndex = 1;
        lblSearch.Text = "Tìm kiếm";
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(895, 59);
        lblTitle.TabIndex = 2;
        lblTitle.Text = "Quản lý nhân viên & tài khoản";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlRight
        // 
        pnlRight.Controls.Add(pnlEditor);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Location = new Point(923, 16);
        pnlRight.Margin = new Padding(3, 4, 3, 4);
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(14, 16, 14, 16);
        pnlRight.Size = new Size(434, 901);
        pnlRight.TabIndex = 1;
        // 
        // pnlEditor
        // 
        pnlEditor.AutoScroll = true;
        pnlEditor.Controls.Add(lblThongTinNhanVien);
        pnlEditor.Controls.Add(lblHoTen);
        pnlEditor.Controls.Add(txtHoTen);
        pnlEditor.Controls.Add(lblSoDienThoai);
        pnlEditor.Controls.Add(txtSoDienThoai);
        pnlEditor.Controls.Add(lblEmail);
        pnlEditor.Controls.Add(txtEmail);
        pnlEditor.Controls.Add(lblTaiKhoan);
        pnlEditor.Controls.Add(lblTenDangNhap);
        pnlEditor.Controls.Add(txtTenDangNhap);
        pnlEditor.Controls.Add(lblMatKhau);
        pnlEditor.Controls.Add(txtMatKhau);
        pnlEditor.Controls.Add(lblQuyen);
        pnlEditor.Controls.Add(cboQuyen);
        pnlEditor.Controls.Add(chkTrangThai);
        pnlEditor.Controls.Add(lblMessage);
        pnlEditor.Controls.Add(pnlActions);
        pnlEditor.Dock = DockStyle.Fill;
        pnlEditor.Location = new Point(14, 16);
        pnlEditor.Margin = new Padding(3, 4, 3, 4);
        pnlEditor.Name = "pnlEditor";
        pnlEditor.Padding = new Padding(18, 21, 18, 21);
        pnlEditor.Size = new Size(406, 869);
        pnlEditor.TabIndex = 0;
        // 
        // lblThongTinNhanVien
        // 
        lblThongTinNhanVien.AutoSize = true;
        lblThongTinNhanVien.Location = new Point(21, 24);
        lblThongTinNhanVien.Name = "lblThongTinNhanVien";
        lblThongTinNhanVien.Padding = new Padding(0, 3, 0, 5);
        lblThongTinNhanVien.Size = new Size(165, 31);
        lblThongTinNhanVien.TabIndex = 0;
        lblThongTinNhanVien.Text = "Thông tin nhân viên";
        // 
        // lblHoTen
        // 
        lblHoTen.AutoSize = true;
        lblHoTen.Location = new Point(21, 69);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(54, 20);
        lblHoTen.TabIndex = 1;
        lblHoTen.Text = "Họ tên";
        // 
        // txtHoTen
        // 
        txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtHoTen.Location = new Point(21, 95);
        txtHoTen.Margin = new Padding(3, 4, 3, 4);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(356, 27);
        txtHoTen.TabIndex = 2;
        // 
        // lblSoDienThoai
        // 
        lblSoDienThoai.AutoSize = true;
        lblSoDienThoai.Location = new Point(21, 135);
        lblSoDienThoai.Name = "lblSoDienThoai";
        lblSoDienThoai.Size = new Size(97, 20);
        lblSoDienThoai.TabIndex = 3;
        lblSoDienThoai.Text = "Số điện thoại";
        // 
        // txtSoDienThoai
        // 
        txtSoDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSoDienThoai.Location = new Point(21, 160);
        txtSoDienThoai.Margin = new Padding(3, 4, 3, 4);
        txtSoDienThoai.Name = "txtSoDienThoai";
        txtSoDienThoai.Size = new Size(356, 27);
        txtSoDienThoai.TabIndex = 4;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(21, 200);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(46, 20);
        lblEmail.TabIndex = 5;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtEmail.Location = new Point(21, 225);
        txtEmail.Margin = new Padding(3, 4, 3, 4);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(356, 27);
        txtEmail.TabIndex = 6;
        // 
        // lblTaiKhoan
        // 
        lblTaiKhoan.AutoSize = true;
        lblTaiKhoan.Location = new Point(21, 269);
        lblTaiKhoan.Name = "lblTaiKhoan";
        lblTaiKhoan.Size = new Size(171, 23);
        lblTaiKhoan.TabIndex = 7;
        lblTaiKhoan.Text = "Tài khoản đăng nhập";
        // 
        // lblTenDangNhap
        // 
        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Location = new Point(21, 309);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Size = new Size(107, 20);
        lblTenDangNhap.TabIndex = 8;
        lblTenDangNhap.Text = "Tên đăng nhập";
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTenDangNhap.Location = new Point(21, 335);
        txtTenDangNhap.Margin = new Padding(3, 4, 3, 4);
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(356, 27);
        txtTenDangNhap.TabIndex = 9;
        // 
        // lblMatKhau
        // 
        lblMatKhau.AutoSize = true;
        lblMatKhau.Location = new Point(21, 375);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(70, 20);
        lblMatKhau.TabIndex = 10;
        lblMatKhau.Text = "Mật khẩu";
        // 
        // txtMatKhau
        // 
        txtMatKhau.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtMatKhau.Location = new Point(21, 400);
        txtMatKhau.Margin = new Padding(3, 4, 3, 4);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(356, 27);
        txtMatKhau.TabIndex = 11;
        txtMatKhau.UseSystemPasswordChar = true;
        // 
        // lblQuyen
        // 
        lblQuyen.AutoSize = true;
        lblQuyen.Location = new Point(21, 440);
        lblQuyen.Name = "lblQuyen";
        lblQuyen.Size = new Size(51, 20);
        lblQuyen.TabIndex = 12;
        lblQuyen.Text = "Quyền";
        // 
        // cboQuyen
        // 
        cboQuyen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboQuyen.Location = new Point(21, 465);
        cboQuyen.Margin = new Padding(3, 4, 3, 4);
        cboQuyen.Name = "cboQuyen";
        cboQuyen.Size = new Size(356, 28);
        cboQuyen.TabIndex = 13;
        // 
        // chkTrangThai
        // 
        chkTrangThai.AutoSize = true;
        chkTrangThai.Location = new Point(21, 513);
        chkTrangThai.Margin = new Padding(3, 4, 3, 4);
        chkTrangThai.Name = "chkTrangThai";
        chkTrangThai.Size = new Size(204, 24);
        chkTrangThai.TabIndex = 14;
        chkTrangThai.Text = "Tài khoản đang hoạt động";
        // 
        // lblMessage
        // 
        lblMessage.AutoSize = true;
        lblMessage.Location = new Point(21, 555);
        lblMessage.Name = "lblMessage";
        lblMessage.Padding = new Padding(0, 8, 0, 8);
        lblMessage.Size = new Size(0, 36);
        lblMessage.TabIndex = 15;
        // 
        // pnlActions
        // 
        pnlActions.Controls.Add(btnThem);
        pnlActions.Controls.Add(btnSua);
        pnlActions.Controls.Add(btnKhoa);
        pnlActions.Controls.Add(btnLuu);
        pnlActions.Controls.Add(btnHuy);
        pnlActions.Controls.Add(btnLamMoi);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Location = new Point(18, 570);
        pnlActions.Margin = new Padding(3, 4, 3, 4);
        pnlActions.Name = "pnlActions";
        pnlActions.Size = new Size(349, 108);
        pnlActions.TabIndex = 16;
        // 
        // btnThem
        // 
        btnThem.Cursor = Cursors.Hand;
        btnThem.Location = new Point(0, 8);
        btnThem.Margin = new Padding(3, 4, 3, 4);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(108, 42);
        btnThem.TabIndex = 0;
        btnThem.Text = "Thêm";
        btnThem.Click += btnThem_Click;
        // 
        // btnSua
        // 
        btnSua.Cursor = Cursors.Hand;
        btnSua.Location = new Point(120, 8);
        btnSua.Margin = new Padding(3, 4, 3, 4);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(108, 42);
        btnSua.TabIndex = 1;
        btnSua.Text = "Sửa";
        btnSua.Click += btnSua_Click;
        // 
        // btnKhoa
        // 
        btnKhoa.Cursor = Cursors.Hand;
        btnKhoa.Location = new Point(240, 8);
        btnKhoa.Margin = new Padding(3, 4, 3, 4);
        btnKhoa.Name = "btnKhoa";
        btnKhoa.Size = new Size(108, 42);
        btnKhoa.TabIndex = 2;
        btnKhoa.Text = "Khóa";
        btnKhoa.Click += btnKhoa_Click;
        // 
        // btnLuu
        // 
        btnLuu.Cursor = Cursors.Hand;
        btnLuu.Location = new Point(0, 58);
        btnLuu.Margin = new Padding(3, 4, 3, 4);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(108, 42);
        btnLuu.TabIndex = 3;
        btnLuu.Text = "Lưu";
        btnLuu.Click += btnLuu_Click;
        // 
        // btnHuy
        // 
        btnHuy.Cursor = Cursors.Hand;
        btnHuy.Location = new Point(120, 58);
        btnHuy.Margin = new Padding(3, 4, 3, 4);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(108, 42);
        btnHuy.TabIndex = 4;
        btnHuy.Text = "Hủy";
        btnHuy.Click += btnHuy_Click;
        // 
        // btnLamMoi
        // 
        btnLamMoi.Cursor = Cursors.Hand;
        btnLamMoi.Location = new Point(240, 58);
        btnLamMoi.Margin = new Padding(3, 4, 3, 4);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(108, 42);
        btnLamMoi.TabIndex = 5;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // FrmNhanVien
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1371, 933);
        Controls.Add(pnlLeft);
        Controls.Add(pnlRight);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1140, 784);
        Name = "FrmNhanVien";
        Padding = new Padding(14, 16, 14, 16);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý nhân viên";
        Load += FrmNhanVien_Load;
        pnlLeft.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlEditor.ResumeLayout(false);
        pnlEditor.PerformLayout();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

}
