namespace QuanLyTienNuoc.DTO;

public class DoanhThuKyTomTatDTO
{
    public string MaKy { get; set; } = string.Empty;
    public decimal TongPhatSinh { get; set; }
    public decimal DaThu { get; set; }
    public decimal ConNo { get; set; }
}

/// <summary>
/// Dữ liệu tổng hợp thời gian thực phục vụ màn hình Live Dashboard trên frmMain
/// </summary>
public class TongQuanHeThongDTO
{
    public string MaKyDangMo { get; set; } = "Chưa mở kỳ";
    public DateTime? HanThanhToanKyMo { get; set; }
    public int TongKhachHangDangCap { get; set; }
    public int TongDongHoDangDung { get; set; }
    public int SoDongHoHong { get; set; }
    public int SoHoCanGhiTrongKy { get; set; }
    public int SoHoDaGhiTrongKy { get; set; }
    public int SoChiSoChoDuyet { get; set; }
    public int SoChiSoBatThuongChoDuyet { get; set; }
    public int SoHoaDonChuaThu { get; set; }
    public decimal TongTienChuaThu { get; set; }
    public int SoHoaDonQuaHan { get; set; }
    public List<DoanhThuKyTomTatDTO> XuHuongDoanhThu { get; set; } = new();
}
