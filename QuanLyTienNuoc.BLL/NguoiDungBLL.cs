using System.Text.RegularExpressions;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ xác thực, đổi mật khẩu và quản trị người dùng (VaiTro: Admin, GhiChiSo, KeToan, ThuNgan)
/// </summary>
public class NguoiDungBLL
{
    private readonly NguoiDungDAL _nguoiDungDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    private static readonly HashSet<string> AllowedRoles = new(StringComparer.Ordinal)
    {
        AppConstants.VaiTro.Admin,
        AppConstants.VaiTro.GhiChiSo,
        AppConstants.VaiTro.KeToan,
        AppConstants.VaiTro.ThuNgan
    };

    public NguoiDungDTO DangNhap(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
            throw new ArgumentException("Vui lòng nhập tên đăng nhập.");
        if (string.IsNullOrEmpty(matKhau))
            throw new ArgumentException("Vui lòng nhập mật khẩu.");

        NguoiDungDTO? user = _nguoiDungDal.LayTheoTenDangNhap(tenDangNhap.Trim());
        if (user == null || !SecurityHelper.VerifyPassword(matKhau, user.MatKhauHash))
            throw new UnauthorizedAccessException("Tên đăng nhập hoặc mật khẩu không chính xác.");

        if (!user.TrangThai)
            throw new UnauthorizedAccessException("Tài khoản này đã bị khóa. Vui lòng liên hệ Quản trị viên.");

        UserSession.SetUser(user);

        try
        {
            _nhatKyBll.GhiLog(
                "DANG_NHAP",
                "NguoiDung",
                user.MaND.ToString(),
                $"Người dùng '{user.TenDangNhap}' ({user.VaiTro}) đăng nhập hệ thống.",
                user.MaND);
        }
        catch
        {
            // Không chặn luồng đăng nhập nếu ghi log phát sinh lỗi phụ
        }

        return user;
    }

    public void DoiMatKhau(int maND, string matKhauHienTai, string matKhauMoi, string xacNhanMatKhauMoi)
    {
        if (string.IsNullOrEmpty(matKhauHienTai))
            throw new ArgumentException("Vui lòng nhập mật khẩu hiện tại.");
        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            throw new ArgumentException("Mật khẩu mới phải có ít nhất 6 ký tự.");
        if (matKhauMoi != xacNhanMatKhauMoi)
            throw new ArgumentException("Mật khẩu xác nhận không khớp với mật khẩu mới.");
        if (matKhauMoi == matKhauHienTai)
            throw new ArgumentException("Mật khẩu mới phải khác mật khẩu hiện tại.");

        NguoiDungDTO user = _nguoiDungDal.LayTheoMa(maND)
            ?? throw new InvalidOperationException("Không tìm thấy thông tin người dùng.");

        if (!SecurityHelper.VerifyPassword(matKhauHienTai, user.MatKhauHash))
            throw new ArgumentException("Mật khẩu hiện tại không chính xác.");

        string hashMoi = SecurityHelper.HashPasswordSHA256(matKhauMoi);
        if (!_nguoiDungDal.DoiMatKhau(maND, hashMoi))
            throw new InvalidOperationException("Không thể cập nhật mật khẩu. Vui lòng thử lại.");

        if (UserSession.CurrentUser?.MaND == maND)
        {
            user.MatKhauHash = hashMoi;
            UserSession.SetUser(user);
        }

        _nhatKyBll.GhiLog(
            "DOI_MAT_KHAU",
            "NguoiDung",
            maND.ToString(),
            $"Người dùng '{user.TenDangNhap}' tự đổi mật khẩu cá nhân.",
            maND);
    }

    public List<NguoiDungDTO> LayDanhSach(string? tuKhoa = null, string? vaiTro = null, bool? trangThai = null)
    {
        return _nguoiDungDal.LayDanhSach(tuKhoa, vaiTro, trangThai);
    }

    public int ThemNguoiDung(NguoiDungDTO nd, string matKhauKhoiTao)
    {
        ValidateThongTinNguoiDung(nd, isNew: true);

        if (string.IsNullOrWhiteSpace(matKhauKhoiTao) || matKhauKhoiTao.Length < 6)
            throw new ArgumentException("Mật khẩu khởi tạo phải có ít nhất 6 ký tự.");

        if (_nguoiDungDal.KiemTraTonTaiTenDangNhap(nd.TenDangNhap))
            throw new InvalidOperationException($"Tên đăng nhập '{nd.TenDangNhap.Trim()}' đã tồn tại trên hệ thống.");

        nd.TenDangNhap = nd.TenDangNhap.Trim();
        nd.MatKhauHash = SecurityHelper.HashPasswordSHA256(matKhauKhoiTao);

        int maMoi = _nguoiDungDal.ThemMoi(nd);
        _nhatKyBll.GhiLog(
            "THEM_NGUOIDUNG",
            "NguoiDung",
            maMoi.ToString(),
            $"Thêm tài khoản '{nd.TenDangNhap}' - Họ tên: {nd.HoTen} - Vai trò: {nd.VaiTro}");

        return maMoi;
    }

