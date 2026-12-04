using System.Drawing.Drawing2D;
using System.Drawing.Text;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Màn hình Live Dashboard điều hành hệ thống:
/// Hiển thị 4 thẻ KPI thời gian thực từ SQL Server + Biểu đồ cột GDI+ xu hướng doanh thu + Lối tắt theo vai trò
/// </summary>
public partial class frmDashboard : Form
{
    private readonly BaoCaoBLL _baoCaoBll = new();
    private TongQuanHeThongDTO _data = new();

    public frmDashboard()
    {
        InitializeComponent();
        UiHelper.EnableDoubleBuffer(pnlChartCanvas);
        UiHelper.StyleButton(btnLamMoi, UiHelper.PrimaryColor);
    }

    private void frmDashboard_Load(object? sender, EventArgs e)
    {
        var user = UserSession.CurrentUser;
        if (user != null)
        {
            lblWelcomeTitle.Text = $"XIN CHÀO, {user.HoTen.ToUpperInvariant()} — {user.TenVaiTro.ToUpperInvariant()}";
            TaoLoiTatTheoVaiTro(user.VaiTro);
        }

        TaiSoLieuDashboard();
    }

    private void TaoLoiTatTheoVaiTro(string vaiTro)
    {
        flpQuickActions.SuspendLayout();
        flpQuickActions.Controls.Clear();

        void AddTile(string text, Color bgColor, string routeKey)
        {
            var btn = new Button
            {
                Text = text,
                Height = 46,
                Width = Math.Max(220, flpQuickActions.ClientSize.Width - 12),
                Margin = new Padding(0, 4, 0, 6),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 10, 0)
            };
            UiHelper.StyleButton(btn, bgColor);
            btn.Click += (_, _) =>
            {
                if (ParentForm is frmMain mainForm)
                    mainForm.DieuHuongTuDashboard(routeKey);
            };
            flpQuickActions.Controls.Add(btn);
        }

        switch (vaiTro)
        {
            case AppConstants.VaiTro.Admin:
                AddTile("📊  Xem Báo cáo Doanh thu & Biểu đồ", UiHelper.PrimaryColor, "BaoCao");
                AddTile("💧  Quản lý Bảng giá & Bậc thang nước", Color.FromArgb(30, 58, 138), "BangGia");
                AddTile("🗺️  Phân công Tuyến đọc chỉ số", Color.FromArgb(79, 70, 229), "TuyenDoc");
                AddTile("👥  Quản lý Người dùng & Phân quyền", Color.FromArgb(51, 65, 85), "NguoiDung");
                AddTile("🛡️  Tra cứu Nhật ký Hệ thống (Audit)", UiHelper.NeutralColor, "NhatKy");
                break;

            case AppConstants.VaiTro.GhiChiSo:
                AddTile("⌨️  Nhập nhanh Chỉ số nước (Phím Enter)", UiHelper.SuccessColor, "NhapChiSo");
                AddTile("🖨️  Xem & In Sổ ghi chỉ số giấy", UiHelper.PrimaryColor, "InSoGhi");
                break;

            case AppConstants.VaiTro.KeToan:
                AddTile("🧾  Tính tiền & Phát hành Hóa đơn hàng loạt", UiHelper.SuccessColor, "HoaDon");
                AddTile("⚠️  Kiểm duyệt Chỉ số nước bất thường", UiHelper.WarningColor, "DuyetChiSo");
                AddTile("📅  Mở / Chốt Kỳ ghi chỉ số hàng tháng", UiHelper.PrimaryColor, "KyGhi");
                AddTile("🏘️  Quản lý Hồ sơ Khách hàng", Color.FromArgb(30, 58, 138), "KhachHang");
                AddTile("🔄  Lập biên bản Thay đồng hồ giữa kỳ", Color.FromArgb(79, 70, 229), "ThayDongHo");
                break;

            case AppConstants.VaiTro.ThuNgan:
                AddTile("💰  Mở Quầy Thu tiền & Gạch nợ (F9)", UiHelper.SuccessColor, "ThuTien");
                AddTile("⏰  Danh sách Nợ quá hạn & In nhắc nợ", UiHelper.DangerColor, "CongNoQuaHan");
                break;
        }

