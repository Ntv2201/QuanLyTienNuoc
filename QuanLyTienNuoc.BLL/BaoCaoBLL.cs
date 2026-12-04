using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ tổng hợp Báo cáo thống kê doanh thu &amp; công nợ theo kỳ từ vw_ThongKeDoanhThuTheoKy
/// </summary>
public class BaoCaoBLL
{
    private readonly BaoCaoDAL _baoCaoDal = new();

    public List<DoanhThuTheoKyViewDTO> LayThongKeDoanhThu(string? maKy = null, int? nam = null)
    {
        return _baoCaoDal.LayThongKeDoanhThu(maKy, nam);
    }

    public List<int> LayDanhSachNam() => _baoCaoDal.LayDanhSachNamCoDuLieu();

    public TongQuanHeThongDTO LayTongQuanDashboard()
    {
        int? maNVGhi = UserSession.IsGhiChiSo ? UserSession.MaND : null;
        return _baoCaoDal.LayTongQuanDashboard(maNVGhi);
    }
}
