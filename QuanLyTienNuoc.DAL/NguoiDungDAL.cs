using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng NguoiDung
/// </summary>
public class NguoiDungDAL
{
    public NguoiDungDTO? LayTheoTenDangNhap(string tenDangNhap)
    {
        const string sql = @"
            SELECT MaND, TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao
            FROM NguoiDung
            WHERE TenDangNhap = @TenDangNhap;";

        var parameters = new SqlParameter[]
        {
            new("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public NguoiDungDTO? LayTheoMa(int maND)
    {
        const string sql = @"
            SELECT MaND, TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao
            FROM NguoiDung
            WHERE MaND = @MaND;";

        var parameters = new SqlParameter[]
        {
            new("@MaND", SqlDbType.Int) { Value = maND }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public List<NguoiDungDTO> LayDanhSach(string? tuKhoa = null, string? vaiTro = null, bool? trangThai = null)
    {
        const string sql = @"
            SELECT MaND, TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai, NgayTao
            FROM NguoiDung
            WHERE (@TuKhoa IS NULL
                   OR TenDangNhap LIKE @TuKhoaPattern
                   OR HoTen LIKE @TuKhoaPattern
                   OR SoDienThoai LIKE @TuKhoaPattern
                   OR Email LIKE @TuKhoaPattern)
              AND (@VaiTro IS NULL OR VaiTro = @VaiTro)
              AND (@TrangThai IS NULL OR TrangThai = @TrangThai)
            ORDER BY MaND ASC;";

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
            new("@VaiTro", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(vaiTro) ? DBNull.Value : vaiTro.Trim()
            },
            new("@TrangThai", SqlDbType.Bit)
            {
                Value = trangThai.HasValue ? trangThai.Value : DBNull.Value
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        var list = new List<NguoiDungDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public bool KiemTraTonTaiTenDangNhap(string tenDangNhap, int? boQuaMaND = null)
    {
        const string sql = @"
            SELECT COUNT(1)
            FROM NguoiDung
            WHERE TenDangNhap = @TenDangNhap
              AND (@BoQuaMaND IS NULL OR MaND <> @BoQuaMaND);";

        var parameters = new SqlParameter[]
        {
            new("@TenDangNhap", SqlDbType.VarChar, 50) { Value = tenDangNhap.Trim() },
            new("@BoQuaMaND", SqlDbType.Int) { Value = boQuaMaND.HasValue ? boQuaMaND.Value : DBNull.Value }
        };

        int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, parameters) ?? 0);
        return count > 0;
    }

    public int ThemMoi(NguoiDungDTO nd)
    {
        const string sql = @"
            INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, SoDienThoai, Email, VaiTro, TrangThai)
            VALUES (@TenDangNhap, @MatKhauHash, @HoTen, @SoDienThoai, @Email, @VaiTro, @TrangThai);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var parameters = new SqlParameter[]
        {
            new("@TenDangNhap", SqlDbType.VarChar, 50) { Value = nd.TenDangNhap.Trim() },
            new("@MatKhauHash", SqlDbType.VarChar, 256) { Value = nd.MatKhauHash },
            new("@HoTen", SqlDbType.NVarChar, 100) { Value = nd.HoTen.Trim() },
            new("@SoDienThoai", SqlDbType.VarChar, 15)
            {
                Value = string.IsNullOrWhiteSpace(nd.SoDienThoai) ? DBNull.Value : nd.SoDienThoai.Trim()
            },
            new("@Email", SqlDbType.VarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(nd.Email) ? DBNull.Value : nd.Email.Trim()
            },
            new("@VaiTro", SqlDbType.VarChar, 20) { Value = nd.VaiTro },
            new("@TrangThai", SqlDbType.Bit) { Value = nd.TrangThai }
        };

        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, parameters) ?? 0);
    }

    public bool CapNhat(NguoiDungDTO nd)
    {
        const string sql = @"
            UPDATE NguoiDung
            SET HoTen = @HoTen,
                SoDienThoai = @SoDienThoai,
                Email = @Email,
                VaiTro = @VaiTro,
                TrangThai = @TrangThai
            WHERE MaND = @MaND;";

        var parameters = new SqlParameter[]
        {
            new("@MaND", SqlDbType.Int) { Value = nd.MaND },
            new("@HoTen", SqlDbType.NVarChar, 100) { Value = nd.HoTen.Trim() },
            new("@SoDienThoai", SqlDbType.VarChar, 15)
            {
                Value = string.IsNullOrWhiteSpace(nd.SoDienThoai) ? DBNull.Value : nd.SoDienThoai.Trim()
            },
            new("@Email", SqlDbType.VarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(nd.Email) ? DBNull.Value : nd.Email.Trim()
            },
            new("@VaiTro", SqlDbType.VarChar, 20) { Value = nd.VaiTro },
            new("@TrangThai", SqlDbType.Bit) { Value = nd.TrangThai }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool DoiMatKhau(int maND, string matKhauHashMoi)
    {
        const string sql = @"
            UPDATE NguoiDung
            SET MatKhauHash = @MatKhauHash
            WHERE MaND = @MaND;";

        var parameters = new SqlParameter[]
        {
            new("@MaND", SqlDbType.Int) { Value = maND },
            new("@MatKhauHash", SqlDbType.VarChar, 256) { Value = matKhauHashMoi }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    public bool CapNhatTrangThai(int maND, bool trangThai)
    {
        const string sql = @"
            UPDATE NguoiDung
            SET TrangThai = @TrangThai
            WHERE MaND = @MaND;";

        var parameters = new SqlParameter[]
        {
            new("@MaND", SqlDbType.Int) { Value = maND },
            new("@TrangThai", SqlDbType.Bit) { Value = trangThai }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, parameters) > 0;
    }

    private static NguoiDungDTO MapRow(DataRow row) => new()
    {
        MaND = Convert.ToInt32(row["MaND"]),
        TenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty,
        MatKhauHash = row["MatKhauHash"].ToString() ?? string.Empty,
        HoTen = row["HoTen"].ToString() ?? string.Empty,
        SoDienThoai = row["SoDienThoai"] == DBNull.Value ? null : row["SoDienThoai"].ToString(),
        Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString(),
        VaiTro = row["VaiTro"].ToString() ?? AppConstants.VaiTro.GhiChiSo,
        TrangThai = Convert.ToBoolean(row["TrangThai"]),
        NgayTao = Convert.ToDateTime(row["NgayTao"])
    };
}
