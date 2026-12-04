using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp truy xuất dữ liệu Báo cáo thống kê từ View vw_ThongKeDoanhThuTheoKy
/// </summary>
public class BaoCaoDAL
{
    public List<DoanhThuTheoKyViewDTO> LayThongKeDoanhThu(string? maKy = null, int? nam = null)
    {
        const string sql = @"
            SELECT tk.MaKy, tk.NhomDoiTuong, tk.SoHoaDon, tk.TongSanLuongM3,
                   tk.TongTienNuoc, tk.TongVAT, tk.TongPhiBVMT,
                   tk.TongDoanhThuPhatSinh, tk.DoanhThuDaThu, tk.CongNoTonDong
            FROM vw_ThongKeDoanhThuTheoKy tk
            INNER JOIN KyGhiChiSo ky ON tk.MaKy = ky.MaKy
            WHERE (@MaKy IS NULL OR tk.MaKy = @MaKy)
              AND (@Nam IS NULL OR ky.Nam = @Nam)
            ORDER BY tk.MaKy DESC,
                     CASE tk.NhomDoiTuong
                         WHEN 'SinhHoat' THEN 1
                         WHEN 'HanhChinh' THEN 2
                         WHEN 'SanXuat' THEN 3
                         WHEN 'KinhDoanh' THEN 4
                         ELSE 5
                     END ASC;";

        var p = new SqlParameter[]
        {
            new("@MaKy", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(maKy) ? DBNull.Value : maKy.Trim()
            },
            new("@Nam", SqlDbType.Int)
            {
                Value = nam.HasValue && nam.Value > 0 ? nam.Value : DBNull.Value
            }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
        var list = new List<DoanhThuTheoKyViewDTO>(dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            list.Add(new DoanhThuTheoKyViewDTO
            {
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                NhomDoiTuong = row["NhomDoiTuong"].ToString() ?? string.Empty,
                SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                TongSanLuongM3 = Convert.ToInt32(row["TongSanLuongM3"]),
                TongTienNuoc = Convert.ToDecimal(row["TongTienNuoc"]),
                TongVAT = Convert.ToDecimal(row["TongVAT"]),
                TongPhiBVMT = Convert.ToDecimal(row["TongPhiBVMT"]),
                TongDoanhThuPhatSinh = Convert.ToDecimal(row["TongDoanhThuPhatSinh"]),
                DoanhThuDaThu = Convert.ToDecimal(row["DoanhThuDaThu"]),
                CongNoTonDong = Convert.ToDecimal(row["CongNoTonDong"])
            });
        }
        return list;
    }

    public List<int> LayDanhSachNamCoDuLieu()
    {
        const string sql = "SELECT DISTINCT Nam FROM KyGhiChiSo ORDER BY Nam DESC;";
        DataTable dt = DatabaseHelper.ExecuteQuery(sql);
        var years = new List<int>();
        foreach (DataRow row in dt.Rows)
        {
            years.Add(Convert.ToInt32(row["Nam"]));
        }
        return years;
    }

    public TongQuanHeThongDTO LayTongQuanDashboard(int? maNVGhiChiSo = null)
    {
        var dto = new TongQuanHeThongDTO();

        const string sqlSummary = @"
            DECLARE @MaKyMo VARCHAR(10), @HanTT DATE;
            SELECT TOP 1 @MaKyMo = MaKy, @HanTT = HanThanhToan
            FROM KyGhiChiSo
            WHERE TrangThaiKy = 'DangMo'
            ORDER BY Nam DESC, Thang DESC;

            SELECT
                ISNULL(@MaKyMo, N'Chưa mở kỳ') AS MaKyDangMo,
                @HanTT AS HanThanhToanKyMo,
                (SELECT COUNT(1) FROM KhachHang WHERE TrangThai = 1) AS TongKHDangCap,
                (SELECT COUNT(1) FROM DongHoNuoc WHERE TrangThai = 'DangDung') AS TongDHDangDung,
                (SELECT COUNT(1) FROM DongHoNuoc WHERE TrangThai = 'Hong') AS SoDHHong,
                (SELECT COUNT(1)
                 FROM KhachHang kh
                 INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
                 WHERE kh.TrangThai = 1
                   AND (@MaNV IS NULL OR td.MaNVPhuTrach = @MaNV)
                   AND EXISTS (SELECT 1 FROM DongHoNuoc dh WHERE dh.MaKH = kh.MaKH AND dh.TrangThai IN ('DangDung', 'Hong'))
                ) AS SoHoCanGhi,
                (SELECT COUNT(1)
                 FROM ChiSoNuoc cs
                 INNER JOIN DongHoNuoc dh ON cs.MaDongHo = dh.MaDongHo
                 INNER JOIN KhachHang kh ON dh.MaKH = kh.MaKH
                 INNER JOIN TuyenDoc td ON kh.MaTuyen = td.MaTuyen
                 WHERE (@MaKyMo IS NOT NULL AND cs.MaKy = @MaKyMo)
                   AND (@MaNV IS NULL OR td.MaNVPhuTrach = @MaNV)
                ) AS SoHoDaGhi,
                (SELECT COUNT(1) FROM ChiSoNuoc WHERE TrangThaiDuyet = 'ChoDuyet') AS SoChoDuyet,
                (SELECT COUNT(1) FROM ChiSoNuoc WHERE TrangThaiDuyet = 'ChoDuyet' AND CanhBaoBatThuong = 1) AS SoBatThuong,
                (SELECT COUNT(1) FROM vw_DanhSachCongNo) AS SoHDChuaThu,
                (SELECT ISNULL(SUM(TongTien), 0) FROM vw_DanhSachCongNo) AS TongTienChuaThu,
                (SELECT COUNT(1) FROM vw_DanhSachCongNo WHERE SoNgayQuaHan > 0) AS SoHDQuaHan;";

        var p = new SqlParameter[]
        {
            new("@MaNV", SqlDbType.Int) { Value = maNVGhiChiSo.HasValue ? maNVGhiChiSo.Value : DBNull.Value }
        };

        DataTable dt = DatabaseHelper.ExecuteQuery(sqlSummary, p);
        if (dt.Rows.Count > 0)
        {
            DataRow r = dt.Rows[0];
            dto.MaKyDangMo = r["MaKyDangMo"].ToString() ?? "Chưa mở kỳ";
            dto.HanThanhToanKyMo = r["HanThanhToanKyMo"] == DBNull.Value ? null : Convert.ToDateTime(r["HanThanhToanKyMo"]);
            dto.TongKhachHangDangCap = Convert.ToInt32(r["TongKHDangCap"]);
            dto.TongDongHoDangDung = Convert.ToInt32(r["TongDHDangDung"]);
            dto.SoDongHoHong = Convert.ToInt32(r["SoDHHong"]);
            dto.SoHoCanGhiTrongKy = Convert.ToInt32(r["SoHoCanGhi"]);
            dto.SoHoDaGhiTrongKy = Convert.ToInt32(r["SoHoDaGhi"]);
            dto.SoChiSoChoDuyet = Convert.ToInt32(r["SoChoDuyet"]);
            dto.SoChiSoBatThuongChoDuyet = Convert.ToInt32(r["SoBatThuong"]);
            dto.SoHoaDonChuaThu = Convert.ToInt32(r["SoHDChuaThu"]);
            dto.TongTienChuaThu = Convert.ToDecimal(r["TongTienChuaThu"]);
            dto.SoHoaDonQuaHan = Convert.ToInt32(r["SoHDQuaHan"]);
        }

        const string sqlTrend = @"
            SELECT TOP 6
                   MaKy,
                   SUM(TongDoanhThuPhatSinh) AS TongPhatSinh,
                   SUM(DoanhThuDaThu) AS DaThu,
                   SUM(CongNoTonDong) AS ConNo
            FROM vw_ThongKeDoanhThuTheoKy
            GROUP BY MaKy
            ORDER BY MaKy DESC;";

        DataTable dtTrend = DatabaseHelper.ExecuteQuery(sqlTrend);
        var trends = new List<DoanhThuKyTomTatDTO>(dtTrend.Rows.Count);
        foreach (DataRow row in dtTrend.Rows)
        {
            trends.Add(new DoanhThuKyTomTatDTO
            {
                MaKy = row["MaKy"].ToString() ?? string.Empty,
                TongPhatSinh = Convert.ToDecimal(row["TongPhatSinh"]),
                DaThu = Convert.ToDecimal(row["DaThu"]),
                ConNo = Convert.ToDecimal(row["ConNo"])
            });
        }
        trends.Reverse(); // Sắp xếp từ kỳ cũ sang kỳ mới để vẽ biểu đồ trái -> phải
        dto.XuHuongDoanhThu = trends;

        return dto;
    }
}
