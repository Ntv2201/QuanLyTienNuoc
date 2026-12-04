using System.Drawing.Printing;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Xem bảng kê từng bậc thang của Hóa đơn và In hóa đơn bằng PrintDocument + PrintPreviewDialog
/// </summary>
public partial class frmChiTietHoaDon : Form
{
    private readonly HoaDonBLL _hoaDonBll = new();
    private readonly string _maHoaDon;
    private HoaDonDTO? _hoaDon;
    private List<ChiTietHoaDonDTO> _chiTietBac = new();

    public frmChiTietHoaDon(string maHoaDon)
    {
        _maHoaDon = maHoaDon;
        InitializeComponent();

        UiHelper.StyleDataGridView(dgvChiTietBac, readOnly: true);
        UiHelper.StyleButton(btnInHoaDon, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnDong, UiHelper.NeutralColor);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvChiTietBac.AutoGenerateColumns = false;
        dgvChiTietBac.Columns.Clear();

        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietHoaDonDTO.BacThu),
            HeaderText = "Bậc thứ",
            FillWeight = 60
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietHoaDonDTO.KhoangMucHienThi),
            HeaderText = "Khoảng định mức áp dụng",
            FillWeight = 150
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietHoaDonDTO.SanLuongBac),
            HeaderText = "Sản lượng bậc (m³)",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietHoaDonDTO.DonGiaApDung),
            HeaderText = "Đơn giá (VNĐ/m³)",
            FillWeight = 110,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietHoaDonDTO.ThanhTien),
            HeaderText = "Thành tiền (VNĐ)",
            FillWeight = 120,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
    }

    private void frmChiTietHoaDon_Load(object? sender, EventArgs e)
    {
        try
        {
            var (hd, dsBac) = _hoaDonBll.LayHoaDonKemChiTiet(_maHoaDon);
            _hoaDon = hd;
            _chiTietBac = dsBac;

            lblTitle.Text = $"HÓA ĐƠN TIỀN NƯỚC — #{hd.MaHoaDon}";
            lblTrangThai.Text = hd.TenTrangThaiThanhToan;
            lblTrangThai.BackColor = hd.TrangThaiThanhToan switch
            {
                AppConstants.TrangThaiHoaDon.DaThu => UiHelper.SuccessColor,
                AppConstants.TrangThaiHoaDon.DaHuy => UiHelper.DangerColor,
                _ => UiHelper.WarningColor
            };

            lblInfoLeft.Text =
                $"Khách hàng: {hd.MaKH} - {hd.TenKhachHang}\r\n" +
                $"Địa chỉ: {hd.DiaChi}\r\n" +
                $"Điện thoại: {hd.SoDienThoai ?? "N/A"}   |   Tuyến: {hd.MaTuyen}\r\n" +
                $"Đối tượng tại kỳ: {hd.TenNhomDoiTuong} ({hd.SoHoTaiKy} hộ)";

            lblInfoRight.Text =
                $"Kỳ ghi chỉ số: {hd.MaKy}   |   Ngày lập: {hd.NgayLap:dd/MM/yyyy}\r\n" +
                $"Hạn thanh toán: {(hd.HanThanhToan.HasValue ? hd.HanThanhToan.Value.ToString("dd/MM/yyyy") : "N/A")}\r\n" +
                $"Đồng hồ: {hd.SoSeriDongHo}   |   CS Cũ: {hd.ChiSoCu:N0} -> CS Mới: {hd.ChiSoMoi:N0}\r\n" +
                $"Tổng sản lượng tiêu thụ: {hd.TongSanLuong:N0} m³";

            lblLyDoHuy.Text = hd.TrangThaiThanhToan == AppConstants.TrangThaiHoaDon.DaHuy
                ? $"⚠ HÓA ĐƠN ĐÃ HỦY — Lý do hủy: {hd.LyDoHuy}"
                : string.Empty;

            dgvChiTietBac.DataSource = _chiTietBac;

            lblTongKet.Text =
                $"Tiền nước chưa thuế: {hd.TienNuocChuaThue:N0} đ    |    Thuế VAT ({hd.TyLeVAT:0.##}%): {hd.TienVAT:N0} đ    |    Phí BVMT ({hd.TyLePhiBVMT:0.##}%): {hd.TienPhiBVMT:N0} đ\r\n" +
                $"TỔNG CỘNG THANH TOÁN: {hd.TongTien:N0} VNĐ";

            lblBangChu.Text = $"Số tiền bằng chữ: {SoTienBangChuHelper.DocSoTien(hd.TongTien)}";
            ThemeManager.ApplyTheme(this);
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải chi tiết hóa đơn: {ex.Message}");
            Close();
        }
    }

    private void btnInHoaDon_Click(object? sender, EventArgs e)
    {
        if (_hoaDon == null) return;

        using var printDoc = new PrintDocument();
        printDoc.DocumentName = $"HoaDon_{_hoaDon.MaHoaDon}";
        printDoc.PrintPage += PrintDoc_InHoaDon;

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = $"Xem trước Hóa đơn Tiền nước #{_hoaDon.MaHoaDon}"
        };
        preview.ShowDialog(this);
    }

    private void PrintDoc_InHoaDon(object sender, PrintPageEventArgs e)
    {
        if (_hoaDon == null) return;
        HoaDonDTO hd = _hoaDon;
        Graphics g = e.Graphics!;
        Rectangle b = e.MarginBounds;
        int x = b.Left;
        int y = b.Top;
        int w = b.Width;

        using var fComp = new Font("Segoe UI", 11F, FontStyle.Bold);
        using var fTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        using var fSub = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        using var fBold = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var fItalic = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        using var fTotal = new Font("Segoe UI", 12F, FontStyle.Bold);
        using var pen = new Pen(Color.FromArgb(51, 65, 85), 1F);
        using var brushHead = new SolidBrush(Color.FromArgb(226, 232, 240));

        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };

        g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fComp, Brushes.Black, x, y);
        g.DrawString($"Số HĐ: {hd.MaHoaDon}", fBold, Brushes.Black, x + w - 210, y);
        y += 22;
        g.DrawString("Hotline CSKH: 1900 1234  |  Hệ thống Quản lý Nước sạch", fSub, Brushes.Black, x, y);
        g.DrawString($"Ngày lập: {hd.NgayLap:dd/MM/yyyy}", fSub, Brushes.Black, x + w - 210, y);
        y += 34;

        g.DrawString("GIẤY BÁO / HÓA ĐƠN TIỀN NƯỚC SẠCH", fTitle, Brushes.Black, new RectangleF(x, y, w, 32), sfCenter);
        y += 32;
        g.DrawString($"Kỳ hóa đơn: {hd.MaKy}   —   Trạng thái: {hd.TenTrangThaiThanhToan.ToUpperInvariant()}",
            fBold, Brushes.Black, new RectangleF(x, y, w, 24), sfCenter);
        y += 34;

        // Khung thông tin khách hàng
        var infoRect = new Rectangle(x, y, w, 118);
        g.DrawRectangle(pen, infoRect);
        g.DrawString($"Mã khách hàng: {hd.MaKH}", fBold, Brushes.Black, x + 12, y + 10);
        g.DrawString($"Tuyến đọc: {hd.MaTuyen} - {hd.TenTuyen}", fSub, Brushes.Black, x + w / 2, y + 10);
        g.DrawString($"Tên khách hàng: {hd.TenKhachHang}", fBold, Brushes.Black, x + 12, y + 34);
        g.DrawString($"Điện thoại: {hd.SoDienThoai ?? "N/A"}", fSub, Brushes.Black, x + w / 2, y + 34);
        g.DrawString($"Địa chỉ lắp đặt: {hd.DiaChi}", fSub, Brushes.Black, x + 12, y + 58);
        g.DrawString(
            $"Đối tượng: {hd.TenNhomDoiTuong} ({hd.SoHoTaiKy} hộ)   |   Đồng hồ: {hd.SoSeriDongHo}   |   CS Cũ: {hd.ChiSoCu:N0}  -  CS Mới: {hd.ChiSoMoi:N0}  =>  Tiêu thụ: {hd.TongSanLuong:N0} m³",
            fBold, Brushes.Black, x + 12, y + 84);
        y += 134;

        // Bảng chi tiết bậc thang
        int[] cw =
        [
            (int)(w * 0.10),
            (int)(w * 0.30),
            (int)(w * 0.18),
            (int)(w * 0.20),
            w - (int)(w * 0.10) - (int)(w * 0.30) - (int)(w * 0.18) - (int)(w * 0.20)
        ];
        string[] cols = ["Bậc", "Định mức áp dụng", "Sản lượng (m³)", "Đơn giá (đ/m³)", "Thành tiền (VNĐ)"];

        int rh = 30;
        int cx = x;
        for (int i = 0; i < cols.Length; i++)
        {
            var r = new Rectangle(cx, y, cw[i], rh);
            g.FillRectangle(brushHead, r);
            g.DrawRectangle(pen, r);
            g.DrawString(cols[i], fBold, Brushes.Black, r, sfCenter);
            cx += cw[i];
        }
        y += rh;

        foreach (var ct in _chiTietBac)
        {
            cx = x;
            string[] vals =
            [
                ct.BacThu.ToString(),
                ct.KhoangMucHienThi,
                ct.SanLuongBac.ToString("N0"),
                ct.DonGiaApDung.ToString("N0"),
                ct.ThanhTien.ToString("N0")
            ];
            for (int i = 0; i < vals.Length; i++)
            {
                var r = new Rectangle(cx, y, cw[i], rh);
                g.DrawRectangle(pen, r);
                var padR = new RectangleF(cx + 6, y, cw[i] - 12, rh);
                StringFormat fmt = i switch { 0 => sfCenter, 1 => sfLeft, _ => sfRight };
                g.DrawString(vals[i], fSub, Brushes.Black, padR, fmt);
                cx += cw[i];
            }
            y += rh;
        }

        // Các dòng tổng hợp tiền
        void DrawSummaryLine(string label, string amount, Font font)
        {
            int leftW = cw[0] + cw[1] + cw[2] + cw[3];
            var rLeft = new Rectangle(x, y, leftW, rh);
            var rRight = new Rectangle(x + leftW, y, cw[4], rh);
            g.DrawRectangle(pen, rLeft);
            g.DrawRectangle(pen, rRight);
            g.DrawString(label, font, Brushes.Black, new RectangleF(x + 8, y, leftW - 16, rh), sfRight);
            g.DrawString(amount, font, Brushes.Black, new RectangleF(x + leftW + 6, y, cw[4] - 12, rh), sfRight);
            y += rh;
        }

        DrawSummaryLine("Cộng tiền nước chưa thuế:", $"{hd.TienNuocChuaThue:N0}", fBold);
        DrawSummaryLine($"Thuế GTGT (VAT {hd.TyLeVAT:0.##}%):", $"{hd.TienVAT:N0}", fSub);
        DrawSummaryLine($"Phí bảo vệ môi trường ({hd.TyLePhiBVMT:0.##}%):", $"{hd.TienPhiBVMT:N0}", fSub);
        DrawSummaryLine("TỔNG CỘNG TIỀN THANH TOÁN (VNĐ):", $"{hd.TongTien:N0}", fTotal);

        y += 14;
        g.DrawString($"Số tiền viết bằng chữ: {SoTienBangChuHelper.DocSoTien(hd.TongTien)}", fItalic, Brushes.Black, x, y);
        y += 24;
        if (hd.HanThanhToan.HasValue)
        {
            g.DrawString($"Quý khách vui lòng thanh toán trước ngày: {hd.HanThanhToan.Value:dd/MM/yyyy}.", fBold, Brushes.Black, x, y);
            y += 32;
        }

        g.DrawString("Khách hàng", fBold, Brushes.Black, new RectangleF(x + 30, y, 200, 24), sfCenter);
        g.DrawString("Người lập biểu", fBold, Brushes.Black, new RectangleF(x + w - 250, y, 220, 24), sfCenter);
        y += 72;
        g.DrawString(hd.TenNVLap ?? "", fSub, Brushes.Black, new RectangleF(x + w - 250, y, 220, 24), sfCenter);

        e.HasMorePages = false;
    }

    private void btnDong_Click(object? sender, EventArgs e) => Close();
}
