using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng BangGiaNuoc và ChiTietBacGia
/// </summary>
public class BangGiaNuocDAL
{
    public List<BangGiaNuocDTO> LayDanhSachBangGia()
    {
        const string sql = @"
            SELECT MaBangGia, TenBangGia, NgayHieuLuc, TyLeVAT, TyLePhiBVMT, DangApDung, GhiChu
            FROM BangGiaNuoc
            ORDER BY DangApDung DESC, NgayHieuLuc DESC, MaBangGia DESC;";

        DataTable dt = DatabaseHelper.ExecuteQuery(sql);
        var list = new List<BangGiaNuocDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new BangGiaNuocDTO
            {
                MaBangGia = Convert.ToInt32(row["MaBangGia"]),
                TenBangGia = row["TenBangGia"].ToString() ?? string.Empty,
                NgayHieuLuc = Convert.ToDateTime(row["NgayHieuLuc"]),
                TyLeVAT = Convert.ToDecimal(row["TyLeVAT"]),
                TyLePhiBVMT = Convert.ToDecimal(row["TyLePhiBVMT"]),
                DangApDung = Convert.ToBoolean(row["DangApDung"]),
                GhiChu = row["GhiChu"] == DBNull.Value ? null : row["GhiChu"].ToString()
            });
        }
        return list;
    }

    public BangGiaNuocDTO? LayTheoMa(int maBangGia)
    {
        const string sql = @"
            SELECT MaBangGia, TenBangGia, NgayHieuLuc, TyLeVAT, TyLePhiBVMT, DangApDung, GhiChu
            FROM BangGiaNuoc
            WHERE MaBangGia = @MaBangGia;";

        var p = new SqlParameter[] { new("@MaBangGia", SqlDbType.Int) { Value = maBangGia } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        if (dt.Rows.Count == 0) return null;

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

    public List<ChiTietBacGiaDTO> LayChiTietTheoBangGia(int maBangGia)
    {
        const string sql = @"
            SELECT MaChiTiet, MaBangGia, NhomDoiTuong, BacThu, TuMuc, DenMuc, DonGia
            FROM ChiTietBacGia
            WHERE MaBangGia = @MaBangGia
            ORDER BY CASE NhomDoiTuong
                        WHEN 'SinhHoat' THEN 1
                        WHEN 'HanhChinh' THEN 2
                        WHEN 'SanXuat' THEN 3
                        WHEN 'KinhDoanh' THEN 4
                        ELSE 5 END,
                     BacThu ASC;";

        var p = new SqlParameter[] { new("@MaBangGia", SqlDbType.Int) { Value = maBangGia } };
        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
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

    public bool KiemTraDaPhatSinhHoaDon(int maBangGia)
    {
        const string sql = "SELECT COUNT(1) FROM HoaDon WHERE MaBangGia = @MaBangGia;";
        var p = new SqlParameter[] { new("@MaBangGia", SqlDbType.Int) { Value = maBangGia } };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0) > 0;
    }

    public int ThemBangGia(SqlConnection conn, SqlTransaction trans, BangGiaNuocDTO bg)
    {
        if (bg.DangApDung)
        {
            DatabaseHelper.ExecuteNonQuery(conn, trans, "UPDATE BangGiaNuoc SET DangApDung = 0 WHERE DangApDung = 1;");
        }

        const string sql = @"
            INSERT INTO BangGiaNuoc (TenBangGia, NgayHieuLuc, TyLeVAT, TyLePhiBVMT, DangApDung, GhiChu)
            VALUES (@TenBangGia, @NgayHieuLuc, @TyLeVAT, @TyLePhiBVMT, @DangApDung, @GhiChu);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var p = new SqlParameter[]
        {
            new("@TenBangGia", SqlDbType.NVarChar, 150) { Value = bg.TenBangGia.Trim() },
            new("@NgayHieuLuc", SqlDbType.Date) { Value = bg.NgayHieuLuc.Date },
            new("@TyLeVAT", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = bg.TyLeVAT },
            new("@TyLePhiBVMT", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = bg.TyLePhiBVMT },
            new("@DangApDung", SqlDbType.Bit) { Value = bg.DangApDung },
            new("@GhiChu", SqlDbType.NVarChar, 250)
            {
                Value = string.IsNullOrWhiteSpace(bg.GhiChu) ? DBNull.Value : bg.GhiChu.Trim()
            }
        };

        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(conn, trans, sql, p) ?? 0);
    }

    public void ThemChiTietBacGia(SqlConnection conn, SqlTransaction trans, ChiTietBacGiaDTO ct)
    {
        const string sql = @"
            INSERT INTO ChiTietBacGia (MaBangGia, NhomDoiTuong, BacThu, TuMuc, DenMuc, DonGia)
            VALUES (@MaBangGia, @NhomDoiTuong, @BacThu, @TuMuc, @DenMuc, @DonGia);";

        var p = new SqlParameter[]
        {
            new("@MaBangGia", SqlDbType.Int) { Value = ct.MaBangGia },
            new("@NhomDoiTuong", SqlDbType.VarChar, 20) { Value = ct.NhomDoiTuong },
            new("@BacThu", SqlDbType.Int) { Value = ct.BacThu },
            new("@TuMuc", SqlDbType.Int) { Value = ct.TuMuc },
            new("@DenMuc", SqlDbType.Int) { Value = ct.DenMuc.HasValue ? ct.DenMuc.Value : DBNull.Value },
            new("@DonGia", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = ct.DonGia }
        };

        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p);
    }

    public void CapNhatDonGiaChiTiet(SqlConnection conn, SqlTransaction trans, int maChiTiet, decimal donGiaMoi)
    {
        const string sql = "UPDATE ChiTietBacGia SET DonGia = @DonGia WHERE MaChiTiet = @MaChiTiet;";
        var p = new SqlParameter[]
        {
            new("@MaChiTiet", SqlDbType.Int) { Value = maChiTiet },
            new("@DonGia", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = donGiaMoi }
        };
        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p);
    }

    public void KichHoatBangGia(SqlConnection conn, SqlTransaction trans, int maBangGia)
    {
        DatabaseHelper.ExecuteNonQuery(conn, trans, "UPDATE BangGiaNuoc SET DangApDung = 0 WHERE DangApDung = 1;");

        const string sql = "UPDATE BangGiaNuoc SET DangApDung = 1 WHERE MaBangGia = @MaBangGia;";
        var p = new SqlParameter[] { new("@MaBangGia", SqlDbType.Int) { Value = maBangGia } };
        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p);
    }

    public void CapNhatThongTinBangGia(SqlConnection conn, SqlTransaction trans, BangGiaNuocDTO bg)
    {
        const string sql = @"
            UPDATE BangGiaNuoc
            SET TenBangGia = @TenBangGia,
                NgayHieuLuc = @NgayHieuLuc,
                TyLeVAT = @TyLeVAT,
                TyLePhiBVMT = @TyLePhiBVMT,
                GhiChu = @GhiChu
            WHERE MaBangGia = @MaBangGia;";

        var p = new SqlParameter[]
        {
            new("@MaBangGia", SqlDbType.Int) { Value = bg.MaBangGia },
            new("@TenBangGia", SqlDbType.NVarChar, 150) { Value = bg.TenBangGia.Trim() },
            new("@NgayHieuLuc", SqlDbType.Date) { Value = bg.NgayHieuLuc.Date },
            new("@TyLeVAT", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = bg.TyLeVAT },
            new("@TyLePhiBVMT", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = bg.TyLePhiBVMT },
            new("@GhiChu", SqlDbType.NVarChar, 250)
            {
                Value = string.IsNullOrWhiteSpace(bg.GhiChu) ? DBNull.Value : bg.GhiChu.Trim()
            }
        };
        DatabaseHelper.ExecuteNonQuery(conn, trans, sql, p);
    }

    public void XoaBangGiaChuaPhatSinhHoaDon(SqlConnection conn, SqlTransaction trans, int maBangGia)
    {
        var p1 = new SqlParameter[] { new("@MaBangGia", SqlDbType.Int) { Value = maBangGia } };
        DatabaseHelper.ExecuteNonQuery(conn, trans, "DELETE FROM ChiTietBacGia WHERE MaBangGia = @MaBangGia;", p1);

        var p2 = new SqlParameter[] { new("@MaBangGia", SqlDbType.Int) { Value = maBangGia } };
        DatabaseHelper.ExecuteNonQuery(conn, trans, "DELETE FROM BangGiaNuoc WHERE MaBangGia = @MaBangGia;", p2);
    }
}
