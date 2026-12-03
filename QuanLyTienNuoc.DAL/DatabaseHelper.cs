using System.Data;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Data.SqlClient;

namespace QuanLyTienNuoc.DAL;

/// <summary>
/// Lớp quản lý kết nối SQL Server tập trung sử dụng Microsoft.Data.SqlClient (ADO.NET thuần).
/// Hỗ trợ đọc/ghi appsettings.json, thực thi truy vấn, Stored Procedure và SqlTransaction.
/// </summary>
public static class DatabaseHelper
{
    public const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=QuanLyTienNuoc;Trusted_Connection=True;TrustServerCertificate=True;";

    private static string? _cachedConnectionString;
    private static readonly object _syncLock = new();

    public static string ConfigFilePath => Path.Combine(AppContext.BaseDirectory, "appsettings.json");

    /// <summary>
    /// Lấy chuỗi kết nối hiện hành từ bộ nhớ đệm hoặc file appsettings.json
    /// </summary>
    public static string ConnectionString
    {
        get
        {
            lock (_syncLock)
            {
                if (!string.IsNullOrWhiteSpace(_cachedConnectionString))
                    return _cachedConnectionString;

                _cachedConnectionString = ReadConnectionStringFromFile();
                return _cachedConnectionString;
            }
        }
    }

    private static string ReadConnectionStringFromFile()
    {
        try
        {
            if (File.Exists(ConfigFilePath))
            {
                string json = File.ReadAllText(ConfigFilePath);
                var node = JsonNode.Parse(json);
                string? conn = node?["ConnectionStrings"]?["QuanLyTienNuocDb"]?.GetValue<string>();
                if (!string.IsNullOrWhiteSpace(conn))
                    return conn;
            }
        }
        catch
        {
            // Trường hợp file cấu hình lỗi định dạng thì dùng chuỗi mặc định an toàn
        }

        return DefaultConnectionString;
    }

    /// <summary>
    /// Lưu chuỗi kết nối mới vào appsettings.json (hỗ trợ đổi IP mạng LAN ngay trên frmLogin)
    /// </summary>
    public static void SaveConnectionString(string newConnectionString)
    {
        if (string.IsNullOrWhiteSpace(newConnectionString))
            throw new ArgumentException("Chuỗi kết nối không được để trống.", nameof(newConnectionString));

        lock (_syncLock)
        {
            var root = new JsonObject
            {
                ["ConnectionStrings"] = new JsonObject
                {
                    ["QuanLyTienNuocDb"] = newConnectionString.Trim()
                }
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string content = root.ToJsonString(options);

            File.WriteAllText(ConfigFilePath, content);

            // Nếu chạy trong môi trường phát triển (bin\Debug\net8.0-windows), đồng bộ về appsettings.json gốc của GUI
            try
            {
                DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
                for (int i = 0; i < 4 && dir?.Parent != null; i++)
                {
                    dir = dir.Parent;
                    string candidate = Path.Combine(dir.FullName, "appsettings.json");
                    if (File.Exists(candidate))
                    {
                        File.WriteAllText(candidate, content);
                        break;
                    }
                }
            }
            catch
            {
                // Không chặn luồng chính nếu thư mục nguồn chỉ đọc
            }

            _cachedConnectionString = newConnectionString.Trim();
        }
    }

    /// <summary>
    /// Khởi tạo đối tượng SqlConnection mới
    /// </summary>
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    /// <summary>
    /// Kiểm tra kết nối tới SQL Server với thời gian chờ ngắn (mặc định 5 giây)
    /// </summary>
    public static bool TestConnection(string? customConnectionString, out string message)
    {
        try
        {
            string rawConn = string.IsNullOrWhiteSpace(customConnectionString)
                ? ConnectionString
                : customConnectionString.Trim();

            var builder = new SqlConnectionStringBuilder(rawConn)
            {
                ConnectTimeout = 5
            };

            using var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand("SELECT DB_NAME(), @@SERVERNAME;", conn);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string dbName = reader.IsDBNull(0) ? "" : reader.GetString(0);
                string srvName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                message = $"Kết nối thành công tới máy chủ '{srvName}', CSDL '{dbName}'.";
            }
            else
            {
                message = "Kết nối SQL Server thành công.";
            }
            return true;
        }
        catch (Exception ex)
        {
            message = $"Không thể kết nối SQL Server: {ex.Message}";
            return false;
        }
    }

