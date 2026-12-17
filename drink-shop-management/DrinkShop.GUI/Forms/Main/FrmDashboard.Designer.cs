namespace DrinkShop.GUI.Forms
{
    partial class FrmDashboard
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
            lblTieuDe = new Label();
            btnBanHangNhanh = new Button();
            btnLamMoi = new Button();
            pnlDoanhThu = new Panel();
            lblDoanhThu = new Label();
            label1 = new Label();
            pnlHoaDon = new Panel();
            label2 = new Label();
            label5 = new Label();
            panel2 = new Panel();
            label7 = new Label();
            lblBanCoKhach = new Label();
            panel3 = new Panel();
            label8 = new Label();
            lblSoSanPham = new Label();
            pnlSoDoBan = new Panel();
            lblThongKeBan = new Label();
            flpBan = new FlowLayoutPanel();
            label10 = new Label();
            label9 = new Label();
            label4 = new Label();
            panel4 = new Panel();
            panel5 = new Panel();
            panel1 = new Panel();
            label3 = new Label();
            pnlHoaDonGanDay = new Panel();
            dgvHoaDonGanDay = new DataGridView();
            label11 = new Label();
            pnlDoanhThu.SuspendLayout();
            pnlHoaDon.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            pnlSoDoBan.SuspendLayout();
            pnlHoaDonGanDay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonGanDay).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Black;
            lblTieuDe.Location = new Point(23, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(434, 32);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Tổng quan hoạt động quán hôm nay";
            // 
            // btnBanHangNhanh
            // 
            btnBanHangNhanh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBanHangNhanh.BackColor = Color.DodgerBlue;
            btnBanHangNhanh.Cursor = Cursors.Hand;
            btnBanHangNhanh.FlatAppearance.BorderSize = 0;
            btnBanHangNhanh.FlatStyle = FlatStyle.Flat;
            btnBanHangNhanh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBanHangNhanh.ForeColor = Color.White;
            btnBanHangNhanh.Location = new Point(1515, 24);
            btnBanHangNhanh.Name = "btnBanHangNhanh";
            btnBanHangNhanh.Size = new Size(98, 34);
            btnBanHangNhanh.TabIndex = 1;
            btnBanHangNhanh.Text = "Bán hàng";
            btnBanHangNhanh.UseVisualStyleBackColor = false;
            btnBanHangNhanh.Click += BtnBanHangNhanh_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = Color.Silver;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.Black;
            btnLamMoi.Location = new Point(1634, 24);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(98, 34);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += button4_Click;
            // 
            // pnlDoanhThu
            // 
            pnlDoanhThu.BackColor = Color.White;
            pnlDoanhThu.Controls.Add(lblDoanhThu);
            pnlDoanhThu.Controls.Add(label1);
            pnlDoanhThu.ForeColor = Color.Black;
            pnlDoanhThu.Location = new Point(101, 61);
            pnlDoanhThu.Name = "pnlDoanhThu";
            pnlDoanhThu.Size = new Size(275, 117);
            pnlDoanhThu.TabIndex = 2;
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.AutoSize = true;
            lblDoanhThu.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblDoanhThu.Location = new Point(16, 42);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(62, 41);
            lblDoanhThu.TabIndex = 0;
            lblDoanhThu.Text = "0 đ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(17, 10);
            label1.Name = "label1";
            label1.Size = new Size(175, 21);
            label1.TabIndex = 0;
            label1.Text = "DOANH THU HÔM NAY";
            // 
            // pnlHoaDon
            // 
            pnlHoaDon.BackColor = Color.White;
            pnlHoaDon.Controls.Add(label2);
            pnlHoaDon.Controls.Add(label5);
            pnlHoaDon.Location = new Point(484, 61);
            pnlHoaDon.Name = "pnlHoaDon";
            pnlHoaDon.Size = new Size(275, 117);
            pnlHoaDon.TabIndex = 3;
            pnlHoaDon.Paint += pnlHoaDon_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(16, 42);
            label2.Name = "label2";
            label2.Size = new Size(35, 41);
            label2.TabIndex = 0;
            label2.Text = "0";
            label2.Click += label2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(14, 11);
            label5.Name = "label5";
            label5.Size = new Size(157, 21);
            label5.TabIndex = 0;
            label5.Text = "HÓA ĐƠN HÔM NAY";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(lblBanCoKhach);
            panel2.Location = new Point(963, 61);
            panel2.Name = "panel2";
            panel2.Size = new Size(275, 117);
            panel2.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(17, 10);
            label7.Name = "label7";
            label7.Size = new Size(170, 21);
            label7.TabIndex = 1;
            label7.Text = "BÀN ĐANG CÓ KHÁCH";
            // 
            // lblBanCoKhach
            // 
            lblBanCoKhach.AutoSize = true;
            lblBanCoKhach.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBanCoKhach.ForeColor = Color.Black;
            lblBanCoKhach.Location = new Point(16, 42);
            lblBanCoKhach.Name = "lblBanCoKhach";
            lblBanCoKhach.Size = new Size(81, 41);
            lblBanCoKhach.TabIndex = 0;
            lblBanCoKhach.Text = "0 / 0";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label8);
            panel3.Controls.Add(lblSoSanPham);
            panel3.Location = new Point(1421, 61);
            panel3.Name = "panel3";
            panel3.Size = new Size(275, 117);
            panel3.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(17, 10);
            label8.Name = "label8";
            label8.Size = new Size(172, 21);
            label8.TabIndex = 2;
            label8.Text = "SẢN PHẨM ĐANG BÁN";
            // 
            // lblSoSanPham
            // 
            lblSoSanPham.AutoSize = true;
            lblSoSanPham.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblSoSanPham.ForeColor = Color.Black;
            lblSoSanPham.Location = new Point(81, 42);
            lblSoSanPham.Name = "lblSoSanPham";
            lblSoSanPham.Size = new Size(35, 41);
            lblSoSanPham.TabIndex = 0;
            lblSoSanPham.Text = "0";
            // 
            // pnlSoDoBan
            // 
            pnlSoDoBan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSoDoBan.BackColor = Color.White;
            pnlSoDoBan.Controls.Add(lblThongKeBan);
            pnlSoDoBan.Controls.Add(flpBan);
            pnlSoDoBan.Controls.Add(label10);
            pnlSoDoBan.Controls.Add(label9);
            pnlSoDoBan.Controls.Add(label4);
            pnlSoDoBan.Controls.Add(panel4);
            pnlSoDoBan.Controls.Add(panel5);
            pnlSoDoBan.Controls.Add(panel1);
            pnlSoDoBan.Controls.Add(label3);
            pnlSoDoBan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            pnlSoDoBan.ForeColor = Color.Black;
            pnlSoDoBan.Location = new Point(20, 184);
            pnlSoDoBan.Name = "pnlSoDoBan";
            pnlSoDoBan.Size = new Size(774, 481);
            pnlSoDoBan.TabIndex = 4;
            // 
            // lblThongKeBan
            // 
            lblThongKeBan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblThongKeBan.AutoSize = true;
            lblThongKeBan.Font = new Font("Segoe UI", 9F);
            lblThongKeBan.ForeColor = Color.DimGray;
            lblThongKeBan.Location = new Point(18, 444);
            lblThongKeBan.Name = "lblThongKeBan";
            lblThongKeBan.Size = new Size(87, 20);
            lblThongKeBan.TabIndex = 8;
            lblThongKeBan.Text = "Tổng: 0 bàn";
            // 
            // flpBan
            // 
            flpBan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpBan.AutoScroll = true;
            flpBan.Font = new Font("Segoe UI", 9.5F);
            flpBan.ForeColor = Color.DimGray;
            flpBan.Location = new Point(17, 48);
            flpBan.Name = "flpBan";
            flpBan.Size = new Size(740, 376);
            flpBan.TabIndex = 7;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.5F);
            label10.Location = new Point(447, 14);
            label10.Name = "label10";
            label10.Size = new Size(55, 21);
            label10.TabIndex = 6;
            label10.Text = "Đã đặt";
            label10.Click += label10_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.5F);
            label9.Location = new Point(342, 14);
            label9.Name = "label9";
            label9.Size = new Size(74, 21);
            label9.TabIndex = 5;
            label9.Text = "Có khách";
            label9.Click += label9_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.Location = new Point(266, 14);
            label4.Name = "label4";
            label4.Size = new Size(50, 21);
            label4.TabIndex = 4;
            label4.Text = "Trống";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(252, 243, 207);
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Location = new Point(423, 18);
            panel4.Name = "panel4";
            panel4.Size = new Size(14, 14);
            panel4.TabIndex = 3;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(250, 219, 216);
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Location = new Point(322, 18);
            panel5.Name = "panel5";
            panel5.Size = new Size(14, 14);
            panel5.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(212, 239, 223);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Location = new Point(246, 18);
            panel1.Name = "panel1";
            panel1.Size = new Size(14, 14);
            panel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(16, 14);
            label3.Name = "label3";
            label3.Size = new Size(186, 28);
            label3.TabIndex = 0;
            label3.Text = "Sơ đồ bàn hiện tại";
            // 
            // pnlHoaDonGanDay
            // 
            pnlHoaDonGanDay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlHoaDonGanDay.BackColor = Color.White;
            pnlHoaDonGanDay.Controls.Add(dgvHoaDonGanDay);
            pnlHoaDonGanDay.Controls.Add(label11);
            pnlHoaDonGanDay.Location = new Point(889, 184);
            pnlHoaDonGanDay.Name = "pnlHoaDonGanDay";
            pnlHoaDonGanDay.Size = new Size(855, 481);
            pnlHoaDonGanDay.TabIndex = 5;
            // 
            // dgvHoaDonGanDay
            // 
            dgvHoaDonGanDay.AllowUserToAddRows = false;
            dgvHoaDonGanDay.AllowUserToDeleteRows = false;
            dgvHoaDonGanDay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHoaDonGanDay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonGanDay.BackgroundColor = Color.White;
            dgvHoaDonGanDay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonGanDay.Location = new Point(16, 52);
            dgvHoaDonGanDay.Name = "dgvHoaDonGanDay";
            dgvHoaDonGanDay.ReadOnly = true;
            dgvHoaDonGanDay.RowHeadersVisible = false;
            dgvHoaDonGanDay.RowHeadersWidth = 51;
            dgvHoaDonGanDay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonGanDay.Size = new Size(823, 412);
            dgvHoaDonGanDay.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(14, 13);
            label11.Name = "label11";
            label11.Size = new Size(176, 28);
            label11.TabIndex = 0;
            label11.Text = "Hóa đơn gần đây";
            // 
            // FrmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1060, 680);
            Controls.Add(pnlHoaDonGanDay);
            Controls.Add(pnlSoDoBan);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(pnlHoaDon);
            Controls.Add(pnlDoanhThu);
            Controls.Add(btnLamMoi);
            Controls.Add(btnBanHangNhanh);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.DimGray;
            Name = "FrmDashboard";
            Text = "Dashboard";
            Load += FrmDashboard_Load;
            pnlDoanhThu.ResumeLayout(false);
            pnlDoanhThu.PerformLayout();
            pnlHoaDon.ResumeLayout(false);
            pnlHoaDon.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlSoDoBan.ResumeLayout(false);
            pnlSoDoBan.PerformLayout();
            pnlHoaDonGanDay.ResumeLayout(false);
            pnlHoaDonGanDay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonGanDay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Button btnBanHangNhanh;
        private Button btnLamMoi;
        private Panel pnlDoanhThu;
        private Label label1;
        private Panel pnlHoaDon;
        private Panel panel2;
        private Panel panel3;
        private Label lblDoanhThu;
        private Label label2;
        private Label label5;
        private Label label7;
        private Label lblBanCoKhach;
        private Label label8;
        private Label lblSoSanPham;
        private Panel pnlSoDoBan;
        private Label label3;
        private Panel panel1;
        private Label label4;
        private Panel panel4;
        private Panel panel5;
        private Label label10;
        private Label label9;
        private Label lblThongKeBan;
        private FlowLayoutPanel flpBan;
        private Panel pnlHoaDonGanDay;
        private DataGridView dgvHoaDonGanDay;
        private Label label11;
    }
}
