#nullable disable

namespace DrinkShop.GUI.Forms.Tables;

partial class FrmBan
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblListTitle;
    private Label lblListHint;
    private Label lblFormTitle;
    private Label lblFormHint;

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
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        lblTitle = new Label();
        lblListTitle = new Label();
        lblListHint = new Label();
        lblFormTitle = new Label();
        lblFormHint = new Label();
        panel1 = new Panel();
        btnLamMoi = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnThem = new Button();
        cboTrangThai = new ComboBox();
        txtTenBan = new TextBox();
        txtMaBan = new TextBox();
        label3 = new Label();
        label2 = new Label();
        label1 = new Label();
        dgvBan = new DataGridView();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBan).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblTitle.Location = new Point(32, 32);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(936, 45);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Quản lý sơ đồ bàn";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // panel1
        // 
        panel1.BackColor = Color.White;
        panel1.BorderStyle = BorderStyle.FixedSingle;
        panel1.Controls.Add(lblFormHint);
        panel1.Controls.Add(lblFormTitle);
        panel1.Controls.Add(btnLamMoi);
        panel1.Controls.Add(btnSua);
        panel1.Controls.Add(btnXoa);
        panel1.Controls.Add(btnThem);
        panel1.Controls.Add(cboTrangThai);
        panel1.Controls.Add(txtTenBan);
        panel1.Controls.Add(txtMaBan);
        panel1.Controls.Add(label3);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(label1);
        panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        panel1.Location = new Point(640, 82);
        panel1.Name = "panel1";
        panel1.Padding = new Padding(24);
        panel1.Size = new Size(336, 504);
        panel1.TabIndex = 1;
        // 
        // lblListTitle
        // 
        lblListTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblListTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblListTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblListTitle.Location = new Point(24, 82);
        lblListTitle.Name = "lblListTitle";
        lblListTitle.Size = new Size(600, 25);
        lblListTitle.TabIndex = 2;
        lblListTitle.Text = "Danh sách bàn";
        // 
        // lblListHint
        // 
        lblListHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblListHint.Font = new Font("Segoe UI", 9F);
        lblListHint.ForeColor = Color.FromArgb(100, 112, 121);
        lblListHint.Location = new Point(24, 105);
        lblListHint.Name = "lblListHint";
        lblListHint.Size = new Size(600, 25);
        lblListHint.TabIndex = 3;
        lblListHint.Text = "Chọn một dòng để xem hoặc chỉnh sửa thông tin bàn.";
        // 
        // lblFormTitle
        // 
        lblFormTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblFormTitle.Location = new Point(24, 22);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(286, 28);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Thông tin bàn";
        // 
        // lblFormHint
        // 
        lblFormHint.Font = new Font("Segoe UI", 9F);
        lblFormHint.ForeColor = Color.FromArgb(100, 112, 121);
        lblFormHint.Location = new Point(24, 51);
        lblFormHint.Name = "lblFormHint";
        lblFormHint.Size = new Size(286, 35);
        lblFormHint.TabIndex = 1;
        lblFormHint.Text = "Nhập thông tin và chọn thao tác bên dưới.";
        // 
        // btnLamMoi
        // 
        btnLamMoi.BackColor = Color.FromArgb(92, 107, 115);
        btnLamMoi.Cursor = Cursors.Hand;
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.FlatAppearance.BorderSize = 0;
        btnLamMoi.ForeColor = Color.White;
        btnLamMoi.Location = new Point(166, 362);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(128, 40);
        btnLamMoi.TabIndex = 9;
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // btnSua
        // 
        btnSua.BackColor = Color.FromArgb(52, 152, 219);
        btnSua.Cursor = Cursors.Hand;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.FlatAppearance.BorderSize = 0;
        btnSua.ForeColor = Color.White;
        btnSua.Location = new Point(24, 362);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(128, 40);
        btnSua.TabIndex = 8;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += btnSua_Click;
        // 
        // btnXoa
        // 
        btnXoa.BackColor = Color.FromArgb(192, 57, 43);
        btnXoa.Cursor = Cursors.Hand;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.FlatAppearance.BorderSize = 0;
        btnXoa.ForeColor = Color.White;
        btnXoa.Location = new Point(166, 312);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(128, 40);
        btnXoa.TabIndex = 7;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.FromArgb(26, 188, 156);
        btnThem.Cursor = Cursors.Hand;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(24, 312);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(128, 40);
        btnThem.TabIndex = 6;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += btnThem_Click;
        // 
        // cboTrangThai
        // 
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.FormattingEnabled = true;
        cboTrangThai.Items.AddRange(new object[] { "Trống", "Có khách", "Đã đặt" });
        cboTrangThai.Location = new Point(24, 238);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(286, 29);
        cboTrangThai.TabIndex = 5;
        // 
        // txtTenBan
        // 
        txtTenBan.Location = new Point(24, 174);
        txtTenBan.Name = "txtTenBan";
        txtTenBan.Size = new Size(286, 29);
        txtTenBan.TabIndex = 4;
        // 
        // txtMaBan
        // 
        txtMaBan.Location = new Point(24, 110);
        txtMaBan.Name = "txtMaBan";
        txtMaBan.ReadOnly = true;
        txtMaBan.Size = new Size(286, 29);
        txtMaBan.TabIndex = 3;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(24, 215);
        label3.Name = "label3";
        label3.Size = new Size(86, 21);
        label3.TabIndex = 2;
        label3.Text = "Trạng thái :";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(24, 151);
        label2.Name = "label2";
        label2.Size = new Size(70, 21);
        label2.TabIndex = 1;
        label2.Text = "Tên bàn :";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(24, 87);
        label1.Name = "label1";
        label1.Size = new Size(69, 21);
        label1.TabIndex = 0;
        label1.Text = "Mã bàn :";
        // 
        // dgvBan
        // 
        dgvBan.AllowUserToAddRows = false;
        dgvBan.AllowUserToDeleteRows = false;
        dgvBan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        dgvBan.BackgroundColor = Color.White;
        dgvBan.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(44, 62, 80);
        dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(44, 62, 80);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvBan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvBan.ColumnHeadersHeight = 42;
        dgvBan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvBan.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(44, 62, 80),
            SelectionBackColor = Color.FromArgb(204, 239, 232),
            SelectionForeColor = Color.FromArgb(30, 39, 44)
        };
        dgvBan.EnableHeadersVisualStyles = false;
        dgvBan.Location = new Point(24, 132);
        dgvBan.Name = "dgvBan";
        dgvBan.ReadOnly = true;
        dgvBan.RowHeadersVisible = false;
        dgvBan.RowTemplate.Height = 40;
        dgvBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBan.Size = new Size(600, 454);
        dgvBan.TabIndex = 2;
        dgvBan.CellClick += dgvBan_CellClick;
        // 
        // FrmBan
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 248);
        ClientSize = new Size(1000, 650);
        Controls.Add(dgvBan);
        Controls.Add(panel1);
        Controls.Add(lblListHint);
        Controls.Add(lblListTitle);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9.5F);
        Name = "FrmBan";
        Padding = new Padding(24);
        Text = "Quản lý bàn";
        Load += FrmBan_Load;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBan).EndInit();
        ResumeLayout(false);
    }

    private Panel panel1;
    private Label label3;
    private Label label2;
    private Label label1;
    private ComboBox cboTrangThai;
    private TextBox txtTenBan;
    private TextBox txtMaBan;
    private Button btnLamMoi;
    private Button btnSua;
    private Button btnXoa;
    private Button btnThem;
    private DataGridView dgvBan;
}
