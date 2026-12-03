using Microsoft.Data.SqlClient;
using QuanLyTienNuoc.DAL;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Dịch vụ cấu hình chuỗi kết nối SQL Server cho tầng GUI (đảm bảo GUI không gọi thẳng DAL)
/// </summary>
public class CauHinhKetNoiBLL
{
    public string LayChuoiKetNoiHienTai() => DatabaseHelper.ConnectionString;

    public string LayChuoiKetNoiMacDinh() => DatabaseHelper.DefaultConnectionString;

    public bool KiemTraKetNoi(string? chuoiKetNoi, out string thongBao)
    {
        return DatabaseHelper.TestConnection(chuoiKetNoi, out thongBao);
    }

    public void LuuChuoiKetNoi(string chuoiKetNoiMoi)
    {
        if (string.IsNullOrWhiteSpace(chuoiKetNoiMoi))
            throw new ArgumentException("Chuỗi kết nối không được để trống.");

        // Kiểm tra cú pháp hợp lệ bằng SqlConnectionStringBuilder trước khi lưu
        _ = new SqlConnectionStringBuilder(chuoiKetNoiMoi.Trim());
        DatabaseHelper.SaveConnectionString(chuoiKetNoiMoi.Trim());
    }

    /// <summary>
    /// Dựng nhanh chuỗi kết nối chuẩn cho cả Windows Authentication và SQL Server Authentication (LAN)
    /// </summary>
    public string TaoChuoiKetNoi(
        string server,
        string database,
        bool windowsAuth,
        string? sqlUser = null,
        string? sqlPassword = null)
    {
        if (string.IsNullOrWhiteSpace(server))
            throw new ArgumentException("Vui lòng nhập tên máy chủ hoặc địa chỉ IP SQL Server.");
        if (string.IsNullOrWhiteSpace(database))
            throw new ArgumentException("Vui lòng nhập tên Cơ sở dữ liệu.");

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = server.Trim(),
            InitialCatalog = database.Trim(),
            TrustServerCertificate = true
        };

        if (windowsAuth)
        {
            builder.IntegratedSecurity = true;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(sqlUser))
                throw new ArgumentException("Vui lòng nhập tài khoản SQL Server (ví dụ: sa).");

            builder.IntegratedSecurity = false;
            builder.UserID = sqlUser.Trim();
            builder.Password = sqlPassword ?? string.Empty;
        }

        return builder.ConnectionString;
    }
}
