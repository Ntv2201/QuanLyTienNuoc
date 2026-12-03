namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Thực thể bảng ChiSoNuoc
/// </summary>
public class ChiSoNuocDTO
{
    public int MaChiSo { get; set; }
    public string MaKy { get; set; } = string.Empty;
    public int MaDongHo { get; set; }
    public int ChiSoCu { get; set; }
    public int ChiSoMoi { get; set; }
    public int SanLuongTieuThu { get; set; }
    public string TinhTrangDongHo { get; set; } = AppConstants.TinhTrangGhiChiSo.BinhThuong;
    public bool CanhBaoBatThuong { get; set; }
    public string TrangThaiDuyet { get; set; } = AppConstants.TrangThaiDuyet.ChoDuyet;
    public DateTime NgayGhi { get; set; } = DateTime.Now;
    public int MaNVGhi { get; set; }
    public int? MaNVDuyet { get; set; }
    public string? GhiChu { get; set; }

    // Thuộc tính mở rộng khi JOIN KhachHang, DongHoNuoc, NguoiDung
    public string? MaKH { get; set; }
    public string? TenKhachHang { get; set; }
    public string? DiaChi { get; set; }
    public string? SoSeri { get; set; }
    public int SoChuSoBoDem { get; set; } = 5;
    public string? MaTuyen { get; set; }
    public string? TenTuyen { get; set; }
    public string? TenNVGhi { get; set; }
    public string? TenNVDuyet { get; set; }

    public string TenTinhTrangDongHo => TinhTrangDongHo switch
    {
        AppConstants.TinhTrangGhiChiSo.BinhThuong => "Bình thường",
        AppConstants.TinhTrangGhiChiSo.TranVong => "Tràn vòng",
        AppConstants.TinhTrangGhiChiSo.Hong => "Đồng hồ hỏng",
        AppConstants.TinhTrangGhiChiSo.ThayMoi => "Thay ĐH giữa kỳ",
        AppConstants.TinhTrangGhiChiSo.VangNha => "Vắng nhà",
        _ => TinhTrangDongHo
    };

    public string TenTrangThaiDuyet => TrangThaiDuyet == AppConstants.TrangThaiDuyet.DaDuyet ? "Đã duyệt" : "Chờ duyệt";
}
