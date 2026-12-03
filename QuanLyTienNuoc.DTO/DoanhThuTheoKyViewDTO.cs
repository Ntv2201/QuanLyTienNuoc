namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể ánh xạ View vw_ThongKeDoanhThuTheoKy
/// </summary>
public class DoanhThuTheoKyViewDTO
{
    public string MaKy { get; set; } = string.Empty;
    public string NhomDoiTuong { get; set; } = string.Empty;
    public int SoHoaDon { get; set; }
    public int TongSanLuongM3 { get; set; }
    public decimal TongTienNuoc { get; set; }
    public decimal TongVAT { get; set; }
    public decimal TongPhiBVMT { get; set; }
    public decimal TongDoanhThuPhatSinh { get; set; }
    public decimal DoanhThuDaThu { get; set; }
    public decimal CongNoTonDong { get; set; }

    public string TenNhomDoiTuong => AppConstants.NhomDoiTuong.LayTenHienThi(NhomDoiTuong);
}
