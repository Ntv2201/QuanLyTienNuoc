namespace QuanLyTienNuoc.GUI;

partial class frmNguoiDung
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
        pnlFilter = new Panel();
        lblTim = new Label();
        txtTimKiem = new TextBox();
        lblLocVaiTro = new Label();
        cboLocVaiTro = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlRight = new Panel();
        lblFormTitle = new Label();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        txtMatKhauKhoiTao = new TextBox();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblSDT = new Label();
        txtSoDienThoai = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblVaiTro = new Label();
        cboVaiTro = new ComboBox();
        chkTrangThai = new CheckBox();
        btnNhapMoi = new Button();
        btnThem = new Button();
        btnCapNhat = new Button();
        btnKhoaMo = new Button();
        btnResetMK = new Button();
        pnlGridWrap = new Panel();
        dgvNguoiDung = new DataGridView();
        lblTongSo = new Label();
        pnlFilter.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlGridWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnTaiLai);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(cboLocTrangThai);
        pnlFilter.Controls.Add(lblLocTrangThai);
        pnlFilter.Controls.Add(cboLocVaiTro);
        pnlFilter.Controls.Add(lblLocVaiTro);
        pnlFilter.Controls.Add(txtTimKiem);
        pnlFilter.Controls.Add(lblTim);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 62;
        pnlFilter.Padding = new Padding(12);

        // lblTim
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI", 9.5F);
        lblTim.Location = new Point(14, 21);
        lblTim.Text = "Từ khóa:";

        // txtTimKiem
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(76, 17);
        txtTimKiem.PlaceholderText = "Tài khoản, họ tên, SĐT...";
        txtTimKiem.Size = new Size(190, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // lblLocVaiTro
        lblLocVaiTro.AutoSize = true;
        lblLocVaiTro.Font = new Font("Segoe UI", 9.5F);
        lblLocVaiTro.Location = new Point(280, 21);
        lblLocVaiTro.Text = "Vai trò:";

        // cboLocVaiTro
        cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocVaiTro.Font = new Font("Segoe UI", 9.5F);
        cboLocVaiTro.Location = new Point(332, 17);
        cboLocVaiTro.Size = new Size(155, 25);
        cboLocVaiTro.SelectedIndexChanged += Filter_Changed;

        // lblLocTrangThai
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        lblLocTrangThai.Location = new Point(500, 21);
        lblLocTrangThai.Text = "Trạng thái:";

        // cboLocTrangThai
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(572, 17);
        cboLocTrangThai.Size = new Size(140, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        // btnTimKiem
        btnTimKiem.Location = new Point(726, 15);
        btnTimKiem.Size = new Size(96, 30);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.Location = new Point(830, 15);
        btnTaiLai.Size = new Size(96, 30);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // pnlRight
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnResetMK);
        pnlRight.Controls.Add(btnKhoaMo);
        pnlRight.Controls.Add(btnCapNhat);
        pnlRight.Controls.Add(btnThem);
        pnlRight.Controls.Add(btnNhapMoi);
        pnlRight.Controls.Add(chkTrangThai);
        pnlRight.Controls.Add(cboVaiTro);
        pnlRight.Controls.Add(lblVaiTro);
        pnlRight.Controls.Add(txtEmail);
        pnlRight.Controls.Add(lblEmail);
        pnlRight.Controls.Add(txtSoDienThoai);
        pnlRight.Controls.Add(lblSDT);
        pnlRight.Controls.Add(txtHoTen);
        pnlRight.Controls.Add(lblHoTen);
        pnlRight.Controls.Add(txtMatKhauKhoiTao);
        pnlRight.Controls.Add(lblMatKhau);
        pnlRight.Controls.Add(txtTenDangNhap);
        pnlRight.Controls.Add(lblTenDangNhap);
        pnlRight.Controls.Add(lblFormTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Padding = new Padding(16);
        pnlRight.Width = 340;

        // lblFormTitle
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFormTitle.Location = new Point(18, 14);
        lblFormTitle.Text = "THÔNG TIN TÀI KHOẢN";

        // lblTenDangNhap
        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblTenDangNhap.Location = new Point(18, 48);
        lblTenDangNhap.Text = "Tên đăng nhập (*)";

        // txtTenDangNhap
        txtTenDangNhap.Font = new Font("Segoe UI", 9.5F);
        txtTenDangNhap.Location = new Point(18, 68);
        txtTenDangNhap.Size = new Size(302, 25);

        // lblMatKhau
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblMatKhau.Location = new Point(18, 102);
        lblMatKhau.Text = "Mật khẩu khởi tạo (*)";

        // txtMatKhauKhoiTao
        txtMatKhauKhoiTao.Font = new Font("Segoe UI", 9.5F);
        txtMatKhauKhoiTao.Location = new Point(18, 122);
        txtMatKhauKhoiTao.Size = new Size(302, 25);
        txtMatKhauKhoiTao.Text = "123456";

        // lblHoTen
        lblHoTen.AutoSize = true;
        lblHoTen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblHoTen.Location = new Point(18, 156);
        lblHoTen.Text = "Họ và tên nhân viên (*)";

        // txtHoTen
        txtHoTen.Font = new Font("Segoe UI", 9.5F);
        txtHoTen.Location = new Point(18, 176);
        txtHoTen.Size = new Size(302, 25);

        // lblSDT
        lblSDT.AutoSize = true;
        lblSDT.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSDT.Location = new Point(18, 210);
        lblSDT.Text = "Số điện thoại";

        // txtSoDienThoai
        txtSoDienThoai.Font = new Font("Segoe UI", 9.5F);
        txtSoDienThoai.Location = new Point(18, 230);
        txtSoDienThoai.Size = new Size(302, 25);

        // lblEmail
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblEmail.Location = new Point(18, 264);
        lblEmail.Text = "Email công vụ";

        // txtEmail
        txtEmail.Font = new Font("Segoe UI", 9.5F);
        txtEmail.Location = new Point(18, 284);
        txtEmail.Size = new Size(302, 25);

        // lblVaiTro
        lblVaiTro.AutoSize = true;
        lblVaiTro.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblVaiTro.Location = new Point(18, 318);
        lblVaiTro.Text = "Vai trò phân quyền (*)";

        // cboVaiTro
        cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVaiTro.Font = new Font("Segoe UI", 9.5F);
        cboVaiTro.Location = new Point(18, 338);
        cboVaiTro.Size = new Size(302, 25);

        // chkTrangThai
        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
        chkTrangThai.Location = new Point(18, 374);
        chkTrangThai.Text = "Tài khoản đang hoạt động";

        // btnNhapMoi
        btnNhapMoi.Location = new Point(18, 408);
        btnNhapMoi.Size = new Size(146, 36);
        btnNhapMoi.Text = "Làm mới ô nhập";
        btnNhapMoi.Click += btnNhapMoi_Click;

        // btnThem
        btnThem.Location = new Point(174, 408);
        btnThem.Size = new Size(146, 36);
        btnThem.Text = "+ Thêm mới";
        btnThem.Click += btnThem_Click;

        // btnCapNhat
        btnCapNhat.Location = new Point(18, 452);
        btnCapNhat.Size = new Size(146, 36);
        btnCapNhat.Text = "Lưu cập nhật";
        btnCapNhat.Click += btnCapNhat_Click;

        // btnKhoaMo
        btnKhoaMo.Location = new Point(174, 452);
        btnKhoaMo.Size = new Size(146, 36);
        btnKhoaMo.Text = "Khóa / Mở khóa";
        btnKhoaMo.Click += btnKhoaMo_Click;

        // btnResetMK
        btnResetMK.Location = new Point(18, 496);
        btnResetMK.Size = new Size(302, 36);
        btnResetMK.Text = "Đặt lại mật khẩu mặc định (123456)";
        btnResetMK.Click += btnResetMK_Click;

        // pnlGridWrap
        pnlGridWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlGridWrap.Controls.Add(dgvNguoiDung);
        pnlGridWrap.Controls.Add(lblTongSo);
        pnlGridWrap.Dock = DockStyle.Fill;
        pnlGridWrap.Padding = new Padding(12, 12, 12, 12);

        // dgvNguoiDung
        dgvNguoiDung.Dock = DockStyle.Fill;
        dgvNguoiDung.SelectionChanged += dgvNguoiDung_SelectionChanged;
        dgvNguoiDung.CellFormatting += dgvNguoiDung_CellFormatting;

        // lblTongSo
        lblTongSo.Dock = DockStyle.Bottom;
        lblTongSo.Font = new Font("Segoe UI", 9F);
        lblTongSo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongSo.Height = 26;
        lblTongSo.Text = "Tổng số: 0 tài khoản";
        lblTongSo.TextAlign = ContentAlignment.BottomLeft;

        // frmNguoiDung
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 620);
        Controls.Add(pnlGridWrap);
        Controls.Add(pnlRight);
        Controls.Add(pnlFilter);
        Name = "frmNguoiDung";
        Text = "Quản lý Người dùng & Phân quyền";
        Load += frmNguoiDung_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        pnlGridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter = null!;
    private Label lblTim = null!;
    private TextBox txtTimKiem = null!;
    private Label lblLocVaiTro = null!;
    private ComboBox cboLocVaiTro = null!;
    private Label lblLocTrangThai = null!;
    private ComboBox cboLocTrangThai = null!;
    private Button btnTimKiem = null!;
    private Button btnTaiLai = null!;
    private Panel pnlRight = null!;
    private Label lblFormTitle = null!;
    private Label lblTenDangNhap = null!;
    private TextBox txtTenDangNhap = null!;
    private Label lblMatKhau = null!;
    private TextBox txtMatKhauKhoiTao = null!;
    private Label lblHoTen = null!;
    private TextBox txtHoTen = null!;
    private Label lblSDT = null!;
    private TextBox txtSoDienThoai = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblVaiTro = null!;
    private ComboBox cboVaiTro = null!;
    private CheckBox chkTrangThai = null!;
    private Button btnNhapMoi = null!;
    private Button btnThem = null!;
    private Button btnCapNhat = null!;
    private Button btnKhoaMo = null!;
    private Button btnResetMK = null!;
    private Panel pnlGridWrap = null!;
    private DataGridView dgvNguoiDung = null!;
    private Label lblTongSo = null!;
}
