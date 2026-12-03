using System.Text.RegularExpressions;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ quản lý Tuyến đọc và phân công nhân viên GhiChiSo
/// </summary>
public class TuyenDocBLL
{
    private readonly TuyenDocDAL _tuyenDocDal = new();
    private readonly NguoiDungDAL _nguoiDungDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    public List<TuyenDocDTO> LayDanhSach(string? tuKhoa = null, int? maNVPhuTrach = null, bool? trangThai = null)
    {
        return _tuyenDocDal.LayDanhSach(tuKhoa, maNVPhuTrach, trangThai);
    }

    public List<TuyenDocDTO> LayDanhSachTuyenDangHoatDong()
    {
        return _tuyenDocDal.LayDanhSach(null, null, true);
    }

    /// <summary>
    /// Lọc danh sách nhân viên có vai trò GhiChiSo để gán phụ trách tuyến
    /// </summary>
    public List<NguoiDungDTO> LayDanhSachNhanVienGhiChiSo(bool chiLayDangHoatDong = true)
    {
        return _nguoiDungDal.LayDanhSach(
            tuKhoa: null,
            vaiTro: AppConstants.VaiTro.GhiChiSo,
            trangThai: chiLayDangHoatDong ? true : null);
    }

    public void ThemTuyenDoc(TuyenDocDTO td)
    {
        ValidateTuyenDoc(td);
        td.MaTuyen = td.MaTuyen.Trim().ToUpperInvariant();

        if (_tuyenDocDal.KiemTraTonTaiMaTuyen(td.MaTuyen))
            throw new InvalidOperationException($"Mã tuyến '{td.MaTuyen}' đã tồn tại trong hệ thống.");

        if (!_tuyenDocDal.ThemMoi(td))
            throw new InvalidOperationException("Không thể thêm mới tuyến đọc.");

        _nhatKyBll.GhiLog(
            "THEM_TUYEN",
            "TuyenDoc",
            td.MaTuyen,
            $"Thêm tuyến đọc '{td.MaTuyen} - {td.TenTuyen}', NV phụ trách: {td.MaNVPhuTrach?.ToString() ?? "Chưa gán"}");
    }

    public void CapNhatTuyenDoc(TuyenDocDTO td)
    {
        ValidateTuyenDoc(td);
        td.MaTuyen = td.MaTuyen.Trim().ToUpperInvariant();

        if (_tuyenDocDal.LayTheoMa(td.MaTuyen) == null)
            throw new InvalidOperationException($"Không tìm thấy tuyến đọc có mã '{td.MaTuyen}'.");

        if (!td.TrangThai)
        {
            KiemTraKhachHangDangHoatDongTruocKhiNgung(td.MaTuyen);
        }

        if (!_tuyenDocDal.CapNhat(td))
            throw new InvalidOperationException("Cập nhật tuyến đọc thất bại.");

        _nhatKyBll.GhiLog(
            "SUA_TUYEN",
            "TuyenDoc",
            td.MaTuyen,
            $"Cập nhật tuyến '{td.MaTuyen} - {td.TenTuyen}', NV phụ trách: {td.MaNVPhuTrach?.ToString() ?? "Chưa gán"}, Trạng thái={(td.TrangThai ? "Hoạt động" : "Ngừng")}");
    }

    public void DoiTrangThaiTuyenDoc(string maTuyen, bool trangThaiMoi)
    {
        if (string.IsNullOrWhiteSpace(maTuyen))
            throw new ArgumentException("Mã tuyến không hợp lệ.");

        TuyenDocDTO hienTai = _tuyenDocDal.LayTheoMa(maTuyen)
            ?? throw new InvalidOperationException("Không tìm thấy tuyến đọc.");

        if (!trangThaiMoi)
        {
            KiemTraKhachHangDangHoatDongTruocKhiNgung(maTuyen);
        }

        if (!_tuyenDocDal.CapNhatTrangThai(maTuyen, trangThaiMoi))
            throw new InvalidOperationException("Không thể đổi trạng thái tuyến đọc.");

        _nhatKyBll.GhiLog(
            trangThaiMoi ? "KICHHOAT_TUYEN" : "NGUNG_TUYEN",
            "TuyenDoc",
            maTuyen.Trim(),
            $"{(trangThaiMoi ? "Kích hoạt lại" : "Ngừng hoạt động")} tuyến đọc '{hienTai.TenTuyen}'.");
    }

    private void ValidateTuyenDoc(TuyenDocDTO td)
    {
        if (string.IsNullOrWhiteSpace(td.MaTuyen))
            throw new ArgumentException("Mã tuyến đọc không được để trống.");

        if (!Regex.IsMatch(td.MaTuyen.Trim(), @"^[a-zA-Z0-9_-]{2,20}$"))
            throw new ArgumentException("Mã tuyến dài 2–20 ký tự, chỉ gồm chữ cái không dấu, số, dấu gạch ngang hoặc gạch dưới.");

        if (string.IsNullOrWhiteSpace(td.TenTuyen))
            throw new ArgumentException("Tên tuyến đọc không được để trống.");

        if (td.MaNVPhuTrach.HasValue && td.MaNVPhuTrach.Value > 0)
        {
            NguoiDungDTO? nv = _nguoiDungDal.LayTheoMa(td.MaNVPhuTrach.Value)
                ?? throw new InvalidOperationException("Nhân viên được chọn không tồn tại.");

            if (!string.Equals(nv.VaiTro, AppConstants.VaiTro.GhiChiSo, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Chỉ được phân công người dùng có vai trò 'GhiChiSo' phụ trách tuyến đọc.");
        }
        else
        {
            td.MaNVPhuTrach = null;
        }
    }

    private void KiemTraKhachHangDangHoatDongTruocKhiNgung(string maTuyen)
    {
        int soKHDangDung = _tuyenDocDal.DemKhachHangDangHoatDongThuocTuyen(maTuyen);
        if (soKHDangDung > 0)
        {
            throw new InvalidOperationException(
                $"Không thể ngừng hoạt động tuyến '{maTuyen.Trim()}' vì hiện vẫn còn {soKHDangDung} khách hàng đang cấp nước hoạt động (TrangThai = 1) thuộc tuyến này.\r\n" +
                "Vui lòng điều chuyển khách hàng sang tuyến khác hoặc khóa khách hàng trước khi ngừng tuyến!");
        }
    }
}
