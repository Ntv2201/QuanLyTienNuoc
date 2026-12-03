namespace QuanLyTienNuoc.GUI;

partial class frmCauHinhKetNoi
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
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        grpThongSo = new GroupBox();
        lblServer = new Label();
        txtServer = new TextBox();
        lblDatabase = new Label();
        txtDatabase = new TextBox();
        rdoWindowsAuth = new RadioButton();
        rdoSqlAuth = new RadioButton();
        lblSqlUser = new Label();
        txtSqlUser = new TextBox();
        lblSqlPass = new Label();
        txtSqlPass = new TextBox();
        btnTaoChuoi = new Button();
        grpRaw = new GroupBox();
        txtConnectionString = new TextBox();
        lblStatus = new Label();
        btnTest = new Button();
        btnDefault = new Button();
        btnSave = new Button();
        btnClose = new Button();
        pnlHeader.SuspendLayout();
        grpThongSo.SuspendLayout();
        grpRaw.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 68;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 10);
        lblTitle.Text = "CẤU HÌNH KẾT NỐI MÁY CHỦ SQL SERVER (MẠNG LAN / LOCAL)";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(186, 230, 253);
        lblSubtitle.Location = new Point(20, 38);
        lblSubtitle.Text = "Thiết lập địa chỉ IP Server khi chạy mô hình Client - Server trên nhiều máy trạm";

        // grpThongSo
        grpThongSo.Controls.Add(lblServer);
        grpThongSo.Controls.Add(txtServer);
        grpThongSo.Controls.Add(lblDatabase);
        grpThongSo.Controls.Add(txtDatabase);
        grpThongSo.Controls.Add(rdoWindowsAuth);
        grpThongSo.Controls.Add(rdoSqlAuth);
        grpThongSo.Controls.Add(lblSqlUser);
        grpThongSo.Controls.Add(txtSqlUser);
        grpThongSo.Controls.Add(lblSqlPass);
        grpThongSo.Controls.Add(txtSqlPass);
        grpThongSo.Controls.Add(btnTaoChuoi);
        grpThongSo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        grpThongSo.Location = new Point(20, 82);
        grpThongSo.Size = new Size(580, 195);
        grpThongSo.Text = "1. Thông số máy chủ SQL Server";

        // lblServer
        lblServer.AutoSize = true;
        lblServer.Font = new Font("Segoe UI", 9.5F);
        lblServer.Location = new Point(16, 32);
        lblServer.Text = "Máy chủ / IP LAN:";

        // txtServer
        txtServer.Font = new Font("Segoe UI", 9.5F);
        txtServer.Location = new Point(140, 28);
        txtServer.Size = new Size(210, 25);
        txtServer.PlaceholderText = @"VD: .\SQLEXPRESS hoặc 192.168.1.10,1433";

        // lblDatabase
        lblDatabase.AutoSize = true;
        lblDatabase.Font = new Font("Segoe UI", 9.5F);
        lblDatabase.Location = new Point(365, 32);
        lblDatabase.Text = "Tên CSDL:";

        // txtDatabase
        txtDatabase.Font = new Font("Segoe UI", 9.5F);
        txtDatabase.Location = new Point(435, 28);
        txtDatabase.Size = new Size(128, 25);
        txtDatabase.Text = "QuanLyTienNuoc";

        // rdoWindowsAuth
        rdoWindowsAuth.AutoSize = true;
        rdoWindowsAuth.Checked = true;
        rdoWindowsAuth.Font = new Font("Segoe UI", 9.5F);
        rdoWindowsAuth.Location = new Point(140, 66);
        rdoWindowsAuth.Text = "Windows Authentication (Local)";
        rdoWindowsAuth.CheckedChanged += AuthMode_CheckedChanged;

        // rdoSqlAuth
        rdoSqlAuth.AutoSize = true;
        rdoSqlAuth.Font = new Font("Segoe UI", 9.5F);
        rdoSqlAuth.Location = new Point(365, 66);
        rdoSqlAuth.Text = "SQL Server Auth (Mạng LAN)";
        rdoSqlAuth.CheckedChanged += AuthMode_CheckedChanged;

        // lblSqlUser
        lblSqlUser.AutoSize = true;
        lblSqlUser.Font = new Font("Segoe UI", 9.5F);
        lblSqlUser.Location = new Point(16, 104);
        lblSqlUser.Text = "Tài khoản SQL:";

        // txtSqlUser
        txtSqlUser.Enabled = false;
        txtSqlUser.Font = new Font("Segoe UI", 9.5F);
        txtSqlUser.Location = new Point(140, 100);
        txtSqlUser.Size = new Size(160, 25);
        txtSqlUser.PlaceholderText = "sa";

        // lblSqlPass
        lblSqlPass.AutoSize = true;
        lblSqlPass.Font = new Font("Segoe UI", 9.5F);
        lblSqlPass.Location = new Point(315, 104);
        lblSqlPass.Text = "Mật khẩu SQL:";

        // txtSqlPass
        txtSqlPass.Enabled = false;
        txtSqlPass.Font = new Font("Segoe UI", 9.5F);
        txtSqlPass.Location = new Point(415, 100);
        txtSqlPass.PasswordChar = '●';
        txtSqlPass.Size = new Size(148, 25);

        // btnTaoChuoi
        btnTaoChuoi.Location = new Point(140, 142);
        btnTaoChuoi.Size = new Size(240, 34);
        btnTaoChuoi.Text = "↓ Tạo chuỗi kết nối từ thông số trên";
        btnTaoChuoi.Click += btnTaoChuoi_Click;

        // grpRaw
        grpRaw.Controls.Add(txtConnectionString);
        grpRaw.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        grpRaw.Location = new Point(20, 286);
        grpRaw.Size = new Size(580, 96);
        grpRaw.Text = "2. Chuỗi kết nối đầy đủ (lưu trong appsettings.json)";

        // txtConnectionString
        txtConnectionString.Font = new Font("Consolas", 9.5F);
        txtConnectionString.Location = new Point(16, 28);
        txtConnectionString.Multiline = true;
        txtConnectionString.Size = new Size(547, 52);

        // lblStatus
        lblStatus.AutoEllipsis = true;
        lblStatus.Font = new Font("Segoe UI", 9.5F);
        lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblStatus.Location = new Point(20, 392);
        lblStatus.Size = new Size(580, 40);
        lblStatus.Text = "Nhấn 'Kiểm tra kết nối' để xác nhận thông số trước khi lưu.";

        // btnTest
        btnTest.Location = new Point(20, 442);
        btnTest.Size = new Size(145, 38);
        btnTest.Text = "Kiểm tra kết nối";
        btnTest.Click += btnTest_Click;

        // btnDefault
        btnDefault.Location = new Point(175, 442);
        btnDefault.Size = new Size(150, 38);
        btnDefault.Text = "Mặc định SQLEXPRESS";
        btnDefault.Click += btnDefault_Click;

        // btnSave
        btnSave.Location = new Point(355, 442);
        btnSave.Size = new Size(130, 38);
        btnSave.Text = "Lưu cấu hình";
        btnSave.Click += btnSave_Click;

        // btnClose
        btnClose.Location = new Point(495, 442);
        btnClose.Size = new Size(105, 38);
        btnClose.Text = "Đóng";
        btnClose.Click += btnClose_Click;

        // frmCauHinhKetNoi
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(620, 500);
        Controls.Add(btnClose);
        Controls.Add(btnSave);
        Controls.Add(btnDefault);
        Controls.Add(btnTest);
        Controls.Add(lblStatus);
        Controls.Add(grpRaw);
        Controls.Add(grpThongSo);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmCauHinhKetNoi";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cấu hình kết nối SQL Server";
        Load += frmCauHinhKetNoi_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpThongSo.ResumeLayout(false);
        grpThongSo.PerformLayout();
        grpRaw.ResumeLayout(false);
        grpRaw.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private GroupBox grpThongSo = null!;
    private Label lblServer = null!;
    private TextBox txtServer = null!;
    private Label lblDatabase = null!;
    private TextBox txtDatabase = null!;
    private RadioButton rdoWindowsAuth = null!;
    private RadioButton rdoSqlAuth = null!;
    private Label lblSqlUser = null!;
    private TextBox txtSqlUser = null!;
    private Label lblSqlPass = null!;
    private TextBox txtSqlPass = null!;
    private Button btnTaoChuoi = null!;
    private GroupBox grpRaw = null!;
    private TextBox txtConnectionString = null!;
    private Label lblStatus = null!;
    private Button btnTest = null!;
    private Button btnDefault = null!;
    private Button btnSave = null!;
    private Button btnClose = null!;
}
