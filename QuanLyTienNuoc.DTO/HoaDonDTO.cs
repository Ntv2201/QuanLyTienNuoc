namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng HoaDon
/// </summary>
public class HoaDonDTO
{
    public string MaHoaDon { get; set; } = string.Empty;
    public int MaChiSo { get; set; }
    public string MaKy { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public int MaBangGia { get; set; }
    public string NhomDoiTuongTaiKy { get; set; } = AppConstants.NhomDoiTuong.SinhHoat;
    public int SoHoTaiKy { get; set; } = 1;
    public int TongSanLuong { get; set; }
    public decimal TienNuocChuaThue { get; set; }
    public decimal TienVAT { get; set; }
    public decimal TienPhiBVMT { get; set; }
    public decimal TongTien { get; set; }
    public string TrangThaiThanhToan { get; set; } = AppConstants.TrangThaiHoaDon.ChuaThu;
    public DateTime NgayLap { get; set; } = DateTime.Now;
    public int MaNVLap { get; set; }
    public string? LyDoHuy { get; set; }

    // Thuộc tính mở rộng khi JOIN
    public string? TenKhachHang { get; set; }
    public string? DiaChi { get; set; }
    public string? SoDienThoai { get; set; }
    public string? MaTuyen { get; set; }
    public string? TenTuyen { get; set; }
    public string? TenBangGia { get; set; }
    public decimal TyLeVAT { get; set; }
    public decimal TyLePhiBVMT { get; set; }
    public int ChiSoCu { get; set; }
    public int ChiSoMoi { get; set; }
    public string? SoSeriDongHo { get; set; }
    public DateTime? HanThanhToan { get; set; }
    public string? TenNVLap { get; set; }

    public string TenNhomDoiTuong => AppConstants.NhomDoiTuong.LayTenHienThi(NhomDoiTuongTaiKy);

    public string TenTrangThaiThanhToan => TrangThaiThanhToan switch
    {
        AppConstants.TrangThaiHoaDon.DaThu => "Đã thu tiền",
        AppConstants.TrangThaiHoaDon.DaHuy => "Đã hủy",
        _ => "Chưa thu"
    };
}
