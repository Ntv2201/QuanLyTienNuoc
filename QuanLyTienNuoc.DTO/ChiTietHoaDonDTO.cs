namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng ChiTietHoaDon
/// </summary>
public class ChiTietHoaDonDTO
{
    public int MaCTHD { get; set; }
    public string MaHoaDon { get; set; } = string.Empty;
    public int BacThu { get; set; }
    public int TuMuc { get; set; }
    public int? DenMuc { get; set; }
    public int SanLuongBac { get; set; }
    public decimal DonGiaApDung { get; set; }
    public decimal ThanhTien { get; set; }

    public string KhoangMucHienThi => DenMuc.HasValue ? $"Từ > {TuMuc} đến {DenMuc.Value} m³" : $"Trên {TuMuc} m³";
}
