using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Thuật toán cốt lõi tính sản lượng tiêu thụ nước sạch (Q) và tính tiền nước lũy tiến bậc thang / 1 giá
/// </summary>
public class TinhTienNuocBLL
{
    private readonly TinhTienNuocDAL _tinhTienDal = new();

    /// <summary>
    /// Tính sản lượng Q thuần toán học theo đúng quy tắc nghiệp vụ:
    /// - BinhThuong: Q = ChiSoMoi - ChiSoCu (chặn ChiSoMoi &lt; ChiSoCu), cảnh báo nếu lệch &gt; 50% bình quân 3 kỳ trước
    /// - TranVong: Q = (10^SoChuSoBoDem - ChiSoCu) + ChiSoMoi
    /// - Hong: Q = SanLuongBinhQuan3Ky (từ sp_TinhSanLuongBinhQuan3Ky)
    /// - ThayMoi: Q = max(0, ChiSoChotCu - ChiSoCuDongHoCu) + (ChiSoMoi - ChiSoDauMoi)
    /// - VangNha: Q = ChiSoMoi - ChiSoCu (mặc định 0 khi giữ nguyên chỉ số cũ)
    /// </summary>
    public KetQuaTinhSanLuongDTO TinhSanLuong(
        string tinhTrangDongHo,
        int chiSoCu,
        int chiSoMoi,
        int soChuSoBoDem = 5,
        int sanLuongBinhQuan3Ky = 0,
        LichSuThayDongHoDTO? phieuThayDongHo = null,
        int? chiSoCuDongHoCu = null)
    {
        if (chiSoCu < 0)
            throw new ArgumentException("Chỉ số cũ không được âm.");
        if (chiSoMoi < 0)
            throw new ArgumentException("Chỉ số mới không được âm.");

        var ketQua = new KetQuaTinhSanLuongDTO();

        switch (tinhTrangDongHo)
        {
            case AppConstants.TinhTrangGhiChiSo.BinhThuong:
                if (chiSoMoi < chiSoCu)
                    throw new ArgumentException("Chỉ số mới không được nhỏ hơn chỉ số cũ khi đồng hồ hoạt động bình thường.");

                ketQua.SanLuongTieuThu = chiSoMoi - chiSoCu;
                KiemTraDoLech50PhanTram(ketQua, sanLuongBinhQuan3Ky);
                break;

            case AppConstants.TinhTrangGhiChiSo.TranVong:
                if (soChuSoBoDem is not (4 or 5 or 6))
                    throw new ArgumentException("Số chữ số bộ đếm đồng hồ phải là 4, 5 hoặc 6 chữ số.");

                int gioiHanBoDem = (int)Math.Pow(10, soChuSoBoDem);
                if (chiSoCu >= gioiHanBoDem || chiSoMoi >= gioiHanBoDem)
                    throw new ArgumentException($"Chỉ số vượt quá giới hạn bộ đếm {soChuSoBoDem} số ({gioiHanBoDem - 1}).");

                ketQua.SanLuongTieuThu = (gioiHanBoDem - chiSoCu) + chiSoMoi;
                ketQua.CanhBaoBatThuong = true;
                ketQua.ThongBaoCanhBao =
                    $"Đồng hồ {soChuSoBoDem} số tràn vòng ({chiSoCu} -> {chiSoMoi}), sản lượng = {ketQua.SanLuongTieuThu} m³.";
                break;

            case AppConstants.TinhTrangGhiChiSo.Hong:
                ketQua.SanLuongTieuThu = Math.Max(0, sanLuongBinhQuan3Ky);
                ketQua.CanhBaoBatThuong = true;
                ketQua.ThongBaoCanhBao =
                    $"Đồng hồ hỏng - Ấn định theo bình quân 3 kỳ đã duyệt gần nhất = {ketQua.SanLuongTieuThu} m³.";
                break;

            case AppConstants.TinhTrangGhiChiSo.ThayMoi:
                if (phieuThayDongHo == null)
                    throw new InvalidOperationException("Chưa có phiếu Lịch sử thay đồng hồ giữa kỳ cho khách hàng này.");

                int dauCu = chiSoCuDongHoCu ?? chiSoCu;
                if (phieuThayDongHo.ChiSoChotCu < dauCu)
                    throw new ArgumentException("Chỉ số chốt đồng hồ cũ nhỏ hơn chỉ số đầu kỳ của đồng hồ cũ.");
                if (chiSoMoi < phieuThayDongHo.ChiSoDauMoi)
                    throw new ArgumentException($"Chỉ số mới ({chiSoMoi}) không được nhỏ hơn chỉ số khởi tạo đồng hồ mới ({phieuThayDongHo.ChiSoDauMoi}).");

                int sanLuongCu = phieuThayDongHo.ChiSoChotCu - dauCu;
                int sanLuongMoi = chiSoMoi - phieuThayDongHo.ChiSoDauMoi;
                ketQua.SanLuongTieuThu = sanLuongCu + sanLuongMoi;
                ketQua.CanhBaoBatThuong = true;
                ketQua.ThongBaoCanhBao =
                    $"Thay đồng hồ giữa kỳ: ĐH cũ ({sanLuongCu} m³) + ĐH mới ({sanLuongMoi} m³) = {ketQua.SanLuongTieuThu} m³.";
                break;

            case AppConstants.TinhTrangGhiChiSo.VangNha:
                if (chiSoMoi < chiSoCu)
                    throw new ArgumentException("Chỉ số mới không được nhỏ hơn chỉ số cũ.");

                ketQua.SanLuongTieuThu = chiSoMoi - chiSoCu;
                ketQua.CanhBaoBatThuong = true;
                ketQua.ThongBaoCanhBao = "Khách hàng vắng nhà khi ghi chỉ số.";
                break;

            default:
                throw new ArgumentException($"Tình trạng đồng hồ '{tinhTrangDongHo}' không hợp lệ.");
        }

        return ketQua;
    }

