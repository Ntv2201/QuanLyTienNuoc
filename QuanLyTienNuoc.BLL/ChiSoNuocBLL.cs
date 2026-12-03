using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ Ghi chỉ số nước theo tuyến (hỗ trợ tự động tính sản lượng Q) và Duyệt chỉ số nước của Kế toán
/// </summary>
public class ChiSoNuocBLL
{
    private readonly ChiSoNuocDAL _chiSoDal = new();
    private readonly TuyenDocDAL _tuyenDocDal = new();
    private readonly KyGhiChiSoDAL _kyDal = new();
    private readonly TinhTienNuocDAL _tinhTienDal = new();
    private readonly TinhTienNuocBLL _tinhTienBll = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    /// <summary>
    /// Nhân viên GhiChiSo chỉ xem được các tuyến được gán MaNVPhuTrach; Admin/KeToan xem toàn bộ tuyến hoạt động
    /// </summary>
    public List<TuyenDocDTO> LayTuyenDocTheoQuyenNguoiDung()
    {
        var user = UserSession.CurrentUser
            ?? throw new UnauthorizedAccessException("Chưa đăng nhập hệ thống.");

        if (UserSession.IsGhiChiSo)
            return _tuyenDocDal.LayDanhSach(tuKhoa: null, maNVPhuTrach: user.MaND, trangThai: true);

        return _tuyenDocDal.LayDanhSach(tuKhoa: null, maNVPhuTrach: null, trangThai: true);
    }

    public List<DongGhiChiSoDTO> LayBangGhiSoTheoTuyen(string maKy, string maTuyen)
    {
        if (string.IsNullOrWhiteSpace(maKy))
            throw new ArgumentException("Vui lòng chọn Kỳ ghi chỉ số.");
        if (string.IsNullOrWhiteSpace(maTuyen))
            throw new ArgumentException("Vui lòng chọn Tuyến đọc.");

        return _chiSoDal.LayDanhSachGhiSoTheoTuyen(maKy, maTuyen);
    }

    /// <summary>
    /// Tính toán tức thời Sản lượng tiêu thụ &amp; Cờ cảnh báo cho 1 dòng nhập trên lưới frmGhiChiSo
    /// </summary>
    public KetQuaTinhSanLuongDTO TinhSanLuongChoDongNhap(DongGhiChiSoDTO dong)
    {
        ArgumentNullException.ThrowIfNull(dong);

        // Nếu đồng hồ hỏng hoặc vắng nhà mà chưa điền ChiSoMoi thì tự gán ChiSoMoi = ChiSoCu
        if (dong.TinhTrangDongHo is AppConstants.TinhTrangGhiChiSo.Hong or AppConstants.TinhTrangGhiChiSo.VangNha &&
            !dong.ChiSoMoi.HasValue)
        {
            dong.ChiSoMoi = dong.ChiSoCu;
        }

        if (!dong.ChiSoMoi.HasValue)
            throw new ArgumentException($"Vui lòng nhập Chỉ số mới cho khách hàng {dong.MaKH} ({dong.TenKhachHang}).");

        if (dong.TinhTrangDongHo == AppConstants.TinhTrangGhiChiSo.Hong)
        {
            dong.ChiSoMoi = dong.ChiSoCu;
        }

        KetQuaTinhSanLuongDTO kq = _tinhTienBll.TinhSanLuongTuCSDL(
            dong.MaDongHo,
            dong.MaKy,
            dong.TinhTrangDongHo,
            dong.ChiSoCu,
            dong.ChiSoMoi.Value,
            dong.SoChuSoBoDem);

        dong.SanLuongTieuThu = kq.SanLuongTieuThu;
        dong.CanhBaoBatThuong = kq.CanhBaoBatThuong;

        // Tự động gợi ý ghi chú cảnh báo nếu người ghi chưa nhập ghi chú
        if (kq.CanhBaoBatThuong && string.IsNullOrWhiteSpace(dong.GhiChu) && !string.IsNullOrWhiteSpace(kq.ThongBaoCanhBao))
        {
            dong.GhiChu = kq.ThongBaoCanhBao;
        }

        return kq;
    }

