using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Quản lý phiên đăng nhập hiện hành trên máy trạm Client
/// </summary>
public static class UserSession
{
    public static NguoiDungDTO? CurrentUser { get; private set; }

    public static int MaND => CurrentUser?.MaND ?? 0;

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool IsAdmin =>
        CurrentUser?.VaiTro.Equals(AppConstants.VaiTro.Admin, StringComparison.OrdinalIgnoreCase) == true;

    public static bool IsGhiChiSo =>
        CurrentUser?.VaiTro.Equals(AppConstants.VaiTro.GhiChiSo, StringComparison.OrdinalIgnoreCase) == true;

    public static bool IsKeToan =>
        CurrentUser?.VaiTro.Equals(AppConstants.VaiTro.KeToan, StringComparison.OrdinalIgnoreCase) == true;

    public static bool IsThuNgan =>
        CurrentUser?.VaiTro.Equals(AppConstants.VaiTro.ThuNgan, StringComparison.OrdinalIgnoreCase) == true;

    public static void SetUser(NguoiDungDTO user)
    {
        CurrentUser = user ?? throw new ArgumentNullException(nameof(user));
    }

    public static void Clear()
    {
        CurrentUser = null;
    }
}
