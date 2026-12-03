using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng TuyenDoc
/// </summary>
public class TuyenDocDAL
{
    public List<TuyenDocDTO> LayDanhSach(string? tuKhoa = null, int? maNVPhuTrach = null, bool? trangThai = null)
    {
        const string sql = @"
            SELECT td.MaTuyen, td.TenTuyen, td.KhuVuc, td.MaNVPhuTrach, td.TrangThai,
                   nd.HoTen AS TenNVPhuTrach
            FROM TuyenDoc td
            LEFT JOIN NguoiDung nd ON td.MaNVPhuTrach = nd.MaND
            WHERE (@TuKhoa IS NULL
                   OR td.MaTuyen LIKE @TuKhoaPattern
                   OR td.TenTuyen LIKE @TuKhoaPattern
                   OR td.KhuVuc LIKE @TuKhoaPattern
                   OR nd.HoTen LIKE @TuKhoaPattern)
              AND (@MaNVPhuTrach IS NULL OR td.MaNVPhuTrach = @MaNVPhuTrach)
              AND (@TrangThai IS NULL OR td.TrangThai = @TrangThai)
            ORDER BY td.MaTuyen ASC;";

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
            new("@MaNVPhuTrach", SqlDbType.Int)
            {
                Value = maNVPhuTrach.HasValue ? maNVPhuTrach.Value : DBNull.Value
            },
            new("@TrangThai", SqlDbType.Bit)
            {
                Value = trangThai.HasValue ? trangThai.Value : DBNull.Value
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        var list = new List<TuyenDocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public TuyenDocDTO? LayTheoMa(string maTuyen)
    {
        const string sql = @"
            SELECT td.MaTuyen, td.TenTuyen, td.KhuVuc, td.MaNVPhuTrach, td.TrangThai,
                   nd.HoTen AS TenNVPhuTrach
            FROM TuyenDoc td
            LEFT JOIN NguoiDung nd ON td.MaNVPhuTrach = nd.MaND
            WHERE td.MaTuyen = @MaTuyen;";

        var p = new SqlParameter[]
        {
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = maTuyen.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public bool KiemTraTonTaiMaTuyen(string maTuyen)
    {
        const string sql = "SELECT COUNT(1) FROM TuyenDoc WHERE MaTuyen = @MaTuyen;";
        var p = new SqlParameter[]
        {
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = maTuyen.Trim() }
        };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0) > 0;
    }

    public bool ThemMoi(TuyenDocDTO td)
    {
        const string sql = @"
            INSERT INTO TuyenDoc (MaTuyen, TenTuyen, KhuVuc, MaNVPhuTrach, TrangThai)
            VALUES (@MaTuyen, @TenTuyen, @KhuVuc, @MaNVPhuTrach, @TrangThai);";

        var p = new SqlParameter[]
        {
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = td.MaTuyen.Trim() },
            new("@TenTuyen", SqlDbType.NVarChar, 100) { Value = td.TenTuyen.Trim() },
            new("@KhuVuc", SqlDbType.NVarChar, 150)
            {
                Value = string.IsNullOrWhiteSpace(td.KhuVuc) ? DBNull.Value : td.KhuVuc.Trim()
            },
            new("@MaNVPhuTrach", SqlDbType.Int)
            {
                Value = td.MaNVPhuTrach.HasValue && td.MaNVPhuTrach.Value > 0 ? td.MaNVPhuTrach.Value : DBNull.Value
            },
            new("@TrangThai", SqlDbType.Bit) { Value = td.TrangThai }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    public bool CapNhat(TuyenDocDTO td)
    {
        const string sql = @"
            UPDATE TuyenDoc
            SET TenTuyen = @TenTuyen,
                KhuVuc = @KhuVuc,
                MaNVPhuTrach = @MaNVPhuTrach,
                TrangThai = @TrangThai
            WHERE MaTuyen = @MaTuyen;";

        var p = new SqlParameter[]
        {
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = td.MaTuyen.Trim() },
            new("@TenTuyen", SqlDbType.NVarChar, 100) { Value = td.TenTuyen.Trim() },
            new("@KhuVuc", SqlDbType.NVarChar, 150)
            {
                Value = string.IsNullOrWhiteSpace(td.KhuVuc) ? DBNull.Value : td.KhuVuc.Trim()
            },
            new("@MaNVPhuTrach", SqlDbType.Int)
            {
                Value = td.MaNVPhuTrach.HasValue && td.MaNVPhuTrach.Value > 0 ? td.MaNVPhuTrach.Value : DBNull.Value
            },
            new("@TrangThai", SqlDbType.Bit) { Value = td.TrangThai }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    public bool CapNhatTrangThai(string maTuyen, bool trangThai)
    {
        const string sql = "UPDATE TuyenDoc SET TrangThai = @TrangThai WHERE MaTuyen = @MaTuyen;";
        var p = new SqlParameter[]
        {
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = maTuyen.Trim() },
            new("@TrangThai", SqlDbType.Bit) { Value = trangThai }
        };
        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    /// <summary>
    /// UC-03: Đếm số lượng khách hàng đang hoạt động (TrangThai = 1) thuộc tuyến đọc
    /// </summary>
    public int DemKhachHangDangHoatDongThuocTuyen(string maTuyen)
    {
        const string sql = "SELECT COUNT(1) FROM KhachHang WHERE MaTuyen = @MaTuyen AND TrangThai = 1;";
        var p = new SqlParameter[]
        {
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = maTuyen.Trim() }
        };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0);
    }

    private static TuyenDocDTO MapRow(DataRow row) => new()
    {
        MaTuyen = row["MaTuyen"].ToString() ?? string.Empty,
        TenTuyen = row["TenTuyen"].ToString() ?? string.Empty,
        KhuVuc = row["KhuVuc"] == DBNull.Value ? null : row["KhuVuc"].ToString(),
        MaNVPhuTrach = row["MaNVPhuTrach"] == DBNull.Value ? null : Convert.ToInt32(row["MaNVPhuTrach"]),
        TrangThai = Convert.ToBoolean(row["TrangThai"]),
        TenNVPhuTrach = row["TenNVPhuTrach"] == DBNull.Value ? "Chưa phân công" : row["TenNVPhuTrach"].ToString()
    };
}
