#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmDanhMuc
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Panel pnlLeft;
    private Panel pnlSearch;
    private Label lblSearch;
    private TextBox txtTimKiem;
    private DataGridView dgvDanhMuc;
    private Panel pnlRight;
    private Label lblEditorTitle;
    private Label lblTenDanhMuc;
    private TextBox txtTenDanhMuc;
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
        dgvDanhMuc = new DataGridView();
        pnlSearch = new Panel();
        txtTimKiem = new TextBox();
        lblSearch = new Label();
        pnlRight = new Panel();
        lblEditorTitle = new Label();
        lblTenDanhMuc = new Label();
        txtTenDanhMuc = new TextBox();
        chkTrangThai = new CheckBox();
        lblInfo = new Label();
        pnlActions = new Panel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        btnLamMoi = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).BeginInit();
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
        lblTitle.Text = "Quản lý danh mục đồ uống";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlLeft
        // 
        pnlLeft.BackColor = Color.Transparent;
        pnlLeft.Controls.Add(dgvDanhMuc);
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
        txtTimKiem.PlaceholderText = "Tên danh mục";
        // 
        // dgvDanhMuc
        // 
        dgvDanhMuc.AllowUserToAddRows = false;
        dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDanhMuc.BackgroundColor = Color.White;
        dgvDanhMuc.BorderStyle = BorderStyle.None;
        headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = Color.FromArgb(44, 62, 80);
        headerStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        headerStyle.ForeColor = Color.White;
        headerStyle.SelectionBackColor = SystemColors.Highlight;
        headerStyle.SelectionForeColor = SystemColors.HighlightText;
        headerStyle.WrapMode = DataGridViewTriState.True;
        dgvDanhMuc.ColumnHeadersDefaultCellStyle = headerStyle;
        dgvDanhMuc.ColumnHeadersHeight = 38;
        dgvDanhMuc.Columns.AddRange(
            new DataGridViewTextBoxColumn { HeaderText = "Mã danh mục", Name = "colMaDanhMuc", FillWeight = 35 },
            new DataGridViewTextBoxColumn { HeaderText = "Tên danh mục", Name = "colTenDanhMuc", FillWeight = 100 },
            new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", Name = "colTrangThai", FillWeight = 55 });
        rowStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        rowStyle.BackColor = SystemColors.Window;
        rowStyle.Font = new Font("Segoe UI", 9F);
        rowStyle.ForeColor = SystemColors.ControlText;
        rowStyle.SelectionBackColor = Color.FromArgb(204, 239, 232);
        rowStyle.SelectionForeColor = Color.FromArgb(30, 39, 44);
        dgvDanhMuc.DefaultCellStyle = rowStyle;
        dgvDanhMuc.Dock = DockStyle.Fill;
        dgvDanhMuc.EnableHeadersVisualStyles = false;
        dgvDanhMuc.MultiSelect = false;
        dgvDanhMuc.ReadOnly = true;
        dgvDanhMuc.RowHeadersVisible = false;
        dgvDanhMuc.RowTemplate.Height = 34;
        dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // pnlRight
        // 
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(lblEditorTitle);
        pnlRight.Controls.Add(lblTenDanhMuc);
        pnlRight.Controls.Add(txtTenDanhMuc);
        pnlRight.Controls.Add(chkTrangThai);
        pnlRight.Controls.Add(lblInfo);
        pnlRight.Controls.Add(pnlActions);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Padding = new Padding(18, 18, 18, 14);
        pnlRight.Width = 434;
        // 
        // lblEditorTitle
        // 
        lblEditorTitle.AutoSize = true;
        lblEditorTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblEditorTitle.ForeColor = Color.FromArgb(44, 62, 80);
        lblEditorTitle.Location = new Point(21, 22);
        lblEditorTitle.Text = "Thông tin danh mục";
        // 
        // lblTenDanhMuc
        // 
        lblTenDanhMuc.AutoSize = true;
        lblTenDanhMuc.ForeColor = Color.FromArgb(70, 83, 92);
        lblTenDanhMuc.Location = new Point(21, 69);
        lblTenDanhMuc.Text = "Tên danh mục";
        // 
        // txtTenDanhMuc
        // 
        txtTenDanhMuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTenDanhMuc.BackColor = Color.FromArgb(248, 249, 250);
        txtTenDanhMuc.BorderStyle = BorderStyle.FixedSingle;
        txtTenDanhMuc.Location = new Point(21, 95);
        txtTenDanhMuc.Size = new Size(356, 27);
        // 
        // chkTrangThai
        // 
        chkTrangThai.AutoSize = true;
        chkTrangThai.ForeColor = Color.FromArgb(44, 62, 80);
        chkTrangThai.Location = new Point(21, 145);
        chkTrangThai.Text = "Đang hoạt động";
        // 
        // lblInfo
        // 
        lblInfo.AutoSize = true;
        lblInfo.ForeColor = Color.FromArgb(70, 83, 92);
        lblInfo.Location = new Point(21, 184);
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
        // 
        // Buttons
        // 
        ConfigureButton(btnThem, "Thêm", Color.FromArgb(26, 188, 156), new Point(-2, 8));
        ConfigureButton(btnSua, "Sửa", Color.FromArgb(52, 152, 219), new Point(116, 8));
        ConfigureButton(btnXoa, "Ngừng", Color.FromArgb(230, 126, 34), new Point(235, 8));
        ConfigureButton(btnLuu, "Lưu", Color.FromArgb(39, 174, 96), new Point(0, 60));
        ConfigureButton(btnHuy, "Hủy", Color.FromArgb(127, 140, 141), new Point(118, 60));
        ConfigureButton(btnLamMoi, "Làm mới", Color.FromArgb(44, 62, 80), new Point(235, 60));
        // 
        // FrmDanhMuc
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 248);
        ClientSize = new Size(1000, 650);
        Controls.Add(pnlLeft);
        Controls.Add(pnlRight);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 9F);
        Name = "FrmDanhMuc";
        Padding = new Padding(14, 16, 14, 16);
        Text = "Quản lý danh mục";
        ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).EndInit();
        pnlLeft.ResumeLayout(false);
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        pnlActions.ResumeLayout(false);
        ResumeLayout(false);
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