        flpQuickActions.ResumeLayout();
    }

    private void flpQuickActions_Resize(object? sender, EventArgs e)
    {
        int targetW = Math.Max(200, flpQuickActions.ClientSize.Width - 24);
        foreach (Control ctrl in flpQuickActions.Controls)
        {
            ctrl.Width = targetW;
        }
    }

    private void TaiSoLieuDashboard()
    {
        try
        {
            _data = _baoCaoBll.LayTongQuanDashboard();

            lblCard1Val.Text = _data.MaKyDangMo;
            string hanTxt = _data.HanThanhToanKyMo.HasValue
                ? $" | Hạn: {_data.HanThanhToanKyMo.Value:dd/MM}"
                : string.Empty;
            lblCard1Sub.Text = $"Đã ghi: {_data.SoHoDaGhiTrongKy}/{_data.SoHoCanGhiTrongKy} hộ{hanTxt}";

            lblCard2Val.Text = $"{_data.TongKhachHangDangCap:N0} hộ cấp nước";
            lblCard2Sub.Text = $"ĐH đang dùng: {_data.TongDongHoDangDung:N0} | Hỏng: {_data.SoDongHoHong:N0}";

            lblCard3Val.Text = $"{_data.SoChiSoChoDuyet:N0} chờ duyệt";
            lblCard3Sub.Text = $"Cảnh báo bất thường: {_data.SoChiSoBatThuongChoDuyet:N0} dòng";

            lblCard4Val.Text = $"{_data.TongTienChuaThu:N0} đ";
            lblCard4Sub.Text = $"{_data.SoHoaDonChuaThu:N0} HĐ chưa thu | {_data.SoHoaDonQuaHan:N0} quá hạn";

            pnlChartCanvas.Invalidate();
        }
        catch (Exception ex)
        {
            lblWelcomeSub.ForeColor = UiHelper.DangerColor;
            lblWelcomeSub.Text = $"Chưa đọc được số liệu trực tuyến từ SQL Server: {ex.Message}";
        }
    }

    private void pnlChartCanvas_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        Rectangle r = pnlChartCanvas.ClientRectangle;
        if (r.Width < 120 || r.Height < 100) return;

        using var fLegend = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        using var fAxis = new Font("Segoe UI", 8.5F);
        using var fVal = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
        using var brushPhatSinh = new SolidBrush(Color.FromArgb(2, 132, 199));
        using var brushDaThu = new SolidBrush(Color.FromArgb(22, 163, 74));
        using var penGrid = new Pen(Color.FromArgb(226, 232, 240), 1F) { DashStyle = DashStyle.Dash };
        using var penAxis = new Pen(Color.FromArgb(148, 163, 184), 1.2F);

        // Chú giải (Legend) góc trên phải
        int lx = r.Right - 270;
        int ly = 6;
        g.FillRectangle(brushPhatSinh, lx, ly + 3, 14, 12);
        g.DrawString("Tổng phát sinh", fLegend, Brushes.DarkSlateGray, lx + 18, ly);
        g.FillRectangle(brushDaThu, lx + 135, ly + 3, 14, 12);
        g.DrawString("Đã thu thực tế", fLegend, Brushes.DarkSlateGray, lx + 153, ly);

        var items = _data.XuHuongDoanhThu;
        if (items == null || items.Count == 0)
        {
            var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Chưa có dữ liệu hóa đơn phát hành để hiển thị biểu đồ xu hướng.", fLegend, Brushes.Gray, r, sfEmpty);
            return;
        }

        int padLeft = 68;
        int padRight = 18;
        int padTop = 36;
        int padBottom = 34;
        int plotW = r.Width - padLeft - padRight;
        int plotH = r.Height - padTop - padBottom;
        if (plotW <= 40 || plotH <= 40) return;

        decimal maxVal = items.Max(x => Math.Max(x.TongPhatSinh, x.DaThu));
        if (maxVal <= 0) maxVal = 1_000_000m;
        maxVal *= 1.15m; // Chừa khoảng trống hiển thị số trên đỉnh cột

        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        // Vẽ 4 đường lưới ngang
        int steps = 4;
        for (int i = 0; i <= steps; i++)
        {
            float gy = padTop + plotH - (plotH * i / (float)steps);
            g.DrawLine(i == 0 ? penAxis : penGrid, padLeft, gy, padLeft + plotW, gy);
            decimal labelVal = maxVal * i / steps;
            g.DrawString(FormatTienRutGon(labelVal), fAxis, Brushes.DimGray,
                new RectangleF(2, gy - 10, padLeft - 8, 20), sfRight);
        }

        float groupW = plotW / (float)items.Count;
        float barW = Math.Clamp(groupW * 0.28f, 12f, 38f);

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            float centerX = padLeft + groupW * i + groupW / 2f;

            float h1 = (float)(item.TongPhatSinh / maxVal) * plotH;
            float h2 = (float)(item.DaThu / maxVal) * plotH;

            RectangleF rect1 = new(centerX - barW - 2, padTop + plotH - h1, barW, Math.Max(2f, h1));
            RectangleF rect2 = new(centerX + 2, padTop + plotH - h2, barW, Math.Max(2f, h2));

            g.FillRectangle(brushPhatSinh, rect1);
            g.FillRectangle(brushDaThu, rect2);

            if (item.TongPhatSinh > 0)
            {
                g.DrawString(FormatTienRutGon(item.TongPhatSinh), fVal, brushPhatSinh,
                    new RectangleF(rect1.Left - 12, rect1.Top - 16, barW + 24, 15), sfCenter);
            }
            if (item.DaThu > 0)
            {
                g.DrawString(FormatTienRutGon(item.DaThu), fVal, brushDaThu,
                    new RectangleF(rect2.Left - 12, rect2.Top - 16, barW + 24, 15), sfCenter);
            }

            g.DrawString($"Kỳ {item.MaKy}", fLegend, Brushes.DarkSlateGray,
                new RectangleF(centerX - groupW / 2f, padTop + plotH + 6, groupW, 22), sfCenter);
        }
    }

    private static string FormatTienRutGon(decimal soTien)
    {
        if (soTien >= 1_000_000_000m) return $"{(soTien / 1_000_000_000m):0.##} tỷ";
        if (soTien >= 1_000_000m) return $"{(soTien / 1_000_000m):0.##} tr";
        if (soTien >= 1_000m) return $"{(soTien / 1_000m):0.#}k";
        return $"{soTien:0}";
    }

    private void btnLamMoi_Click(object? sender, EventArgs e) => TaiSoLieuDashboard();

    private void frmDashboard_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiSoLieuDashboard();
        }
    }
}
