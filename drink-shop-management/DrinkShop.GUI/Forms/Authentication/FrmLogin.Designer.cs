#nullable disable

namespace DrinkShop.GUI.Forms;

partial class FrmLogin
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpLogin;
    private Label lblBrand;
    private Label lblSubtitle;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private CheckBox chkShowPassword;
    private Label lblError;
    private Button btnLogin;
    private Button btnExit;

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
        grpLogin = new GroupBox();
        lblBrand = new Label();
        lblSubtitle = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        lblError = new Label();
        btnLogin = new Button();
        btnExit = new Button();
        grpLogin.SuspendLayout();
        SuspendLayout();
        // 
        // lblBrand
        // 
        lblBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblBrand.ForeColor = Color.Black;
        lblBrand.Location = new Point(12, 16);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(420, 32);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "ĐĂNG NHẬP HỆ THỐNG";
        lblBrand.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.DimGray;
        lblSubtitle.Location = new Point(12, 50);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(420, 20);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Phần mềm Quản lý Quán nước - Drink Shop";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // grpLogin
        // 
        grpLogin.Controls.Add(lblUsername);
        grpLogin.Controls.Add(txtUsername);
        grpLogin.Controls.Add(lblPassword);
        grpLogin.Controls.Add(txtPassword);
        grpLogin.Controls.Add(chkShowPassword);
        grpLogin.Font = new Font("Segoe UI", 9.5F);
        grpLogin.ForeColor = Color.FromArgb(50, 50, 50);
        grpLogin.Location = new Point(27, 82);
        grpLogin.Name = "grpLogin";
        grpLogin.Size = new Size(390, 145);
        grpLogin.TabIndex = 2;
        grpLogin.TabStop = false;
        grpLogin.Text = "Thông tin đăng nhập";
        // 
        // lblUsername
        // 
        lblUsername.Location = new Point(20, 34);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(110, 24);
        lblUsername.TabIndex = 0;
        lblUsername.Text = "Tên đăng nhập:";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtUsername
        // 
        txtUsername.BackColor = Color.White;
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 9.5F);
        txtUsername.ForeColor = Color.Black;
        txtUsername.Location = new Point(135, 32);
        txtUsername.Name = "txtUsername";
        txtUsername.PlaceholderText = "Nhập tên đăng nhập";
        txtUsername.Size = new Size(228, 24);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.Location = new Point(20, 74);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(110, 24);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Mật khẩu:";
        lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.White;
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 9.5F);
        txtPassword.ForeColor = Color.Black;
        txtPassword.Location = new Point(135, 72);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Nhập mật khẩu";
        txtPassword.Size = new Size(228, 24);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShowPassword
        // 
        chkShowPassword.AutoSize = true;
        chkShowPassword.Font = new Font("Segoe UI", 9F);
        chkShowPassword.ForeColor = Color.FromArgb(50, 50, 50);
        chkShowPassword.Location = new Point(135, 108);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(125, 19);
        chkShowPassword.TabIndex = 4;
        chkShowPassword.Text = "Hiển thị mật khẩu";
        chkShowPassword.UseVisualStyleBackColor = true;
        chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
        // 
        // lblError
        // 
        lblError.Font = new Font("Segoe UI", 9F);
        lblError.ForeColor = Color.Red;
        lblError.Location = new Point(27, 232);
        lblError.Name = "lblError";
        lblError.Size = new Size(390, 28);
        lblError.TabIndex = 3;
        lblError.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(46, 134, 222);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(102, 268);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(120, 36);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(224, 224, 224);
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 9.5F);
        btnExit.ForeColor = Color.Black;
        btnExit.Location = new Point(238, 268);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(110, 36);
        btnExit.TabIndex = 5;
        btnExit.Text = "Thoát";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += BtnExit_Click;
        // 
        // FrmLogin
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        CancelButton = btnExit;
        ClientSize = new Size(444, 324);
        Controls.Add(lblBrand);
        Controls.Add(lblSubtitle);
        Controls.Add(grpLogin);
        Controls.Add(lblError);
        Controls.Add(btnLogin);
        Controls.Add(btnExit);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Drink Shop | Đăng nhập";
        Shown += FrmLogin_Shown;
        grpLogin.ResumeLayout(false);
        grpLogin.PerformLayout();
        ResumeLayout(false);
    }
}
