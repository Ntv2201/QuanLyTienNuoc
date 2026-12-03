using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng DongHoNuoc
/// </summary>
public class DongHoNuocDAL
{
    public List<DongHoNuocDTO> LayDanhSach(string? tuKhoa = null, string? maKH = null, string? trangThai = null)
    {
        const string sql = @"
            SELECT dh.MaDongHo, dh.SoSeri, dh.MaKH, dh.SoChuSoBoDem, dh.NgayLapDat, dh.ChiSoKhoiTao, dh.TrangThai,
                   kh.HoTen AS TenKhachHang
            FROM DongHoNuoc dh
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            WHERE (@TuKhoa IS NULL
                   OR dh.SoSeri LIKE @TuKhoaPattern
                   OR dh.MaKH LIKE @TuKhoaPattern
                   OR kh.HoTen LIKE @TuKhoaPattern)
              AND (@MaKH IS NULL OR dh.MaKH = @MaKH)
              AND (@TrangThai IS NULL OR dh.TrangThai = @TrangThai)
            ORDER BY dh.MaDongHo DESC;";

        var parameters = new SqlParameter[]
        {
            new("@TuKhoa", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim()
            },
            new("@TuKhoaPattern", SqlDbType.NVarChar, 110)
            {
                Value = string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : $"%{tuKhoa.Trim()}%"
            },
            new("@MaKH", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(maKH) ? DBNull.Value : maKH.Trim()
            },
            new("@TrangThai", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(trangThai) ? DBNull.Value : trangThai.Trim()
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        var list = new List<DongHoNuocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public DongHoNuocDTO? LayTheoMa(int maDongHo, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT dh.MaDongHo, dh.SoSeri, dh.MaKH, dh.SoChuSoBoDem, dh.NgayLapDat, dh.ChiSoKhoiTao, dh.TrangThai,
                   kh.HoTen AS TenKhachHang
            FROM DongHoNuoc dh
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            WHERE dh.MaDongHo = @MaDongHo;";

        var p = new SqlParameter[] { new("@MaDongHo", SqlDbType.Int) { Value = maDongHo } };
        DataTable dt = conn != null
            ? DatabaseHelper.ExecuteQuery(conn, trans, sql, p)
            : DatabaseHelper.ExecuteQuery(sql, p);

        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public DongHoNuocDTO? LayDongHoDangDungCuaKH(string maKH, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT TOP 1 dh.MaDongHo, dh.SoSeri, dh.MaKH, dh.SoChuSoBoDem, dh.NgayLapDat, dh.ChiSoKhoiTao, dh.TrangThai,
                   kh.HoTen AS TenKhachHang
            FROM DongHoNuoc dh
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            WHERE dh.MaKH = @MaKH AND dh.TrangThai = 'DangDung';";

        var p = new SqlParameter[] { new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() } };
        DataTable dt = conn != null
            ? DatabaseHelper.ExecuteQuery(conn, trans, sql, p)
            : DatabaseHelper.ExecuteQuery(sql, p);

        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    /// <summary>
    /// Lấy đồng hồ hiện tại cần thay của khách hàng (ưu tiên DangDung, nếu đã đánh dấu Hong thì lấy đồng hồ Hong mới nhất)
    /// </summary>
    public DongHoNuocDTO? LayDongHoHienTaiDeThay(string maKH)
    {
        const string sql = @"
            SELECT TOP 1 dh.MaDongHo, dh.SoSeri, dh.MaKH, dh.SoChuSoBoDem, dh.NgayLapDat, dh.ChiSoKhoiTao, dh.TrangThai,
                   kh.HoTen AS TenKhachHang
            FROM DongHoNuoc dh
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            WHERE dh.MaKH = @MaKH AND dh.TrangThai IN ('DangDung', 'Hong')
            ORDER BY CASE WHEN dh.TrangThai = 'DangDung' THEN 0 ELSE 1 END, dh.MaDongHo DESC;";

        var p = new SqlParameter[] { new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public int LayChiSoGanNhatCuaDongHo(int maDongHo)
    {
        const string sql = @"
            SELECT TOP 1 ChiSoMoi
            FROM ChiSoNuoc
            WHERE MaDongHo = @MaDongHo
            ORDER BY MaKy DESC, MaChiSo DESC;";

        var p1 = new SqlParameter[] { new("@MaDongHo", SqlDbType.Int) { Value = maDongHo } };
        object? val = DatabaseHelper.ExecuteScalar(sql, p1);
        if (val != null)
            return Convert.ToInt32(val);

        const string sqlInit = "SELECT ChiSoKhoiTao FROM DongHoNuoc WHERE MaDongHo = @MaDongHo;";
        var p2 = new SqlParameter[] { new("@MaDongHo", SqlDbType.Int) { Value = maDongHo } };
        object? initVal = DatabaseHelper.ExecuteScalar(sqlInit, p2);
        return initVal != null ? Convert.ToInt32(initVal) : 0;
    }

    public bool KiemTraTonTaiSoSeri(string soSeri, int? boQuaMaDongHo = null, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT COUNT(1)
            FROM DongHoNuoc
            WHERE SoSeri = @SoSeri
              AND (@BoQua IS NULL OR MaDongHo <> @BoQua);";

        var p = new SqlParameter[]
        {
            new("@SoSeri", SqlDbType.VarChar, 30) { Value = soSeri.Trim() },
            new("@BoQua", SqlDbType.Int) { Value = boQuaMaDongHo.HasValue ? boQuaMaDongHo.Value : DBNull.Value }
        };

        object? res = conn != null
            ? DatabaseHelper.ExecuteScalar(conn, trans, sql, p)
            : DatabaseHelper.ExecuteScalar(sql, p);

        return Convert.ToInt32(res ?? 0) > 0;
    }

    public bool KiemTraDaPhatSinhChiSo(int maDongHo)
    {
        const string sql = "SELECT COUNT(1) FROM ChiSoNuoc WHERE MaDongHo = @MaDongHo;";
        var p = new SqlParameter[] { new("@MaDongHo", SqlDbType.Int) { Value = maDongHo } };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0) > 0;
    }

    public int ThemMoi(DongHoNuocDTO dh, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            INSERT INTO DongHoNuoc (SoSeri, MaKH, SoChuSoBoDem, NgayLapDat, ChiSoKhoiTao, TrangThai)
            VALUES (@SoSeri, @MaKH, @SoChuSoBoDem, @NgayLapDat, @ChiSoKhoiTao, @TrangThai);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var p = new SqlParameter[]
        {
            new("@SoSeri", SqlDbType.VarChar, 30) { Value = dh.SoSeri.Trim() },
            new("@MaKH", SqlDbType.VarChar, 20) { Value = dh.MaKH.Trim() },
            new("@SoChuSoBoDem", SqlDbType.Int) { Value = dh.SoChuSoBoDem },
            new("@NgayLapDat", SqlDbType.Date) { Value = dh.NgayLapDat.Date },
            new("@ChiSoKhoiTao", SqlDbType.Int) { Value = dh.ChiSoKhoiTao },
            new("@TrangThai", SqlDbType.VarChar, 20) { Value = dh.TrangThai }
        };

        object? res = conn != null
            ? DatabaseHelper.ExecuteScalar(conn, trans, sql, p)
            : DatabaseHelper.ExecuteScalar(sql, p);

        return Convert.ToInt32(res ?? 0);
    }

    public bool CapNhatThongTinCoBan(DongHoNuocDTO dh)
    {
        const string sql = @"
            UPDATE DongHoNuoc
            SET SoSeri = @SoSeri,
                SoChuSoBoDem = @SoChuSoBoDem,
                NgayLapDat = @NgayLapDat,
                ChiSoKhoiTao = @ChiSoKhoiTao
            WHERE MaDongHo = @MaDongHo;";

        var p = new SqlParameter[]
        {
            new("@MaDongHo", SqlDbType.Int) { Value = dh.MaDongHo },
            new("@SoSeri", SqlDbType.VarChar, 30) { Value = dh.SoSeri.Trim() },
            new("@SoChuSoBoDem", SqlDbType.Int) { Value = dh.SoChuSoBoDem },
            new("@NgayLapDat", SqlDbType.Date) { Value = dh.NgayLapDat.Date },
            new("@ChiSoKhoiTao", SqlDbType.Int) { Value = dh.ChiSoKhoiTao }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    public bool CapNhatTrangThai(int maDongHo, string trangThaiMoi, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = "UPDATE DongHoNuoc SET TrangThai = @TrangThai WHERE MaDongHo = @MaDongHo;";
        var p = new SqlParameter[]
        {
            new("@MaDongHo", SqlDbType.Int) { Value = maDongHo },
            new("@TrangThai", SqlDbType.VarChar, 20) { Value = trangThaiMoi }
        };

        int rows = conn != null
            ? DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p)
            : DatabaseHelper.ExecuteNonQuery(sql, p);

        return rows > 0;
    }

    private static DongHoNuocDTO MapRow(DataRow row) => new()
    {
        MaDongHo = Convert.ToInt32(row["MaDongHo"]),
        SoSeri = row["SoSeri"].ToString() ?? string.Empty,
        MaKH = row["MaKH"].ToString() ?? string.Empty,
        SoChuSoBoDem = Convert.ToInt32(row["SoChuSoBoDem"]),
        NgayLapDat = Convert.ToDateTime(row["NgayLapDat"]),
        ChiSoKhoiTao = Convert.ToInt32(row["ChiSoKhoiTao"]),
        TrangThai = row["TrangThai"].ToString() ?? AppConstants.TrangThaiDongHo.DangDung,
        TenKhachHang = row["TenKhachHang"] == DBNull.Value ? null : row["TenKhachHang"].ToString()
    };
}
