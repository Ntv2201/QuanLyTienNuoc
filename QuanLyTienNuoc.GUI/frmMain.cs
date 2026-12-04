using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form chính của hệ thống: Sidebar trái phân quyền 4 vai trò + Panel phải nhúng Form con
/// </summary>
public partial class frmMain : Form
{
    public bool IsLoggingOut { get; private set; }

    private Form? _activeChildForm;
    private Button? _activeMenuButton;
    private Button? _btnMenuThayDongHo;
    private Button? _btnMenuThuTien;
    private readonly List<Button> _sidebarButtons = new();
    private readonly Dictionary<string, Button> _routeButtonMap = new(StringComparer.OrdinalIgnoreCase);

    public frmMain()
    {
        InitializeComponent();
        UiHelper.StyleButton(btnDoiMatKhau, Color.FromArgb(30, 41, 59));
        UiHelper.StyleButton(btnDangXuat, Color.FromArgb(153, 27, 27));
    }

    private void frmMain_Load(object? sender, EventArgs e)
    {
        var user = UserSession.CurrentUser;
        if (user == null)
        {
            IsLoggingOut = true;
            Close();
            return;
        }

        lblCurrentUser.Text = $"{user.HoTen} ({user.TenDangNhap})";
        lblCurrentRole.Text = $"Vai trò: {user.TenVaiTro}";
        CapNhatDongHo();

        KhoiTaoMenuPhanQuyen(user.VaiTro);
    }

