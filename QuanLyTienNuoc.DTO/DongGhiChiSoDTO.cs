namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Dòng dữ liệu phục vụ nhập nhanh trên lưới frmGhiChiSo (kết hợp KhachHang + DongHoNuoc + ChiSoNuoc trong kỳ)
/// </summary>
public class DongGhiChiSoDTO
{
    public int STT { get; set; }
    public int? MaChiSo { get; set; }
    public string MaKy { get; set; } = string.Empty;
    public string MaTuyen { get; set; } = string.Empty;
    public string MaKH { get; set; } = string.Empty;
    public string TenKhachHang { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public int MaDongHo { get; set; }
    public string SoSeri { get; set; } = string.Empty;
    public int SoChuSoBoDem { get; set; } = 5;
    public int ChiSoCu { get; set; }
    public int? ChiSoMoi { get; set; }
    public int SanLuongTieuThu { get; set; }
    public string TinhTrangDongHo { get; set; } = AppConstants.TinhTrangGhiChiSo.BinhThuong;
    public bool CanhBaoBatThuong { get; set; }
    public string TrangThaiDuyet { get; set; } = "ChuaGhi";
    public string? GhiChu { get; set; }
    public bool CoThayDongHoTrongKy { get; set; }

    public bool DaDuyet => string.Equals(TrangThaiDuyet, AppConstants.TrangThaiDuyet.DaDuyet, StringComparison.OrdinalIgnoreCase);

    public string TenTrangThaiDuyet => TrangThaiDuyet switch
    {
        AppConstants.TrangThaiDuyet.DaDuyet => "Đã duyệt",
        AppConstants.TrangThaiDuyet.ChoDuyet => "Chờ duyệt",
        _ => "Chưa ghi"
    };
}
