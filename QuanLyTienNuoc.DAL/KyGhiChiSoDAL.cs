using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng KyGhiChiSo
/// </summary>
public class KyGhiChiSoDAL
{
    public List<KyGhiChiSoDTO> LayDanhSach(bool chiLayKyDangMo = false)
    {
        const string sql = @"
            SELECT MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy
            FROM KyGhiChiSo
            WHERE (@ChiDangMo = 0 OR TrangThaiKy = 'DangMo')
            ORDER BY Nam DESC, Thang DESC;";

        var p = new SqlParameter[]
        {
            new("@ChiDangMo", SqlDbType.Bit) { Value = chiLayKyDangMo }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<KyGhiChiSoDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public KyGhiChiSoDTO? LayTheoMa(string maKy)
    {
        const string sql = @"
            SELECT MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy
            FROM KyGhiChiSo
            WHERE MaKy = @MaKy;";

        var p = new SqlParameter[] { new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public bool KiemTraTonTaiMaKy(string maKy)
    {
        const string sql = "SELECT COUNT(1) FROM KyGhiChiSo WHERE MaKy = @MaKy;";
        var p = new SqlParameter[] { new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() } };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0) > 0;
    }

    public bool KiemTraTonTaiThangNam(int thang, int nam, string? boQuaMaKy = null)
    {
        const string sql = @"
            SELECT COUNT(1)
            FROM KyGhiChiSo
            WHERE Thang = @Thang AND Nam = @Nam
              AND (@BoQua IS NULL OR MaKy <> @BoQua);";

        var p = new SqlParameter[]
        {
            new("@Thang", SqlDbType.Int) { Value = thang },
            new("@Nam", SqlDbType.Int) { Value = nam },
            new("@BoQua", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(boQuaMaKy) ? DBNull.Value : boQuaMaKy.Trim()
            }
        };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0) > 0;
    }

    public int DemChiSoChoDuyetTrongKy(string maKy)
    {
        const string sql = "SELECT COUNT(1) FROM ChiSoNuoc WHERE MaKy = @MaKy AND TrangThaiDuyet = 'ChoDuyet';";
        var p = new SqlParameter[] { new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() } };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0);
    }

    /// <summary>
    /// UC-08: Đếm số chỉ số đã duyệt trong kỳ nhưng chưa có hóa đơn hiệu lực (TrangThaiThanhToan &lt;&gt; 'DaHuy')
    /// </summary>
    public int DemChiSoDaDuyetChuaCoHoaDonHieuLuc(string maKy)
    {
        const string sql = @"
            SELECT COUNT(1)
            FROM ChiSoNuoc cs
            WHERE cs.MaKy = @MaKy
              AND cs.TrangThaiDuyet = 'DaDuyet'
              AND NOT EXISTS (
                  SELECT 1
                  FROM HoaDon hd
                  WHERE hd.MaChiSo = cs.MaChiSo
                    AND hd.TrangThaiThanhToan <> 'DaHuy'
              );";
        var p = new SqlParameter[] { new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() } };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0);
    }

    public bool ThemMoi(KyGhiChiSoDTO ky)
    {
        const string sql = @"
            INSERT INTO KyGhiChiSo (MaKy, Thang, Nam, NgayBatDau, NgayKetThuc, HanThanhToan, TrangThaiKy)
            VALUES (@MaKy, @Thang, @Nam, @NgayBatDau, @NgayKetThuc, @HanThanhToan, @TrangThaiKy);";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10) { Value = ky.MaKy.Trim() },
            new("@Thang", SqlDbType.Int) { Value = ky.Thang },
            new("@Nam", SqlDbType.Int) { Value = ky.Nam },
            new("@NgayBatDau", SqlDbType.Date) { Value = ky.NgayBatDau.Date },
            new("@NgayKetThuc", SqlDbType.Date) { Value = ky.NgayKetThuc.Date },
            new("@HanThanhToan", SqlDbType.Date) { Value = ky.HanThanhToan.Date },
            new("@TrangThaiKy", SqlDbType.VarChar, 20) { Value = ky.TrangThaiKy }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    public bool CapNhat(KyGhiChiSoDTO ky)
    {
        const string sql = @"
            UPDATE KyGhiChiSo
            SET NgayBatDau = @NgayBatDau,
                NgayKetThuc = @NgayKetThuc,
                HanThanhToan = @HanThanhToan
            WHERE MaKy = @MaKy AND TrangThaiKy = 'DangMo';";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10) { Value = ky.MaKy.Trim() },
            new("@NgayBatDau", SqlDbType.Date) { Value = ky.NgayBatDau.Date },
            new("@NgayKetThuc", SqlDbType.Date) { Value = ky.NgayKetThuc.Date },
            new("@HanThanhToan", SqlDbType.Date) { Value = ky.HanThanhToan.Date }
        };

        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    public bool ChotKy(string maKy)
    {
        const string sql = "UPDATE KyGhiChiSo SET TrangThaiKy = 'DaChot' WHERE MaKy = @MaKy AND TrangThaiKy = 'DangMo';";
        var p = new SqlParameter[] { new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() } };
        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    private static KyGhiChiSoDTO MapRow(DataRow row) => new()
    {
        MaKy = row["MaKy"].ToString() ?? string.Empty,
        Thang = Convert.ToInt32(row["Thang"]),
        Nam = Convert.ToInt32(row["Nam"]),
        NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
        NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]),
        HanThanhToan = Convert.ToDateTime(row["HanThanhToan"]),
        TrangThaiKy = row["TrangThaiKy"].ToString() ?? AppConstants.TrangThaiKy.DangMo
    };
}
