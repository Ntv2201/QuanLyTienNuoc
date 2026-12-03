namespace QuanLyTienNuoc.GUI;

partial class frmMain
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
        components = new System.ComponentModel.Container();
        pnlSidebar = new Panel();
        flpMenu = new FlowLayoutPanel();
        pnlSidebarBottom = new Panel();
        btnDoiMatKhau = new Button();
        btnDangXuat = new Button();
        pnlBrand = new Panel();
        lblAppBrand = new Label();
        lblCurrentUser = new Label();
        lblCurrentRole = new Label();
        pnlTopBar = new Panel();
        lblPageTitle = new Label();
        lblClock = new Label();
        pnlContent = new Panel();
        tmrClock = new System.Windows.Forms.Timer(components);
        pnlSidebar.SuspendLayout();
        pnlSidebarBottom.SuspendLayout();
        pnlBrand.SuspendLayout();
        pnlTopBar.SuspendLayout();
        SuspendLayout();

        // pnlSidebar
        pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
        pnlSidebar.Controls.Add(flpMenu);
        pnlSidebar.Controls.Add(pnlSidebarBottom);
        pnlSidebar.Controls.Add(pnlBrand);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Width = 268;

        // pnlBrand
        pnlBrand.BackColor = Color.FromArgb(12, 19, 36);
        pnlBrand.Controls.Add(lblCurrentRole);
        pnlBrand.Controls.Add(lblCurrentUser);
        pnlBrand.Controls.Add(lblAppBrand);
        pnlBrand.Dock = DockStyle.Top;
        pnlBrand.Height = 112;
        pnlBrand.Padding = new Padding(16, 14, 16, 10);

        // lblAppBrand
        lblAppBrand.AutoSize = true;
        lblAppBrand.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblAppBrand.ForeColor = Color.FromArgb(56, 189, 248);
        lblAppBrand.Location = new Point(16, 14);
        lblAppBrand.Text = "💧 CẤP NƯỚC SẠCH";

        // lblCurrentUser
        lblCurrentUser.AutoEllipsis = true;
        lblCurrentUser.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblCurrentUser.ForeColor = Color.White;
        lblCurrentUser.Location = new Point(18, 48);
        lblCurrentUser.Size = new Size(232, 22);
        lblCurrentUser.Text = "Người dùng";

        // lblCurrentRole
        lblCurrentRole.AutoEllipsis = true;
        lblCurrentRole.Font = new Font("Segoe UI", 8.75F);
        lblCurrentRole.ForeColor = Color.FromArgb(148, 163, 184);
        lblCurrentRole.Location = new Point(18, 72);
        lblCurrentRole.Size = new Size(232, 22);
        lblCurrentRole.Text = "Vai trò";

        // flpMenu
        flpMenu.AutoScroll = true;
        flpMenu.Dock = DockStyle.Fill;
        flpMenu.FlowDirection = FlowDirection.TopDown;
        flpMenu.Padding = new Padding(10, 10, 10, 10);
        flpMenu.WrapContents = false;

        // pnlSidebarBottom
        pnlSidebarBottom.BackColor = Color.FromArgb(12, 19, 36);
        pnlSidebarBottom.Controls.Add(btnDangXuat);
        pnlSidebarBottom.Controls.Add(btnDoiMatKhau);
        pnlSidebarBottom.Dock = DockStyle.Bottom;
        pnlSidebarBottom.Height = 104;
        pnlSidebarBottom.Padding = new Padding(12, 10, 12, 10);

        // btnDoiMatKhau
        btnDoiMatKhau.Location = new Point(12, 10);
        btnDoiMatKhau.Size = new Size(244, 38);
        btnDoiMatKhau.Text = "🔑  Đổi mật khẩu cá nhân";
        btnDoiMatKhau.TextAlign = ContentAlignment.MiddleLeft;
        btnDoiMatKhau.Padding = new Padding(12, 0, 0, 0);
        btnDoiMatKhau.Click += btnDoiMatKhau_Click;

        // btnDangXuat
        btnDangXuat.Location = new Point(12, 54);
        btnDangXuat.Size = new Size(244, 38);
        btnDangXuat.Text = "🚪  Đăng xuất tài khoản";
        btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
        btnDangXuat.Padding = new Padding(12, 0, 0, 0);
        btnDangXuat.Click += btnDangXuat_Click;

        // pnlTopBar
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(lblClock);
        pnlTopBar.Controls.Add(lblPageTitle);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Height = 56;
        pnlTopBar.Padding = new Padding(20, 0, 20, 0);

        // lblPageTitle
        lblPageTitle.AutoSize = true;
        lblPageTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
        lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblPageTitle.Location = new Point(20, 14);
        lblPageTitle.Text = "TỔNG QUAN HỆ THỐNG";

        // lblClock
        lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblClock.Font = new Font("Segoe UI", 9.5F);
        lblClock.ForeColor = Color.FromArgb(100, 116, 139);
        lblClock.Location = new Point(710, 18);
        lblClock.Size = new Size(280, 22);
        lblClock.Text = "01/01/2026 00:00:00";
        lblClock.TextAlign = ContentAlignment.MiddleRight;

        // pnlContent
        pnlContent.BackColor = Color.FromArgb(241, 245, 249);
        pnlContent.Dock = DockStyle.Fill;

        // tmrClock
        tmrClock.Enabled = true;
        tmrClock.Interval = 1000;
        tmrClock.Tick += tmrClock_Tick;

        // frmMain
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 740);
        Controls.Add(pnlContent);
        Controls.Add(pnlTopBar);
        Controls.Add(pnlSidebar);
        MinimumSize = new Size(1080, 660);
        Name = "frmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phần mềm Quản lý Tính tiền nước sạch - Client/Server (.NET 8.0)";
        WindowState = FormWindowState.Maximized;
        Load += frmMain_Load;
        FormClosed += frmMain_FormClosed;
        pnlSidebar.ResumeLayout(false);
        pnlSidebarBottom.ResumeLayout(false);
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlSidebar = null!;
    private FlowLayoutPanel flpMenu = null!;
    private Panel pnlSidebarBottom = null!;
    private Button btnDoiMatKhau = null!;
    private Button btnDangXuat = null!;
    private Panel pnlBrand = null!;
    private Label lblAppBrand = null!;
    private Label lblCurrentUser = null!;
    private Label lblCurrentRole = null!;
    private Panel pnlTopBar = null!;
    private Label lblPageTitle = null!;
    private Label lblClock = null!;
    private Panel pnlContent = null!;
    private System.Windows.Forms.Timer tmrClock = null!;
}
