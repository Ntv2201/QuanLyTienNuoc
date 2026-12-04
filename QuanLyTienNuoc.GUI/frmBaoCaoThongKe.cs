using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Báo cáo Thống kê Doanh thu &amp; Công nợ đọc từ vw_ThongKeDoanhThuTheoKy:
/// Hiển thị 4 thẻ KPI tổng hợp + 2 Biểu đồ trực quan GDI+ + Xuất Excel CSV + In báo cáo
/// </summary>
public partial class frmBaoCaoThongKe : Form
{
    private readonly BaoCaoBLL _baoCaoBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private List<DoanhThuTheoKyViewDTO> _duLieuHienTai = new();
    private bool _isBinding;
    private int _printIndex;

    private sealed record SelectItem(string Value, string Text);

    public frmBaoCaoThongKe()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvBaoCao, readOnly: true);
        UiHelper.EnableDoubleBuffer(pnlChartTheoKy);
        UiHelper.EnableDoubleBuffer(pnlChartTheoNhom);

        UiHelper.StyleButton(btnThongKe, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXuatExcel, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnInBaoCao, Color.FromArgb(30, 58, 138));

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvBaoCao.AutoGenerateColumns = false;
        dgvBaoCao.Columns.Clear();

        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.MaKy),
            HeaderText = "Kỳ hóa đơn",
            FillWeight = 72
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.TenNhomDoiTuong),
            HeaderText = "Nhóm đối tượng",
            FillWeight = 135
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.SoHoaDon),
            HeaderText = "Số HĐ",
            FillWeight = 55,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.TongSanLuongM3),
            HeaderText = "Sản lượng (m³)",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.TongTienNuoc),
            HeaderText = "Tiền nước chưa thuế",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.TongVAT),
            HeaderText = "Thuế VAT",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.TongPhiBVMT),
            HeaderText = "Phí BVMT",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.TongDoanhThuPhatSinh),
            HeaderText = "Tổng phát sinh (đ)",
            FillWeight = 110,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.DoanhThuDaThu),
            HeaderText = "Đã thu (đ)",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                ForeColor = Color.FromArgb(21, 128, 61)
            }
        });
        dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DoanhThuTheoKyViewDTO.CongNoTonDong),
            HeaderText = "Còn nợ (đ)",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                ForeColor = Color.FromArgb(185, 28, 28)
            }
        });
    }

    private void frmBaoCaoThongKe_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin && !UserSession.IsKeToan)
        {
            UiHelper.ShowError("Bạn không có quyền truy cập Báo cáo thống kê.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();
        TaiDuLieuBaoCao();
    }

    private void NapDanhMucBoLoc()
    {
        _isBinding = true;
        try
        {
            var dsNam = new List<SelectItem> { new("0", "-- Tất cả các năm --") };
            foreach (int nam in _baoCaoBll.LayDanhSachNam())
            {
                dsNam.Add(new SelectItem(nam.ToString(), $"Năm {nam}"));
            }
            cboNam.DataSource = dsNam;
            cboNam.ValueMember = nameof(SelectItem.Value);
            cboNam.DisplayMember = nameof(SelectItem.Text);

            var dsKy = new List<SelectItem> { new("", "-- Tất cả các kỳ --") };
            foreach (var ky in _kyBll.LayDanhSach())
            {
                dsKy.Add(new SelectItem(ky.MaKy, $"Kỳ {ky.MaKy}"));
            }
            cboKy.DataSource = dsKy;
            cboKy.ValueMember = nameof(SelectItem.Value);
            cboKy.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDuLieuBaoCao()
    {
        try
        {
            int? nam = int.TryParse(cboNam.SelectedValue?.ToString(), out int y) && y > 0 ? y : null;
            string? maKy = cboKy.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKy)) maKy = null;

            _duLieuHienTai = _baoCaoBll.LayThongKeDoanhThu(maKy, nam);
            dgvBaoCao.DataSource = _duLieuHienTai;

            int tongHoaDon = _duLieuHienTai.Sum(x => x.SoHoaDon);
            int tongSanLuong = _duLieuHienTai.Sum(x => x.TongSanLuongM3);
            decimal tongPhatSinh = _duLieuHienTai.Sum(x => x.TongDoanhThuPhatSinh);
            decimal tongDaThu = _duLieuHienTai.Sum(x => x.DoanhThuDaThu);
            decimal tongCongNo = _duLieuHienTai.Sum(x => x.CongNoTonDong);
            decimal tyLeThu = tongPhatSinh > 0 ? Math.Round(tongDaThu * 100m / tongPhatSinh, 1) : 0m;

            lblKpiSanLuong.Text = $"{tongSanLuong:N0} m³";
            lblKpiSanLuongSub.Text = $"Tổng số hóa đơn phát hành: {tongHoaDon:N0}";

            lblKpiPhatSinh.Text = $"{tongPhatSinh:N0} đ";
            lblKpiPhatSinhSub.Text = $"Tiền nước thuần: {_duLieuHienTai.Sum(x => x.TongTienNuoc):N0} đ";

            lblKpiDaThu.Text = $"{tongDaThu:N0} đ";
            lblKpiDaThuSub.Text = $"Tỷ lệ thu đạt: {tyLeThu:0.#}%";

            lblKpiCongNo.Text = $"{tongCongNo:N0} đ";
            lblKpiCongNoSub.Text = $"Tỷ lệ còn nợ: {(tongPhatSinh > 0 ? Math.Round(100m - tyLeThu, 1) : 0m):0.#}%";

            pnlChartTheoKy.Invalidate();
            pnlChartTheoNhom.Invalidate();
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải dữ liệu thống kê: {ex.Message}");
        }
    }

    /// <summary>
    /// Vẽ biểu đồ cột nhóm GDI+ so sánh Tổng phát sinh vs Đã thu theo từng Kỳ
    /// </summary>
    private void pnlChartTheoKy_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        Rectangle r = pnlChartTheoKy.ClientRectangle;
        if (r.Width < 100 || r.Height < 80) return;

        using var fSmall = new Font("Segoe UI", 8.25F);
        using var fBold = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        using var bPhatSinh = new SolidBrush(Color.FromArgb(2, 132, 199));
        using var bDaThu = new SolidBrush(Color.FromArgb(22, 163, 74));
        using var penGrid = new Pen(Color.FromArgb(226, 232, 240), 1F) { DashStyle = DashStyle.Dot };
        using var penAxis = new Pen(Color.FromArgb(148, 163, 184), 1F);

        var kyGroups = _duLieuHienTai
            .GroupBy(x => x.MaKy)
            .OrderBy(k => k.Key)
            .TakeLast(6)
            .Select(k => new
            {
                MaKy = k.Key,
                PhatSinh = k.Sum(v => v.TongDoanhThuPhatSinh),
                DaThu = k.Sum(v => v.DoanhThuDaThu)
            })
            .ToList();

        if (kyGroups.Count == 0)
        {
            var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Không có số liệu kỳ để vẽ biểu đồ.", fSmall, Brushes.Gray, r, sfEmpty);
            return;
        }

        // Legend góc trên phải
        g.FillRectangle(bPhatSinh, r.Right - 190, 2, 11, 11);
        g.DrawString("Phát sinh", fSmall, Brushes.DarkSlateGray, r.Right - 176, 0);
        g.FillRectangle(bDaThu, r.Right - 96, 2, 11, 11);
        g.DrawString("Đã thu", fSmall, Brushes.DarkSlateGray, r.Right - 82, 0);

        int padLeft = 58, padRight = 10, padTop = 22, padBottom = 24;
        int plotW = r.Width - padLeft - padRight;
        int plotH = r.Height - padTop - padBottom;
        if (plotW <= 20 || plotH <= 20) return;

        decimal maxVal = kyGroups.Max(x => Math.Max(x.PhatSinh, x.DaThu));
        if (maxVal <= 0) maxVal = 1_000_000m;
        maxVal *= 1.18m;

        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        for (int s = 0; s <= 3; s++)
        {
            float gy = padTop + plotH - (plotH * s / 3f);
            g.DrawLine(s == 0 ? penAxis : penGrid, padLeft, gy, padLeft + plotW, gy);
            g.DrawString(FormatShortMoney(maxVal * s / 3m), fSmall, Brushes.DimGray,
                new RectangleF(0, gy - 8, padLeft - 6, 16), sfRight);
        }

        float groupW = plotW / (float)kyGroups.Count;
        float barW = Math.Clamp(groupW * 0.28f, 10f, 32f);

        for (int i = 0; i < kyGroups.Count; i++)
        {
            var item = kyGroups[i];
            float cx = padLeft + groupW * i + groupW / 2f;
            float h1 = (float)(item.PhatSinh / maxVal) * plotH;
            float h2 = (float)(item.DaThu / maxVal) * plotH;

            g.FillRectangle(bPhatSinh, cx - barW - 1.5f, padTop + plotH - h1, barW, Math.Max(2f, h1));
            g.FillRectangle(bDaThu, cx + 1.5f, padTop + plotH - h2, barW, Math.Max(2f, h2));

            g.DrawString(item.MaKy, fBold, Brushes.DarkSlateGray,
                new RectangleF(cx - groupW / 2f, padTop + plotH + 4, groupW, 18), sfCenter);
        }
    }

    /// <summary>
    /// Vẽ biểu đồ thanh ngang cơ cấu doanh thu &amp; tỷ trọng % theo 4 nhóm đối tượng
    /// </summary>
    private void pnlChartTheoNhom_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        Rectangle r = pnlChartTheoNhom.ClientRectangle;
        if (r.Width < 120 || r.Height < 80) return;

        using var fLabel = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        using var fVal = new Font("Segoe UI", 8.25F);
        using var brushTrack = new SolidBrush(Color.FromArgb(241, 245, 249));

        decimal tongTatCa = _duLieuHienTai.Sum(x => x.TongDoanhThuPhatSinh);
        if (tongTatCa <= 0)
        {
            var sfEmpty = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Không có dữ liệu tỷ trọng nhóm đối tượng.", fVal, Brushes.Gray, r, sfEmpty);
            return;
        }

        (string Code, string Name, Color Color)[] groups =
        [
            (AppConstants.NhomDoiTuong.SinhHoat, "Sinh hoạt", Color.FromArgb(2, 132, 199)),
            (AppConstants.NhomDoiTuong.KinhDoanh, "Kinh doanh", Color.FromArgb(217, 119, 6)),
            (AppConstants.NhomDoiTuong.SanXuat, "Sản xuất", Color.FromArgb(22, 163, 74)),
            (AppConstants.NhomDoiTuong.HanhChinh, "Hành chính", Color.FromArgb(79, 70, 229))
        ];

        int rowH = Math.Max(28, (r.Height - 8) / 4);
        int barLeft = 92;
        int barMaxW = Math.Max(40, r.Width - barLeft - 125);

        for (int i = 0; i < groups.Length; i++)
        {
            var grp = groups[i];
            decimal val = _duLieuHienTai
                .Where(x => string.Equals(x.NhomDoiTuong, grp.Code, StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.TongDoanhThuPhatSinh);

            decimal pct = Math.Round(val * 100m / tongTatCa, 1);
            int y = 6 + i * rowH;

            g.DrawString(grp.Name, fLabel, Brushes.DarkSlateGray, 4, y + 4);

            Rectangle trackRect = new(barLeft, y + 6, barMaxW, 14);
            g.FillRectangle(brushTrack, trackRect);

            int fillW = (int)Math.Round((double)(val / tongTatCa) * barMaxW);
            if (fillW > 0)
            {
                using var bFill = new SolidBrush(grp.Color);
                g.FillRectangle(bFill, new Rectangle(barLeft, y + 6, Math.Max(3, fillW), 14));
            }

            g.DrawString($"{FormatShortMoney(val)} ({pct:0.#}%)", fVal, Brushes.Black, barLeft + barMaxW + 8, y + 4);
        }
    }

    private static string FormatShortMoney(decimal val)
    {
        if (val >= 1_000_000_000m) return $"{(val / 1_000_000_000m):0.##} tỷ";
        if (val >= 1_000_000m) return $"{(val / 1_000_000m):0.##} tr";
        if (val >= 1_000m) return $"{(val / 1_000m):0.#}k";
        return $"{val:0}";
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiDuLieuBaoCao();
    }

    private void btnThongKe_Click(object? sender, EventArgs e) => TaiDuLieuBaoCao();

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiHelper.ExportDataGridViewToCsv(dgvBaoCao, "BaoCaoDoanhThuTienNuoc");
    }

    private void frmBaoCaoThongKe_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDuLieuBaoCao();
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.P)
        {
            e.SuppressKeyPress = true;
            btnInBaoCao_Click(sender, EventArgs.Empty);
        }
    }

    private void btnInBaoCao_Click(object? sender, EventArgs e)
    {
        if (_duLieuHienTai.Count == 0)
        {
            UiHelper.ShowWarning("Không có dữ liệu thống kê để in báo cáo.");
            return;
        }

        _printIndex = 0;
        using var printDoc = new PrintDocument();
        printDoc.DefaultPageSettings.Landscape = true;
        printDoc.DocumentName = "BaoCaoThongKeDoanhThu";
        printDoc.PrintPage += PrintDoc_InBaoCao;

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = "Xem trước trang in - Báo cáo Thống kê Doanh thu & Công nợ"
        };
        preview.ShowDialog(this);
    }

    private void PrintDoc_InBaoCao(object sender, PrintPageEventArgs e)
    {
        Graphics g = e.Graphics!;
        Rectangle b = e.MarginBounds;
        int x = b.Left;
        int y = b.Top;
        int w = b.Width;

        using var fComp = new Font("Segoe UI", 11F, FontStyle.Bold);
        using var fTitle = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        using var fHead = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        using var fCell = new Font("Segoe UI", 9.25F, FontStyle.Regular);
        using var pen = new Pen(Color.FromArgb(51, 65, 85), 1F);
        using var brushHead = new SolidBrush(Color.FromArgb(224, 242, 254));

        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        if (_printIndex == 0)
        {
            g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fComp, Brushes.Black, x, y);
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", fCell, Brushes.Black, x + w - 200, y);
            y += 28;

            g.DrawString("BÁO CÁO THỐNG KÊ DOANH THU & CÔNG NỢ TIỀN NƯỚC THEO KỲ",
                fTitle, Brushes.Black, new RectangleF(x, y, w, 30), sfCenter);
            y += 32;

            g.DrawString($"Phạm vi lọc: {cboNam.Text}  |  {cboKy.Text}",
                fCell, Brushes.Black, new RectangleF(x, y, w, 22), sfCenter);
            y += 28;
        }

        int[] cw =
        [
            (int)(w * 0.08),
            (int)(w * 0.18),
            (int)(w * 0.06),
            (int)(w * 0.09),
            (int)(w * 0.12),
            (int)(w * 0.09),
            (int)(w * 0.09),
            (int)(w * 0.11),
            (int)(w * 0.09),
            w - (int)(w * 0.08) - (int)(w * 0.18) - (int)(w * 0.06) - (int)(w * 0.09)
              - (int)(w * 0.12) - (int)(w * 0.09) - (int)(w * 0.09) - (int)(w * 0.11) - (int)(w * 0.09)
        ];
        string[] cols = ["Kỳ", "Nhóm đối tượng", "Số HĐ", "SL (m³)", "Tiền nước", "VAT", "BVMT", "Tổng phát sinh", "Đã thu", "Còn nợ"];

        int rh = 30;
        int cx = x;
        for (int i = 0; i < cols.Length; i++)
        {
            var r = new Rectangle(cx, y, cw[i], rh);
            g.FillRectangle(brushHead, r);
            g.DrawRectangle(pen, r);
            g.DrawString(cols[i], fHead, Brushes.Black, r, sfCenter);
            cx += cw[i];
        }
        y += rh;

        while (_printIndex < _duLieuHienTai.Count)
        {
            if (y + rh > b.Bottom - 90)
            {
                e.HasMorePages = true;
                return;
            }

            var item = _duLieuHienTai[_printIndex];
            string[] vals =
            [
                item.MaKy,
                item.TenNhomDoiTuong,
                item.SoHoaDon.ToString("N0"),
                item.TongSanLuongM3.ToString("N0"),
                item.TongTienNuoc.ToString("N0"),
                item.TongVAT.ToString("N0"),
                item.TongPhiBVMT.ToString("N0"),
                item.TongDoanhThuPhatSinh.ToString("N0"),
                item.DoanhThuDaThu.ToString("N0"),
                item.CongNoTonDong.ToString("N0")
            ];

            cx = x;
            for (int i = 0; i < vals.Length; i++)
            {
                var r = new Rectangle(cx, y, cw[i], rh);
                g.DrawRectangle(pen, r);
                var pad = new RectangleF(cx + 4, y, cw[i] - 8, rh);
                StringFormat fmt = i switch { 0 => sfCenter, 1 => sfLeft, _ => sfRight };
                g.DrawString(vals[i], fCell, Brushes.Black, pad, fmt);
                cx += cw[i];
            }

            y += rh;
            _printIndex++;
        }

        cx = x;
        string[] totals =
        [
            "TỔNG",
            "",
            _duLieuHienTai.Sum(i => i.SoHoaDon).ToString("N0"),
            _duLieuHienTai.Sum(i => i.TongSanLuongM3).ToString("N0"),
            _duLieuHienTai.Sum(i => i.TongTienNuoc).ToString("N0"),
            _duLieuHienTai.Sum(i => i.TongVAT).ToString("N0"),
            _duLieuHienTai.Sum(i => i.TongPhiBVMT).ToString("N0"),
            _duLieuHienTai.Sum(i => i.TongDoanhThuPhatSinh).ToString("N0"),
            _duLieuHienTai.Sum(i => i.DoanhThuDaThu).ToString("N0"),
            _duLieuHienTai.Sum(i => i.CongNoTonDong).ToString("N0")
        ];
        for (int i = 0; i < totals.Length; i++)
        {
            var r = new Rectangle(cx, y, cw[i], rh);
            g.FillRectangle(brushHead, r);
            g.DrawRectangle(pen, r);
            var pad = new RectangleF(cx + 4, y, cw[i] - 8, rh);
            StringFormat fmt = i <= 1 ? sfCenter : sfRight;
            g.DrawString(totals[i], fHead, Brushes.Black, pad, fmt);
            cx += cw[i];
        }

        y += rh + 24;
        if (y + 30 <= b.Bottom)
        {
            g.DrawString($"Người lập báo cáo: {UserSession.CurrentUser?.HoTen}", fHead, Brushes.Black, x + w - 320, y);
        }

        e.HasMorePages = false;
    }
}
