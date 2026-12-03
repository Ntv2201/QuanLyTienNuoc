namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng ChiTietBacGia
/// </summary>
public class ChiTietBacGiaDTO
{
    public int MaChiTiet { get; set; }
    public int MaBangGia { get; set; }
    public string NhomDoiTuong { get; set; } = AppConstants.NhomDoiTuong.SinhHoat;
    public int BacThu { get; set; } = 1;
    public int TuMuc { get; set; }
    public int? DenMuc { get; set; }
    public decimal DonGia { get; set; }

    public string TenNhomDoiTuong => AppConstants.NhomDoiTuong.LayTenHienThi(NhomDoiTuong);
    public string KhoangMucHienThi => DenMuc.HasValue ? $"Từ > {TuMuc} đến {DenMuc.Value} m³" : $"Trên {TuMuc} m³";
}