    /// <summary>
    /// Lưu nhanh 1 dòng chỉ số ngay khi nhấn Enter trên lưới
    /// </summary>
    public int LuuMotDongChiSo(DongGhiChiSoDTO dong)
    {
        int maNVGhi = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        KiemTraKyDangMo(dong.MaKy);

        if (dong.DaDuyet)
            throw new InvalidOperationException($"Chỉ số của khách hàng {dong.MaKH} đã được Kế toán duyệt, không thể sửa đổi.");

        KetQuaTinhSanLuongDTO kq = TinhSanLuongChoDongNhap(dong);

        var dto = new ChiSoNuocDTO
        {
            MaKy = dong.MaKy,
            MaDongHo = dong.MaDongHo,
            ChiSoCu = dong.ChiSoCu,
            ChiSoMoi = dong.ChiSoMoi!.Value,
            SanLuongTieuThu = kq.SanLuongTieuThu,
            TinhTrangDongHo = dong.TinhTrangDongHo,
            CanhBaoBatThuong = kq.CanhBaoBatThuong,
            MaNVGhi = maNVGhi,
            GhiChu = dong.GhiChu
        };

        int maChiSo = _chiSoDal.LuuHoacCapNhatChiSo(dto);
        dong.MaChiSo = maChiSo;
        dong.TrangThaiDuyet = AppConstants.TrangThaiDuyet.ChoDuyet;
        return maChiSo;
    }

    /// <summary>
    /// Lưu toàn bộ các dòng đã nhập chỉ số trên tuyến trong 1 SqlTransaction
    /// </summary>
    public int LuuBangChiSoToanTuyen(string maKy, string maTuyen, IEnumerable<DongGhiChiSoDTO> danhSachDong)
    {
        int maNVGhi = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        KiemTraKyDangMo(maKy);

        var cacDongCanLuu = danhSachDong
            .Where(d => !d.DaDuyet && (d.ChiSoMoi.HasValue || d.TinhTrangDongHo == AppConstants.TinhTrangGhiChiSo.Hong))
            .ToList();

        if (cacDongCanLuu.Count == 0)
            throw new ArgumentException("Chưa có dòng dữ liệu chỉ số mới nào (chưa duyệt) cần lưu.");

        var danhSachDtoHopLe = new List<(DongGhiChiSoDTO Source, ChiSoNuocDTO Entity)>(cacDongCanLuu.Count);
        foreach (var dong in cacDongCanLuu)
        {
            KetQuaTinhSanLuongDTO kq = TinhSanLuongChoDongNhap(dong);
            danhSachDtoHopLe.Add((dong, new ChiSoNuocDTO
            {
                MaKy = maKy,
                MaDongHo = dong.MaDongHo,
                ChiSoCu = dong.ChiSoCu,
                ChiSoMoi = dong.ChiSoMoi!.Value,
                SanLuongTieuThu = kq.SanLuongTieuThu,
                TinhTrangDongHo = dong.TinhTrangDongHo,
                CanhBaoBatThuong = kq.CanhBaoBatThuong,
                MaNVGhi = maNVGhi,
                GhiChu = dong.GhiChu
            }));
        }

        int soDongDaLuu = DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            int count = 0;
            foreach (var (src, entity) in danhSachDtoHopLe)
            {
                int id = _chiSoDal.LuuHoacCapNhatChiSo(entity, conn, trans);
                src.MaChiSo = id;
                src.TrangThaiDuyet = AppConstants.TrangThaiDuyet.ChoDuyet;
                count++;
            }

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "GHI_CHI_SO",
                "ChiSoNuoc",
                $"{maKy}:{maTuyen}",
                $"Lưu {count} bản ghi chỉ số nước tuyến {maTuyen} kỳ {maKy}.",
                maNVGhi);