    public static DataTable ExecuteQuery(
        string query,
        SqlParameter[]? parameters = null,
        CommandType commandType = CommandType.Text)
    {
        using var conn = GetConnection();
        conn.Open();
        return ExecuteQuery(conn, null, query, parameters, commandType);
    }

    public static DataTable ExecuteQuery(
        SqlConnection conn,
        SqlTransaction? transaction,
        string query,
        SqlParameter[]? parameters = null,
        CommandType commandType = CommandType.Text)
    {
        using var cmd = CreateCommand(conn, transaction, query, parameters, commandType);
        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        cmd.Parameters.Clear();
        return dt;
    }

    public static int ExecuteNonQuery(
        string query,
        SqlParameter[]? parameters = null,
        CommandType commandType = CommandType.Text)
    {
        using var conn = GetConnection();
        conn.Open();
        return ExecuteNonQuery(conn, null, query, parameters, commandType);
    }

    public static int ExecuteNonQuery(
        SqlConnection conn,
        SqlTransaction? transaction,
        string query,
        SqlParameter[]? parameters = null,
        CommandType commandType = CommandType.Text)
    {
        using var cmd = CreateCommand(conn, transaction, query, parameters, commandType);
        int affected = cmd.ExecuteNonQuery();
        // Giữ lại giá trị Output parameter trước khi Clear collection
        cmd.Parameters.Clear();
        return affected;
    }

    public static object? ExecuteScalar(
        string query,
        SqlParameter[]? parameters = null,
        CommandType commandType = CommandType.Text)
    {
        using var conn = GetConnection();
        conn.Open();
        return ExecuteScalar(conn, null, query, parameters, commandType);
    }

    public static object? ExecuteScalar(
        SqlConnection conn,
        SqlTransaction? transaction,
        string query,
        SqlParameter[]? parameters = null,
        CommandType commandType = CommandType.Text)
    {
        using var cmd = CreateCommand(conn, transaction, query, parameters, commandType);
        object? result = cmd.ExecuteScalar();
        cmd.Parameters.Clear();
        return result == DBNull.Value ? null : result;
    }

    /// <summary>
    /// Thực thi khối lệnh nghiệp vụ an toàn bên trong một SqlTransaction
    /// </summary>
    public static void ExecuteInTransaction(
        Action<SqlConnection, SqlTransaction> action,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        using var conn = GetConnection();
        conn.Open();
        using var trans = conn.BeginTransaction(isolationLevel);
        try
        {
            action(conn, trans);
            trans.Commit();
        }
        catch
        {
            try { trans.Rollback(); } catch { /* Bỏ qua lỗi phụ khi rollback */ }
            throw;
        }
    }

    /// <summary>
    /// Thực thi khối lệnh nghiệp vụ trả về kết quả bên trong một SqlTransaction
    /// </summary>
    public static T ExecuteInTransaction<T>(
        Func<SqlConnection, SqlTransaction, T> func,
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        using var conn = GetConnection();
        conn.Open();
        using var trans = conn.BeginTransaction(isolationLevel);
        try
        {
            T result = func(conn, trans);
            trans.Commit();
            return result;
        }
        catch
        {
            try { trans.Rollback(); } catch { /* Bỏ qua lỗi phụ khi rollback */ }
            throw;
        }
    }

    private static SqlCommand CreateCommand(
        SqlConnection conn,
        SqlTransaction? transaction,
        string query,
        SqlParameter[]? parameters,
        CommandType commandType)
    {
        var cmd = new SqlCommand(query, conn)
        {
            CommandType = commandType,
            CommandTimeout = 30
        };

        if (transaction != null)
        {
            cmd.Transaction = transaction;
        }

        if (parameters is { Length: > 0 })
        {
            cmd.Parameters.AddRange(parameters);
        }

        return cmd;
    }
}
