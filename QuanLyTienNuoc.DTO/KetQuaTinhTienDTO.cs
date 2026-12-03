namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Kết quả tính sản lượng tiêu thụ Q và cờ cảnh báo bất thường
/// </summary>
public class KetQuaTinhSanLuongDTO
{
    public int SanLuongTieuThu { get; set; }
    public bool CanhBaoBatThuong { get; set; }
    public string? ThongBaoCanhBao { get; set; }
}

/// <summary>
/// Kết quả bóc tách tiền nước theo bậc thang, thuế VAT và phí BVMT
/// </summary>
public class KetQuaTinhTienDTO
{
    public int MaBangGia { get; set; }
    public string NhomDoiTuongTaiKy { get; set; } = string.Empty;
    public int SoHoTaiKy { get; set; } = 1;
    public int TongSanLuong { get; set; }
    public decimal TienNuocChuaThue { get; set; }
    public decimal TienVAT { get; set; }
    public decimal TienPhiBVMT { get; set; }
    public decimal TongTien { get; set; }
    public List<ChiTietHoaDonDTO> DanhSachChiTietBac { get; set; } = new();
}
