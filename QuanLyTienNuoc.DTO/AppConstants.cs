namespace QuanLyTienNuoc.DTO;

/// <summary>
/// Hằng số chuẩn ánh xạ đúng ràng buộc CHECK trong CSDL QuanLyTienNuoc.sql
/// </summary>
public static class AppConstants
{
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string GhiChiSo = "GhiChiSo";
        public const string KeToan = "KeToan";
        public const string ThuNgan = "ThuNgan";

        public static string LayTenHienThi(string? vaiTro) => vaiTro switch
        {
            Admin => "Quản trị viên (Admin)",
            GhiChiSo => "Nhân viên ghi chỉ số",
            KeToan => "Kế toán công nợ & hóa đơn",
            ThuNgan => "Thu ngân quầy thu",
            _ => vaiTro ?? string.Empty
        };
    }

    public static class NhomDoiTuong
    {
        public const string SinhHoat = "SinhHoat";
        public const string HanhChinh = "HanhChinh";
        public const string SanXuat = "SanXuat";
        public const string KinhDoanh = "KinhDoanh";

        public static string LayTenHienThi(string? nhom) => nhom switch
        {
            SinhHoat => "Hộ dân sinh hoạt",
            HanhChinh => "Cơ quan hành chính sự nghiệp",
            SanXuat => "Đơn vị sản xuất vật chất",
            KinhDoanh => "Kinh doanh dịch vụ",
            _ => nhom ?? string.Empty
        };
    }

    public static class TrangThaiDongHo
    {
        public const string DangDung = "DangDung";
        public const string Hong = "Hong";
        public const string DaThay = "DaThay";
    }

    public static class TinhTrangGhiChiSo
    {
        public const string BinhThuong = "BinhThuong";
        public const string Hong = "Hong";
        public const string TranVong = "TranVong";
        public const string ThayMoi = "ThayMoi";
        public const string VangNha = "VangNha";
    }

    public static class TrangThaiDuyet
    {
        public const string ChoDuyet = "ChoDuyet";
        public const string DaDuyet = "DaDuyet";
    }

    public static class TrangThaiKy
    {
        public const string DangMo = "DangMo";
        public const string DaChot = "DaChot";
    }

    public static class TrangThaiHoaDon
    {
        public const string ChuaThu = "ChuaThu";
        public const string DaThu = "DaThu";
        public const string DaHuy = "DaHuy";
    }

    public static class HinhThucThu
    {
        public const string TienMat = "TienMat";
        public const string ChuyenKhoan = "ChuyenKhoan";
    }
}
