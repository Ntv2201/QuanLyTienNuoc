using System.Security.Cryptography;
using System.Text;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Tiện ích bảo mật: băm mật khẩu chuẩn SHA-256 chữ thường bằng SHA256.HashData (.NET 8)
/// </summary>
public static class SecurityHelper
{
    public static string HashPasswordSHA256(string plainText)
    {
        if (plainText == null)
            throw new ArgumentNullException(nameof(plainText));

        byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] hashBytes = SHA256.HashData(inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    public static bool VerifyPassword(string plainText, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(storedHash))
            return false;

        string computed = HashPasswordSHA256(plainText);
        return string.Equals(computed, storedHash.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
