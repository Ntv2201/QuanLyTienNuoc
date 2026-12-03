namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng NguoiDung
/// </summary>
public class NguoiDungDTO
{
    public int MaND { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string VaiTro { get; set; } = AppConstants.VaiTro.GhiChiSo;
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; } = DateTime.Now;

    public string TenVaiTro => AppConstants.VaiTro.LayTenHienThi(VaiTro);
    public string TenTrangThai => TrangThai ? "Đang hoạt động" : "Đã khóa";
}
