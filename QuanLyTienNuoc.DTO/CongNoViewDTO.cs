namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể ánh xạ View vw_DanhSachCongNo
/// </summary>
public class CongNoViewDTO
{
    public string MaHoaDon { get; set; } = string.Empty;
    public string MaKy { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public string TenKhachHang { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public string NhomDoiTuong { get; set; } = string.Empty;
    public string TenTuyen { get; set; } = string.Empty;
    public int TongSanLuong { get; set; }
    public decimal TongTien { get; set; }
    public DateTime HanThanhToan { get; set; }
    public int SoNgayQuaHan { get; set; }
    public string TinhTrangNo { get; set; } = string.Empty;

    public string TenNhomDoiTuong => AppConstants.NhomDoiTuong.LayTenHienThi(NhomDoiTuong);
}
