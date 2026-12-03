using System.Text.RegularExpressions;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ lập biên bản Thay đồng hồ giữa kỳ an toàn bằng SqlTransaction:
/// 1) Cập nhật đồng hồ cũ sang DaThay
/// 2) Thêm mới đồng hồ mới trạng thái DangDung
/// 3) Ghi bản ghi vào LichSuThayDongHo
/// 4) Ghi nhật ký hệ thống NhatKyHeThong
/// </summary>
public class ThayDongHoBLL
{
    private readonly LichSuThayDongHoDAL _lichSuDal = new();
    private readonly DongHoNuocDAL _dongHoDal = new();
    private readonly KhachHangDAL _khachHangDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    public List<LichSuThayDongHoDTO> LayDanhSachLichSu(string? tuKhoa = null, string? maKy = null)
    {
        return _lichSuDal.LayDanhSach(tuKhoa, maKy);
    }

    public List<KyGhiChiSoDTO> LayDanhSachKyGhiChiSo(bool chiLayKyDangMo = false)
    {
        return _lichSuDal.LayDanhSachKyGhiChiSo(chiLayKyDangMo);
    }

    public (DongHoNuocDTO? DongHoHienTai, int ChiSoGanNhat) LayDongHoHienTaiVaChiSo(string maKH)
    {
        if (string.IsNullOrWhiteSpace(maKH))
            return (null, 0);

        DongHoNuocDTO? dh = _dongHoDal.LayDongHoHienTaiDeThay(maKH);
        if (dh == null)
            return (null, 0);

        int chiSoGanNhat = _dongHoDal.LayChiSoGanNhatCuaDongHo(dh.MaDongHo);
        return (dh, chiSoGanNhat);
    }

