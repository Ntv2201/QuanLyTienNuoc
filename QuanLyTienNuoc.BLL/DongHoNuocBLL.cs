using System.Text.RegularExpressions;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ quản lý Đồng hồ nước (ràng buộc mỗi KH chỉ có tối đa 1 đồng hồ DangDung, cập nhật trạng thái Hong)
/// </summary>
public class DongHoNuocBLL
{
    private readonly DongHoNuocDAL _dongHoDal = new();
    private readonly KhachHangDAL _khachHangDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    public List<DongHoNuocDTO> LayDanhSach(string? tuKhoa = null, string? maKH = null, string? trangThai = null)
    {
        return _dongHoDal.LayDanhSach(tuKhoa, maKH, trangThai);
    }

    public int GanDongHoMoiChoKhachHang(DongHoNuocDTO dh)
    {
        ValidateThongSoCoBan(dh);
        dh.SoSeri = dh.SoSeri.Trim().ToUpperInvariant();
        dh.MaKH = dh.MaKH.Trim().ToUpperInvariant();

        KhachHangDTO kh = _khachHangDal.LayTheoMa(dh.MaKH)
            ?? throw new InvalidOperationException($"Không tìm thấy khách hàng '{dh.MaKH}'.");

        // Kiểm tra trùng Số Seri toàn hệ thống
        if (_dongHoDal.KiemTraTonTaiSoSeri(dh.SoSeri))
            throw new InvalidOperationException($"Số Seri đồng hồ '{dh.SoSeri}' đã tồn tại trên hệ thống.");

        // Kiểm tra ràng buộc mỗi KH chỉ được có duy nhất 1 đồng hồ DangDung
        DongHoNuocDTO? dangDung = _dongHoDal.LayDongHoDangDungCuaKH(dh.MaKH);
        if (dangDung != null)
        {
            throw new InvalidOperationException(
                $"Khách hàng '{kh.HoTen}' ({kh.MaKH}) hiện đã có đồng hồ '{dangDung.SoSeri}' đang hoạt động (DangDung).\r\n" +
                "Mỗi khách hàng chỉ được phép có 1 đồng hồ Đang dùng. Nếu muốn đổi đồng hồ mới, vui lòng sử dụng chức năng 'Thay đồng hồ giữa kỳ'!");
        }

        // Nếu KH đang có đồng hồ bị Hỏng chưa lập biên bản thay thế thì hướng dẫn sang Thay đồng hồ giữa kỳ để không mất lịch sử chốt số cũ
        DongHoNuocDTO? dongHoCanThay = _dongHoDal.LayDongHoHienTaiDeThay(dh.MaKH);
        if (dongHoCanThay != null && dongHoCanThay.TrangThai == AppConstants.TrangThaiDongHo.Hong)
        {
            throw new InvalidOperationException(
                $"Khách hàng '{kh.HoTen}' ({kh.MaKH}) đang có đồng hồ '{dongHoCanThay.SoSeri}' ở trạng thái Bị hỏng chưa chốt thay thế.\r\n" +
                "Vui lòng sử dụng chức năng 'Thay đồng hồ giữa kỳ' để chốt chỉ số đồng hồ cũ và gắn đồng hồ mới đúng quy trình!");
        }

        dh.TrangThai = AppConstants.TrangThaiDongHo.DangDung;
        int maDongHoMoi = _dongHoDal.ThemMoi(dh);

        _nhatKyBll.GhiLog(
            "GAN_DONG_HO",
            "DongHoNuoc",
            maDongHoMoi.ToString(),
            $"Gắn đồng hồ mới Seri '{dh.SoSeri}' ({dh.SoChuSoBoDem} số, chỉ số đầu {dh.ChiSoKhoiTao}) cho KH {dh.MaKH} - {kh.HoTen}");

        return maDongHoMoi;
    }

    public void CapNhatThongTinDongHo(DongHoNuocDTO dh)
    {
        if (dh.MaDongHo <= 0)
            throw new ArgumentException("Mã đồng hồ không hợp lệ.");

        ValidateThongSoCoBan(dh);
        dh.SoSeri = dh.SoSeri.Trim().ToUpperInvariant();

        DongHoNuocDTO hienTai = _dongHoDal.LayTheoMa(dh.MaDongHo)
            ?? throw new InvalidOperationException("Không tìm thấy đồng hồ cần cập nhật.");

        if (hienTai.TrangThai == AppConstants.TrangThaiDongHo.DaThay)
            throw new InvalidOperationException("Đồng hồ đã thay thế (lịch sử) không được phép chỉnh sửa thông tin.");

        if (_dongHoDal.KiemTraTonTaiSoSeri(dh.SoSeri, dh.MaDongHo))
            throw new InvalidOperationException($"Số Seri '{dh.SoSeri}' đã trùng với một đồng hồ khác.");

        bool daCoChiSo = _dongHoDal.KiemTraDaPhatSinhChiSo(dh.MaDongHo);
        if (daCoChiSo && (dh.ChiSoKhoiTao != hienTai.ChiSoKhoiTao || dh.SoChuSoBoDem != hienTai.SoChuSoBoDem))
        {
            throw new InvalidOperationException(
                "Đồng hồ này đã phát sinh dữ liệu Ghi chỉ số hàng tháng nên không được thay đổi Chỉ số khởi tạo hoặc Số chữ số bộ đếm.");
        }

        if (!_dongHoDal.CapNhatThongTinCoBan(dh))
            throw new InvalidOperationException("Cập nhật thông tin đồng hồ thất bại.");

        _nhatKyBll.GhiLog(
            "SUA_DONG_HO",
            "DongHoNuoc",
            dh.MaDongHo.ToString(),
            $"Cập nhật đồng hồ #{dh.MaDongHo} (Seri: {dh.SoSeri}, KH: {hienTai.MaKH})");
    }

