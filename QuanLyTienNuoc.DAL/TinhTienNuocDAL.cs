using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu phục vụ trực tiếp cho thuật toán TinhTienNuocBLL:
/// - Gọi sp_TinhSanLuongBinhQuan3Ky
/// - Lấy thông tin bảng giá đang áp dụng & chi tiết bậc giá
/// - Lấy phiếu thay đồng hồ giữa kỳ (LichSuThayDongHo) và chỉ số kỳ trước của đồng hồ cũ
/// </summary>
public class TinhTienNuocDAL
{
    /// <summary>
    /// Gọi Stored Procedure sp_TinhSanLuongBinhQuan3Ky để lấy sản lượng bình quân 3 kỳ đã duyệt gần nhất
    /// </summary>
    public int TinhSanLuongBinhQuan3Ky(int maDongHo, string maKyHienTai)
    {
        var outParam = new SqlParameter("@SanLuongAnDinh", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        var parameters = new SqlParameter[]
        {
            new("@MaDongHo", SqlDbType.Int) { Value = maDongHo },
            new("@MaKyHienTai", SqlDbType.VarChar, 10) { Value = maKyHienTai.Trim() },
            outParam
        };

        DatabaseHelper.ExecuteNonQuery("sp_TinhSanLuongBinhQuan3Ky", parameters, CommandType.StoredProcedure);
        return outParam.Value == DBNull.Value || outParam.Value == null
            ? 0
            : Convert.ToInt32(outParam.Value);
    }

    public BangGiaNuocDTO? LayBangGiaDangApDung(SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT TOP 1 MaBangGia, TenBangGia, NgayHieuLuc, TyLeVAT, TyLePhiBVMT, DangApDung, GhiChu
            FROM BangGiaNuoc
            WHERE DangApDung = 1;";

        DataTable dt = conn != null
            ? DatabaseHelper.ExecuteQuery(conn, trans, sql)
            : DatabaseHelper.ExecuteQuery(sql);

        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new BangGiaNuocDTO
        {
            MaBangGia = Convert.ToInt32(row["MaBangGia"]),
            TenBangGia = row["TenBangGia"].ToString() ?? string.Empty,
            NgayHieuLuc = Convert.ToDateTime(row["NgayHieuLuc"]),
            TyLeVAT = Convert.ToDecimal(row["TyLeVAT"]),
            TyLePhiBVMT = Convert.ToDecimal(row["TyLePhiBVMT"]),
            DangApDung = Convert.ToBoolean(row["DangApDung"]),
            GhiChu = row["GhiChu"] == DBNull.Value ? null : row["GhiChu"].ToString()
        };
    }

    public List<ChiTietBacGiaDTO> LayChiTietBacGia(
        int maBangGia,
        string nhomDoiTuong,
        SqlConnection? conn = null,
        SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT MaChiTiet, MaBangGia, NhomDoiTuong, BacThu, TuMuc, DenMuc, DonGia
            FROM ChiTietBacGia
            WHERE MaBangGia = @MaBangGia AND NhomDoiTuong = @NhomDoiTuong
            ORDER BY BacThu ASC;";

        var parameters = new SqlParameter[]
        {
            new("@MaBangGia", SqlDbType.Int) { Value = maBangGia },
            new("@NhomDoiTuong", SqlDbType.VarChar, 20) { Value = nhomDoiTuong.Trim() }
        };

        DataTable dt = conn != null
            ? DatabaseHelper.ExecuteQuery(conn, trans, sql, parameters)
            : DatabaseHelper.ExecuteQuery(sql, parameters);

        var list = new List<ChiTietBacGiaDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new ChiTietBacGiaDTO
            {
                MaChiTiet = Convert.ToInt32(row["MaChiTiet"]),
                MaBangGia = Convert.ToInt32(row["MaBangGia"]),
                NhomDoiTuong = row["NhomDoiTuong"].ToString() ?? string.Empty,
                BacThu = Convert.ToInt32(row["BacThu"]),
                TuMuc = Convert.ToInt32(row["TuMuc"]),
                DenMuc = row["DenMuc"] == DBNull.Value ? null : Convert.ToInt32(row["DenMuc"]),
                DonGia = Convert.ToDecimal(row["DonGia"])
            });
        }
        return list;
    }

    public LichSuThayDongHoDTO? LayThongTinThayDongHoTrongKy(int maDongHoMoi, string maKy)
    {
        const string sql = @"
            SELECT TOP 1 MaThay, MaKH, MaKy, MaDongHoCu, ChiSoChotCu, MaDongHoMoi, ChiSoDauMoi, NgayThay, LyDo, MaNVThucHien
            FROM LichSuThayDongHo
            WHERE MaDongHoMoi = @MaDongHoMoi AND MaKy = @MaKy
            ORDER BY MaThay DESC;";

        var parameters = new SqlParameter[]
        {
            new("@MaDongHoMoi", SqlDbType.Int) { Value = maDongHoMoi },
            new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        if (dt.Rows.Count == 0)
            return null;

        DataRow row = dt.Rows[0];
        return new LichSuThayDongHoDTO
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
            MaNVThucHien = Convert.ToInt32(row["MaNVThucHien"])
        };
    }

    /// <summary>
    /// Lấy chỉ số cuối kỳ liền trước của một đồng hồ (nếu chưa có kỳ nào thì lấy ChiSoKhoiTao)
    /// </summary>
    public int LayChiSoCuoiCuaDongHoTruocKy(int maDongHo, string maKyHienTai)
    {
        const string sql = @"
            SELECT TOP 1 ChiSoMoi
            FROM ChiSoNuoc
            WHERE MaDongHo = @MaDongHo AND MaKy < @MaKyHienTai
            ORDER BY MaKy DESC;";

        var p1 = new SqlParameter[]
        {
            new("@MaDongHo", SqlDbType.Int) { Value = maDongHo },
            new("@MaKyHienTai", SqlDbType.VarChar, 10) { Value = maKyHienTai.Trim() }
        };

        object? val = DatabaseHelper.ExecuteScalar(sql, p1);
        if (val != null)
            return Convert.ToInt32(val);

        const string sqlInit = "SELECT ChiSoKhoiTao FROM DongHoNuoc WHERE MaDongHo = @MaDongHo;";
        var p2 = new SqlParameter[]
        {
            new("@MaDongHo", SqlDbType.Int) { Value = maDongHo }
        };

        object? initVal = DatabaseHelper.ExecuteScalar(sqlInit, p2);
        return initVal != null ? Convert.ToInt32(initVal) : 0;
    }
}
