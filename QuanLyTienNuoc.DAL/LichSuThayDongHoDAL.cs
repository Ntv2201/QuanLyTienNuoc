using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng LichSuThayDongHo và danh sách Kỳ đang mở phục vụ thay đồng hồ giữa kỳ
/// </summary>
public class LichSuThayDongHoDAL
{
    public List<LichSuThayDongHoDTO> LayDanhSach(string? tuKhoa = null, string? maKy = null)
    {
        const string sql = @"
            SELECT ls.MaThay, ls.MaKH, ls.MaKy, ls.MaDongHoCu, ls.ChiSoChotCu,
                   ls.MaDongHoMoi, ls.ChiSoDauMoi, ls.NgayThay, ls.LyDo, ls.MaNVThucHien,
                   kh.HoTen AS TenKhachHang,
                   dhCu.SoSeri AS SoSeriCu,
                   dhMoi.SoSeri AS SoSeriMoi,
                   nd.HoTen AS TenNVThucHien
            FROM LichSuThayDongHo ls
            INNER JOIN KhachHang kh ON ls.MaKH = kh.MaKH
            INNER JOIN DongHoNuoc dhCu ON ls.MaDongHoCu = dhCu.MaDongHo
            INNER JOIN DongHoNuoc dhMoi ON ls.MaDongHoMoi = dhMoi.MaDongHo
            INNER JOIN NguoiDung nd ON ls.MaNVThucHien = nd.MaND
            WHERE (@TuKhoa IS NULL
                   OR ls.MaKH LIKE @TuKhoaPattern
                   OR kh.HoTen LIKE @TuKhoaPattern
                   OR dhCu.SoSeri LIKE @TuKhoaPattern
                   OR dhMoi.SoSeri LIKE @TuKhoaPattern
                   OR ls.LyDo LIKE @TuKhoaPattern)
              AND (@MaKy IS NULL OR ls.MaKy = @MaKy)
            ORDER BY ls.MaThay DESC;";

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
            new("@MaKy", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(maKy) ? DBNull.Value : maKy.Trim()
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        var list = new List<LichSuThayDongHoDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new LichSuThayDongHoDTO
            {
                MaThay = Convert.ToInt32(row["MaThay"]),
                MaKH = row["MaKH"].ToString() ?? string.Empty,
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                MaDongHoCu = Convert.ToInt32(row["MaDongHoCu"]),
                ChiSoChotCu = Convert.ToInt32(row["ChiSoChotCu"]),
                MaDongHoMoi = Convert.ToInt32(row["MaDongHoMoi"]),
                ChiSoDauMoi = Convert.ToInt32(row["ChiSoDauMoi"]),
                NgayThay = Convert.ToDateTime(row["NgayThay"]),
                LyDo = row["LyDo"].ToString() ?? string.Empty,
                MaNVThucHien = Convert.ToInt32(row["MaNVThucHien"]),
                TenKhachHang = row["TenKhachHang"].ToString(),
                SoSeriCu = row["SoSeriCu"].ToString(),
                SoSeriMoi = row["SoSeriMoi"].ToString(),
                TenNVThucHien = row["TenNVThucHien"].ToString()
            });
        }
        return list;
    }

    public int ThemMoi(SqlConnection conn, SqlTransaction trans, LichSuThayDongHoDTO ls)
    {
        const string sql = @"
            INSERT INTO LichSuThayDongHo
                (MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien)
            VALUES
                (@MaKH, @MaKy, @MaDongHoCu, @ChiSoChotCu, @MaDongHoMoi, @ChiSoDauMoi, @NgayThay, @LyDo, @MaNVThucHien);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var p = new SqlParameter[]
        {
            new("@MaKH", SqlDbType.VarChar, 20) { Value = ls.MaKH.Trim() },
            new("@MaKy", SqlDbType.VarChar, 10) { Value = ls.MaKy.Trim() },
            new("@MaDongHoCu", SqlDbType.Int) { Value = ls.MaDongHoCu },
            new("@ChiSoChotCu", SqlDbType.Int) { Value = ls.ChiSoChotCu },
            new("@MaDongHoMoi", SqlDbType.Int) { Value = ls.MaDongHoMoi },
            new("@ChiSoDauMoi", SqlDbType.Int) { Value = ls.ChiSoDauMoi },
            new("@NgayThay", SqlDbType.Date) { Value = ls.NgayThay.Date },
            new("@LyDo", SqlDbType.NVarChar, 250) { Value = ls.LyDo.Trim() },
            new("@MaNVThucHien", SqlDbType.Int) { Value = ls.MaNVThucHien }
        };

        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(conn, trans, sql, p) ?? 0);
    }

    public List<KyGhiChiSoDTO> LayDanhSachKyGhiChiSo(bool chiLayKyDangMo = false)
    {
        string sql = @"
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
            list.Add(new KyGhiChiSoDTO
            {
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                Thang = Convert.ToInt32(row["Thang"]),
                Nam = Convert.ToInt32(row["Nam"]),
                NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]),
                HanThanhToan = Convert.ToDateTime(row["HanThanhToan"]),
                TrangThaiKy = row["TrangThaiKy"].ToString() ?? AppConstants.TrangThaiKy.DangMo
            });
        }
        return list;
    }
}
