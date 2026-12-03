using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng HoaDon và ChiTietHoaDon
/// </summary>
public class HoaDonDAL
{
    public DataTable LayChiSoDaDuyetChuaLapHoaDon(
        string maKy,
        string? maTuyen = null,
        SqlConnection? conn = null,
        SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT cs.MaChiSo, cs.MaKy, cs.SanLuongTieuThu,
                   kh.MaKH, kh.HoTen, kh.NhomDoiTuong, kh.SoHoDungChung, kh.MaTuyen
            FROM ChiSoNuoc cs
            INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            WHERE cs.MaKy = @MaKy
              AND cs.TrangThaiDuyet = 'DaDuyet'
              AND (@MaTuyen IS NULL OR kh.MaTuyen = @MaTuyen)
              AND NOT EXISTS (
                  SELECT 1
                  FROM HoaDon hd
                  WHERE hd.MaChiSo = cs.MaChiSo
                    AND hd.TrangThaiThanhToan <> 'DaHuy'
              )
            ORDER BY kh.MaKH ASC;";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() },
            new("@MaTuyen", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(maTuyen) ? DBNull.Value : maTuyen.Trim()
            }
        };

        return conn != null
            ? DatabaseHelper.ExecuteQuery(conn, trans, sql, p)
            : DatabaseHelper.ExecuteQuery(sql, p);
    }

    /// <summary>
    /// Sinh số thứ tự bắt đầu cho mã hóa đơn dạng HDYYYYMM0001 bên trong SqlTransaction (UPDLOCK, HOLDLOCK)
    /// </summary>
    public int LaySoThuTuHoaDonTiepTheo(SqlConnection conn, SqlTransaction trans, string prefix)
    {
        const string sql = @"
            SELECT TOP 1 MaHoaDon
            FROM HoaDon WITH (UPDLOCK, HOLDLOCK)
            WHERE MaHoaDon LIKE @Pattern
            ORDER BY MaHoaDon DESC;";

        var p = new SqlParameter[]
        {
            new("@Pattern", SqlDbType.VarChar, 25) { Value = $"{prefix}%" }
        };

        object? val = DatabaseHelper.ExecuteScalar(conn, trans, sql, p);
        if (val != null)
        {
            string lastCode = val.ToString()!.Trim();
            if (lastCode.Length > prefix.Length &&
                int.TryParse(lastCode[prefix.Length..], out int currentSeq))
            {
                return currentSeq + 1;
            }
        }
        return 1;
    }

    public void ThemHoaDon(SqlConnection conn, SqlTransaction trans, HoaDonDTO hd)
    {
        const string sql = @"
            INSERT INTO HoaDon
                (MaHoaDon, MaChiSo, MaKy, MaKH, MaBangGia, NhomDoiTuongTaiKy, SoHoTaiKy,
                 TongSanLuong, TienNuocChuaThue, TienVAT, TienPhiBVMT, TongTien, TrangThaiThanhToan, MaNVLap)
            VALUES
                (@MaHoaDon, @MaChiSo, @MaKy, @MaKH, @MaBangGia, @NhomDoiTuongTaiKy, @SoHoTaiKy,
                 @TongSanLuong, @TienNuocChuaThue, @TienVAT, @TienPhiBVMT, @TongTien, 'ChuaThu', @MaNVLap);";

        var p = new SqlParameter[]
        {
            new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = hd.MaHoaDon },
            new("@MaChiSo", SqlDbType.Int) { Value = hd.MaChiSo },
            new("@MaKy", SqlDbType.VarChar, 10) { Value = hd.MaKy },
            new("@MaKH", SqlDbType.VarChar, 20) { Value = hd.MaKH },
            new("@MaBangGia", SqlDbType.Int) { Value = hd.MaBangGia },
            new("@NhomDoiTuongTaiKy", SqlDbType.VarChar, 20) { Value = hd.NhomDoiTuongTaiKy },
            new("@SoHoTaiKy", SqlDbType.Int) { Value = hd.SoHoTaiKy },
            new("@TongSanLuong", SqlDbType.Int) { Value = hd.TongSanLuong },
            new("@TienNuocChuaThue", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TienNuocChuaThue },
            new("@TienVAT", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TienVAT },
            new("@TienPhiBVMT", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TienPhiBVMT },
            new("@TongTien", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TongTien },
            new("@MaNVLap", SqlDbType.Int) { Value = hd.MaNVLap }
        };

        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p);
    }

    public void ThemChiTietHoaDon(SqlConnection conn, SqlTransaction trans, ChiTietHoaDonDTO cthd)
    {
        const string sql = @"
            INSERT INTO ChiTietHoaDon
                (MaHoaDon, BacThu, TuMuc, DenMuc, SanLuongBac, DonGiaApDung, ThanhTien)
            VALUES
                (@MaHoaDon, @BacThu, @TuMuc, @DenMuc, @SanLuongBac, @DonGiaApDung, @ThanhTien);";

        var p = new SqlParameter[]
        {
            new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = cthd.MaHoaDon },
            new("@BacThu", SqlDbType.Int) { Value = cthd.BacThu },
            new("@TuMuc", SqlDbType.Int) { Value = cthd.TuMuc },
            new("@DenMuc", SqlDbType.Int) { Value = cthd.DenMuc.HasValue ? cthd.DenMuc.Value : DBNull.Value },
            new("@SanLuongBac", SqlDbType.Int) { Value = cthd.SanLuongBac },
            new("@DonGiaApDung", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = cthd.DonGiaApDung },
            new("@ThanhTien", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = cthd.ThanhTien }
        };

        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p);
    }

    public List<HoaDonDTO> LayDanhSachHoaDon(
        string? maKy = null,
        string? maTuyen = null,
        string? trangThaiThanhToan = null,
        string? tuKhoa = null)
    {
        const string sql = @"
            SELECT hd.MaHoaDon, hd.MaChiSo, hd.MaKy, hd.MaKH, hd.MaBangGia,
                   hd.NhomDoiTuongTaiKy, hd.SoHoTaiKy, hd.TongSanLuong,
                   hd.TienNuocChuaThue, hd.TienVAT, hd.TienPhiBVMT, hd.TongTien,
                   hd.TrangThaiThanhToan, hd.NgayLap, hd.MaNVLap, hd.LyDoHuy,
                   kh.HoTen AS TenKhachHang, kh.DiaChi, kh.SoDienThoai, kh.MaTuyen,
                   td.TenTuyen,
                   bg.TenBangGia, bg.TyLeVAT, bg.TyLePhiBVMT,
                   cs.ChiSoCu, cs.ChiSoMoi,
                   dh.SoSeri AS SoSeriDongHo,
                   ky.HanThanhToan,
                   nv.HoTen AS TenNVLap
            FROM HoaDon hd
            INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            INNER JOIN BangGiaNuoc bg ON hd.MaBangGia = bg.MaBangGia
            INNER JOIN ChiSoNuoc cs ON hd.MaChiSo = cs.MaChiSo
            INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
            INNER JOIN KyGhiChiSo ky ON hd.MaKy = ky.MaKy
            INNER JOIN NguoiDung nv ON hd.MaNVLap = nv.MaND
            WHERE (@MaKy IS NULL OR hd.MaKy = @MaKy)
              AND (@MaTuyen IS NULL OR kh.MaTuyen = @MaTuyen)
              AND (@TrangThai IS NULL OR hd.TrangThaiThanhToan = @TrangThai)
              AND (@TuKhoa IS NULL
                   OR hd.MaHoaDon LIKE @TuKhoaPattern
                   OR hd.MaKH LIKE @TuKhoaPattern
                   OR kh.HoTen LIKE @TuKhoaPattern)
            ORDER BY hd.MaHoaDon DESC;";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(maKy) ? DBNull.Value : maKy.Trim()
            },
            new("@MaTuyen", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(maTuyen) ? DBNull.Value : maTuyen.Trim()
            },
            new("@TrangThai", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(trangThaiThanhToan) ? DBNull.Value : trangThaiThanhToan.Trim()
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

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<HoaDonDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public HoaDonDTO? LayTheoMa(string maHoaDon, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            SELECT hd.MaHoaDon, hd.MaChiSo, hd.MaKy, hd.MaKH, hd.MaBangGia,
                   hd.NhomDoiTuongTaiKy, hd.SoHoTaiKy, hd.TongSanLuong,
                   hd.TienNuocChuaThue, hd.TienVAT, hd.TienPhiBVMT, hd.TongTien,
                   hd.TrangThaiThanhToan, hd.NgayLap, hd.MaNVLap, hd.LyDoHuy,
                   kh.HoTen AS TenKhachHang, kh.DiaChi, kh.SoDienThoai, kh.MaTuyen,
                   td.TenTuyen,
                   bg.TenBangGia, bg.TyLeVAT, bg.TyLePhiBVMT,
                   cs.ChiSoCu, cs.ChiSoMoi,
                   dh.SoSeri AS SoSeriDongHo,
                   ky.HanThanhToan,
                   nv.HoTen AS TenNVLap
            FROM HoaDon hd
            INNER JOIN KhachHang kh ON hd.MaKH = kh.MaKH
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            INNER JOIN BangGiaNuoc bg ON hd.MaBangGia = bg.MaBangGia
            INNER JOIN ChiSoNuoc cs ON hd.MaChiSo = cs.MaChiSo
            INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
            INNER JOIN KyGhiChiSo ky ON hd.MaKy = ky.MaKy
            INNER JOIN NguoiDung nv ON hd.MaNVLap = nv.MaND
            WHERE hd.MaHoaDon = @MaHoaDon;";

        var p = new SqlParameter[] { new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = maHoaDon.Trim() } };
        DataTable dt = conn != null
            ? DatabaseHelper.ExecuteQuery(conn, trans, sql, p)
            : DatabaseHelper.ExecuteQuery(sql, p);

        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public List<ChiTietHoaDonDTO> LayChiTietHoaDon(string maHoaDon)
    {
        const string sql = @"
            SELECT MaCTHD, MaHoaDon, BacThu, TuMuc, DenMuc, SanLuongBac, DonGiaApDung, ThanhTien
            FROM ChiTietHoaDon
            WHERE MaHoaDon = @MaHoaDon
            ORDER BY BacThu ASC;";

        var p = new SqlParameter[] { new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = maHoaDon.Trim() } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<ChiTietHoaDonDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new ChiTietHoaDonDTO
            {
                MaCTHD = Convert.ToInt32(row["MaCTHD"]),
                MaHoaDon = row["MaHoaDon"].ToString() ?? string.Empty,
                BacThu = Convert.ToInt32(row["BacThu"]),
                TuMuc = Convert.ToInt32(row["TuMuc"]),
                DenMuc = row["DenMuc"] == DBNull.Value ? null : Convert.ToInt32(row["DenMuc"]),
                SanLuongBac = Convert.ToInt32(row["SanLuongBac"]),
                DonGiaApDung = Convert.ToDecimal(row["DonGiaApDung"]),
                ThanhTien = Convert.ToDecimal(row["ThanhTien"])
            });
        }
        return list;
    }

    /// <summary>
    /// UC-12: Khóa dòng (UPDLOCK, ROWLOCK) và đọc trực tiếp TrangThaiThanhToan trên SQL Server trước khi hủy
    /// </summary>
    public string? LayTrangThaiKhoaCapNhat(SqlConnection conn, SqlTransaction trans, string maHoaDon)
    {
        const string sql = @"
            SELECT TrangThaiThanhToan
            FROM HoaDon WITH (UPDLOCK, ROWLOCK)
            WHERE MaHoaDon = @MaHoaDon;";

        var p = new SqlParameter[]
        {
            new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = maHoaDon.Trim() }
        };

        object? val = DatabaseHelper.ExecuteScalar(conn, trans, sql, p);
        return val?.ToString();
    }

    public bool HuyHoaDon(SqlConnection conn, SqlTransaction trans, string maHoaDon, string lyDoHuy)
    {
        const string sql = @"
            UPDATE HoaDon WITH (ROWLOCK)
            SET TrangThaiThanhToan = 'DaHuy',
                LyDoHuy = @LyDoHuy
            WHERE MaHoaDon = @MaHoaDon AND TrangThaiThanhToan = 'ChuaThu';";

        var p = new SqlParameter[]
        {
            new("@MaHoaDon", SqlDbType.VarChar, 20) { Value = maHoaDon.Trim() },
            new("@LyDoHuy", SqlDbType.NVarChar, 250) { Value = lyDoHuy.Trim() }
        };

        return DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p) > 0;
    }

    private static HoaDonDTO MapRow(DataRow row) => new()
    {
        MaHoaDon = row["MaHoaDon"].ToString() ?? string.Empty,
        MaChiSo = Convert.ToInt32(row["MaChiSo"]),
        MaKy = row["MaKy"].ToString() ?? string.Empty,
        MaKH = row["MaKH"].ToString() ?? string.Empty,
        MaBangGia = Convert.ToInt32(row["MaBangGia"]),
        NhomDoiTuongTaiKy = row["NhomDoiTuongTaiKy"].ToString() ?? string.Empty,
        SoHoTaiKy = Convert.ToInt32(row["SoHoTaiKy"]),
        TongSanLuong = Convert.ToInt32(row["TongSanLuong"]),
        TienNuocChuaThue = Convert.ToDecimal(row["TienNuocChuaThue"]),
        TienVAT = Convert.ToDecimal(row["TienVAT"]),
        TienPhiBVMT = Convert.ToDecimal(row["TienPhiBVMT"]),
        TongTien = Convert.ToDecimal(row["TongTien"]),
        TrangThaiThanhToan = row["TrangThaiThanhToan"].ToString() ?? AppConstants.TrangThaiHoaDon.ChuaThu,
        NgayLap = Convert.ToDateTime(row["NgayLap"]),
        MaNVLap = Convert.ToInt32(row["MaNVLap"]),
        LyDoHuy = row["LyDoHuy"] == DBNull.Value ? null : row["LyDoHuy"].ToString(),
        TenKhachHang = row["TenKhachHang"].ToString(),
        DiaChi = row["DiaChi"].ToString(),
        SoDienThoai = row["SoDienThoai"] == DBNull.Value ? null : row["SoDienThoai"].ToString(),
        MaTuyen = row["MaTuyen"].ToString(),
        TenTuyen = row["TenTuyen"].ToString(),
        TenBangGia = row["TenBangGia"].ToString(),
        TyLeVAT = Convert.ToDecimal(row["TyLeVAT"]),
        TyLePhiBVMT = Convert.ToDecimal(row["TyLePhiBVMT"]),
        ChiSoCu = Convert.ToInt32(row["ChiSoCu"]),
        ChiSoMoi = Convert.ToInt32(row["ChiSoMoi"]),
        SoSeriDongHo = row["SoSeriDongHo"].ToString(),
        HanThanhToan = Convert.ToDateTime(row["HanThanhToan"]),
        TenNVLap = row["TenNVLap"].ToString()
    };
}