    /// <summary>
    /// Dựng menu Sidebar động hoàn chỉnh cho 4 vai trò: Admin, GhiChiSo, KeToan, ThuNgan
    /// </summary>
    private void KhoiTaoMenuPhanQuyen(string vaiTro)
    {
        flpMenu.SuspendLayout();
        flpMenu.Controls.Clear();
        _sidebarButtons.Clear();
        _routeButtonMap.Clear();

        Button btnHome = ThemNutMenu("Home", "🏠  Bảng điều hành (Home)", (btn) => HienThiTrangChu(btn));

        switch (vaiTro)
        {
            case AppConstants.VaiTro.Admin:
                ThemNhanNhom("QUẢN TRỊ HỆ THỐNG");
                ThemNutMenu("NguoiDung", "👥  Quản lý Người dùng", (btn) =>
                    MoFormCon(new frmNguoiDung(), btn, "QUẢN LÝ NGƯỜI DÙNG & PHÂN QUYỀN"));
                ThemNutMenu("TuyenDoc", "🗺️  Quản lý Tuyến đọc", (btn) =>
                    MoFormCon(new frmTuyenDoc(), btn, "QUẢN LÝ TUYẾN ĐỌC & PHÂN CÔNG NHÂN VIÊN"));
                ThemNutMenu("BangGia", "💧  Quản lý Bảng giá nước", (btn) =>
                    MoFormCon(new frmBangGia(), btn, "QUẢN LÝ BẢNG GIÁ NƯỚC & BẬC THANG"));

                ThemNhanNhom("BÁO CÁO & KIỂM TOÁN");
                ThemNutMenu("BaoCao", "📊  Báo cáo & Thống kê", (btn) =>
                    MoFormCon(new frmBaoCaoThongKe(), btn, "BÁO CÁO THỐNG KÊ DOANH THU & CÔNG NỢ"));
                ThemNutMenu("CongNoQuaHan", "⏰  Danh sách Nợ quá hạn", (btn) =>
                    MoFormCon(new frmCongNoQuaHan(), btn, "DANH SÁCH NỢ QUÁ HẠN & NHẮC NỢ"));
                ThemNutMenu("NhatKy", "🛡️  Nhật ký hệ thống", (btn) =>
                    MoFormCon(new frmNhatKyHeThong(), btn, "NHẬT KÝ HỆ THỐNG (AUDIT LOG)"));
                ThemNutMenu("KiemThu", "🧪  Kiểm thử Bậc thang", (btn) =>
                    MoFormCon(new frmKiemThuTinhTien(), btn, "KIỂM THỬ THUẬT TOÁN TINHTIENNUOCBLL"));
                break;

            case AppConstants.VaiTro.GhiChiSo:
                ThemNhanNhom("NGHIỆP VỤ GHI CHỈ SỐ");
                ThemNutMenu("InSoGhi", "📋  Tuyến đọc & In sổ ghi", (btn) =>
                    MoFormCon(new frmGhiChiSo(moSanInSo: true), btn, "DANH SÁCH TUYẾN PHÂN CÔNG & IN SỔ GHI GIẤY"));
                ThemNutMenu("NhapChiSo", "⌨️  Nhập chỉ số nước", (btn) =>
                    MoFormCon(new frmGhiChiSo(moSanInSo: false), btn, "NHẬP NHANH CHỈ SỐ NƯỚC HÀNG THÁNG"));
                break;

            case AppConstants.VaiTro.KeToan:
                ThemNhanNhom("DANH MỤC KHÁCH HÀNG & ĐỒNG HỒ");
                ThemNutMenu("KhachHang", "🏘️  Quản lý Khách hàng", (btn) =>
                    MoFormCon(new frmKhachHang(), btn, "QUẢN LÝ KHÁCH HÀNG DÙNG NƯỚC"));
                ThemNutMenu("DongHo", "⏱️  Quản lý Đồng hồ nước", (btn) =>
                    MoFormCon(new frmDongHoNuoc(), btn, "QUẢN LÝ ĐỒNG HỒ NƯỚC THEO KHÁCH HÀNG"));
                _btnMenuThayDongHo = ThemNutMenu("ThayDongHo", "🔄  Thay đồng hồ giữa kỳ", (btn) =>
                    MoFormCon(new frmThayDongHo(), btn, "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ"));

                ThemNhanNhom("KỲ GHI SỐ & HÓA ĐƠN");
                ThemNutMenu("KyGhi", "📅  Kỳ ghi chỉ số", (btn) =>
                    MoFormCon(new frmKyGhiChiSo(), btn, "MỞ / CHỐT KỲ GHI CHỈ SỐ HÀNG THÁNG"));
                ThemNutMenu("DuyetChiSo", "⚠️  Duyệt chỉ số bất thường", (btn) =>
                    MoFormCon(new frmDuyetChiSo(), btn, "KIỂM DUYỆT CHỈ SỐ NƯỚC & CẢNH BÁO BẤT THƯỜNG"));
                ThemNutMenu("HoaDon", "🧾  Phát hành & Hủy hóa đơn", (btn) =>
                    MoFormCon(new frmTinhTienHoaDon(), btn, "TÍNH TIỀN - PHÁT HÀNH & QUẢN LÝ HÓA ĐƠN"));
                ThemNutMenu("BaoCao", "📊  Thống kê Doanh thu", (btn) =>
                    MoFormCon(new frmBaoCaoThongKe(), btn, "THỐNG KÊ DOANH THU & CÔNG NỢ THEO KỲ"));
                break;

            case AppConstants.VaiTro.ThuNgan:
                ThemNhanNhom("NGHIỆP VỤ QUẦY THU NGÂN");
                _btnMenuThuTien = ThemNutMenu("ThuTien", "💰  Tra cứu nợ & Thu tiền", (btn) =>
                    MoFormCon(new frmThuTien(), btn, "TRA CỨU CÔNG NỢ & GẠCH NỢ HÓA ĐƠN"));
                ThemNutMenu("CongNoQuaHan", "⏰  Nợ quá hạn & Nhắc nợ", (btn) =>
                    MoFormCon(new frmCongNoQuaHan(), btn, "DANH SÁCH KHÁCH HÀNG NỢ QUÁ HẠN"));
                break;
        }

        flpMenu.ResumeLayout();
        HienThiTrangChu(btnHome);
    }

