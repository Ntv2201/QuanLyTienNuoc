namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng ThanhToan
/// </summary>
public class ThanhToanDTO
{
    public int MaThanhToan { get; set; }
    public string MaHoaDon { get; set; } = string.Empty;
    public DateTime NgayThu { get; set; } = DateTime.Now;
    public decimal SoTienThu { get; set; }
    public string HinhThucThu { get; set; } = AppConstants.HinhThucThu.TienMat;
    public int MaThuNgan { get; set; }
    public string? GhiChu { get; set; }

    // Thuộc tính mở rộng khi JOIN NguoiDung & HoaDon & KhachHang
    public string? TenThuNgan { get; set; }
    public string? MaKy { get; set; }
    public string? MaKH { get; set; }
    public string? TenKhachHang { get; set; }
    public string? DiaChi { get; set; }
    public int TongSanLuong { get; set; }

    public string TenHinhThucThu => HinhThucThu == AppConstants.HinhThucThu.ChuyenKhoan
        ? "Chuyển khoản"
        : "Tiền mặt";
}
