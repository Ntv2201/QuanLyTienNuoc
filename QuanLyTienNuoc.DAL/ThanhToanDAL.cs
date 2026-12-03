using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu nghiệp vụ Thu ngân:
/// - Tra cứu công nợ từ vw_DanhSachCongNo
/// - Gạch nợ trọn gói an toàn qua sp_ThuTienHoaDon (UPDLOCK, ROWLOCK chống thu trùng)
/// - Tra cứu phiếu thu ThanhToan phục vụ in biên nhận
/// </summary>
public class ThanhToanDAL
{
    public List<CongNoViewDTO> TraCuuCongNo(
        string? tuKhoa = null,
        string? maKy = null,
        string? tenTuyen = null,
        int? soNgayQuaHanToiThieu = null)
    {
        const string sql = @"
            SELECT MaHoaDon, MaKy, MaKH, TenKhachHang, DiaChi, SoDienThoai,
                   NhomDoiTuong, TenTuyen, TongSanLuong, TongTien,
                   HanThanhToan, SoNgayQuaHan, TinhTrangNo
            FROM vw_DanhSachCongNo
            WHERE (@TuKhoa IS NULL
                   OR MaHoaDon LIKE @TuKhoaPattern
                   OR MaKH LIKE @TuKhoaPattern
                   OR TenKhachHang LIKE @TuKhoaPattern
                   OR SoDienThoai LIKE @TuKhoaPattern
                   OR DiaChi LIKE @TuKhoaPattern)
              AND (@MaKy IS NULL OR MaKy = @MaKy)
              AND (@TenTuyen IS NULL OR TenTuyen = @TenTuyen)
              AND (@MinQuaHan IS NULL OR SoNgayQuaHan >= @MinQuaHan)
            ORDER BY SoNgayQuaHan DESC, HanThanhToan ASC, MaHoaDon ASC;";

        var p = new SqlParameter[]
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
            },
            new("@TenTuyen", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(tenTuyen) ? DBNull.Value : tenTuyen.Trim()
            },
            new("@MinQuaHan", SqlDbType.Int)
            {
                Value = soNgayQuaHanToiThieu.HasValue ? soNgayQuaHanToiThieu.Value : DBNull.Value
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<CongNoViewDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new CongNoViewDTO
            {
                MaHoaDon = row["MaHoaDon"].ToString() ?? string.Empty,
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                MaKH = row["MaKH"].ToString() ?? string.Empty,
                TenKhachHang = row["TenKhachHang"].ToString() ?? string.Empty,
                DiaChi = row["DiaChi"].ToString() ?? string.Empty,
                SoDienThoai = row["SoDienThoai"] == DBNull.Value ? null : row["SoDienThoai"].ToString(),
                NhomDoiTuong = row["NhomDoiTuong"].ToString() ?? string.Empty,
                TenTuyen = row["TenTuyen"].ToString() ?? string.Empty,
                TongSanLuong = Convert.ToInt32(row["TongSanLuong"]),
                TongTien = Convert.ToDecimal(row["TongTien"]),
                HanThanhToan = Convert.ToDateTime(row["HanThanhToan"]),
                SoNgayQuaHan = Convert.ToInt32(row["SoNgayQuaHan"]),
                TinhTrangNo = row["TinhTrangNo"].ToString() ?? string.Empty
            });
        }
        return list;
    }

    /// <summary>
    /// Gọi Stored Procedure sp_ThuTienHoaDon để thu tiền trọn gói 1 lần (chống 2 thu ngân gạch nợ trùng)
    /// </summary>
    public void ThuTienQuaStoredProcedure(string maHoaDon, string hinhThucThu, int maThuNgan, string? ghiChu)
    {
        var p = new SqlParameter[]
        {
            new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = maHoaDon.Trim() },
            new("@HinhThucThu", SqlDbType.VarChar, 20) { Value = hinhThucThu.Trim() },
            new("@MaThuNgan", SqlDbType.Int) { Value = maThuNgan },
            new("@GhiChu", SqlDbType.NVarChar, 200)
            {
                Value = string.IsNullOrWhiteSpace(ghiChu) ? DBNull.Value : ghiChu.Trim()
            }
        };

        DatabaseHelper.ExecuteNonQuery("sp_ThuTienHoaDon", p, CommandType.StoredProcedure);
    }

    public ThanhToanDTO? LayPhieuThuTheoMaHoaDon(string maHoaDon)
    {
        const string sql = @"
            SELECT tt.MaThanhToan, tt.MaHoaDon, tt.NgayThu, tt.SoTienThu, tt.HinhThucThu, tt.MaThuNgan, tt.GhiChu,
                   nd.HoTen AS TenThuNgan,
                   hd.MaKy, hd.MaKH, hd.TongSanLuong,
                   kh.HoTen AS TenKhachHang, kh.DiaChi
            FROM ThanhToan tt
            INNER JOIN NguoiDung nd ON tt.MaThuNgan = nd.MaND
            INNER JOIN HoaDon hd ON tt.MaHoaDon = hd.MaHoaDon
            INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
            WHERE tt.MaHoaDon = @MaHoaDon;";

        var p = new SqlParameter[] { new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = maHoaDon.Trim() } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        return dt.Rows.Count > 0 ? MapPhieuThu(dt.Rows[0]) : null;
    }

    public List<ThanhToanDTO> LayDanhSachPhieuThuGanDay(int top = 50, string? tuKhoa = null)
    {
        string sql = $@"
            SELECT TOP ({Math.Clamp(top, 10, 500)})
                   tt.MaThanhToan, tt.MaHoaDon, tt.NgayThu, tt.SoTienThu, tt.HinhThucThu, tt.MaThuNgan, tt.GhiChu,
                   nd.HoTen AS TenThuNgan,
                   hd.MaKy, hd.MaKH, hd.TongSanLuong,
                   kh.HoTen AS TenKhachHang, kh.DiaChi
            FROM ThanhToan tt
            INNER JOIN NguoiDung nd ON tt.MaThuNgan = nd.MaND
            INNER JOIN HoaDon hd ON tt.MaHoaDon = hd.MaHoaDon
            INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
            WHERE (@TuKhoa IS NULL
                   OR tt.MaHoaDon LIKE @TuKhoaPattern
                   OR hd.MaKH LIKE @TuKhoaPattern
                   OR kh.HoTen LIKE @TuKhoaPattern)
            ORDER BY tt.NgayThu DESC, tt.MaThanhToan DESC;";

        var p = new SqlParameter[]
        {
            new("@TuKhoa", SqlDbType.NVarChar, 100)
            {
                Value = string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : tuKhoa.Trim()
            },
            new("@TuKhoaPattern", SqlDbType.NVarChar, 110)
            {
                Value = string.IsNullOrWhiteSpace(tuKhoa) ? DBNull.Value : $"%{tuKhoa.Trim()}%"
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<ThanhToanDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapPhieuThu(row));
        }
        return list;
    }

    private static ThanhToanDTO MapPhieuThu(DataRow row) => new()
    {
        MaThanhToan = Convert.ToInt32(row["MaThanhToan"]),
        MaHoaDon = row["MaHoaDon"].ToString() ?? string.Empty,
        NgayThu = Convert.ToDateTime(row["NgayThu"]),
        SoTienThu = Convert.ToDecimal(row["SoTienThu"]),
        HinhThucThu = row["HinhThucThu"].ToString() ?? AppConstants.HinhThucThu.TienMat,
        MaThuNgan = Convert.ToInt32(row["MaThuNgan"]),
        GhiChu = row["GhiChu"] == DBNull.Value ? null : row["GhiChu"].ToString(),
        TenThuNgan = row["TenThuNgan"].ToString(),
        MaKy = row["MaKy"].ToString(),
        MaKH = row["MaKH"].ToString(),
        TongSanLuong = Convert.ToInt32(row["TongSanLuong"]),
        TenKhachHang = row["TenKhachHang"].ToString(),
        DiaChi = row["DiaChi"].ToString()
    };
}