    private void ThemNhanNhom(string tieuDeNhom)
    {
        var lbl = new Label
        {
            Text = tieuDeNhom,
            AutoSize = false,
            Width = 240,
            Height = 28,
            Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(148, 163, 184),
            TextAlign = ContentAlignment.BottomLeft,
            Margin = new Padding(4, 10, 0, 4)
        };
        flpMenu.Controls.Add(lbl);
    }

    private Button ThemNutMenu(string routeKey, string text, Action<Button> onClick)
    {
        var btn = new Button
        {
            Text = text,
            Width = 242,
            Height = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiHelper.SidebarBg,
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Margin = new Padding(0, 2, 0, 2),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = UiHelper.SidebarHover;
        btn.Click += (_, _) => onClick(btn);

        _sidebarButtons.Add(btn);
        _routeButtonMap[routeKey] = btn;
        flpMenu.Controls.Add(btn);
        return btn;
    }

    private void DanhDauNutDangChon(Button? selectedBtn)
    {
        _activeMenuButton = selectedBtn;
        foreach (var btn in _sidebarButtons)
        {
            bool active = ReferenceEquals(btn, selectedBtn);
            btn.BackColor = active ? UiHelper.SidebarActive : UiHelper.SidebarBg;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, active ? FontStyle.Bold : FontStyle.Regular);
        }

        btnDoiMatKhau.BackColor = ReferenceEquals(selectedBtn, btnDoiMatKhau)
            ? UiHelper.SidebarActive
            : Color.FromArgb(30, 41, 59);
    }

    /// <summary>
    /// Nhúng Form con vào Panel phải chuẩn kiến trúc TopLevel = false; Dock = DockStyle.Fill
    /// </summary>
    public void MoFormCon(Form childForm, Button? menuButton, string tieuDeTrang)
    {
        if (_activeChildForm != null)
        {
            _activeChildForm.Close();
            _activeChildForm.Dispose();
            _activeChildForm = null;
        }

        pnlContent.Controls.Clear();
        DanhDauNutDangChon(menuButton);
        lblPageTitle.Text = tieuDeTrang;

        _activeChildForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        pnlContent.Controls.Add(childForm);
        pnlContent.Tag = childForm;
        childForm.Show();
    }

    public void DieuHuongTuDashboard(string routeKey)
    {
        if (_routeButtonMap.TryGetValue(routeKey, out Button? btn))
        {
            btn.PerformClick();
        }
    }

    public void MoFormThayDongHo(string? maKH = null)
    {
        MoFormCon(new frmThayDongHo(maKH), _btnMenuThayDongHo, "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ");
    }

    /// <summary>
    /// UC-14: Điều hướng nhanh từ frmCongNoQuaHan sang frmThuTien nạp sẵn mã hóa đơn cần thu
    /// </summary>
    public void MoFormThuTien(string? maHoaDon = null)
    {
        MoFormCon(new frmThuTien(maHoaDon), _btnMenuThuTien, "TRA CỨU CÔNG NỢ & GẠCH NỢ HÓA ĐƠN");
    }

    private void HienThiTrangChu(Button btnHome)
    {
        MoFormCon(new frmDashboard(), btnHome, "BẢNG ĐIỀU HÀNH TRỰC TUYẾN");
    }

    private void btnDoiMatKhau_Click(object? sender, EventArgs e)
    {
        MoFormCon(new frmDoiMatKhau(), btnDoiMatKhau, "ĐỔI MẬT KHẨU CÁ NHÂN");
    }

    private void btnDangXuat_Click(object? sender, EventArgs e)
    {
        if (!UiHelper.Confirm("Bạn có muốn đăng xuất khỏi phiên làm việc hiện tại?"))
            return;

        UserSession.Clear();
        IsLoggingOut = true;
        Close();
    }

    private void tmrClock_Tick(object? sender, EventArgs e) => CapNhatDongHo();

    private void CapNhatDongHo()
    {
        lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
    }

    private void frmMain_FormClosed(object? sender, FormClosedEventArgs e)
    {
        if (_activeChildForm != null)
        {
            _activeChildForm.Dispose();
            _activeChildForm = null;
        }
    }
}
