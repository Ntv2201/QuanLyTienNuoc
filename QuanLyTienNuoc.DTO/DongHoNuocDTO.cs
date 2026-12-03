namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng DongHoNuoc
/// </summary>
public class DongHoNuocDTO
{
    public int MaDongHo { get; set; }
    public string SoSeri { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public int SoChuSoBoDem { get; set; } = 5;
    public DateTime NgayLapDat { get; set; } = DateTime.Today;
    public int ChiSoKhoiTao { get; set; }
    public string TrangThai { get; set; } = AppConstants.TrangThaiDongHo.DangDung;

    // Thuộc tính mở rộng khi JOIN KhachHang
    public string? TenKhachHang { get; set; }

    public string TenTrangThai => TrangThai switch
    {
        AppConstants.TrangThaiDongHo.DangDung => "Đang dùng",
        AppConstants.TrangThaiDongHo.Hong => "Bị hỏng",
        AppConstants.TrangThaiDongHo.DaThay => "Đã thay thế",
        _ => TrangThai
    };
}
