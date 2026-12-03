using System.Text.RegularExpressions;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ quản lý Hồ sơ Khách hàng dùng nước
/// </summary>
public class KhachHangBLL
{
    private readonly KhachHangDAL _khachHangDal = new();
    private readonly TuyenDocDAL _tuyenDocDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    private static readonly HashSet<string> AllowedGroups = new(StringComparer.Ordinal)
    {
        AppConstants.NhomDoiTuong.SinhHoat,
        AppConstants.NhomDoiTuong.HanhChinh,
        AppConstants.NhomDoiTuong.SanXuat,
        AppConstants.NhomDoiTuong.KinhDoanh
    };

    public List<KhachHangDTO> LayDanhSach(
        string? tuKhoa = null,
        string? maTuyen = null,
        string? nhomDoiTuong = null,
        bool? trangThai = null)
    {
        return _khachHangDal.LayDanhSach(tuKhoa, maTuyen, nhomDoiTuong, trangThai);
    }

    public KhachHangDTO? LayTheoMa(string maKH) => _khachHangDal.LayTheoMa(maKH);

    public string GoiYMaKhachHangMoi() => _khachHangDal.GoiYMaKhachHangMoi();

    /// <summary>
    /// UC-06: Trả về số lượng hóa đơn ChuaThu và tổng nợ của khách hàng
    /// </summary>
    public (int SoHoaDonChuaThu, decimal TongTienNo) KiemTraCongNoChuaThu(string maKH)
    {
        if (string.IsNullOrWhiteSpace(maKH))
            return (0, 0m);
        return _khachHangDal.KiemTraCongNoChuaThu(maKH);
    }

    public void ThemKhachHang(KhachHangDTO kh)
    {
        ChuanHoaVaValidate(kh);

        if (_khachHangDal.KiemTraTonTaiMaKH(kh.MaKH))
            throw new InvalidOperationException($"Mã khách hàng '{kh.MaKH}' đã tồn tại trên hệ thống.");

        if (!_khachHangDal.ThemMoi(kh))
            throw new InvalidOperationException("Thêm mới khách hàng thất bại.");

        _nhatKyBll.GhiLog(
            "THEM_KHACHHANG",
            "KhachHang",
            kh.MaKH,
            $"Thêm khách hàng '{kh.MaKH} - {kh.HoTen}', Nhóm={kh.NhomDoiTuong}, Số hộ={kh.SoHoDungChung}, Tuyến={kh.MaTuyen}");
    }

    public void CapNhatKhachHang(KhachHangDTO kh)
    {
        ChuanHoaVaValidate(kh);

        if (_khachHangDal.LayTheoMa(kh.MaKH) == null)
            throw new InvalidOperationException($"Không tìm thấy khách hàng có mã '{kh.MaKH}'.");

        if (!_khachHangDal.CapNhat(kh))
            throw new InvalidOperationException("Cập nhật khách hàng thất bại.");

        _nhatKyBll.GhiLog(
            "SUA_KHACHHANG",
            "KhachHang",
            kh.MaKH,
            $"Cập nhật khách hàng '{kh.MaKH} - {kh.HoTen}', Nhóm={kh.NhomDoiTuong}, Số hộ={kh.SoHoDungChung}, Tuyến={kh.MaTuyen}");
    }

    public void DoiTrangThaiKhoa(string maKH, bool trangThaiMoi)
    {
        if (string.IsNullOrWhiteSpace(maKH))
            throw new ArgumentException("Mã khách hàng không hợp lệ.");

        KhachHangDTO kh = _khachHangDal.LayTheoMa(maKH)
            ?? throw new InvalidOperationException("Không tìm thấy khách hàng.");

        if (!_khachHangDal.CapNhatTrangThai(maKH, trangThaiMoi))
            throw new InvalidOperationException("Không thể thay đổi trạng thái khách hàng.");

        _nhatKyBll.GhiLog(
            trangThaiMoi ? "MOKHOA_KHACHHANG" : "KHOA_KHACHHANG",
            "KhachHang",
            kh.MaKH,
            $"{(trangThaiMoi ? "Mở cấp nước lại" : "Khóa ngừng cấp nước")} khách hàng '{kh.MaKH} - {kh.HoTen}'.");
    }

    private void ChuanHoaVaValidate(KhachHangDTO kh)
    {
        if (string.IsNullOrWhiteSpace(kh.MaKH))
            throw new ArgumentException("Mã khách hàng không được để trống.");

        kh.MaKH = kh.MaKH.Trim().ToUpperInvariant();
        if (!Regex.IsMatch(kh.MaKH, @"^[A-Z0-9_-]{3,20}$"))
            throw new ArgumentException("Mã khách hàng dài 3–20 ký tự, chỉ gồm chữ không dấu, số, gạch ngang hoặc gạch dưới.");

        if (string.IsNullOrWhiteSpace(kh.HoTen))
            throw new ArgumentException("Họ tên / Tên đơn vị khách hàng không được để trống.");

        if (string.IsNullOrWhiteSpace(kh.DiaChi))
            throw new ArgumentException("Địa chỉ lắp đặt nước không được để trống.");

        if (!AllowedGroups.Contains(kh.NhomDoiTuong))
            throw new ArgumentException("Nhóm đối tượng sử dụng nước không hợp lệ.");

        // Quy tắc bắt buộc: Chỉ nhóm SinhHoat mới có SoHoDungChung > 1
        if (!string.Equals(kh.NhomDoiTuong, AppConstants.NhomDoiTuong.SinhHoat, StringComparison.OrdinalIgnoreCase))
        {
            kh.SoHoDungChung = 1;
        }
        else if (kh.SoHoDungChung < 1)
        {
            throw new ArgumentException("Số hộ dùng chung phải lớn hơn hoặc bằng 1.");
        }

        if (string.IsNullOrWhiteSpace(kh.MaTuyen))
            throw new ArgumentException("Vui lòng chọn Tuyến đọc quản lý khách hàng.");

        if (_tuyenDocDal.LayTheoMa(kh.MaTuyen) == null)
            throw new InvalidOperationException($"Tuyến đọc '{kh.MaTuyen}' không tồn tại.");

        if (!string.IsNullOrWhiteSpace(kh.SoDienThoai) &&
            !Regex.IsMatch(kh.SoDienThoai.Trim(), @"^[0-9+\-\s]{8,15}$"))
        {
            throw new ArgumentException("Số điện thoại không đúng định dạng (8–15 chữ số).");
        }
    }
}
