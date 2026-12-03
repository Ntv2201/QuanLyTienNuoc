using System.Drawing.Printing;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Báo cáo Thống kê Doanh thu &amp; Công nợ đọc từ vw_ThongKeDoanhThuTheoKy:
/// Hiển thị 4 thẻ KPI tổng hợp + bảng chi tiết theo 4 nhóm đối tượng + In báo cáo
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
        UiHelper.StyleButton(btnThongKe, UiHelper.PrimaryColor);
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
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải dữ liệu thống kê: {ex.Message}");
        }
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiDuLieuBaoCao();
    }

    private void btnThongKe_Click(object? sender, EventArgs e) => TaiDuLieuBaoCao();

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
            (int)(w * 0.08), // Kỳ
            (int)(w * 0.18), // Nhóm ĐT
            (int)(w * 0.06), // Số HĐ
            (int)(w * 0.09), // SL
            (int)(w * 0.12), // Tiền nước
            (int)(w * 0.09), // VAT
            (int)(w * 0.09), // BVMT
            (int)(w * 0.11), // Tổng PS
            (int)(w * 0.09), // Đã thu
            w - (int)(w * 0.08) - (int)(w * 0.18) - (int)(w * 0.06) - (int)(w * 0.09)
              - (int)(w * 0.12) - (int)(w * 0.09) - (int)(w * 0.09) - (int)(w * 0.11) - (int)(w * 0.09) // Còn nợ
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

        // Dòng tổng cộng cuối bảng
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
