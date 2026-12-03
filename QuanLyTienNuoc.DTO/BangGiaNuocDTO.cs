namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng BangGiaNuoc
/// </summary>
public class BangGiaNuocDTO
{
    public int MaBangGia { get; set; }
    public string TenBangGia { get; set; } = string.Empty;
    public DateTime NgayHieuLuc { get; set; } = DateTime.Today;
    public decimal TyLeVAT { get; set; } = 5.00m;
    public decimal TyLePhiBVMT { get; set; } = 10.00m;
    public bool DangApDung { get; set; }
    public string? GhiChu { get; set; }
}
