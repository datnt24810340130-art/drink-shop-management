namespace DrinkShop.GUI.Forms
{
    partial class FrmMain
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
            components = new System.ComponentModel.Container();
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnThongKe = new Button();
            btnNhanVien = new Button();
            btnHoaDon = new Button();
            btnDanhMuc = new Button();
            btnSanPham = new Button();
            btnBan = new Button();
            btnBanHang = new Button();
            btnDashboard = new Button();
            lblBrand = new Label();
            pnlContent = new Panel();
            pnlHeader = new Panel();
            lblUserInfo = new Label();
            lblClock = new Label();
            lblCurrentTitle = new Label();
            clockTimer = new System.Windows.Forms.Timer(components);
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.White;
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnThongKe);
            pnlSidebar.Controls.Add(btnNhanVien);
            pnlSidebar.Controls.Add(btnHoaDon);
            pnlSidebar.Controls.Add(btnDanhMuc);
            pnlSidebar.Controls.Add(btnSanPham);
            pnlSidebar.Controls.Add(btnBan);
            pnlSidebar.Controls.Add(btnBanHang);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12, 12, 12, 10);
            pnlSidebar.Size = new Size(230, 960);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F);
            btnLogout.ForeColor = Color.Black;
            btnLogout.Location = new Point(15, 552);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(15, 0, 0, 0);
            btnLogout.Size = new Size(200, 42);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += BtnLogout_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 9.5F);
            btnThongKe.ForeColor = Color.Black;
            btnThongKe.Location = new Point(15, 498);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Padding = new Padding(15, 0, 0, 0);
            btnThongKe.Size = new Size(200, 42);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Thống kê";
            btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += BtnThongKe_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Cursor = Cursors.Hand;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 9.5F);
            btnNhanVien.ForeColor = Color.Black;
            btnNhanVien.Location = new Point(15, 436);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(15, 0, 0, 0);
            btnNhanVien.Size = new Size(200, 42);
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += BtnNhanVien_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.Cursor = Cursors.Hand;
            btnHoaDon.FlatAppearance.BorderSize = 0;
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI", 9.5F);
            btnHoaDon.ForeColor = Color.Black;
            btnHoaDon.Location = new Point(15, 384);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Padding = new Padding(15, 0, 0, 0);
            btnHoaDon.Size = new Size(200, 42);
            btnHoaDon.TabIndex = 5;
            btnHoaDon.Text = "Hóa đơn";
            btnHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += BtnHoaDon_Click;
            // 
            // btnDanhMuc
            // 
            btnDanhMuc.Cursor = Cursors.Hand;
            btnDanhMuc.FlatAppearance.BorderSize = 0;
            btnDanhMuc.FlatStyle = FlatStyle.Flat;
            btnDanhMuc.Font = new Font("Segoe UI", 9.5F);
            btnDanhMuc.ForeColor = Color.Black;
            btnDanhMuc.Location = new Point(15, 321);
            btnDanhMuc.Name = "btnDanhMuc";
            btnDanhMuc.Padding = new Padding(15, 0, 0, 0);
            btnDanhMuc.Size = new Size(200, 42);
            btnDanhMuc.TabIndex = 4;
            btnDanhMuc.Text = "Danh mục";
            btnDanhMuc.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhMuc.UseVisualStyleBackColor = true;
            btnDanhMuc.Click += BtnDanhMuc_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Cursor = Cursors.Hand;
            btnSanPham.FlatAppearance.BorderSize = 0;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.Font = new Font("Segoe UI", 9.5F);
            btnSanPham.ForeColor = Color.Black;
            btnSanPham.Location = new Point(15, 269);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Padding = new Padding(15, 0, 0, 0);
            btnSanPham.Size = new Size(200, 42);
            btnSanPham.TabIndex = 3;
            btnSanPham.Text = "Đồ uống";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += BtnSanPham_Click;
            // 
            // btnBan
            // 
            btnBan.Cursor = Cursors.Hand;
            btnBan.FlatAppearance.BorderSize = 0;
            btnBan.FlatStyle = FlatStyle.Flat;
            btnBan.Font = new Font("Segoe UI", 9.5F);
            btnBan.ForeColor = Color.Black;
            btnBan.Location = new Point(15, 203);
            btnBan.Name = "btnBan";
            btnBan.Padding = new Padding(15, 0, 0, 0);
            btnBan.Size = new Size(200, 42);
            btnBan.TabIndex = 2;
            btnBan.Text = "Bàn";
            btnBan.TextAlign = ContentAlignment.MiddleLeft;
            btnBan.UseVisualStyleBackColor = true;
            btnBan.Click += BtnBan_Click;
            // 
            // btnBanHang
            // 
            btnBanHang.Cursor = Cursors.Hand;
            btnBanHang.FlatAppearance.BorderSize = 0;
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Font = new Font("Segoe UI", 9.5F);
            btnBanHang.ForeColor = Color.Black;
            btnBanHang.Location = new Point(15, 149);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Padding = new Padding(15, 0, 0, 0);
            btnBanHang.Size = new Size(200, 42);
            btnBanHang.TabIndex = 1;
            btnBanHang.Text = "Bán hàng";
            btnBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnBanHang.UseVisualStyleBackColor = true;
            btnBanHang.Click += BtnBanHang_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 9.5F);
            btnDashboard.ForeColor = Color.Black;
            btnDashboard.Location = new Point(15, 84);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(15, 0, 0, 0);
            btnDashboard.Size = new Size(200, 42);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += BtnDashboard_Click;
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrand.ForeColor = Color.Black;
            lblBrand.Location = new Point(12, 12);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(206, 60);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "Drink Shop LTA";
            lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            lblBrand.Click += lblBrand_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.WhiteSmoke;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 65);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(0);
            pnlContent.Size = new Size(892, 895);
            pnlContent.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblClock);
            pnlHeader.Controls.Add(lblCurrentTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(230, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(892, 65);
            pnlHeader.TabIndex = 1;
            // 
            // lblUserInfo
            // 
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.Black;
            lblUserInfo.Location = new Point(526, 20);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(350, 24);
            lblUserInfo.TabIndex = 2;
            lblUserInfo.Text = "Xin chào: Admin";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            lblUserInfo.Click += lblUserInfo_Click;
            // 
            // lblClock
            // 
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.AutoSize = true;
            lblClock.ForeColor = Color.DimGray;
            lblClock.Location = new Point(360, 22);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(143, 20);
            lblClock.TabIndex = 1;
            lblClock.Text = "01/12/2026 00:00:00";
            lblClock.Click += label1_Click;
            // 
            // lblCurrentTitle
            // 
            lblCurrentTitle.AutoSize = true;
            lblCurrentTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCurrentTitle.ForeColor = Color.Black;
            lblCurrentTitle.Location = new Point(6, 9);
            lblCurrentTitle.Name = "lblCurrentTitle";
            lblCurrentTitle.Size = new Size(138, 32);
            lblCurrentTitle.TabIndex = 0;
            lblCurrentTitle.Text = "Dashboard";
            lblCurrentTitle.Click += lblCurrentTitle_Click;
            // 
            // clockTimer
            // 
            clockTimer.Interval = 1000;
            clockTimer.Tick += ClockTimer_Tick;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 960);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 851);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drink Shop Management";
            FormClosed += FrmMain_FormClosed;
            Load += FrmMain_Load;
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlHeader;
        private Label lblBrand;
        private Button btnLogout;
        private Button btnThongKe;
        private Button btnNhanVien;
        private Button btnHoaDon;
        private Button btnDanhMuc;
        private Button btnSanPham;
        private Button btnBan;
        private Button btnBanHang;
        private Button btnDashboard;
        private Label lblCurrentTitle;
        private Label lblClock;
        private Label lblUserInfo;
        private System.Windows.Forms.Timer clockTimer;
    }
}
