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
}
