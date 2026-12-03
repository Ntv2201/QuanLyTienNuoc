namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng KhachHang
/// </summary>
public class KhachHangDTO
{
    public string MaKH { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public string? CCCD_MST { get; set; }
    public string NhomDoiTuong { get; set; } = AppConstants.NhomDoiTuong.SinhHoat;
    public int SoHoDungChung { get; set; } = 1;
    public string MaTuyen { get; set; } = string.Empty;
    public DateTime NgayDangKy { get; set; } = DateTime.Today;
    public bool TrangThai { get; set; } = true;

    // Thuộc tính mở rộng khi JOIN
    public string? TenTuyen { get; set; }
    public string? SoSeriDongHoDangDung { get; set; }
    public string TenNhomDoiTuong => AppConstants.NhomDoiTuong.LayTenHienThi(NhomDoiTuong);
    public string TenTrangThai => TrangThai ? "Đang cấp nước" : "Đã khóa";
}
