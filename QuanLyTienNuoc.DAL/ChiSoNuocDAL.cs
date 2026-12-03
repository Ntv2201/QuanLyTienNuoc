using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng ChiSoNuoc (phục vụ Nhập chỉ số theo tuyến &amp; Kế toán duyệt chỉ số)
/// </summary>
public class ChiSoNuocDAL
{
    /// <summary>
    /// Nạp danh sách khách hàng trên tuyến cùng đồng hồ hiện hành và chỉ số cũ/mới trong kỳ
    /// </summary>
    public List<DongGhiChiSoDTO> LayDanhSachGhiSoTheoTuyen(string maKy, string maTuyen)
    {
        const string sql = @"
            WITH DongHoHienHanh AS (
                SELECT dh.*,
                       ROW_NUMBER() OVER (
                           PARTITION BY dh.MaKH
                           ORDER BY CASE WHEN dh.TrangThai = 'DangDung' THEN 0 ELSE 1 END, dh.MaDongHo DESC
                       ) AS rn
                FROM DongHoNuoc dh
                WHERE dh.TrangThai IN ('DangDung', 'Hong')
            )
            SELECT kh.MaKH, kh.HoTen AS TenKhachHang, kh.DiaChi, kh.MaTuyen,
                   dh.MaDongHo, dh.SoSeri, dh.SoChuSoBoDem, dh.TrangThai AS TrangThaiDongHoGoc,
                   cs.MaChiSo,
                   ISNULL(
                       cs.ChiSoCu,
                       CASE WHEN ls.MaThay IS NOT NULL THEN ls.ChiSoDauMoi
                            ELSE ISNULL((
                                SELECT TOP 1 cPrev.ChiSoMoi
                                FROM ChiSoNuoc cPrev
                                WHERE cPrev.MaDongHo = dh.MaDongHo AND cPrev.MaKy < @MaKy
                                ORDER BY cPrev.MaKy DESC
                            ), dh.ChiSoKhoiTao)
                       END
                   ) AS ChiSoCuGoiY,
                   cs.ChiSoMoi,
                   ISNULL(cs.SanLuongTieuThu, 0) AS SanLuongTieuThu,
                   ISNULL(
                       cs.TinhTrangDongHo,
                       CASE WHEN ls.MaThay IS NOT NULL THEN 'ThayMoi'
                            WHEN dh.TrangThai = 'Hong' THEN 'Hong'
                            ELSE 'BinhThuong'
                       END
                   ) AS TinhTrangHienThi,
                   ISNULL(cs.CanhBaoBatThuong, 0) AS CanhBaoBatThuong,
                   ISNULL(cs.TrangThaiDuyet, 'ChuaGhi') AS TrangThaiDuyet,
                   cs.GhiChu,
                   CASE WHEN ls.MaThay IS NOT NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS CoThayDongHoTrongKy
            FROM KhachHang kh
            INNER JOIN DongHoHienHanh dh ON kh.MaKH = dh.MaKH AND dh.rn = 1
            LEFT JOIN ChiSoNuoc cs ON cs.MaDongHo = dh.MaDongHo AND cs.MaKy = @MaKy
            LEFT JOIN LichSuThayDongHo ls ON ls.MaDongHoMoi = dh.MaDongHo AND ls.MaKy = @MaKy
            WHERE kh.TrangThai = 1 AND kh.MaTuyen = @MaTuyen
            ORDER BY kh.MaKH ASC;";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() },
            new("@MaTuyen", SqlDbType.VarChar, 20) { Value = maTuyen.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<DongGhiChiSoDTO>(dt.Rows.Count);
        int stt = 1;
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new DongGhiChiSoDTO
            {
                STT = stt++,
                MaChiSo = row["MaChiSo"] == DBNull.Value ? null : Convert.ToInt32(row["MaChiSo"]),
                MaKy = maKy.Trim(),
                MaTuyen = row["MaTuyen"].ToString() ?? string.Empty,
                MaKH = row["MaKH"].ToString() ?? string.Empty,
                TenKhachHang = row["TenKhachHang"].ToString() ?? string.Empty,
                DiaChi = row["DiaChi"].ToString() ?? string.Empty,
                MaDongHo = Convert.ToInt32(row["MaDongHo"]),
                SoSeri = row["SoSeri"].ToString() ?? string.Empty,
                SoChuSoBoDem = Convert.ToInt32(row["SoChuSoBoDem"]),
                ChiSoCu = Convert.ToInt32(row["ChiSoCuGoiY"]),
                ChiSoMoi = row["ChiSoMoi"] == DBNull.Value ? null : Convert.ToInt32(row["ChiSoMoi"]),
                SanLuongTieuThu = Convert.ToInt32(row["SanLuongTieuThu"]),
                TinhTrangDongHo = row["TinhTrangHienThi"].ToString() ?? AppConstants.TinhTrangGhiChiSo.BinhThuong,
                CanhBaoBatThuong = Convert.ToBoolean(row["CanhBaoBatThuong"]),
                TrangThaiDuyet = row["TrangThaiDuyet"].ToString() ?? "ChuaGhi",
                GhiChu = row["GhiChu"] == DBNull.Value ? null : row["GhiChu"].ToString(),
                CoThayDongHoTrongKy = Convert.ToBoolean(row["CoThayDongHoTrongKy"])
            });
        }
        return list;
    }

    public int LuuHoacCapNhatChiSo(ChiSoNuocDTO cs, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            DECLARE @ExistingId INT, @TrangThaiDuyet VARCHAR(20);
            SELECT @ExistingId = MaChiSo, @TrangThaiDuyet = TrangThaiDuyet
            FROM ChiSoNuoc
            WHERE MaKy = @MaKy AND MaDongHo = @MaDongHo;

            IF @ExistingId IS NOT NULL
            BEGIN
                IF @TrangThaiDuyet = 'DaDuyet'
                BEGIN
                    RAISERROR(N'Chỉ số này đã được Kế toán duyệt nên không thể ghi đè.', 16, 1);
                    RETURN;
                END

                UPDATE ChiSoNuoc
                SET ChiSoCu = @ChiSoCu,
                    ChiSoMoi = @ChiSoMoi,
                    SanLuongTieuThu = @SanLuongTieuThu,
                    TinhTrangDongHo = @TinhTrangDongHo,
                    CanhBaoBatThuong = @CanhBaoBatThuong,
                    NgayGhi = GETDATE(),
                    MaNVGhi = @MaNVGhi,
                    GhiChu = @GhiChu
                WHERE MaChiSo = @ExistingId;

                SELECT @ExistingId;
            END
            ELSE
            BEGIN
                INSERT INTO ChiSoNuoc
                    (MaKy, MaDongHo, ChiSoCu, ChiSoMoi, SanLuongTieuThu, TinhTrangDongHo, CanhBaoBatThuong, TrangThaiDuyet, MaNVGhi, GhiChu)
                VALUES
                    (@MaKy, @MaDongHo, @ChiSoCu, @ChiSoMoi, @SanLuongTieuThu, @TinhTrangDongHo, @CanhBaoBatThuong, 'ChoDuyet', @MaNVGhi, @GhiChu);

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            END";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10) { Value = cs.MaKy.Trim() },
            new("@MaDongHo", SqlDbType.Int) { Value = cs.MaDongHo },
            new("@ChiSoCu", SqlDbType.Int) { Value = cs.ChiSoCu },
            new("@ChiSoMoi", SqlDbType.Int) { Value = cs.ChiSoMoi },
            new("@SanLuongTieuThu", SqlDbType.Int) { Value = cs.SanLuongTieuThu },
            new("@TinhTrangDongHo", SqlDbType.VarChar, 20) { Value = cs.TinhTrangDongHo },
            new("@CanhBaoBatThuong", SqlDbType.Bit) { Value = cs.CanhBaoBatThuong },
            new("@MaNVGhi", SqlDbType.Int) { Value = cs.MaNVGhi },
            new("@GhiChu", SqlDbType.NVarChar, 250)
            {
                Value = string.IsNullOrWhiteSpace(cs.GhiChu) ? DBNull.Value : cs.GhiChu.Trim()
            }
        };

        object? res = conn != null
            ? DatabaseHelper.ExecuteScalar(conn, trans, sql, p)
            : DatabaseHelper.ExecuteScalar(sql, p);

        return Convert.ToInt32(res ?? 0);
    }

    public List<ChiSoNuocDTO> LayDanhSachChiSo(
        string maKy,
        string? maTuyen = null,
        string? trangThaiDuyet = null,
        bool chiXemBatThuong = false,
        string? tuKhoa = null)
    {
        const string sql = @"
            SELECT cs.MaChiSo, cs.MaKy, cs.MaDongHo, cs.ChiSoCu, cs.ChiSoMoi, cs.SanLuongTieuThu,
                   cs.TinhTrangDongHo, cs.CanhBaoBatThuong, cs.TrangThaiDuyet, cs.NgayGhi,
                   cs.MaNVGhi, cs.MaNVDuyet, cs.GhiChu,
                   dh.SoSeri, dh.SoChuSoBoDem,
                   kh.MaKH, kh.HoTen AS TenKhachHang, kh.DiaChi, kh.MaTuyen,
                   td.TenTuyen,
                   nvGhi.HoTen AS TenNVGhi,
                   nvDuyet.HoTen AS TenNVDuyet
            FROM ChiSoNuoc cs
            INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            INNER JOIN NguoiDung nvGhi ON cs.MaNVGhi = nvGhi.MaND
            LEFT JOIN NguoiDung nvDuyet ON cs.MaNVDuyet = nvDuyet.MaND
            WHERE cs.MaKy = @MaKy
              AND (@MaTuyen IS NULL OR kh.MaTuyen = @MaTuyen)
              AND (@TrangThaiDuyet IS NULL OR cs.TrangThaiDuyet = @TrangThaiDuyet)
              AND (@ChiBatThuong = 0 OR cs.CanhBaoBatThuong = 1)
              AND (@TuKhoa IS NULL
                   OR kh.MaKH LIKE @TuKhoaPattern
                   OR kh.HoTen LIKE @TuKhoaPattern
                   OR dh.SoSeri LIKE @TuKhoaPattern)
            ORDER BY cs.CanhBaoBatThuong DESC, kh.MaKH ASC;";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10) { Value = maKy.Trim() },
            new("@MaTuyen", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(maTuyen) ? DBNull.Value : maTuyen.Trim()
            },
            new("@TrangThaiDuyet", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(trangThaiDuyet) ? DBNull.Value : trangThaiDuyet.Trim()
            },
            new("@ChiBatThuong", SqlDbType.Bit) { Value = chiXemBatThuong },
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
        var list = new List<ChiSoNuocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public ChiSoNuocDTO? LayTheoMa(int maChiSo)
    {
        const string sql = @"
            SELECT cs.MaChiSo, cs.MaKy, cs.MaDongHo, cs.ChiSoCu, cs.ChiSoMoi, cs.SanLuongTieuThu,
                   cs.TinhTrangDongHo, cs.CanhBaoBatThuong, cs.TrangThaiDuyet, cs.NgayGhi,
                   cs.MaNVGhi, cs.MaNVDuyet, cs.GhiChu,
                   dh.SoSeri, dh.SoChuSoBoDem,
                   kh.MaKH, kh.HoTen AS TenKhachHang, kh.DiaChi, kh.MaTuyen,
                   td.TenTuyen,
                   nvGhi.HoTen AS TenNVGhi,
                   nvDuyet.HoTen AS TenNVDuyet
            FROM ChiSoNuoc cs
            INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            INNER JOIN NguoiDung nvGhi ON cs.MaNVGhi = nvGhi.MaND
            LEFT JOIN NguoiDung nvDuyet ON cs.MaNVDuyet = nvDuyet.MaND
            WHERE cs.MaChiSo = @MaChiSo;";

        var p = new SqlParameter[] { new("@MaChiSo", SqlDbType.Int) { Value = maChiSo } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    /// <summary>
    /// Lấy lịch sử 3 kỳ đã duyệt gần nhất của khách hàng (kể cả trên đồng hồ cũ nếu mới thay đồng hồ)
    /// </summary>
    public List<ChiSoNuocDTO> LayLichSu3KyGanNhatTheoKhachHang(string maKH, string maKyHienTai)
    {
        const string sql = @"
            SELECT TOP 3
                   cs.MaChiSo, cs.MaKy, cs.MaDongHo, cs.ChiSoCu, cs.ChiSoMoi, cs.SanLuongTieuThu,
                   cs.TinhTrangDongHo, cs.CanhBaoBatThuong, cs.TrangThaiDuyet, cs.NgayGhi,
                   cs.MaNVGhi, cs.MaNVDuyet, cs.GhiChu,
                   dh.SoSeri, dh.SoChuSoBoDem,
                   kh.MaKH, kh.HoTen AS TenKhachHang, kh.DiaChi, kh.MaTuyen,
                   td.TenTuyen,
                   nvGhi.HoTen AS TenNVGhi,
                   nvDuyet.HoTen AS TenNVDuyet
            FROM ChiSoNuoc cs
            INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
            INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            INNER JOIN NguoiDung nvGhi ON cs.MaNVGhi = nvGhi.MaND
            LEFT JOIN NguoiDung nvDuyet ON cs.MaNVDuyet = nvDuyet.MaND
            WHERE kh.MaKH = @MaKH
              AND cs.MaKy < @MaKyHienTai
              AND cs.TrangThaiDuyet = 'DaDuyet'
            ORDER BY cs.MaKy DESC;";

        var p = new SqlParameter[]
        {
            new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() },
            new("@MaKyHienTai", SqlDbType.VarChar, 10) { Value = maKyHienTai.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<ChiSoNuocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public bool CapNhatGhiChuChiSo(int maChiSo, string? ghiChu)
    {
        const string sql = "UPDATE ChiSoNuoc SET GhiChu = @GhiChu WHERE MaChiSo = @MaChiSo;";
        var p = new SqlParameter[]
        {
            new("@MaChiSo", SqlDbType.Int) { Value = maChiSo },
            new("@GhiChu", SqlDbType.NVarChar, 250)
            {
                Value = string.IsNullOrWhiteSpace(ghiChu) ? DBNull.Value : ghiChu.Trim()
            }
        };
        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    public bool DuyetChiSo(int maChiSo, int maNVDuyet, string? ghiChu = null, SqlConnection? conn = null, SqlTransaction? trans = null)
    {
        const string sql = @"
            UPDATE ChiSoNuoc
            SET TrangThaiDuyet = 'DaDuyet',
                MaNVDuyet = @MaNVDuyet,
                GhiChu = COALESCE(@GhiChu, GhiChu)
            WHERE MaChiSo = @MaChiSo AND TrangThaiDuyet = 'ChoDuyet';";

        var p = new SqlParameter[]
        {
            new("@MaChiSo", SqlDbType.Int) { Value = maChiSo },
            new("@MaNVDuyet", SqlDbType.Int) { Value = maNVDuyet },
            new("@GhiChu", SqlDbType.NVarChar, 250)
            {
                Value = ghiChu == null ? DBNull.Value : ghiChu.Trim()
            }
        };

        int rows = conn != null
            ? DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p)
            : DatabaseHelper.ExecuteNonQuery(sql, p);
        return rows > 0;
    }

    /// <summary>
    /// UC-10: Kế toán hiệu chỉnh ChiSoMoi / SanLuongTieuThu / TinhTrangDongHo khi bản ghi đang ở trạng thái ChoDuyet
    /// </summary>
    public bool HieuChinhChiSoChoDuyet(
        SqlConnection conn,
        SqlTransaction trans,
        int maChiSo,
        int chiSoMoi,
        int sanLuongTieuThu,
        string tinhTrangDongHo,
        bool canhBaoBatThuong,
        string? ghiChu)
    {
        const string sql = @"
            UPDATE ChiSoNuoc
            SET ChiSoMoi = @ChiSoMoi,
                SanLuongTieuThu = @SanLuongTieuThu,
                TinhTrangDongHo = @TinhTrangDongHo,
                CanhBaoBatThuong = @CanhBaoBatThuong,
                GhiChu = @GhiChu
            WHERE MaChiSo = @MaChiSo AND TrangThaiDuyet = 'ChoDuyet';";

        var p = new SqlParameter[]
        {
            new("@MaChiSo", SqlDbType.Int) { Value = maChiSo },
            new("@ChiSoMoi", SqlDbType.Int) { Value = chiSoMoi },
            new("@SanLuongTieuThu", SqlDbType.Int) { Value = sanLuongTieuThu },
            new("@TinhTrangDongHo", SqlDbType.VarChar, 20) { Value = tinhTrangDongHo },
            new("@CanhBaoBatThuong", SqlDbType.Bit) { Value = canhBaoBatThuong },
            new("@GhiChu", SqlDbType.NVarChar, 250)
            {
                Value = string.IsNullOrWhiteSpace(ghiChu) ? DBNull.Value : ghiChu.Trim()
            }
        };

        return DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p) > 0;
    }

    /// <summary>
    /// UC-10: Kiểm tra MaChiSo đã có hóa đơn hiệu lực (TrangThaiThanhToan &lt;&gt; 'DaHuy') chưa trước khi Bỏ duyệt
    /// </summary>
    public string? LayMaHoaDonHieuLucCuaChiSo(SqlConnection conn, SqlTransaction trans, int maChiSo)
    {
        const string sql = @"
            SELECT TOP 1 MaHoaDon
            FROM HoaDon WITH (UPDLOCK, HOLDLOCK)
            WHERE MaChiSo = @MaChiSo AND TrangThaiThanhToan <> 'DaHuy';";

        var p = new SqlParameter[] { new("@MaChiSo", SqlDbType.Int) { Value = maChiSo } };
        object? val = DatabaseHelper.ExecuteScalar(conn, trans, sql, p);
        return val?.ToString();
    }

    /// <summary>
    /// UC-10: Bỏ duyệt chỉ số trả về trạng thái ChoDuyet
    /// </summary>
    public bool BoDuyetChiSo(SqlConnection conn, SqlTransaction trans, int maChiSo)
    {
        const string sql = @"
            UPDATE ChiSoNuoc
            SET TrangThaiDuyet = 'ChoDuyet',
                MaNVDuyet = NULL
            WHERE MaChiSo = @MaChiSo AND TrangThaiDuyet = 'DaDuyet';";

        var p = new SqlParameter[] { new("@MaChiSo", SqlDbType.Int) { Value = maChiSo } };
        return DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p) > 0;
    }

    private static ChiSoNuocDTO MapRow(DataRow row) => new()
    {
        MaChiSo = Convert.ToInt32(row["MaChiSo"]),
        MaKy = row["MaKy"].ToString() ?? string.Empty,
        MaDongHo = Convert.ToInt32(row["MaDongHo"]),
        ChiSoCu = Convert.ToInt32(row["ChiSoCu"]),
        ChiSoMoi = Convert.ToInt32(row["ChiSoMoi"]),
        SanLuongTieuThu = Convert.ToInt32(row["SanLuongTieuThu"]),
        TinhTrangDongHo = row["TinhTrangDongHo"].ToString() ?? AppConstants.TinhTrangGhiChiSo.BinhThuong,
        CanhBaoBatThuong = Convert.ToBoolean(row["CanhBaoBatThuong"]),
        TrangThaiDuyet = row["TrangThaiDuyet"].ToString() ?? AppConstants.TrangThaiDuyet.ChoDuyet,
        NgayGhi = Convert.ToDateTime(row["NgayGhi"]),
        MaNVGhi = Convert.ToInt32(row["MaNVGhi"]),
        MaNVDuyet = row["MaNVDuyet"] == DBNull.Value ? null : Convert.ToInt32(row["MaNVDuyet"]),
        GhiChu = row["GhiChu"] == DBNull.Value ? null : row["GhiChu"].ToString(),
        SoSeri = row["SoSeri"].ToString(),
        SoChuSoBoDem = Convert.ToInt32(row["SoChuSoBoDem"]),
        MaKH = row["MaKH"].ToString(),
        TenKhachHang = row["TenKhachHang"].ToString(),
        DiaChi = row["DiaChi"].ToString(),
        MaTuyen = row["MaTuyen"].ToString(),
        TenTuyen = row["TenTuyen"].ToString(),
        TenNVGhi = row["TenNVGhi"].ToString(),
        TenNVDuyet = row["TenNVDuyet"] == DBNull.Value ? null : row["TenNVDuyet"].ToString()
    };
}
