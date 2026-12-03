namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng KyGhiChiSo
/// </summary>
public class KyGhiChiSoDTO
{
    public string MaKy { get; set; } = string.Empty;
    public int Thang { get; set; }
    public int Nam { get; set; }
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
    public DateTime HanThanhToan { get; set; }
    public string TrangThaiKy { get; set; } = AppConstants.TrangThaiKy.DangMo;

    public string TenTrangThaiKy => TrangThaiKy == AppConstants.TrangThaiKy.DaChot ? "Đã chốt" : "Đang mở";
}
