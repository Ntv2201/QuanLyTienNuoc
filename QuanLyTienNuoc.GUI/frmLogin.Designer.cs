namespace QuanLyTienNuoc.GUI;

partial class frmLogin
{
    private System.ComponentModel.IContainer components = null;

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
        pnlLeft = new Panel();
        lblBrandBadge = new Label();
        lblAppName = new Label();
        lblAppDesc = new Label();
        lblServerInfo = new Label();
        lblDemoHint = new Label();
        pnlRight = new Panel();
        btnToggleTheme = new Button();
        lblLoginTitle = new Label();
        lblLoginSub = new Label();
        lblUser = new Label();
        txtTenDangNhap = new TextBox();
        lblPass = new Label();
        txtMatKhau = new TextBox();
        chkHienMatKhau = new CheckBox();
        btnDangNhap = new Button();
        btnCauHinhServer = new Button();
        btnThoat = new Button();
        pnlLeft.SuspendLayout();
        pnlRight.SuspendLayout();
        SuspendLayout();

        // pnlLeft
        pnlLeft.BackColor = Color.FromArgb(15, 23, 42);
        pnlLeft.Controls.Add(lblDemoHint);
        pnlLeft.Controls.Add(lblServerInfo);
        pnlLeft.Controls.Add(lblAppDesc);
        pnlLeft.Controls.Add(lblAppName);
        pnlLeft.Controls.Add(lblBrandBadge);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Width = 330;

        // lblBrandBadge
        lblBrandBadge.AutoSize = true;
        lblBrandBadge.BackColor = Color.FromArgb(2, 132, 199);
        lblBrandBadge.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblBrandBadge.ForeColor = Color.White;
        lblBrandBadge.Location = new Point(28, 36);
        lblBrandBadge.Padding = new Padding(8, 4, 8, 4);
        lblBrandBadge.Text = "CLIENT - SERVER EDITION (.NET 8)";

        // lblAppName
        lblAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblAppName.ForeColor = Color.White;
        lblAppName.Location = new Point(25, 82);
        lblAppName.Size = new Size(280, 96);
        lblAppName.Text = "QUẢN LÝ TÍNH TIỀN NƯỚC SẠCH";

        // lblAppDesc
        lblAppDesc.Font = new Font("Segoe UI", 9.5F);
        lblAppDesc.ForeColor = Color.FromArgb(186, 230, 253);
        lblAppDesc.Location = new Point(28, 185);
        lblAppDesc.Size = new Size(274, 80);
        lblAppDesc.Text = "Hệ thống quản lý tuyến đọc, ghi chỉ số đồng hồ, tính tiền nước lũy tiến bậc thang, phát hành hóa đơn và gạch nợ tập trung.";

        // lblDemoHint
        lblDemoHint.BackColor = Color.FromArgb(30, 41, 59);
        lblDemoHint.Font = new Font("Segoe UI", 8.75F);
        lblDemoHint.ForeColor = Color.FromArgb(226, 232, 240);
        lblDemoHint.Location = new Point(28, 282);
        lblDemoHint.Padding = new Padding(10);
        lblDemoHint.Size = new Size(274, 96);
        lblDemoHint.Text = "Tài khoản mẫu kiểm thử (MK: 123456):\r\n• Admin: admin\r\n• Ghi số: ghiso1 | Kế toán: ketoan1\r\n• Thu ngân: thungan1";

        // lblServerInfo
        lblServerInfo.AutoEllipsis = true;
        lblServerInfo.Font = new Font("Consolas", 8.5F);
        lblServerInfo.ForeColor = Color.FromArgb(125, 211, 252);
        lblServerInfo.Location = new Point(28, 398);
        lblServerInfo.Size = new Size(274, 38);
        lblServerInfo.Text = "Server: .\\SQLEXPRESS";