    public int LapBienBanThayDongHo(
        string maKH,
        string maKy,
        int maDongHoCu,
        int chiSoChotCu,
        string soSeriMoi,
        int soChuSoBoDemMoi,
        int chiSoDauMoi,
        DateTime ngayThay,
        string lyDo)
    {
        if (string.IsNullOrWhiteSpace(maKH))
            throw new ArgumentException("Vui lòng chọn Khách hàng cần thay đồng hồ.");
        if (string.IsNullOrWhiteSpace(maKy))
            throw new ArgumentException("Vui lòng chọn Kỳ ghi chỉ số đang mở để ghi nhận thay đồng hồ.");
        if (maDongHoCu <= 0)
            throw new ArgumentException("Khách hàng chưa có đồng hồ cũ hợp lệ để thay thế.");
        if (chiSoChotCu < 0)
            throw new ArgumentException("Chỉ số chốt đồng hồ cũ không được âm.");

        if (string.IsNullOrWhiteSpace(soSeriMoi))
            throw new ArgumentException("Vui lòng nhập Số Seri của đồng hồ mới.");
        soSeriMoi = soSeriMoi.Trim().ToUpperInvariant();
        if (!Regex.IsMatch(soSeriMoi, @"^[A-Z0-9_-]{3,30}$"))
            throw new ArgumentException("Số Seri đồng hồ mới dài 3–30 ký tự, chỉ gồm chữ không dấu, số, gạch ngang hoặc gạch dưới.");

        if (soChuSoBoDemMoi is not (4 or 5 or 6))
            throw new ArgumentException("Số chữ số bộ đếm đồng hồ mới phải là 4, 5 hoặc 6.");
        if (chiSoDauMoi < 0)
            throw new ArgumentException("Chỉ số khởi tạo đồng hồ mới không được âm.");
        int maxMoi = (int)Math.Pow(10, soChuSoBoDemMoi) - 1;
        if (chiSoDauMoi > maxMoi)
            throw new ArgumentException($"Chỉ số đầu đồng hồ mới vượt quá bộ đếm {soChuSoBoDemMoi} số ({maxMoi}).");

        if (string.IsNullOrWhiteSpace(lyDo))
            throw new ArgumentException("Vui lòng nhập Lý do thay đồng hồ vào biên bản.");

        int maNV = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.");

        KhachHangDTO kh = _khachHangDal.LayTheoMa(maKH)
            ?? throw new InvalidOperationException($"Không tìm thấy khách hàng '{maKH}'.");

        var dsKyMo = _lichSuDal.LayDanhSachKyGhiChiSo(chiLayKyDangMo: true);
        if (!dsKyMo.Any(k => string.Equals(k.MaKy, maKy.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Kỳ ghi chỉ số '{maKy}' không tồn tại hoặc đã chốt sổ (DaChot). Chỉ được lập phiếu thay đồng hồ trong kỳ Đang mở.");
        }

        int chiSoGanNhatCu = _dongHoDal.LayChiSoGanNhatCuaDongHo(maDongHoCu);
        if (chiSoChotCu < chiSoGanNhatCu)
        {
            throw new ArgumentException(
                $"Chỉ số chốt đồng hồ cũ ({chiSoChotCu}) không được nhỏ hơn chỉ số gần nhất đã ghi nhận ({chiSoGanNhatCu}).");
        }

        // Bọc toàn bộ 4 thao tác vào duy nhất 1 SqlTransaction đảm bảo tính nguyên tử (ACID)
        return DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            DongHoNuocDTO dhCu = _dongHoDal.LayTheoMa(maDongHoCu, conn, trans)
                ?? throw new InvalidOperationException("Không tìm thấy đồng hồ cũ trong CSDL.");

            if (!string.Equals(dhCu.MaKH, kh.MaKH, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Đồng hồ cũ không thuộc sở hữu của khách hàng đã chọn.");

            if (dhCu.TrangThai == AppConstants.TrangThaiDongHo.DaThay)
                throw new InvalidOperationException($"Đồng hồ cũ '{dhCu.SoSeri}' đã được thay thế ở biên bản khác trước đó.");

            if (_dongHoDal.KiemTraTonTaiSoSeri(soSeriMoi, null, conn, trans))
                throw new InvalidOperationException($"Số Seri đồng hồ mới '{soSeriMoi}' đã tồn tại trên hệ thống.");

            // 1. Đổi trạng thái đồng hồ cũ sang DaThay (giải phóng Filtered Unique Index UX_DongHoNuoc_MaKH_DangDung)
            if (!_dongHoDal.CapNhatTrangThai(maDongHoCu, AppConstants.TrangThaiDongHo.DaThay, conn, trans))
                throw new InvalidOperationException("Không thể chuyển trạng thái đồng hồ cũ sang Đã thay.");

            // Phòng vệ nếu khách hàng có đồng hồ DangDung khác thì khóa nốt trước khi chèn mới
            DongHoNuocDTO? conDangDung = _dongHoDal.LayDongHoDangDungCuaKH(kh.MaKH, conn, trans);
            if (conDangDung != null)
                throw new InvalidOperationException($"Khách hàng vẫn còn đồng hồ '{conDangDung.SoSeri}' đang dùng chưa xử lý.");

            // 2. Tạo đồng hồ mới với trạng thái DangDung
            var dhMoi = new DongHoNuocDTO
            {
                SoSeri = soSeriMoi,
                MaKH = kh.MaKH,
                SoChuSoBoDem = soChuSoBoDemMoi,
                NgayLapDat = ngayThay.Date,
                ChiSoKhoiTao = chiSoDauMoi,
                TrangThai = AppConstants.TrangThaiDongHo.DangDung
            };
            int maDongHoMoi = _dongHoDal.ThemMoi(dhMoi, conn, trans);

            // 3. Lưu bản ghi vào LichSuThayDongHo
            var bienBan = new LichSuThayDongHoDTO
            {
                MaKH = kh.MaKH,
                MaKy = maKy.Trim(),
                MaDongHoCu = maDongHoCu,
                ChiSoChotCu = chiSoChotCu,
                MaDongHoMoi = maDongHoMoi,
                ChiSoDauMoi = chiSoDauMoi,
                NgayThay = ngayThay.Date,
                LyDo = lyDo.Trim(),
                MaNVThucHien = maNV
            };
            int maThay = _lichSuDal.ThemMoi(conn, trans, bienBan);

            // 4. Ghi Nhật ký hệ thống ngay trong cùng SqlTransaction
            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "THAY_DONG_HO",
                "LichSuThayDongHo",
                maThay.ToString(),
                $"Thay đồng hồ KH {kh.MaKH} ({kh.HoTen}) kỳ {maKy}: ĐH cũ '{dhCu.SoSeri}' (chốt {chiSoChotCu}) -> ĐH mới '{soSeriMoi}' (đầu {chiSoDauMoi}). Lý do: {lyDo.Trim()}",
                maNV);

            return maThay;
        });
    }
}
