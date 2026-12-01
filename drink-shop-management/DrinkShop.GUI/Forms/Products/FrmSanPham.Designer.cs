#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmSanPham
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Panel pnlLeft;
    private Panel pnlSearch;
    private Label lblSearch;
    private TextBox txtTimKiem;
    private DataGridView dgvSanPham;
    private Panel pnlRight;
    private Label lblEditorTitle;
    private Label lblTenSanPham;
    private TextBox txtTenSanPham;
    private Label lblDanhMuc;
    private ComboBox cboDanhMuc;
    private Label lblDonGia;
    private TextBox txtDonGia;
    private Label lblSoLuongTon;
    private TextBox txtSoLuongTon;
    private Label lblHinhAnh;
    private TextBox txtHinhAnh;
    private CheckBox chkTrangThai;
    private Label lblInfo;
    private Panel pnlActions;
    private Button btnThem;
    private Button btnSua;
    private Button btnXoa;
    private Button btnLuu;
    private Button btnHuy;
    private Button btnLamMoi;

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
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
        lblTitle = new Label();
        pnlLeft = new Panel();
        dgvSanPham = new DataGridView();
        pnlSearch = new Panel();
        txtTimKiem = new TextBox();
        lblSearch = new Label();
        pnlRight = new Panel();
        lblEditorTitle = new Label();
        lblTenSanPham = new Label();
        txtTenSanPham = new TextBox();
        lblDanhMuc = new Label();
        cboDanhMuc = new ComboBox();
        lblDonGia = new Label();
        txtDonGia = new TextBox();
        lblSoLuongTon = new Label();
        txtSoLuongTon = new TextBox();
        lblHinhAnh = new Label();
        txtHinhAnh = new TextBox();
        chkTrangThai = new CheckBox();
        lblInfo = new Label();
        pnlActions = new Panel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        btnLamMoi = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
        pnlLeft.SuspendLayout();
        pnlSearch.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlActions.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblTitle.Height = 59;
        lblTitle.Text = "Quản lý sản phẩm đồ uống";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlLeft
        // 
        pnlLeft.BackColor = Color.Transparent;
        pnlLeft.Controls.Add(dgvSanPham);
        pnlLeft.Controls.Add(pnlSearch);
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.Padding = new Padding(0, 0, 14, 0);
        // 
        // pnlSearch
        // 
        pnlSearch.Controls.Add(txtTimKiem);
        pnlSearch.Controls.Add(lblSearch);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Height = 64;
        pnlSearch.Padding = new Padding(0, 5, 0, 11);
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.ForeColor = Color.FromArgb(44, 62, 80);
        lblSearch.Location = new Point(2, 15);
        lblSearch.Text = "Tìm kiếm";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTimKiem.Location = new Point(97, 7);
        txtTimKiem.Size = new Size(445, 27);
        txtTimKiem.PlaceholderText = "Tên sản phẩm hoặc danh mục";
        // 
        // dgvSanPham
        // 
        dgvSanPham.AllowUserToAddRows = false;
        dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSanPham.BackgroundColor = Color.White;
        dgvSanPham.BorderStyle = BorderStyle.None;
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(44, 62, 80);
        headerStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        headerStyle.ForeColor = Color.White;
        headerStyle.SelectionBackColor = SystemColors.Highlight;
        headerStyle.SelectionForeColor = SystemColors.HighlightText;
        headerStyle.WrapMode = DataGridViewTriState.True;
        dgvSanPham.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvSanPham.ColumnHeadersHeight = 38;
        dgvSanPham.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Mã", Name = "colMaSanPham", FillWeight = 35 },
            new DataGridViewTextBoxColumn { HeaderText = "Sản phẩm", Name = "colTenSanPham", FillWeight = 100 },
            new DataGridViewTextBoxColumn { HeaderText = "Danh mục", Name = "colDanhMuc", FillWeight = 70 },
            new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", Name = "colDonGia", FillWeight = 55 },
            new DataGridViewTextBoxColumn { HeaderText = "Tồn kho", Name = "colSoLuongTon", FillWeight = 45 },
            new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", Name = "colTrangThai", FillWeight = 55 });
        rowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        rowStyle.BackColor = SystemColors.Window;
        rowStyle.Font = new Font("Segoe UI", 9F);
        rowStyle.ForeColor = SystemColors.ControlText;
        rowStyle.SelectionBackColor = Color.FromArgb(204, 239, 232);
        rowStyle.SelectionForeColor = Color.FromArgb(30, 39, 44);
        dgvSanPham.DefaultCellStyle = rowStyle;
        dgvSanPham.Dock = DockStyle.Fill;
        dgvSanPham.EnableHeadersVisualStyles = false;
        dgvSanPham.MultiSelect = false;
        dgvSanPham.ReadOnly = true;
        dgvSanPham.RowHeadersVisible = false;
        dgvSanPham.RowTemplate.Height = 34;
        dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // pnlRight
        // 
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(lblEditorTitle);
        pnlRight.Controls.Add(lblTenSanPham);
        pnlRight.Controls.Add(txtTenSanPham);
        pnlRight.Controls.Add(lblDanhMuc);
        pnlRight.Controls.Add(cboDanhMuc);
        pnlRight.Controls.Add(lblDonGia);
        pnlRight.Controls.Add(txtDonGia);
        pnlRight.Controls.Add(lblSoLuongTon);
        pnlRight.Controls.Add(txtSoLuongTon);
        pnlRight.Controls.Add(lblHinhAnh);
        pnlRight.Controls.Add(txtHinhAnh);
        pnlRight.Controls.Add(chkTrangThai);
        pnlRight.Controls.Add(lblInfo);
        pnlRight.Controls.Add(pnlActions);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Padding = new Padding(18, 18, 18, 14);
        pnlRight.Width = 434;
        // 
        // Editor controls
        // 
        lblEditorTitle.AutoSize = true;
        lblEditorTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblEditorTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblEditorTitle.Location = new Point(21, 22);
        lblEditorTitle.Text = "Thông tin sản phẩm";
        ConfigureField(lblTenSanPham, txtTenSanPham, "Tên sản phẩm", 64);
        ConfigureField(lblDanhMuc, cboDanhMuc, "Danh mục", 127);
        cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
        ConfigureField(lblDonGia, txtDonGia, "Đơn giá", 190);
        ConfigureField(lblSoLuongTon, txtSoLuongTon, "Số lượng tồn", 253);
        ConfigureField(lblHinhAnh, txtHinhAnh, "Đường dẫn hình ảnh", 316);
        chkTrangThai.AutoSize = true;
        chkTrangThai.ForeColor = Color.FromArgb(44, 62, 80);
        chkTrangThai.Location = new Point(21, 375);
        chkTrangThai.Text = "Đang kinh doanh";
        lblInfo.AutoSize = true;
        lblInfo.ForeColor = Color.FromArgb(70, 83, 92);
        lblInfo.Location = new Point(21, 407);
        lblInfo.Text = "Chọn một dòng trong bảng để xem thông tin.";
        // 
        // pnlActions
        // 
        pnlActions.BackColor = Color.White;
        pnlActions.Controls.Add(btnThem);
        pnlActions.Controls.Add(btnSua);
        pnlActions.Controls.Add(btnXoa);
        pnlActions.Controls.Add(btnLuu);
        pnlActions.Controls.Add(btnHuy);
        pnlActions.Controls.Add(btnLamMoi);
        pnlActions.Dock = DockStyle.Bottom;
        pnlActions.Height = 116;
        ConfigureButton(btnThem, "Thêm", Color.FromArgb(26, 188, 156), new Point(-2, 8));
        ConfigureButton(btnSua, "Sửa", Color.FromArgb(52, 152, 219), new Point(116, 8));
        ConfigureButton(btnXoa, "Ngừng", Color.FromArgb(230, 126, 34), new Point(235, 8));
        ConfigureButton(btnLuu, "Lưu", Color.FromArgb(39, 174, 96), new Point(0, 60));
        ConfigureButton(btnHuy, "Hủy", Color.FromArgb(127, 140, 141), new Point(118, 60));
        ConfigureButton(btnLamMoi, "Làm mới", Color.FromArgb(44, 62, 80), new Point(235, 60));
        // 
        // FrmSanPham
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 248);
        ClientSize = new Size(1000, 650);
        Controls.Add(pnlLeft);
        Controls.Add(pnlRight);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        Name = "FrmSanPham";
        Padding = new Padding(14, 16, 14, 16);
        Text = "Quản lý đồ uống";
        ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
        pnlLeft.ResumeLayout(false);
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigureField(Label label, Control field, string caption, int top)
    {
        label.AutoSize = true;
        label.ForeColor = Color.FromArgb(70, 83, 92);
        label.Location = new Point(21, top);
        label.Text = caption;
        field.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        field.Location = new Point(21, top + 26);
        field.Size = new Size(356, 27);
        if (field is TextBox textBox)
        {
            textBox.BackColor = Color.FromArgb(248, 249, 250);
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }
    }

    private static void ConfigureButton(Button button, string text, Color color, Point location)
    {
        button.BackColor = color;
        button.Cursor = Cursors.Hand;
        button.FlatAppearance.BorderSize = 0;
        button.FlatStyle = FlatStyle.Flat;
        button.ForeColor = Color.White;
        button.Location = location;
        button.Size = new Size(112, 45);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }
}
