using System.Data;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ Tính tiền - Phát hành Hóa đơn hàng loạt (bọc SqlTransaction + Snapshot + ChiTietHoaDon)
/// và Hủy hóa đơn khi trạng thái là ChuaThu
/// </summary>
public class HoaDonBLL
{
    private readonly HoaDonDAL _hoaDonDal = new();
    private readonly TinhTienNuocDAL _tinhTienDal = new();
    private readonly TinhTienNuocBLL _tinhTienBll = new();
    private readonly NhatKyBLL _nhatKyBll = new();

    public List<HoaDonDTO> LayDanhSachHoaDon(
        string? maKy = null,
        string? maTuyen = null,
        string? trangThaiThanhToan = null,
        string? tuKhoa = null)
    {
        return _hoaDonDal.LayDanhSachHoaDon(maKy, maTuyen, trangThaiThanhToan, tuKhoa);
    }

    public (HoaDonDTO HoaDon, List<ChiTietHoaDonDTO> ChiTietBac) LayHoaDonKemChiTiet(string maHoaDon)
    {
        if (string.IsNullOrWhiteSpace(maHoaDon))
            throw new ArgumentException("Mã hóa đơn không hợp lệ.");

        HoaDonDTO hd = _hoaDonDal.LayTheoMa(maHoaDon)
            ?? throw new InvalidOperationException($"Không tìm thấy hóa đơn '{maHoaDon}'.");

        List<ChiTietHoaDonDTO> chiTiet = _hoaDonDal.LayChiTietHoaDon(maHoaDon);
        return (hd, chiTiet);
    }

    public int DemChiSoChoPhatHanhHoaDon(string maKy, string? maTuyen = null)
    {
        if (string.IsNullOrWhiteSpace(maKy))
            return 0;

        DataTable dt = _hoaDonDal.LayChiSoDaDuyetChuaLapHoaDon(maKy, maTuyen);
        return dt.Rows.Count;
    }

    /// <summary>
    /// Tính tiền &amp; Phát hành hóa đơn hàng loạt cho toàn bộ chỉ số DaDuyet chưa có hóa đơn trong kỳ
    /// </summary>
    public (int SoHoaDonPhatHanh, decimal TongTienPhatHanh) PhatHanhHoaDonHangLoat(string maKy, string? maTuyen = null)
    {
        if (string.IsNullOrWhiteSpace(maKy))
            throw new ArgumentException("Vui lòng chọn Kỳ ghi chỉ số cần phát hành hóa đơn.");

        int maNVLap = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        return DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            BangGiaNuocDTO bangGia = _tinhTienDal.LayBangGiaDangApDung(conn, trans)
                ?? throw new InvalidOperationException("Chưa có Bảng giá nước nào được bật trạng thái Đang áp dụng. Vui lòng liên hệ Admin cấu hình bảng giá.");

            DataTable dtChoLap = _hoaDonDal.LayChiSoDaDuyetChuaLapHoaDon(maKy, maTuyen, conn, trans);
            if (dtChoLap.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    $"Không có bản ghi chỉ số 'Đã duyệt' nào chưa lập hóa đơn trong kỳ {maKy}" +
                    (string.IsNullOrWhiteSpace(maTuyen) ? "." : $" (Tuyến {maTuyen})."));
            }

            // Cache bậc giá của 4 nhóm đối tượng trong bộ nhớ để không phải query lặp lại trên từng khách hàng
            var cacheBacGia = new Dictionary<string, List<ChiTietBacGiaDTO>>(StringComparer.OrdinalIgnoreCase);
            foreach (string nhom in new[]
                     {
                         AppConstants.NhomDoiTuong.SinhHoat,
                         AppConstants.NhomDoiTuong.HanhChinh,
                         AppConstants.NhomDoiTuong.SanXuat,
                         AppConstants.NhomDoiTuong.KinhDoanh
                     })
            {
                cacheBacGia[nhom] = _tinhTienDal.LayChiTietBacGia(bangGia.MaBangGia, nhom, conn, trans);
            }

            string prefix = "HD" + maKy.Trim().Replace("-", "");
            int nextSeq = _hoaDonDal.LaySoThuTuHoaDonTiepTheo(conn, trans, prefix);

            int soHoaDon = 0;
            decimal tongTienKy = 0m;