    public void CapNhatTrangThaiHong(int maDongHo)
    {
        DongHoNuocDTO hienTai = _dongHoDal.LayTheoMa(maDongHo)
            ?? throw new InvalidOperationException("Không tìm thấy đồng hồ nước.");

        if (hienTai.TrangThai == AppConstants.TrangThaiDongHo.DaThay)
            throw new InvalidOperationException("Đồng hồ đã thay thế không thể chuyển trạng thái.");

        if (hienTai.TrangThai == AppConstants.TrangThaiDongHo.Hong)
            throw new InvalidOperationException("Đồng hồ này đã ở trạng thái Bị hỏng trước đó.");

        if (!_dongHoDal.CapNhatTrangThai(maDongHo, AppConstants.TrangThaiDongHo.Hong))
            throw new InvalidOperationException("Không thể cập nhật trạng thái đồng hồ hỏng.");

        _nhatKyBll.GhiLog(
            "BAO_HONG_DONGHO",
            "DongHoNuoc",
            maDongHo.ToString(),
            $"Cập nhật trạng thái HỎNG cho đồng hồ '{hienTai.SoSeri}' của khách hàng {hienTai.MaKH} ({hienTai.TenKhachHang}).");
    }

    public void KhoiPhucTrangThaiDangDung(int maDongHo)
    {
        DongHoNuocDTO hienTai = _dongHoDal.LayTheoMa(maDongHo)
            ?? throw new InvalidOperationException("Không tìm thấy đồng hồ nước.");

        if (hienTai.TrangThai != AppConstants.TrangThaiDongHo.Hong)
            throw new InvalidOperationException("Chỉ có thể khôi phục hoạt động cho đồng hồ đang ở trạng thái Bị hỏng (chưa thay thế).");

        DongHoNuocDTO? dangDungKhac = _dongHoDal.LayDongHoDangDungCuaKH(hienTai.MaKH);
        if (dangDungKhac != null && dangDungKhac.MaDongHo != maDongHo)
        {
            throw new InvalidOperationException(
                $"Khách hàng {hienTai.MaKH} hiện đã có đồng hồ '{dangDungKhac.SoSeri}' đang dùng nên không thể khôi phục đồng hồ cũ này.");
        }

        if (!_dongHoDal.CapNhatTrangThai(maDongHo, AppConstants.TrangThaiDongHo.DangDung))
            throw new InvalidOperationException("Khôi phục trạng thái đồng hồ thất bại.");

        _nhatKyBll.GhiLog(
            "KHOIPHUC_DONGHO",
            "DongHoNuoc",
            maDongHo.ToString(),
            $"Khôi phục trạng thái Đang dùng cho đồng hồ '{hienTai.SoSeri}' của KH {hienTai.MaKH}.");
    }

    private static void ValidateThongSoCoBan(DongHoNuocDTO dh)
    {
        if (string.IsNullOrWhiteSpace(dh.MaKH))
            throw new ArgumentException("Vui lòng chọn Khách hàng gắn đồng hồ.");

        if (string.IsNullOrWhiteSpace(dh.SoSeri))
            throw new ArgumentException("Số Seri đồng hồ không được để trống.");

        if (!Regex.IsMatch(dh.SoSeri.Trim(), @"^[a-zA-Z0-9_-]{3,30}$"))
            throw new ArgumentException("Số Seri dài 3–30 ký tự, chỉ gồm chữ không dấu, số, gạch ngang hoặc gạch dưới.");

        if (dh.SoChuSoBoDem is not (4 or 5 or 6))
            throw new ArgumentException("Số chữ số bộ đếm đồng hồ chỉ nhận giá trị 4, 5 hoặc 6.");

        if (dh.ChiSoKhoiTao < 0)
            throw new ArgumentException("Chỉ số khởi tạo không được nhỏ hơn 0.");

        int maxVal = (int)Math.Pow(10, dh.SoChuSoBoDem) - 1;
        if (dh.ChiSoKhoiTao > maxVal)
            throw new ArgumentException($"Chỉ số khởi tạo vượt quá giới hạn bộ đếm {dh.SoChuSoBoDem} số ({maxVal}).");
    }
}