    /// <summary>
    /// Tính sản lượng Q kết hợp truy vấn CSDL tự động (sp_TinhSanLuongBinhQuan3Ky &amp; LichSuThayDongHo)
    /// </summary>
    public KetQuaTinhSanLuongDTO TinhSanLuongTuCSDL(
        int maDongHo,
        string maKy,
        string tinhTrangDongHo,
        int chiSoCu,
        int chiSoMoi,
        int soChuSoBoDem = 5)
    {
        int sanLuongBQ3Ky = _tinhTienDal.TinhSanLuongBinhQuan3Ky(maDongHo, maKy);

        LichSuThayDongHoDTO? phieuThay = null;
        int? chiSoCuDongHoCu = null;

        if (tinhTrangDongHo == AppConstants.TinhTrangGhiChiSo.ThayMoi)
        {
            phieuThay = _tinhTienDal.LayThongTinThayDongHoTrongKy(maDongHo, maKy)
                ?? throw new InvalidOperationException($"Không tìm thấy phiếu thay đồng hồ kỳ {maKy} cho đồng hồ mã {maDongHo}.");

            chiSoCuDongHoCu = _tinhTienDal.LayChiSoCuoiCuaDongHoTruocKy(phieuThay.MaDongHoCu, maKy);

            // Nếu đồng hồ mới chưa có lịch sử 3 kỳ thì lấy bình quân 3 kỳ từ đồng hồ cũ
            if (sanLuongBQ3Ky == 0)
            {
                sanLuongBQ3Ky = _tinhTienDal.TinhSanLuongBinhQuan3Ky(phieuThay.MaDongHoCu, maKy);
            }
        }

        return TinhSanLuong(
            tinhTrangDongHo,
            chiSoCu,
            chiSoMoi,
            soChuSoBoDem,
            sanLuongBQ3Ky,
            phieuThay,
            chiSoCuDongHoCu);
    }

    private static void KiemTraDoLech50PhanTram(KetQuaTinhSanLuongDTO ketQua, int sanLuongBinhQuan3Ky)
    {
        if (sanLuongBinhQuan3Ky <= 0)
            return;

        decimal doLech = Math.Abs(ketQua.SanLuongTieuThu - sanLuongBinhQuan3Ky) / (decimal)sanLuongBinhQuan3Ky;
        if (doLech > 0.50m)
        {
            decimal phanTram = Math.Round(doLech * 100m, 1);
            ketQua.CanhBaoBatThuong = true;
            ketQua.ThongBaoCanhBao =
                $"Sản lượng {ketQua.SanLuongTieuThu} m³ lệch {phanTram}% (> 50%) so với TB 3 kỳ trước ({sanLuongBinhQuan3Ky} m³).";
        }
    }