            foreach (DataRow row in dtChoLap.Rows)
            {
                int maChiSo = Convert.ToInt32(row["MaChiSo"]);
                string maKH = row["MaKH"].ToString()!;
                string nhomDoiTuong = row["NhomDoiTuong"].ToString()!;
                int soHoDungChung = Convert.ToInt32(row["SoHoDungChung"]);
                int sanLuong = Convert.ToInt32(row["SanLuongTieuThu"]);

                if (!cacheBacGia.TryGetValue(nhomDoiTuong, out var dsBac) || dsBac.Count == 0)
                    throw new InvalidOperationException($"Bảng giá hiện hành chưa cấu hình đơn giá cho nhóm '{nhomDoiTuong}'.");

                KetQuaTinhTienDTO ketQua = _tinhTienBll.TinhTienNuoc(
                    bangGia,
                    dsBac,
                    nhomDoiTuong,
                    soHoDungChung,
                    sanLuong);

                string maHoaDonMoi = $"{prefix}{nextSeq:D4}";
                nextSeq++;

                var hd = new HoaDonDTO
                {
                    MaHoaDon = maHoaDonMoi,
                    MaChiSo = maChiSo,
                    MaKy = maKy.Trim(),
                    MaKH = maKH,
                    MaBangGia = bangGia.MaBangGia,
                    NhomDoiTuongTaiKy = ketQua.NhomDoiTuongTaiKy,
                    SoHoTaiKy = ketQua.SoHoTaiKy,
                    TongSanLuong = ketQua.TongSanLuong,
                    TienNuocChuaThue = ketQua.TienNuocChuaThue,
                    TienVAT = ketQua.TienVAT,
                    TienPhiBVMT = ketQua.TienPhiBVMT,
                    TongTien = ketQua.TongTien,
                    TrangThaiThanhToan = AppConstants.TrangThaiHoaDon.ChuaThu,
                    MaNVLap = maNVLap
                };

                _hoaDonDal.ThemHoaDon(conn, trans, hd);

                foreach (var bac in ketQua.DanhSachChiTietBac)
                {
                    bac.MaHoaDon = maHoaDonMoi;
                    _hoaDonDal.ThemChiTietHoaDon(conn, trans, bac);
                }

                soHoaDon++;
                tongTienKy += ketQua.TongTien;
            }

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "PHAT_HANH_HD",
                "KyGhiChiSo",
                maKy.Trim(),
                $"Phát hành hàng loạt {soHoaDon} hóa đơn kỳ {maKy} (Tổng phát sinh: {tongTienKy:N0} đ).",
                maNVLap);

            return (soHoaDon, tongTienKy);
        });
    }

    /// <summary>
    /// Hủy hóa đơn khi trạng thái là ChuaThu (chặn tuyệt đối nếu DaThu) và lưu LyDoHuy + NhatKyHeThong
    /// </summary>
    public void HuyHoaDon(string maHoaDon, string lyDoHuy)
    {
        if (string.IsNullOrWhiteSpace(maHoaDon))
            throw new ArgumentException("Vui lòng chọn hóa đơn cần hủy.");
        if (string.IsNullOrWhiteSpace(lyDoHuy) || lyDoHuy.Trim().Length < 5)
            throw new ArgumentException("Vui lòng nhập Lý do hủy hóa đơn rõ ràng (ít nhất 5 ký tự).");

        int maNV = UserSession.CurrentUser?.MaND
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập hết hạn.");

        DatabaseHelper.ExecuteInTransaction((conn, trans) =>
        {
            // UC-12: Khóa dòng bằng SELECT TrangThaiThanhToan FROM HoaDon WITH (UPDLOCK, ROWLOCK) kiểm tra lại trên SQL Server
            string? trangThaiTrenServer = _hoaDonDal.LayTrangThaiKhoaCapNhat(conn, trans, maHoaDon)
                ?? throw new InvalidOperationException($"Không tìm thấy hóa đơn '{maHoaDon}'.");

            if (trangThaiTrenServer == AppConstants.TrangThaiHoaDon.DaThu)
            {
                throw new InvalidOperationException(
                    $"Hóa đơn '{maHoaDon}' vừa được thu tiền trên hệ thống (DaThu) nên TUYỆT ĐỐI không được phép hủy!");
            }

            if (trangThaiTrenServer == AppConstants.TrangThaiHoaDon.DaHuy)
            {
                throw new InvalidOperationException($"Hóa đơn '{maHoaDon}' đã bị hủy trước đó.");
            }

            HoaDonDTO hd = _hoaDonDal.LayTheoMa(maHoaDon, conn, trans)!;

            if (!_hoaDonDal.HuyHoaDon(conn, trans, maHoaDon, lyDoHuy.Trim()))
                throw new InvalidOperationException("Không thể hủy hóa đơn (trạng thái hóa đơn đã thay đổi).");

            _nhatKyBll.GhiLogTrongTransaction(
                conn,
                trans,
                "HUY_HOA_DON",
                "HoaDon",
                maHoaDon.Trim(),
                $"Hủy hóa đơn {maHoaDon} của KH {hd.MaKH} ({hd.TenKhachHang}), số tiền {hd.TongTien:N0} đ. Lý do: {lyDoHuy.Trim()}",
                maNV);
        });
    }
}