    public void CapNhatNguoiDung(NguoiDungDTO nd)
    {
        if (nd.MaND <= 0)
            throw new ArgumentException("Mã người dùng không hợp lệ.");

        ValidateThongTinNguoiDung(nd, isNew: false);

        NguoiDungDTO hienTai = _nguoiDungDal.LayTheoMa(nd.MaND)
            ?? throw new InvalidOperationException("Không tìm thấy người dùng cần cập nhật.");

        if (UserSession.MaND == nd.MaND)
        {
            if (!nd.TrangThai)
                throw new InvalidOperationException("Không thể tự khóa tài khoản đang đăng nhập của chính bạn.");
            if (nd.VaiTro != AppConstants.VaiTro.Admin && hienTai.VaiTro == AppConstants.VaiTro.Admin)
                throw new InvalidOperationException("Không thể tự hạ vai trò Quản trị viên của tài khoản đang đăng nhập.");
        }

        if (!_nguoiDungDal.CapNhat(nd))
            throw new InvalidOperationException("Cập nhật thông tin người dùng thất bại.");

        if (UserSession.CurrentUser?.MaND == nd.MaND)
        {
            var refreshed = _nguoiDungDal.LayTheoMa(nd.MaND);
            if (refreshed != null) UserSession.SetUser(refreshed);
        }

        _nhatKyBll.GhiLog(
            "SUA_NGUOIDUNG",
            "NguoiDung",
            nd.MaND.ToString(),
            $"Cập nhật tài khoản '{hienTai.TenDangNhap}': Vai trò={nd.VaiTro}, Trạng thái={(nd.TrangThai ? "Hoạt động" : "Khóa")}");
    }

    public void DatLaiMatKhau(int maND, string matKhauMoi = "123456")
    {
        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            throw new ArgumentException("Mật khẩu đặt lại phải có ít nhất 6 ký tự.");

        NguoiDungDTO user = _nguoiDungDal.LayTheoMa(maND)
            ?? throw new InvalidOperationException("Không tìm thấy người dùng cần đặt lại mật khẩu.");

        string hashMoi = SecurityHelper.HashPasswordSHA256(matKhauMoi);
        if (!_nguoiDungDal.DoiMatKhau(maND, hashMoi))
            throw new InvalidOperationException("Đặt lại mật khẩu thất bại.");

        _nhatKyBll.GhiLog(
            "RESET_MAT_KHAU",
            "NguoiDung",
            maND.ToString(),
            $"Quản trị viên đặt lại mật khẩu cho tài khoản '{user.TenDangNhap}'.");
    }

    public void DoiTrangThaiKhoa(int maND, bool trangThaiMoi)
    {
        NguoiDungDTO user = _nguoiDungDal.LayTheoMa(maND)
            ?? throw new InvalidOperationException("Không tìm thấy tài khoản người dùng.");

        if (UserSession.MaND == maND && !trangThaiMoi)
            throw new InvalidOperationException("Không thể tự khóa tài khoản đang đăng nhập của chính bạn.");

        if (!_nguoiDungDal.CapNhatTrangThai(maND, trangThaiMoi))
            throw new InvalidOperationException("Thay đổi trạng thái tài khoản thất bại.");

        _nhatKyBll.GhiLog(
            trangThaiMoi ? "MOKHOA_NGUOIDUNG" : "KHOA_NGUOIDUNG",
            "NguoiDung",
            maND.ToString(),
            $"{(trangThaiMoi ? "Mở khóa" : "Khóa")} tài khoản '{user.TenDangNhap}' ({user.HoTen}).");
    }

    private static void ValidateThongTinNguoiDung(NguoiDungDTO nd, bool isNew)
    {
        if (isNew)
        {
            if (string.IsNullOrWhiteSpace(nd.TenDangNhap))
                throw new ArgumentException("Tên đăng nhập không được để trống.");
            if (!Regex.IsMatch(nd.TenDangNhap.Trim(), @"^[a-zA-Z0-9_.-]{3,50}$"))
                throw new ArgumentException("Tên đăng nhập dài 3–50 ký tự, chỉ gồm chữ không dấu, số và dấu . _ -");
        }

        if (string.IsNullOrWhiteSpace(nd.HoTen))
            throw new ArgumentException("Họ tên người dùng không được để trống.");

        if (!AllowedRoles.Contains(nd.VaiTro))
            throw new ArgumentException("Vai trò người dùng không hợp lệ.");

        if (!string.IsNullOrWhiteSpace(nd.SoDienThoai) &&
            !Regex.IsMatch(nd.SoDienThoai.Trim(), @"^[0-9+\-\s]{8,15}$"))
        {
            throw new ArgumentException("Số điện thoại không đúng định dạng (8–15 chữ số).");
        }

        if (!string.IsNullOrWhiteSpace(nd.Email) &&
            !Regex.IsMatch(nd.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            throw new ArgumentException("Địa chỉ Email không đúng định dạng.");
        }
    }
}
