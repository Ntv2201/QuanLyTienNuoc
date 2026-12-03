using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ Mở / Cập nhật / Chốt Kỳ ghi chỉ số hàng tháng (MaKy dạng YYYY-MM)
/// </summary>
public class KyGhiChiSoBLL
{
    private readonly KyGhiChiSoDAL _kyDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    public List<KyGhiChiSoDTO> LayDanhSach(bool chiLayKyDangMo = false) =>
        _kyDal.LayDanhSach(chiLayKyDangMo);

    public KyGhiChiSoDTO? LayTheoMa(string maKy) => _kyDal.LayTheoMa(maKy);

    public int DemChiSoChoDuyetTrongKy(string maKy) => _kyDal.DemChiSoChoDuyetTrongKy(maKy);

    /// <summary>
    /// UC-08: Kiểm tra số lượng bản ghi ChoDuyet và bản ghi DaDuyet chưa phát hành hóa đơn hiệu lực trước khi chốt kỳ
    /// </summary>
    public (int SoChoDuyet, int SoDaDuyetChuaLapHoaDon) KiemTraCanhBaoTruocKhiChotKy(string maKy)
    {
        if (string.IsNullOrWhiteSpace(maKy))
            return (0, 0);

        int choDuyet = _kyDal.DemChiSoChoDuyetTrongKy(maKy);
        int chuaLapHD = _kyDal.DemChiSoDaDuyetChuaCoHoaDonHieuLuc(maKy);
        return (choDuyet, chuaLapHD);
    }

    public string MoKyMoi(int thang, int nam, DateTime ngayBatDau, DateTime ngayKetThuc, DateTime hanThanhToan)
    {
        if (thang < 1 || thang > 12)
            throw new ArgumentException("Tháng phải nằm trong khoảng từ 1 đến 12.");
        if (nam < 2020 || nam > 2100)
            throw new ArgumentException("Năm của kỳ ghi chỉ số phải từ 2020 trở lên.");
        if (ngayKetThuc.Date < ngayBatDau.Date)
            throw new ArgumentException("Ngày kết thúc kỳ ghi số không được nhỏ hơn ngày bắt đầu.");
        if (hanThanhToan.Date < ngayKetThuc.Date)
            throw new ArgumentException("Hạn thanh toán phải lớn hơn hoặc bằng ngày kết thúc kỳ.");

        string maKy = $"{nam:D4}-{thang:D2}";
        if (_kyDal.KiemTraTonTaiMaKy(maKy) || _kyDal.KiemTraTonTaiThangNam(thang, nam))
            throw new InvalidOperationException($"Kỳ ghi chỉ số tháng {thang:D2}/{nam} ({maKy}) đã tồn tại trong hệ thống.");

        var kyMoi = new KyGhiChiSoDTO
        {
            MaKy = maKy,
            Thang = thang,
            Nam = nam,
            NgayBatDau = ngayBatDau.Date,
            NgayKetThuc = ngayKetThuc.Date,
            HanThanhToan = hanThanhToan.Date,
            TrangThaiKy = AppConstants.TrangThaiKy.DangMo
        };

        if (!_kyDal.ThemMoi(kyMoi))
            throw new InvalidOperationException("Không thể mở kỳ ghi chỉ số mới.");

        _nhatKyBll.GhiLog(
            "MO_KY_GHI",
            "KyGhiChiSo",
            maKy,
            $"Mở kỳ ghi chỉ số mới {maKy} (Từ {ngayBatDau:dd/MM/yyyy} đến {ngayKetThuc:dd/MM/yyyy}, Hạn TT: {hanThanhToan:dd/MM/yyyy}).");

        return maKy;
    }

    public void CapNhatKyDangMo(string maKy, DateTime ngayBatDau, DateTime ngayKetThuc, DateTime hanThanhToan)
    {
        KyGhiChiSoDTO ky = _kyDal.LayTheoMa(maKy)
            ?? throw new InvalidOperationException($"Không tìm thấy kỳ '{maKy}'.");

        if (ky.TrangThaiKy == AppConstants.TrangThaiKy.DaChot)
            throw new InvalidOperationException($"Kỳ '{maKy}' đã chốt sổ nên không thể chỉnh sửa ngày tháng.");

        if (ngayKetThuc.Date < ngayBatDau.Date)
            throw new ArgumentException("Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");
        if (hanThanhToan.Date < ngayKetThuc.Date)
            throw new ArgumentException("Hạn thanh toán phải lớn hơn hoặc bằng ngày kết thúc kỳ.");

        ky.NgayBatDau = ngayBatDau.Date;
        ky.NgayKetThuc = ngayKetThuc.Date;
        ky.HanThanhToan = hanThanhToan.Date;

        if (!_kyDal.CapNhat(ky))
            throw new InvalidOperationException("Cập nhật kỳ ghi chỉ số thất bại.");

        _nhatKyBll.GhiLog(
            "SUA_KY_GHI",
            "KyGhiChiSo",
            maKy,
            $"Cập nhật mốc thời gian kỳ {maKy} (Hạn TT mới: {hanThanhToan:dd/MM/yyyy}).");
    }

    public void ChotKyGhiChiSo(string maKy, bool daXacNhanCanhBao = false)
    {
        KyGhiChiSoDTO ky = _kyDal.LayTheoMa(maKy)
            ?? throw new InvalidOperationException($"Không tìm thấy kỳ '{maKy}'.");

        if (ky.TrangThaiKy == AppConstants.TrangThaiKy.DaChot)
            throw new InvalidOperationException($"Kỳ '{maKy}' đã được chốt trước đó.");

        var (soChoDuyet, soChuaLapHD) = KiemTraCanhBaoTruocKhiChotKy(maKy);
        if (!daXacNhanCanhBao && (soChoDuyet > 0 || soChuaLapHD > 0))
        {
            throw new InvalidOperationException(
                $"Cảnh báo tồn đọng kỳ '{maKy}': còn {soChoDuyet} chỉ số Chờ duyệt và {soChuaLapHD} chỉ số Đã duyệt chưa lập hóa đơn hiệu lực.");
        }

        if (!_kyDal.ChotKy(maKy))
            throw new InvalidOperationException("Không thể chốt kỳ ghi chỉ số.");

        _nhatKyBll.GhiLog(
            "CHOT_KY_GHI",
            "KyGhiChiSo",
            maKy,
            $"Chốt sổ kỳ ghi chỉ số {maKy} sang trạng thái Đã chốt (ChoDuyet tồn={soChoDuyet}, Chưa lập HĐ={soChuaLapHD}).");
    }
}
