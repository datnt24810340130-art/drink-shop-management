namespace DrinkShop.GUI.Forms
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            lblBrand = new Label();
            grpLogin = new GroupBox();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblSubtitle = new Label();
            lblError = new Label();
            btnLogin = new Button();
            button2 = new Button();
            btnExit = new Button();
            grpLogin.SuspendLayout();
            SuspendLayout();
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.BackColor = Color.Transparent;
            lblBrand.Font = new Font("Segoe UI", 15F);
            lblBrand.ForeColor = Color.Black;
            lblBrand.Location = new Point(69, 21);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(290, 35);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblBrand.Click += lblBrand_Click;
            // 
            // grpLogin
            // 
            grpLogin.BackColor = Color.Transparent;
            grpLogin.Controls.Add(chkShowPassword);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(lblUsername);
            grpLogin.Controls.Add(txtUsername);
            grpLogin.Location = new Point(30, 128);
            grpLogin.Margin = new Padding(1);
            grpLogin.Name = "grpLogin";
            grpLogin.Padding = new Padding(1);
            grpLogin.Size = new Size(422, 176);
            grpLogin.TabIndex = 1;
            grpLogin.TabStop = false;
            grpLogin.Text = "Thông tin đăng nhập";
            grpLogin.Enter += groupBox1_Enter;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(136, 135);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(149, 26);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "Hiển thị mật khẩu";
            chkShowPassword.UseCompatibleTextRendering = true;
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(136, 93);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Nhập mật khẩu";
            txtPassword.Size = new Size(268, 29);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Location = new Point(4, 101);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(78, 21);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mật khẩu:";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Location = new Point(4, 50);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(89, 21);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Đăng nhập:";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(136, 42);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tên đăng nhập";
            txtUsername.Size = new Size(268, 29);
            txtUsername.TabIndex = 0;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(88, 76);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(246, 20);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Phần mềm Quản lý Quán nước - LTA";
            // 
            // lblError
            // 
            lblError.BackColor = Color.Transparent;
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(23, 305);
            lblError.Name = "lblError";
            lblError.RightToLeft = RightToLeft.No;
            lblError.Size = new Size(429, 25);
            lblError.TabIndex = 3;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.Highlight;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(88, 337);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(142, 48);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            // 
            // button2
            // 
            button2.Location = new Point(270, 337);
            button2.Name = "button2";
            button2.Size = new Size(0, 0);
            button2.TabIndex = 4;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.ButtonHighlight;
            btnExit.ForeColor = Color.Black;
            btnExit.Location = new Point(270, 337);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(93, 48);
            btnExit.TabIndex = 5;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += BtnExit_Click;
            // 
            // FrmLogin
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            CancelButton = btnLogin;
            ClientSize = new Size(483, 452);
            Controls.Add(lblError);
            Controls.Add(btnExit);
            Controls.Add(button2);
            Controls.Add(btnLogin);
            Controls.Add(lblSubtitle);
            Controls.Add(grpLogin);
            Controls.Add(lblBrand);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9.5F);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LTA | Đăng nhập";
            Load += FrmLogin_Load;
            Shown += FrmLogin_Shown;
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBrand;
        private GroupBox grpLogin;
        private Label lblSubtitle;
        private Label lblPassword;
        private Label lblUsername;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Label lblError;
        private Button btnLogin;
        private Button button2;
        private Button btnExit;
    }
}
