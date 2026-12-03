using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu bảng KhachHang
/// </summary>
public class KhachHangDAL
{
    public List<KhachHangDTO> LayDanhSach(
        string? tuKhoa = null,
        string? maTuyen = null,
        string? nhomDoiTuong = null,
        bool? trangThai = null)
    {
        const string sql = @"
            SELECT kh.MaKH, kh.HoTen, kh.DiaChi, kh.SoDienThoai, kh.CCCD_MST,
                   kh.NhomDoiTuong, kh.SoHoDungChung, kh.MaTuyen, kh.NgayDangKy, kh.TrangThai,
                   td.TenTuyen,
                   dh.SoSeri AS SoSeriDongHoDangDung
            FROM KhachHang kh
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            LEFT JOIN DongHoNuoc dh ON kh.MaKH = dh.MaKH AND dh.TrangThai = 'DangDung'
            WHERE (@TuKhoa IS NULL
                   OR kh.MaKH LIKE @TuKhoaPattern
                   OR kh.HoTen LIKE @TuKhoaPattern
                   OR kh.SoDienThoai LIKE @TuKhoaPattern
                   OR kh.DiaChi LIKE @TuKhoaPattern
                   OR kh.CCCD_MST LIKE @TuKhoaPattern)
              AND (@MaTuyen IS NULL OR kh.MaTuyen = @MaTuyen)
              AND (@NhomDoiTuong IS NULL OR kh.NhomDoiTuong = @NhomDoiTuong)
              AND (@TrangThai IS NULL OR kh.TrangThai = @TrangThai)
            ORDER BY kh.MaKH ASC;";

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
            new("@MaTuyen", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(maTuyen) ? DBNull.Value : maTuyen.Trim()
            },
            new("@NhomDoiTuong", SqlDbType.VarChar, 20)
            {
                Value = string.IsNullOrWhiteSpace(nhomDoiTuong) ? DBNull.Value : nhomDoiTuong.Trim()
            },
            new("@TrangThai", SqlDbType.Bit)
            {
                Value = trangThai.HasValue ? trangThai.Value : DBNull.Value
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);
        var list = new List<KhachHangDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(MapRow(row));
        }
        return list;
    }

    public KhachHangDTO? LayTheoMa(string maKH)
    {
        const string sql = @"
            SELECT kh.MaKH, kh.HoTen, kh.DiaChi, kh.SoDienThoai, kh.CCCD_MST,
                   kh.NhomDoiTuong, kh.SoHoDungChung, kh.MaTuyen, kh.NgayDangKy, kh.TrangThai,
                   td.TenTuyen,
                   dh.SoSeri AS SoSeriDongHoDangDung
            FROM KhachHang kh
            INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
            LEFT JOIN DongHoNuoc dh ON kh.MaKH = dh.MaKH AND dh.TrangThai = 'DangDung'
            WHERE kh.MaKH = @MaKH;";

        var p = new SqlParameter[]
        {
            new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
    }

    public bool KiemTraTonTaiMaKH(string maKH)
    {
        const string sql = "SELECT COUNT(1) FROM KhachHang WHERE MaKH = @MaKH;";
        var p = new SqlParameter[]
        {
            new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() }
        };
        return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p) ?? 0) > 0;
    }

    public string GoiYMaKhachHangMoi()
    {
        const string sql = @"
            SELECT TOP 1 MaKH
            FROM KhachHang
            WHERE MaKH LIKE 'KH[0-9][0-9][0-9][0-9]%'
            ORDER BY LEN(MaKH) DESC, MaKH DESC;";

        object? lastObj = DatabaseHelper.ExecuteScalar(sql);
        if (lastObj != null)
        {
            string lastCode = lastObj.ToString()!.Trim();
            if (lastCode.StartsWith("KH", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(lastCode[2..], out int num))
            {
                return $"KH{(num + 1):D4}";
            }
        }
        return "KH0001";
    }

    public bool ThemMoi(KhachHangDTO kh)
    {
        const string sql = @"
            INSERT INTO KhachHang (MaKH, HoTen, DiaChi, SoDienThoai, CCCD_MST, NhomDoiTuong, SoHoDungChung, MaTuyen, NgayDangKy, TrangThai)
            VALUES (@MaKH, @HoTen, @DiaChi, @SoDienThoai, @CCCD_MST, @NhomDoiTuong, @SoHoDungChung, @MaTuyen, @NgayDangKy, @TrangThai);";

        return DatabaseHelper.ExecuteNonQuery(sql, BuildParameters(kh)) > 0;
    }

    public bool CapNhat(KhachHangDTO kh)
    {
        const string sql = @"
            UPDATE KhachHang
            SET HoTen = @HoTen,
                DiaChi = @DiaChi,
                SoDienThoai = @SoDienThoai,
                CCCD_MST = @CCCD_MST,
                NhomDoiTuong = @NhomDoiTuong,
                SoHoDungChung = @SoHoDungChung,
                MaTuyen = @MaTuyen,
                NgayDangKy = @NgayDangKy,
                TrangThai = @TrangThai
            WHERE MaKH = @MaKH;";

        return DatabaseHelper.ExecuteNonQuery(sql, BuildParameters(kh)) > 0;
    }

    public bool CapNhatTrangThai(string maKH, bool trangThai)
    {
        const string sql = "UPDATE KhachHang SET TrangThai = @TrangThai WHERE MaKH = @MaKH;";
        var p = new SqlParameter[]
        {
            new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() },
            new("@TrangThai", SqlDbType.Bit) { Value = trangThai }
        };
        return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
    }

    /// <summary>
    /// UC-06: Kiểm tra khách hàng còn hóa đơn ChuaThu không trước khi ngừng cấp nước (TrangThai = 0)
    /// </summary>
    public (int SoHoaDonChuaThu, decimal TongTienNo) KiemTraCongNoChuaThu(string maKH)
    {
        const string sql = @"
            SELECT COUNT(1) AS SoHD, ISNULL(SUM(TongTien), 0) AS TongNo
            FROM HoaDon
            WHERE MaKH = @MaKH AND TrangThaiThanhToan = 'ChuaThu';";

        var p = new SqlParameter[]
        {
            new("@MaKH", SqlDbType.VarChar, 20) { Value = maKH.Trim() }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        if (dt.Rows.Count == 0)
            return (0, 0m);

        return (
            Convert.ToInt32(dt.Rows[0]["SoHD"]),
            Convert.ToDecimal(dt.Rows[0]["TongNo"])
        );
    }

    private static SqlParameter[] BuildParameters(KhachHangDTO kh) =>
    [
        new SqlParameter("@MaKH", SqlDbType.VarChar, 20) { Value = kh.MaKH.Trim() },
        new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = kh.HoTen.Trim() },
        new SqlParameter("@DiaChi", SqlDbType.NVarChar, 200) { Value = kh.DiaChi.Trim() },
        new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 15)
        {
            Value = string.IsNullOrWhiteSpace(kh.SoDienThoai) ? DBNull.Value : kh.SoDienThoai.Trim()
        },
        new SqlParameter("@CCCD_MST", SqlDbType.VarChar, 20)
        {
            Value = string.IsNullOrWhiteSpace(kh.CCCD_MST) ? DBNull.Value : kh.CCCD_MST.Trim()
        },
        new SqlParameter("@NhomDoiTuong", SqlDbType.VarChar, 20) { Value = kh.NhomDoiTuong },
        new SqlParameter("@SoHoDungChung", SqlDbType.Int) { Value = kh.SoHoDungChung },
        new SqlParameter("@MaTuyen", SqlDbType.VarChar, 20) { Value = kh.MaTuyen.Trim() },
        new SqlParameter("@NgayDangKy", SqlDbType.Date) { Value = kh.NgayDangKy.Date },
        new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = kh.TrangThai }
    ];

    private static KhachHangDTO MapRow(DataRow row) => new()
    {
        MaKH = row["MaKH"].ToString() ?? string.Empty,
        HoTen = row["HoTen"].ToString() ?? string.Empty,
        DiaChi = row["DiaChi"].ToString() ?? string.Empty,
        SoDienThoai = row["SoDienThoai"] == DBNull.Value ? null : row["SoDienThoai"].ToString(),
        CCCD_MST = row["CCCD_MST"] == DBNull.Value ? null : row["CCCD_MST"].ToString(),
        NhomDoiTuong = row["NhomDoiTuong"].ToString() ?? AppConstants.NhomDoiTuong.SinhHoat,
        SoHoDungChung = Convert.ToInt32(row["SoHoDungChung"]),
        MaTuyen = row["MaTuyen"].ToString() ?? string.Empty,
        NgayDangKy = Convert.ToDateTime(row["NgayDangKy"]),
        TrangThai = Convert.ToBoolean(row["TrangThai"]),
        TenTuyen = row["TenTuyen"] == DBNull.Value ? null : row["TenTuyen"].ToString(),
        SoSeriDongHoDangDung = row["SoSeriDongHoDangDung"] == DBNull.Value ? "Chưa gắn" : row["SoSeriDongHoDangDung"].ToString()
    };
}
