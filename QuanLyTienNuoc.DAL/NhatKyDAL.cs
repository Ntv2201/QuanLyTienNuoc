using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng NhatKyHeThong (Audit Log)
/// </summary>
public class NhatKyDAL
{
    public void GhiNhatKy(NhatKyHeThongDTO log)
    {
        const string sql = @"
            INSERT INTO NhatKyHeThong (MaND, HanhDong, BangTacDong, MaBanGhi, NoiDungChiTiet)
            VALUES (@MaND, @HanhDong, @BangTacDong, @MaBanGhi, @NoiDungChiTiet);";

        DatabaseHelper.ExecuteNonQuery(sql, BuildInsertParameters(log));
    }

    public void GhiNhatKy(SqlConnection conn, SqlTransaction trans, NhatKyHeThongDTO log)
    {
        const string sql = @"
            INSERT INTO NhatKyHeThong (MaND, HanhDong, BangTacDong, MaBanGhi, NoiDungChiTiet)
            VALUES (@MaND, @HanhDong, @BangTacDong, @MaBanGhi, @NoiDungChiTiet);";

        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, BuildInsertParameters(log));
    }

    private static SqlParameter[] BuildInsertParameters(NhatKyHeThongDTO log) =>
    [
        new SqlParameter("@MaND", SqlDbType.Int) { Value = log.MaND },
        new SqlParameter("@HanhDong", SqlDbType.VarChar, 50) { Value = log.HanhDong },
        new SqlParameter("@BangTacDong", SqlDbType.VarChar, 50) { Value = log.BangTacDong },
        new SqlParameter("@MaBanGhi", SqlDbType.VarChar, 50)
        {
            Value = string.IsNullOrWhiteSpace(log.MaBanGhi) ? DBNull.Value : log.MaBanGhi
        },
        new SqlParameter("@NoiDungChiTiet", SqlDbType.NVarChar, 500)
        {
            Value = string.IsNullOrWhiteSpace(log.NoiDungChiTiet) ? DBNull.Value : log.NoiDungChiTiet
        }
    ];

    public List<NhatKyHeThongDTO> TimKiemNhatKy(
        DateTime? tuNgay = null,
        DateTime? denNgay = null,
        string? hanhDong = null,
        string? bangTacDong = null,
        string? tuKhoa = null,
        int topLimit = 500)
    {
        string sql = $@"
            SELECT TOP ({Math.Clamp(topLimit, 10, 5000)})
                   nk.MaLog, nk.MaND, nk.ThoiGian, nk.HanhDong, nk.BangTacDong,
                   nk.MaBanGhi, nk.NoiDungChiTiet,
                   nd.TenDangNhap, nd.HoTen AS HoTenNguoiDung, nd.VaiTro
            FROM NhatKyHeThong nk
            INNER JOIN NguoiDung nd ON nk.MaND = nd.MaND
            WHERE (@TuNgay IS NULL OR nk.ThoiGian >= @TuNgay)
              AND (@DenNgay IS NULL OR nk.ThoiGian < @DenNgayTiepTheo)
              AND (@HanhDong IS NULL OR nk.HanhDong = @HanhDong)
              AND (@BangTacDong IS NULL OR nk.BangTacDong = @BangTacDong)
              AND (@TuKhoa IS NULL
                   OR nk.NoiDungChiTiet LIKE @TuKhoaPattern
                   OR nk.MaBanGhi LIKE @TuKhoaPattern
                   OR nd.TenDangNhap LIKE @TuKhoaPattern
                   OR nd.HoTen LIKE @TuKhoaPattern)
            ORDER BY nk.ThoiGian DESC, nk.MaLog DESC;";

        var parameters = new SqlParameter[]
        {
            new("@TuNgay", SqlDbType.DateTime)
            {
                Value = tuNgay.HasValue ? tuNgay.Value.Date : DBNull.Value
            },
            new("@DenNgay", SqlDbType.DateTime)
            {
                Value = denNgay.HasValue ? denNgay.Value.Date : DBNull.Value
            },
            new("@DenNgayTiepTheo", SqlDbType.DateTime)
            {
                Value = denNgay.HasValue ? denNgay.Value.Date.AddDays(1) : DBNull.Value
            },
            new("@HanhDong", SqlDbType.VarChar, 50)
            {
                Value = string.IsNullOrWhiteSpace(hanhDong) ? DBNull.Value : hanhDong.Trim()
            },
            new("@BangTacDong", SqlDbType.VarChar, 50)
            {
                Value = string.IsNullOrWhiteSpace(bangTacDong) ? DBNull.Value : bangTacDong.Trim()
            },
            new("@TuKhoa", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim()
            },
            new("@TuKhoaPattern", SqlDbType.NVarChar, 110)
            {
                Value = string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : $"%{tuKhoa.Trim()}%"
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        var list = new List<NhatKyHeThongDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new NhatKyHeThongDTO
            {
                MaLog = Convert.ToInt64(row["MaLog"]),
                MaND = Convert.ToInt32(row["MaND"]),
                ThoiGian = Convert.ToDateTime(row["ThoiGian"]),
                HanhDong = row["HanhDong"].ToString() ?? string.Empty,
                BangTacDong = row["BangTacDong"].ToString() ?? string.Empty,
                MaBanGhi = row["MaBanGhi"] == DBNull.Value ? null : row["MaBanGhi"].ToString(),
                NoiDungChiTiet = row["NoiDungChiTiet"] == DBNull.Value ? null : row["NoiDungChiTiet"].ToString(),
                TenDangNhap = row["TenDangNhap"].ToString(),
                HoTenNguoiDung = row["HoTenNguoiDung"].ToString(),
                VaiTro = row["VaiTro"].ToString()
            });
        }

        return list;
    }

    public List<string> LayDanhSachHanhDong()
    {
        const string sql = "SELECT DISTINCT HanhDong FROM NhatKyHeThong ORDER BY HanhDong;";
        DataTable dt = DatabaseHelper.ExecuteQuery(sql);
        var result = new List<string>();
        foreach (DataRow row in dt.Rows)
        {
            if (row["HanhDong"] != DBNull.Value)
                result.Add(row["HanhDong"].ToString()!);
        }
        return result;
    }

    public List<string> LayDanhSachBangTacDong()
    {
        const string sql = "SELECT DISTINCT BangTacDong FROM NhatKyHeThong ORDER BY BangTacDong;";
        DataTable dt = DatabaseHelper.ExecuteQuery(sql);
        var result = new List<string>();
        foreach (DataRow row in dt.Rows)
        {
            if (row["BangTacDong"] != DBNull.Value)
                result.Add(row["BangTacDong"].ToString()!);
        }
        return result;
    }
}
