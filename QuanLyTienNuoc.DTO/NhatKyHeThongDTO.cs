namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng NhatKyHeThong
/// </summary>
public class NhatKyHeThongDTO
{
    public long MaLog { get; set; }
    public int MaND { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string HanhDong { get; set; } = string.Empty;
    public string BangTacDong { get; set; } = string.Empty;
    public string? MaBanGhi { get; set; }
    public string? NoiDungChiTiet { get; set; }

    // Thuộc tính mở rộng khi JOIN NguoiDung
    public string? TenDangNhap { get; set; }
    public string? HoTenNguoiDung { get; set; }
    public string? VaiTro { get; set; }
}
