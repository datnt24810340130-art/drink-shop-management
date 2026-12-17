namespace DrinkShop.GUI.Forms
{
    partial class FrmNhanVien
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
            pnlRight = new Panel();
            pnlLeft = new Panel();
            pnlSearch = new Panel();
            lblTimKiem = new Label();
            lblTitle = new Label();
            txtTimKiem = new TextBox();
            dgvNhanVien = new DataGridView();
            label1 = new Label();
            lblHoTen = new Label();
            lblSoDienThoai = new Label();
            lblEmail = new Label();
            lblTenDangNhap = new Label();
            lblMatKhau = new Label();
            lblQuyen = new Label();
            txtHoTen = new TextBox();
            txtEmail = new TextBox();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            txtSoDienThoai = new TextBox();
            cboQuyen = new ComboBox();
            chkTrangThai = new CheckBox();
            lblMessage = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnKhoa = new Button();
            btnLuu = new Button();
            btnHuy = new Button();
            btnLamMoi = new Button();
            pnlRight.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(btnLamMoi);
            pnlRight.Controls.Add(btnHuy);
            pnlRight.Controls.Add(btnLuu);
            pnlRight.Controls.Add(btnKhoa);
            pnlRight.Controls.Add(btnSua);
            pnlRight.Controls.Add(btnThem);
            pnlRight.Controls.Add(lblMessage);
            pnlRight.Controls.Add(chkTrangThai);
            pnlRight.Controls.Add(cboQuyen);
            pnlRight.Controls.Add(txtSoDienThoai);
            pnlRight.Controls.Add(txtTenDangNhap);
            pnlRight.Controls.Add(txtMatKhau);
            pnlRight.Controls.Add(txtEmail);
            pnlRight.Controls.Add(txtHoTen);
            pnlRight.Controls.Add(lblQuyen);
            pnlRight.Controls.Add(lblMatKhau);
            pnlRight.Controls.Add(lblTenDangNhap);
            pnlRight.Controls.Add(lblEmail);
            pnlRight.Controls.Add(lblSoDienThoai);
            pnlRight.Controls.Add(lblHoTen);
            pnlRight.Controls.Add(label1);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(773, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(15);
            pnlRight.Size = new Size(370, 867);
            pnlRight.TabIndex = 0;
            pnlRight.TabStop = true;
            // 
            // pnlLeft
            // 
            pnlLeft.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlLeft.BackColor = Color.WhiteSmoke;
            pnlLeft.Controls.Add(dgvNhanVien);
            pnlLeft.Controls.Add(pnlSearch);
            pnlLeft.Controls.Add(lblTitle);
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(0, 0, 12, 0);
            pnlLeft.Size = new Size(773, 867);
            pnlLeft.TabIndex = 1;
            pnlLeft.Paint += panel2_Paint;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 45);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(761, 45);
            pnlSearch.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(12, 14);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(73, 20);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            lblTimKiem.Click += lbltimkiem_Click;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(761, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản lý nhân viên";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(91, 11);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = " Nhập họ tên, số điện thoại hoặc tên đăng nhập";
            txtTimKiem.Size = new Size(667, 27);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(0, 90);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.Size = new Size(761, 777);
            dgvNhanVien.TabIndex = 2;
            dgvNhanVien.CellClick += DgvNhanVien_CellClick;
            dgvNhanVien.DataError += DgvNhanVien_DataError;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 17);
            label1.Name = "label1";
            label1.Size = new Size(224, 20);
            label1.TabIndex = 0;
            label1.Text = "Thông tin nhân viên và Tài khoản";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(24, 56);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(57, 20);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ tên:";
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(24, 123);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(105, 20);
            lblSoDienThoai.TabIndex = 1;
            lblSoDienThoai.Text = "Số Điện Thoại:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(24, 193);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email:";
            lblEmail.Click += label4_Click;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(24, 271);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(110, 20);
            lblTenDangNhap.TabIndex = 1;
            lblTenDangNhap.Text = "Tên đăng nhập:";
            lblTenDangNhap.Click += label7_Click;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(24, 355);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(73, 20);
            lblMatKhau.TabIndex = 1;
            lblMatKhau.Text = "Mật khẩu:";
            // 
            // lblQuyen
            // 
            lblQuyen.AutoSize = true;
            lblQuyen.Location = new Point(24, 447);
            lblQuyen.Name = "lblQuyen";
            lblQuyen.Size = new Size(55, 20);
            lblQuyen.TabIndex = 1;
            lblQuyen.Text = "Vai trò:";
            lblQuyen.Click += label12_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.Location = new Point(24, 88);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(299, 27);
            txtHoTen.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(24, 230);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(299, 27);
            txtEmail.TabIndex = 2;

            // 
            // txtMatKhau
            // 
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Location = new Point(24, 392);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(299, 27);
            txtMatKhau.TabIndex = 2;
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.TextChanged += textBox3_TextChanged;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            txtTenDangNhap.Location = new Point(24, 311);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(299, 27);
            txtTenDangNhap.TabIndex = 3;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSoDienThoai.BorderStyle = BorderStyle.FixedSingle;
            txtSoDienThoai.Location = new Point(24, 158);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(299, 27);
            txtSoDienThoai.TabIndex = 4;
            // 
            // cboQuyen
            // 
            cboQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuyen.FormattingEnabled = true;
            cboQuyen.Location = new Point(24, 487);
            cboQuyen.Name = "cboQuyen";
            cboQuyen.Size = new Size(299, 28);
            cboQuyen.TabIndex = 5;
            // 
            // chkTrangThai
            // 
            chkTrangThai.AutoSize = true;
            chkTrangThai.Location = new Point(24, 539);
            chkTrangThai.Name = "chkTrangThai";
            chkTrangThai.Size = new Size(140, 24);
            chkTrangThai.TabIndex = 6;
            chkTrangThai.Text = "Đang hoạt động";
            chkTrangThai.UseVisualStyleBackColor = true;
            // 
            // lblMessage
            // 
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(24, 579);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(299, 30);
            lblMessage.TabIndex = 7;
            lblMessage.Click += label2_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(18, 593);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 8;
            btnThem.Tag = "";
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(134, 593);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnKhoa
            // 
            btnKhoa.Location = new Point(245, 593);
            btnKhoa.Name = "btnKhoa";
            btnKhoa.Size = new Size(94, 29);
            btnKhoa.TabIndex = 9;
            btnKhoa.Text = "Khóa";
            btnKhoa.UseVisualStyleBackColor = true;
            btnKhoa.Click += btnKhoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(18, 647);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(134, 647);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 11;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(245, 647);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 12;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // FrmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 867);
            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmNhanVien";
            Text = "Quản lý nhân viên";
            Load += FrmNhanVien_Load;
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlLeft.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRight;
        private Panel pnlLeft;
        private Label lblTitle;
        private Panel pnlSearch;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvNhanVien;
        private Label lblQuyen;
        private Label lblMatKhau;
        private Label lblTenDangNhap;
        private Label lblEmail;
        private Label lblSoDienThoai;
        private Label lblHoTen;
        private Label label1;
        private TextBox txtHoTen;
        private TextBox txtMatKhau;
        private TextBox txtEmail;
        private TextBox txtSoDienThoai;
        private TextBox txtTenDangNhap;
        private CheckBox chkTrangThai;
        private ComboBox cboQuyen;
        private Label lblMessage;
        private Button btnLamMoi;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnKhoa;
        private Button btnSua;
        private Button btnThem;
    }
}
