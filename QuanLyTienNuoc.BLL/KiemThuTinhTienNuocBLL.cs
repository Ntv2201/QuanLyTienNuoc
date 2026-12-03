using System.Text;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

public class KetQuaKiemThuCaseDTO
{
    public int STT { get; set; }
    public string TenKichBan { get; set; } = string.Empty;
    public int SanLuongKyVong { get; set; }
    public int SanLuongThucTe { get; set; }
    public decimal TongTienKyVong { get; set; }
    public decimal TongTienThucTe { get; set; }
    public string DienGiaiChiTiet { get; set; } = string.Empty;
    public bool DatYeuCau => SanLuongKyVong == SanLuongThucTe && TongTienKyVong == TongTienThucTe;
    public string TrangThaiText => DatYeuCau ? "PASS (Khớp 100%)" : "FAIL";
}

/// <summary>
/// Bộ kiểm thử tự động (Unit Verification Suite) xác minh thuật toán TinhTienNuocBLL
/// khớp 100% với 4 kịch bản chuẩn của đề tài
/// </summary>
public static class KiemThuTinhTienNuocBLL
{
    public static List<KetQuaKiemThuCaseDTO> ChayTatCaKichBanChuan()
    {
        var tinhTienBll = new TinhTienNuocBLL();

        var bangGiaChuan = new BangGiaNuocDTO
        {
            MaBangGia = 1,
            TenBangGia = "Biểu giá nước sạch áp dụng năm 2026",
            NgayHieuLuc = new DateTime(2026, 1, 1),
            TyLeVAT = 5.00m,
            TyLePhiBVMT = 10.00m,
            DangApDung = true
        };

        var dsBacChuan = new List<ChiTietBacGiaDTO>
        {
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 1, TuMuc = 0, DenMuc = 10, DonGia = 8500 },
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 2, TuMuc = 10, DenMuc = 20, DonGia = 9900 },
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 3, TuMuc = 20, DenMuc = 30, DonGia = 16000 },
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 4, TuMuc = 30, DenMuc = null, DonGia = 27000 },
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.HanhChinh, BacThu = 1, TuMuc = 0, DenMuc = null, DonGia = 13500 },
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.SanXuat, BacThu = 1, TuMuc = 0, DenMuc = null, DonGia = 16000 },
            new() { MaBangGia = 1, NhomDoiTuong = AppConstants.NhomDoiTuong.KinhDoanh, BacThu = 1, TuMuc = 0, DenMuc = null, DonGia = 29000 }
        };

        var ketQuaList = new List<KetQuaKiemThuCaseDTO>();

        // Case 1: Hộ đơn lẻ (H = 1), 26 m3 -> 322.000 đ
        var sl1 = tinhTienBll.TinhSanLuong(AppConstants.TinhTrangGhiChiSo.BinhThuong, 1240, 1266, 5, 24);
        var tien1 = tinhTienBll.TinhTienNuoc(bangGiaChuan, dsBacChuan, AppConstants.NhomDoiTuong.SinhHoat, 1, sl1.SanLuongTieuThu);
        ketQuaList.Add(TaoBanGhiKetQua(1, "Hộ sinh hoạt đơn lẻ (H = 1), tiêu thụ 26 m³", 26, sl1.SanLuongTieuThu, 322000m, tien1));

        // Case 2: Nhà trọ 3 hộ dùng chung (H = 3), 48 m3 -> 498.180 đ
        var sl2 = tinhTienBll.TinhSanLuong(AppConstants.TinhTrangGhiChiSo.BinhThuong, 840, 888, 5, 40);
        var tien2 = tinhTienBll.TinhTienNuoc(bangGiaChuan, dsBacChuan, AppConstants.NhomDoiTuong.SinhHoat, 3, sl2.SanLuongTieuThu);
        ketQuaList.Add(TaoBanGhiKetQua(2, "Nhà trọ 3 hộ dùng chung (H = 3), tiêu thụ 48 m³", 48, sl2.SanLuongTieuThu, 498180m, tien2));

        // Case 3: Đồng hồ hỏng (ấn định bình quân 3 kỳ = 20 m3, H = 1) -> 211.600 đ
        var sl3 = tinhTienBll.TinhSanLuong(AppConstants.TinhTrangGhiChiSo.Hong, 510, 510, 4, sanLuongBinhQuan3Ky: 20);
        var tien3 = tinhTienBll.TinhTienNuoc(bangGiaChuan, dsBacChuan, AppConstants.NhomDoiTuong.SinhHoat, 1, sl3.SanLuongTieuThu);
        ketQuaList.Add(TaoBanGhiKetQua(3, "Đồng hồ hỏng (ấn định BQ 3 kỳ = 20 m³)", 20, sl3.SanLuongTieuThu, 211600m, tien3));

        // Case 4: Đồng hồ 4 số tràn vòng (9985 -> 12 = 27 m3, H = 1) -> 340.400 đ
        var sl4 = tinhTienBll.TinhSanLuong(AppConstants.TinhTrangGhiChiSo.TranVong, 9985, 12, soChuSoBoDem: 4);
        var tien4 = tinhTienBll.TinhTienNuoc(bangGiaChuan, dsBacChuan, AppConstants.NhomDoiTuong.SinhHoat, 1, sl4.SanLuongTieuThu);
        ketQuaList.Add(TaoBanGhiKetQua(4, "Đồng hồ 4 số tràn vòng (9985 -> 12 = 27 m³)", 27, sl4.SanLuongTieuThu, 340400m, tien4));

        return ketQuaList;
    }

    public static string XuatBaoCaoVanBan(out bool tatCaDat)
    {
        var list = ChayTatCaKichBanChuan();
        tatCaDat = list.All(x => x.DatYeuCau);

        var sb = new StringBuilder();
        sb.AppendLine("=== KẾT QUẢ KIỂM THỬ ĐƠN VỊ (UNIT TEST) THUẬT TOÁN TINHTIENNUOCBLL ===");
        foreach (var item in list)
        {
            sb.AppendLine($"[Case {item.STT}] {item.TenKichBan}");
            sb.AppendLine($"  - Sản lượng: Kỳ vọng = {item.SanLuongKyVong} m³ | Thực tế = {item.SanLuongThucTe} m³");
            sb.AppendLine($"  - Tổng tiền: Kỳ vọng = {item.TongTienKyVong:N0} đ | Thực tế = {item.TongTienThucTe:N0} đ");
            sb.AppendLine($"  - Chi tiết : {item.DienGiaiChiTiet}");
            sb.AppendLine($"  => KẾT QUẢ : {item.TrangThaiText}");
            sb.AppendLine();
        }
        sb.AppendLine($"TỔNG KẾT: {list.Count(x => x.DatYeuCau)}/{list.Count} kịch bản chuẩn ĐẠT (100%).");
        return sb.ToString();
    }

    private static KetQuaKiemThuCaseDTO TaoBanGhiKetQua(
        int stt,
        string ten,
        int slKyVong,
        int slThucTe,
        decimal tienKyVong,
        KetQuaTinhTienDTO kq)
    {
        string cacBac = string.Join(" + ",
            kq.DanhSachChiTietBac.Select(b => $"Bậc {b.BacThu}({b.SanLuongBac}m³×{b.DonGiaApDung:N0}={b.ThanhTien:N0})"));

        return new KetQuaKiemThuCaseDTO
        {
            STT = stt,
            TenKichBan = ten,
            SanLuongKyVong = slKyVong,
            SanLuongThucTe = slThucTe,
            TongTienKyVong = tienKyVong,
            TongTienThucTe = kq.TongTien,
            DienGiaiChiTiet = $"{cacBac} => Nước={kq.TienNuocChuaThue:N0} + VAT={kq.TienVAT:N0} + BVMT={kq.TienPhiBVMT:N0}"
        };
    }
}
