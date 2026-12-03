using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ quản lý Bảng giá nước &amp; Chi tiết bậc giá (bọc SqlTransaction + ghi NhatKyHeThong)
/// </summary>
public class BangGiaNuocBLL
{
    private readonly BangGiaNuocDAL _bangGiaDal = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    public List<BangGiaNuocDTO> LayDanhSachBangGia() => _bangGiaDal.LayDanhSachBangGia();

    public List<ChiTietBacGiaDTO> LayChiTietTheoBangGia(int maBangGia) =>
        _bangGiaDal.LayChiTietTheoBangGia(maBangGia);

    public bool KiemTraDaPhatSinhHoaDon(int maBangGia) =>
        _bangGiaDal.KiemTraDaPhatSinhHoaDon(maBangGia);

    /// <summary>
    /// Tạo bộ bậc giá mặc định chuẩn 4 bậc Sinh hoạt + 3 nhóm Phi sinh hoạt để Admin dễ chỉnh sửa khi thêm biểu giá mới
    /// </summary>
    public List<ChiTietBacGiaDTO> TaoDanhSachBacMacDinh() =>
    [
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 1, TuMuc = 0, DenMuc = 10, DonGia = 8500 },
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 2, TuMuc = 10, DenMuc = 20, DonGia = 9900 },
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 3, TuMuc = 20, DenMuc = 30, DonGia = 16000 },
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.SinhHoat, BacThu = 4, TuMuc = 30, DenMuc = null, DonGia = 27000 },
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.HanhChinh, BacThu = 1, TuMuc = 0, DenMuc = null, DonGia = 13500 },
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.SanXuat, BacThu = 1, TuMuc = 0, DenMuc = null, DonGia = 16000 },
        new() { NhomDoiTuong = AppConstants.NhomDoiTuong.KinhDoanh, BacThu = 1, TuMuc = 0, DenMuc = null, DonGia = 29000 }
    ];

    public int ThemBangGiaMoi(BangGiaNuocDTO bg, List<ChiTietBacGiaDTO> danhSachBac)
    {
        if (string.IsNullOrWhiteSpace(bg.TenBangGia))
            throw new ArgumentException("Tên bảng giá nước không được để trống.");
        if (bg.TyLeVAT < 0 || bg.TyLeVAT > 100)
            throw new ArgumentException("Tỷ lệ thuế VAT phải nằm trong khoảng 0% – 100%.");
        if (bg.TyLePhiBVMT < 0 || bg.TyLePhiBVMT > 100)
            throw new ArgumentException("Tỷ lệ phí BVMT phải nằm trong khoảng 0% – 100%.");
        if (danhSachBac == null || danhSachBac.Count == 0)
            throw new ArgumentException("Danh sách bậc giá không được để trống.");

        foreach (var ct in danhSachBac)
        {
            if (ct.DonGia <= 0)
                throw new ArgumentException($"Đơn giá bậc {ct.BacThu} ({ct.TenNhomDoiTuong}) phải lớn hơn 0.");
            if (ct.DenMuc.HasValue && ct.DenMuc.Value <= ct.TuMuc)
                throw new ArgumentException($"Khoảng mức bậc {ct.BacThu} ({ct.TenNhomDoiTuong}) không hợp lệ.");
        }

        return DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            int maBangGiaMoi = _bangGiaDal.ThemBangGia(conn, trans, bg);
            foreach (var ct in danhSachBac)
            {
                ct.MaBangGia = maBangGiaMoi;
                _bangGiaDal.ThemChiTietBacGia(conn, trans, ct);
            }

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "THEM_BANGGIA",
                "BangGiaNuoc",
                maBangGiaMoi.ToString(),
                $"Tạo bảng giá '{bg.TenBangGia}' (VAT {bg.TyLeVAT}%, BVMT {bg.TyLePhiBVMT}%, Đang áp dụng={bg.DangApDung})");

            return maBangGiaMoi;
        });
    }

    public void CapNhatDonGiaCacBac(int maBangGia, BangGiaNuocDTO? thongTinChung, List<ChiTietBacGiaDTO> danhSachBacCapNhat)
    {
        BangGiaNuocDTO bg = _bangGiaDal.LayTheoMa(maBangGia)
            ?? throw new InvalidOperationException("Không tìm thấy bảng giá cần cập nhật.");

        if (_bangGiaDal.KiemTraDaPhatSinhHoaDon(maBangGia))
        {
            throw new InvalidOperationException(
                "Bảng giá này đã tồn tại trong bảng Hóa đơn nên bị vô hiệu hóa sửa/xóa (UC-04). " +
                "Vui lòng tạo đợt Bảng giá mới và bấm Kích hoạt áp dụng!");
        }

        if (thongTinChung != null)
        {
            if (string.IsNullOrWhiteSpace(thongTinChung.TenBangGia))
                throw new ArgumentException("Tên bảng giá không được để trống.");
            if (thongTinChung.TyLeVAT < 0 || thongTinChung.TyLeVAT > 100)
                throw new ArgumentException("Tỷ lệ thuế VAT phải từ 0% đến 100%.");
            if (thongTinChung.TyLePhiBVMT < 0 || thongTinChung.TyLePhiBVMT > 100)
                throw new ArgumentException("Tỷ lệ phí BVMT phải từ 0% đến 100%.");
            thongTinChung.MaBangGia = maBangGia;
        }

        foreach (var ct in danhSachBacCapNhat)
        {
            if (ct.DonGia <= 0)
                throw new ArgumentException($"Đơn giá bậc {ct.BacThu} ({ct.TenNhomDoiTuong}) phải lớn hơn 0.");
        }

        DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            if (thongTinChung != null)
            {
                _bangGiaDal.CapNhatThongTinBangGia(conn, trans, thongTinChung);
            }

            foreach (var ct in danhSachBacCapNhat)
            {
                _bangGiaDal.CapNhatDonGiaChiTiet(conn, trans, ct.MaChiTiet, ct.DonGia);
            }

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "SUA_BANGGIA",
                "BangGiaNuoc",
                maBangGia.ToString(),
                $"Cập nhật biểu giá '{thongTinChung?.TenBangGia ?? bg.TenBangGia}'.");
        });
    }

    public void XoaBangGia(int maBangGia)
    {
        BangGiaNuocDTO bg = _bangGiaDal.LayTheoMa(maBangGia)
            ?? throw new InvalidOperationException("Không tìm thấy bảng giá cần xóa.");

        if (_bangGiaDal.KiemTraDaPhatSinhHoaDon(maBangGia))
        {
            throw new InvalidOperationException(
                "Bảng giá này đã tồn tại trong bảng Hóa đơn nên bị vô hiệu hóa sửa/xóa (UC-04). " +
                "Vui lòng tạo đợt Bảng giá mới nếu cần thay đổi biểu giá!");
        }

        if (bg.DangApDung)
        {
            throw new InvalidOperationException("Không thể xóa bảng giá đang được kích hoạt áp dụng. Vui lòng kích hoạt bảng giá khác trước!");
        }

        DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            _bangGiaDal.XoaBangGiaChuaPhatSinhHoaDon(conn, trans, maBangGia);
            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "XOA_BANGGIA",
                "BangGiaNuoc",
                maBangGia.ToString(),
                $"Xóa bảng giá nháp chưa phát sinh hóa đơn '{bg.TenBangGia}'.");
        });
    }

    public void KichHoatApDung(int maBangGia)
    {
        BangGiaNuocDTO bg = _bangGiaDal.LayTheoMa(maBangGia)
            ?? throw new InvalidOperationException("Không tìm thấy bảng giá cần kích hoạt.");

        if (bg.DangApDung)
            return;

        DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            _bangGiaDal.KichHoatBangGia(conn, trans, maBangGia);
            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "AP_DUNG_BANGGIA",
                "BangGiaNuoc",
                maBangGia.ToString(),
                $"Kích hoạt áp dụng biểu giá '{bg.TenBangGia}' (Hiệu lực: {bg.NgayHieuLuc:dd/MM/yyyy}).");
        });
    }
}