        // pnlRight
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnToggleTheme);
        pnlRight.Controls.Add(btnThoat);
        pnlRight.Controls.Add(btnCauHinhServer);
        pnlRight.Controls.Add(btnDangNhap);
        pnlRight.Controls.Add(chkHienMatKhau);
        pnlRight.Controls.Add(txtMatKhau);
        pnlRight.Controls.Add(lblPass);
        pnlRight.Controls.Add(txtTenDangNhap);
        pnlRight.Controls.Add(lblUser);
        pnlRight.Controls.Add(lblLoginSub);
        pnlRight.Controls.Add(lblLoginTitle);
        pnlRight.Dock = DockStyle.Fill;

        // btnToggleTheme
        btnToggleTheme.Location = new Point(282, 12);
        btnToggleTheme.Size = new Size(116, 26);
        btnToggleTheme.TabStop = false;
        btnToggleTheme.Text = "🌙  Nền tối";
        btnToggleTheme.Click += btnToggleTheme_Click;

        // lblLoginTitle
        lblLoginTitle.AutoSize = true;
        lblLoginTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLoginTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblLoginTitle.Location = new Point(42, 42);
        lblLoginTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";

        // lblLoginSub
        lblLoginSub.AutoSize = true;
        lblLoginSub.Font = new Font("Segoe UI", 9.5F);
        lblLoginSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblLoginSub.Location = new Point(44, 76);
        lblLoginSub.Text = "Vui lòng nhập thông tin tài khoản được cấp quyền";

        // lblUser
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblUser.ForeColor = Color.FromArgb(51, 65, 85);
        lblUser.Location = new Point(44, 118);
        lblUser.Text = "Tên đăng nhập";

        // txtTenDangNhap
        txtTenDangNhap.Font = new Font("Segoe UI", 11F);
        txtTenDangNhap.Location = new Point(44, 142);
        txtTenDangNhap.Size = new Size(320, 27);
        txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập (VD: admin)";

        // lblPass
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblPass.ForeColor = Color.FromArgb(51, 65, 85);
        lblPass.Location = new Point(44, 186);
        lblPass.Text = "Mật khẩu";

        // txtMatKhau
        txtMatKhau.Font = new Font("Segoe UI", 11F);
        txtMatKhau.Location = new Point(44, 210);
        txtMatKhau.PasswordChar = '●';
        txtMatKhau.Size = new Size(320, 27);
        txtMatKhau.PlaceholderText = "Nhập mật khẩu";

        // chkHienMatKhau
        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Font = new Font("Segoe UI", 9F);
        chkHienMatKhau.ForeColor = Color.FromArgb(71, 85, 105);
        chkHienMatKhau.Location = new Point(44, 246);
        chkHienMatKhau.Text = "Hiển thị mật khẩu";
        chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

        // btnDangNhap
        btnDangNhap.Location = new Point(44, 286);
        btnDangNhap.Size = new Size(320, 42);
        btnDangNhap.Text = "ĐĂNG NHẬP";
        btnDangNhap.Click += btnDangNhap_Click;

        // btnCauHinhServer
        btnCauHinhServer.Location = new Point(44, 344);
        btnCauHinhServer.Size = new Size(195, 36);
        btnCauHinhServer.Text = "⚙ Cấu hình Server";
        btnCauHinhServer.Click += btnCauHinhServer_Click;

        // btnThoat
        btnThoat.Location = new Point(250, 344);
        btnThoat.Size = new Size(114, 36);
        btnThoat.Text = "Thoát";
        btnThoat.Click += btnThoat_Click;

        // frmLogin
        AcceptButton = btnDangNhap;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(740, 450);
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "frmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Phần mềm Quản lý Tính tiền nước sạch";
        Load += frmLogin_Load;
        pnlLeft.ResumeLayout(false);
        pnlLeft.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlLeft = null!;
    private Label lblBrandBadge = null!;
    private Label lblAppName = null!;
    private Label lblAppDesc = null!;
    private Label lblServerInfo = null!;
    private Label lblDemoHint = null!;
    private Panel pnlRight = null!;
    private Button btnToggleTheme = null!;
    private Label lblLoginTitle = null!;
    private Label lblLoginSub = null!;
    private Label lblUser = null!;
    private TextBox txtTenDangNhap = null!;
    private Label lblPass = null!;
    private TextBox txtMatKhau = null!;
    private CheckBox chkHienMatKhau = null!;
    private Button btnDangNhap = null!;
    private Button btnCauHinhServer = null!;
    private Button btnThoat = null!;
}