    /// <summary>
    /// Tính tiền nước lũy tiến bậc thang (SinhHoat nhân hệ số H hộ dùng chung) hoặc 1 giá cố định (HanhChinh, SanXuat, KinhDoanh),
    /// cộng thuế VAT (mặc định 5%) và phí BVMT (mặc định 10% trên tiền nước chưa thuế).
    /// </summary>
    public KetQuaTinhTienDTO TinhTienNuoc(
        BangGiaNuocDTO bangGia,
        IReadOnlyList<ChiTietBacGiaDTO> danhSachBacGia,
        string nhomDoiTuong,
        int soHoDungChung,
        int tongSanLuong)
    {
        ArgumentNullException.ThrowIfNull(bangGia);
        if (danhSachBacGia == null || danhSachBacGia.Count == 0)
            throw new InvalidOperationException($"Biểu giá '{bangGia.TenBangGia}' chưa cấu hình bậc giá cho nhóm '{nhomDoiTuong}'.");
        if (tongSanLuong < 0)
            throw new ArgumentException("Tổng sản lượng tiêu thụ không được âm.");
        if (soHoDungChung < 1)
            throw new ArgumentException("Số hộ dùng chung phải lớn hơn hoặc bằng 1.");

        bool laSinhHoat = string.Equals(nhomDoiTuong, AppConstants.NhomDoiTuong.SinhHoat, StringComparison.OrdinalIgnoreCase);
        int heSoHo = laSinhHoat ? soHoDungChung : 1;

        var cacBacSapXep = danhSachBacGia
            .Where(b => string.Equals(b.NhomDoiTuong, nhomDoiTuong, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.BacThu)
            .ToList();

        if (cacBacSapXep.Count == 0)
            throw new InvalidOperationException($"Không tìm thấy đơn giá cho nhóm đối tượng '{nhomDoiTuong}'.");

        var ketQua = new KetQuaTinhTienDTO
        {
            MaBangGia = bangGia.MaBangGia,
            NhomDoiTuongTaiKy = nhomDoiTuong,
            SoHoTaiKy = heSoHo,
            TongSanLuong = tongSanLuong
        };

        // Trường hợp sản lượng = 0 m3: vẫn ghi nhận 1 dòng bậc 1 với sản lượng 0, thành tiền 0
        if (tongSanLuong == 0)
        {
            var bacDau = cacBacSapXep[0];
            ketQua.DanhSachChiTietBac.Add(new ChiTietHoaDonDTO
            {
                BacThu = bacDau.BacThu,
                TuMuc = bacDau.TuMuc * heSoHo,
                DenMuc = bacDau.DenMuc.HasValue ? bacDau.DenMuc.Value * heSoHo : null,
                SanLuongBac = 0,
                DonGiaApDung = bacDau.DonGia,
                ThanhTien = 0m
            });
            return ketQua;
        }

        int sanLuongConLai = tongSanLuong;
        decimal tongTienNuocChuaThue = 0m;

        foreach (var bac in cacBacSapXep)
        {
            if (sanLuongConLai <= 0)
                break;

            int tuMucNhanHeSo = bac.TuMuc * heSoHo;
            int? denMucNhanHeSo = bac.DenMuc.HasValue ? bac.DenMuc.Value * heSoHo : null;

            int sanLuongTrongBac;
            if (!denMucNhanHeSo.HasValue)
            {
                sanLuongTrongBac = sanLuongConLai;
            }
            else
            {
                int dinhMucBac = denMucNhanHeSo.Value - tuMucNhanHeSo;
                if (dinhMucBac <= 0)
                    throw new InvalidOperationException($"Cấu hình bậc {bac.BacThu} không hợp lệ (DenMuc <= TuMuc).");

                sanLuongTrongBac = Math.Min(sanLuongConLai, dinhMucBac);
            }

            if (sanLuongTrongBac > 0)
            {
                decimal thanhTienBac = sanLuongTrongBac * bac.DonGia;
                tongTienNuocChuaThue += thanhTienBac;
                sanLuongConLai -= sanLuongTrongBac;

                ketQua.DanhSachChiTietBac.Add(new ChiTietHoaDonDTO
                {
                    BacThu = bac.BacThu,
                    TuMuc = tuMucNhanHeSo,
                    DenMuc = denMucNhanHeSo,
                    SanLuongBac = sanLuongTrongBac,
                    DonGiaApDung = bac.DonGia,
                    ThanhTien = thanhTienBac
                });
            }
        }

        decimal tienVat = Math.Round(
            tongTienNuocChuaThue * (bangGia.TyLeVAT / 100m),
            0,
            MidpointRounding.AwayFromZero);

        decimal tienPhiBvmt = Math.Round(
            tongTienNuocChuaThue * (bangGia.TyLePhiBVMT / 100m),
            0,
            MidpointRounding.AwayFromZero);

        ketQua.TienNuocChuaThue = tongTienNuocChuaThue;
        ketQua.TienVAT = tienVat;
        ketQua.TienPhiBVMT = tienPhiBvmt;
        ketQua.TongTien = tongTienNuocChuaThue + tienVat + tienPhiBvmt;

        return ketQua;
    }

    /// <summary>
    /// Tính tiền nước trực tiếp theo biểu giá đang áp dụng trong CSDL (hỗ trợ gọi bên trong SqlTransaction khi phát hành hóa đơn)
    /// </summary>
    public KetQuaTinhTienDTO TinhTienTheoBangGiaDangApDung(
        string nhomDoiTuong,
        int soHoDungChung,
        int tongSanLuong,
        SqlConnection? conn = null,
        SqlTransaction? trans = null)
    {
        BangGiaNuocDTO bangGia = _tinhTienDal.LayBangGiaDangApDung(conn, trans)
            ?? throw new InvalidOperationException("Hệ thống chưa có Bảng giá nước nào được bật trạng thái Đang áp dụng.");

        List<ChiTietBacGiaDTO> chiTietBac = _tinhTienDal.LayChiTietBacGia(bangGia.MaBangGia, nhomDoiTuong, conn, trans);
        return TinhTienNuoc(bangGia, chiTietBac, nhomDoiTuong, soHoDungChung, tongSanLuong);
    }
}
