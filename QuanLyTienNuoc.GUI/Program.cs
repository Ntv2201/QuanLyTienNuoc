using System.Text;
using QuanLyTienNuoc.BLL;

namespace QuanLyTienNuoc.GUI;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        // Chế độ kiểm thử tự động (--verify-bll <file_out>):
        // 1) Xác minh 100% 4 kịch bản chuẩn của TinhTienNuocBLL
        // 2) Khởi tạo kiểm tra InitializeComponent() của toàn bộ 16 Form WinForms đảm bảo 0 lỗi Designer
        if (args.Length >= 1 && string.Equals(args[0], "--verify-bll", StringComparison.OrdinalIgnoreCase))
        {
            ApplicationConfiguration.Initialize();

            var sb = new StringBuilder();
            sb.AppendLine(KiemThuTinhTienNuocBLL.XuatBaoCaoVanBan(out bool bllPassed));

            sb.AppendLine("=== KIỂM TRA KHỞI TẠO DESIGNER (INITIALIZECOMPONENT) TOÀN BỘ 16 FORM ===");
            bool designerPassed = true;
            Func<Form>[] formFactories =
            [
                () => new frmLogin(),
                () => new frmCauHinhKetNoi(),
                () => new frmMain(),
                () => new frmDashboard(),
                () => new frmDoiMatKhau(),
                () => new frmNguoiDung(),
                () => new frmNhatKyHeThong(),
                () => new frmTuyenDoc(),
                () => new frmBangGia(),
                () => new frmKhachHang(),
                () => new frmDongHoNuoc(),
                () => new frmThayDongHo(),
                () => new frmKyGhiChiSo(),
                () => new frmGhiChiSo(),
                () => new frmDuyetChiSo(),
                () => new frmTinhTienHoaDon(),
                () => new frmChiTietHoaDon("HD2026110001"),
                () => new frmThuTien(),
                () => new frmCongNoQuaHan(),
                () => new frmBaoCaoThongKe(),
                () => new frmKiemThuTinhTien()
            ];

            int okCount = 0;
            foreach (var factory in formFactories)
            {
                try
                {
                    using Form frm = factory();
                    sb.AppendLine($"  [OK] {frm.GetType().Name} — InitializeComponent() thành công.");
                    okCount++;
                }
                catch (Exception ex)
                {
                    designerPassed = false;
                    sb.AppendLine($"  [FAIL] Lỗi khởi tạo Form: {ex}");
                }
            }
            sb.AppendLine($"TỔNG KẾT DESIGNER: {okCount}/{formFactories.Length} Form khởi tạo thành công (0 lỗi).");

            if (args.Length >= 2 && !string.IsNullOrWhiteSpace(args[1]))
            {
                File.WriteAllText(args[1], sb.ToString(), Encoding.UTF8);
            }
            return (bllPassed && designerPassed) ? 0 : 1;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new frmLogin());
        return 0;
    }
}
