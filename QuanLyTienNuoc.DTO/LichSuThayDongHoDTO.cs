namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng LichSuThayDongHo
/// </summary>
public class LichSuThayDongHoDTO
{
    public int MaThay { get; set; }
    public string MaKH { get; set; } = string.Empty;
    public string MaKy { get; set; } = string.Empty;
    public int MaDongHoCu { get; set; }
    public int ChiSoChotCu { get; set; }
    public int MaDongHoMoi { get; set; }
    public int ChiSoDauMoi { get; set; }
    public DateTime NgayThay { get; set; } = DateTime.Today;
    public string LyDo { get; set; } = string.Empty;
    public int MaNVThucHien { get; set; }

    // Thuộc tính mở rộng khi JOIN
    public string? TenKhachHang { get; set; }
    public string? SoSeriCu { get; set; }
    public string? SoSeriMoi { get; set; }
    public string? TenNVThucHien { get; set; }
}
