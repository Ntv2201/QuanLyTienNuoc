using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DAL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Nghiệp vụ quản lý Nhật ký hệ thống (Audit Log)
/// </summary>
public class NhatKyBLL
{
    private readonly NhatKyDAL _nhatKyDal = new();

    public void GhiLog(string hanhDong, string bangTacDong, string? maBanGhi, string? noiDungChiTiet, int? maND = null)
    {
        int userId = maND ?? UserSession.CurrentUser?.MaND ?? 0;
        if (userId <= 0)
            return;

        _nhatKyDal.GhiNhatKy(new NhatKyHeThongDTO
        {
            MaND = userId,
            HanhDong = hanhDong.Trim(),
            BangTacDong = bangTacDong.Trim(),
            MaBanGhi = maBanGhi?.Trim(),
            NoiDungChiTiet = noiDungChiTiet?.Trim()
        });
    }

    public void GhiLogTrongTransaction(
        SqlConnection conn,
        SqlTransaction trans,
        string hanhDong,
        string bangTacDong,
        string? maBanGhi,
        string? noiDungChiTiet,
        int? maND = null)
    {
        int userId = maND ?? UserSession.CurrentUser?.MaND
            ?? throw new InvalidOperationException("Chưa xác định người dùng thực hiện giao dịch.");

        _nhatKyDal.GhiNhatKy(conn, trans, new NhatKyHeThongDTO
        {
            MaND = userId,
            HanhDong = hanhDong.Trim(),
            BangTacDong = bangTacDong.Trim(),
            MaBanGhi = maBanGhi?.Trim(),
            NoiDungChiTiet = noiDungChiTiet?.Trim()
        });
    }

    public List<NhatKyHeThongDTO> TimKiemNhatKy(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? hanhDong = null,
        string? bangTacDong = null,
        string? tuKhoa = null,
        int topLimit = 500)
    {
        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        return _nhatKyDal.TimKiemNhatKy(tuNgay, denNgay, hanhDong, bangTacDong, tuKhoa, topLimit);
    }

    public List<string> LayDanhSachHanhDong() => _nhatKyDal.LayDanhSachHanhDong();

    public List<string> LayDanhSachBangTacDong() => _nhatKyDal.LayDanhSachBangTacDong();
}
