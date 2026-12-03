namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng TuyenDoc
/// </summary>
public class TuyenDocDTO
{
    public string MaTuyen { get; set; } = string.Empty;
    public string TenTuyen { get; set; } = string.Empty;
    public string? KhuVuc { get; set; }
    public int? MaNVPhuTrach { get; set; }
    public bool TrangThai { get; set; } = true;

    // Thuộc tính mở rộng khi JOIN NguoiDung
    public string? TenNVPhuTrach { get; set; }
    public string TenTrangThai => TrangThai ? "Đang hoạt động" : "Ngừng hoạt động";
}