            return count;
        });

        return soDongDaLuu;
    }

    // ---------------- NGHIỆP VỤ DUYỆT CHỈ SỐ CỦA KẾ TOÁN ----------------

    public List<ChiSoNuocDTO> LayDanhSachDuyet(
        string maKy,
        string? maTuyen = null,
        string? trangThaiDuyet = null,
        bool chiXemBatThuong = false,
        string? tuKhoa = null)
    {
        if (string.IsNullOrWhiteSpace(maKy))
            return new List<ChiSoNuocDTO>();

        return _chiSoDal.LayDanhSachChiSo(maKy, maTuyen, trangThaiDuyet, chiXemBatThuong, tuKhoa);
    }

    public (List<ChiSoNuocDTO> LichSu3Ky, int SanLuongBQ3Ky, LichSuThayDongHoDTO? PhieuThayDongHo)
        LayThongTinDoiChieu(ChiSoNuocDTO chiSoHienTai)
    {
        var lichSu = string.IsNullOrWhiteSpace(chiSoHienTai.MaKH)
            ? new List<ChiSoNuocDTO>()
            : _chiSoDal.LayLichSu3KyGanNhatTheoKhachHang(chiSoHienTai.MaKH, chiSoHienTai.MaKy);

        int bq3Ky = _tinhTienDal.TinhSanLuongBinhQuan3Ky(chiSoHienTai.MaDongHo, chiSoHienTai.MaKy);
        LichSuThayDongHoDTO? phieuThay = _tinhTienDal.LayThongTinThayDongHoTrongKy(chiSoHienTai.MaDongHo, chiSoHienTai.MaKy);

        if (bq3Ky == 0 && phieuThay != null)
        {
            bq3Ky = _tinhTienDal.TinhSanLuongBinhQuan3Ky(phieuThay.MaDongHoCu, chiSoHienTai.MaKy);
        }

        return (lichSu, bq3Ky, phieuThay);
    }

    public void CapNhatGhiChuChiSo(int maChiSo, string? ghiChuMoi)
    {
        if (maChiSo <= 0)
            throw new ArgumentException("Mã chỉ số không hợp lệ.");

        if (!_chiSoDal.CapNhatGhiChuChiSo(maChiSo, ghiChuMoi))
            throw new InvalidOperationException("Không thể lưu ghi chú chỉ số.");
    }

    /// <summary>
    /// UC-10: Kế toán hiệu chỉnh ChiSoMoi / SanLuongTieuThu trước khi duyệt và bắt buộc ghi NhatKyHeThong ('SUA_CHISO')
    /// </summary>
    public void HieuChinhChiSoTruocDuyet(
        int maChiSo,
        int chiSoMoi,
        int sanLuongMoi,
        string tinhTrangMoi,
        string? ghiChuMoi)
    {
        int maNV = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        ChiSoNuocDTO cs = _chiSoDal.LayTheoMa(maChiSo)
            ?? throw new InvalidOperationException("Không tìm thấy bản ghi chỉ số cần hiệu chỉnh.");

        if (cs.TrangThaiDuyet == AppConstants.TrangThaiDuyet.DaDuyet)
        {
            throw new InvalidOperationException(
                "Bản ghi chỉ số đã ở trạng thái 'Đã duyệt'. Nếu cần hiệu chỉnh lại, vui lòng bấm nút 'Bỏ duyệt' trước!");
        }

        if (chiSoMoi < 0)
            throw new ArgumentException("Chỉ số mới không được âm.");
        if (sanLuongMoi < 0)
            throw new ArgumentException("Sản lượng tiêu thụ không được âm.");
        if (tinhTrangMoi == AppConstants.TinhTrangGhiChiSo.BinhThuong && chiSoMoi < cs.ChiSoCu)
            throw new ArgumentException("Chỉ số mới không được nhỏ hơn chỉ số cũ khi trạng thái là Bình thường.");

        int bq3Ky = _tinhTienDal.TinhSanLuongBinhQuan3Ky(cs.MaDongHo, cs.MaKy);
        bool canhBao = tinhTrangMoi != AppConstants.TinhTrangGhiChiSo.BinhThuong ||
                       (bq3Ky > 0 && Math.Abs(sanLuongMoi - bq3Ky) / (decimal)bq3Ky > 0.50m);

        DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            if (!_chiSoDal.HieuChinhChiSoChoDuyet(conn, trans, maChiSo, chiSoMoi, sanLuongMoi, tinhTrangMoi, canhBao, ghiChuMoi))
                throw new InvalidOperationException("Không thể lưu hiệu chỉnh chỉ số.");

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "SUA_CHISO",
                "ChiSoNuoc",
                maChiSo.ToString(),
                $"Hiệu chỉnh chỉ số KH {cs.MaKH} kỳ {cs.MaKy}: CS mới {cs.ChiSoMoi}->{chiSoMoi}, SL {cs.SanLuongTieuThu}->{sanLuongMoi} m³, TT {cs.TinhTrangDongHo}->{tinhTrangMoi}.",
                maNV);
        });
    }

    public void DuyetLeChiSo(
        int maChiSo,
        string? ghiChuCapNhat = null,
        int? chiSoMoiHieuChinh = null,
        int? sanLuongHieuChinh = null,
        string? tinhTrangHieuChinh = null)
    {
        int maNVDuyet = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        ChiSoNuocDTO cs = _chiSoDal.LayTheoMa(maChiSo)
            ?? throw new InvalidOperationException("Không tìm thấy bản ghi chỉ số cần duyệt.");

        if (cs.TrangThaiDuyet == AppConstants.TrangThaiDuyet.DaDuyet)
            throw new InvalidOperationException("Bản ghi chỉ số này đã được duyệt trước đó.");

        int csMoiFinal = chiSoMoiHieuChinh ?? cs.ChiSoMoi;
        int slFinal = sanLuongHieuChinh ?? cs.SanLuongTieuThu;
        string ttFinal = string.IsNullOrWhiteSpace(tinhTrangHieuChinh) ? cs.TinhTrangDongHo : tinhTrangHieuChinh;

        bool coThayDoiSoLieu = csMoiFinal != cs.ChiSoMoi ||
                               slFinal != cs.SanLuongTieuThu ||
                               !string.Equals(ttFinal, cs.TinhTrangDongHo, StringComparison.OrdinalIgnoreCase);

        if (coThayDoiSoLieu)
        {
            HieuChinhChiSoTruocDuyet(maChiSo, csMoiFinal, slFinal, ttFinal, ghiChuCapNhat);
        }

        if (!_chiSoDal.DuyetChiSo(maChiSo, maNVDuyet, ghiChuCapNhat))
            throw new InvalidOperationException("Duyệt chỉ số thất bại.");

        _nhatKyBll.GhiLog(
            "DUYET_CHI_SO",
            "ChiSoNuoc",
            maChiSo.ToString(),
            $"Duyệt chỉ số kỳ {cs.MaKy} của KH {cs.MaKH} ({cs.TenKhachHang}), Sản lượng={slFinal} m³.");
    }

    /// <summary>
    /// UC-10: Bỏ duyệt trả về ChoDuyet (chặn tuyệt đối nếu MaChiSo đã có hóa đơn hiệu lực TrangThaiThanhToan &lt;&gt; 'DaHuy')
    /// </summary>
    public void BoDuyetChiSo(int maChiSo)
    {
        int maNV = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        ChiSoNuocDTO cs = _chiSoDal.LayTheoMa(maChiSo)
            ?? throw new InvalidOperationException("Không tìm thấy bản ghi chỉ số.");

        if (cs.TrangThaiDuyet != AppConstants.TrangThaiDuyet.DaDuyet)
            throw new InvalidOperationException("Bản ghi chỉ số này đang ở trạng thái Chờ duyệt.");

        DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            string? maHoaDonHieuLuc = _chiSoDal.LayMaHoaDonHieuLucCuaChiSo(conn, trans, maChiSo);
            if (!string.IsNullOrWhiteSpace(maHoaDonHieuLuc))
            {
                throw new InvalidOperationException(
                    $"Không thể Bỏ duyệt chỉ số này vì đã phát sinh Hóa đơn hiệu lực '{maHoaDonHieuLuc}' (TrangThaiThanhToan <> 'DaHuy')!\r\n" +
                    "Nếu bắt buộc phải sửa lại chỉ số, vui lòng hủy hóa đơn đó (khi chưa thu tiền) trước.");
            }

            if (!_chiSoDal.BoDuyetChiSo(conn, trans, maChiSo))
                throw new InvalidOperationException("Không thể bỏ duyệt bản ghi chỉ số.");

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "BO_DUYET_CHISO",
                "ChiSoNuoc",
                maChiSo.ToString(),
                $"Bỏ duyệt chỉ số kỳ {cs.MaKy} của KH {cs.MaKH} ({cs.TenKhachHang}), trả về trạng thái ChoDuyet.",
                maNV);
        });
    }

    public int DuyetHangLoat(string maKy, IReadOnlyList<int> danhSachMaChiSo)
    {
        int maNVDuyet = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        if (danhSachMaChiSo == null || danhSachMaChiSo.Count == 0)
            throw new ArgumentException("Không có bản ghi Chờ duyệt nào trong danh sách để duyệt hàng loạt.");

        return DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            int count = 0;
            foreach (int id in danhSachMaChiSo)
            {
                if (_chiSoDal.DuyetChiSo(id, maNVDuyet, null, conn, trans))
                    count++;
            }

            if (count > 0)
            {
                _nhatKyBll.GhiLogTrongTransaction(
                    conn,
                    trans,
                    "DUYET_HANG_LOAT",
                    "ChiSoNuoc",
                    maKy,
                    $"Duyệt hàng loạt {count} bản ghi chỉ số nước kỳ {maKy}.",
                    maNVDuyet);
            }

            return count;
        });
    }

    private void KiemTraKyDangMo(string maKy)
    {
        KyGhiChiSoDTO ky = _kyDal.LayTheoMa(maKy)
            ?? throw new InvalidOperationException($"Không tìm thấy kỳ ghi chỉ số '{maKy}'.");

        if (ky.TrangThaiKy != AppConstants.TrangThaiKy.DangMo)
            throw new InvalidOperationException($"Kỳ ghi chỉ số '{maKy}' đã chốt sổ (DaChot), không được phép nhập hoặc sửa chỉ số.");
    }
}
