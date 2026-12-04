using System.Drawing.Printing;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Lọc danh sách hóa đơn quá hạn theo tuyến đọc &amp; số ngày quá hạn,
/// hỗ trợ In danh sách nhắc nợ / tạm ngừng cấp nước (cho ThuNgan / Admin / KeToan)
/// </summary>
public partial class frmCongNoQuaHan : Form
{
    private readonly ThanhToanBLL _thanhToanBll = new();
    private readonly TuyenDocBLL _tuyenBll = new();
    private List<CongNoViewDTO> _dsQuaHan = new();
    private bool _isBinding;
    private int _printIndex;

    private sealed record SelectItem(string Value, string Text);

    public frmCongNoQuaHan()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvQuaHan, readOnly: true);
        UiHelper.StyleButton(btnLoc, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXuatExcel, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnInDanhSachNhacNo, UiHelper.DangerColor);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvQuaHan.AutoGenerateColumns = false;
        dgvQuaHan.Columns.Clear();

        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.MaHoaDon),
            HeaderText = "Mã hóa đơn",
            FillWeight = 95
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.MaKy),
            HeaderText = "Kỳ",
            FillWeight = 58
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 62
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 135
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.DiaChi),
            HeaderText = "Địa chỉ lắp đặt",
            FillWeight = 150
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.SoDienThoai),
            HeaderText = "Điện thoại",
            FillWeight = 85
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TenTuyen),
            HeaderText = "Tuyến đọc",
            FillWeight = 120
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.HanThanhToan),
            HeaderText = "Hạn TT",
            FillWeight = 80,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.SoNgayQuaHan),
            HeaderText = "Số ngày quá hạn",
            FillWeight = 78,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
        dgvQuaHan.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TongTien),
            HeaderText = "Số tiền nợ (đ)",
            FillWeight = 98,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
    }

    private void frmCongNoQuaHan_Load(object? sender, EventArgs e)
    {
        _isBinding = true;
        var dsTuyen = new List<SelectItem> { new("", "-- Tất cả tuyến đọc --") };
        dsTuyen.AddRange(_tuyenBll.LayDanhSach().Select(t => new SelectItem(t.TenTuyen, $"{t.MaTuyen} - {t.TenTuyen}")));
        cboTuyen.DataSource = dsTuyen;
        cboTuyen.ValueMember = nameof(SelectItem.Value);
        cboTuyen.DisplayMember = nameof(SelectItem.Text);
        _isBinding = false;

        TaiDanhSachQuaHan();
    }

    private void TaiDanhSachQuaHan()
    {
        try
        {
            string? tenTuyen = cboTuyen.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(tenTuyen)) tenTuyen = null;

            int minDays = (int)nudMinNgayQuaHan.Value;
            _dsQuaHan = _thanhToanBll.TraCuuCongNo(
                tuKhoa: txtTuKhoa.Text,
                maKy: null,
                tenTuyen: tenTuyen,
                soNgayQuaHanToiThieu: minDays);

            dgvQuaHan.DataSource = _dsQuaHan;

            decimal tongTien = _dsQuaHan.Sum(x => x.TongTien);
            int soCanhBaoCatNuoc = _dsQuaHan.Count(x => x.SoNgayQuaHan >= 30);
            string goiYClick = UserSession.IsThuNgan
                ? "   |   (Nhấp đúp dòng để chuyển nhanh sang Thu tiền HĐ)"
                : "   |   (Nhấp đúp dòng để xem chi tiết HĐ)";

            lblThongKeQuaHan.Text =
                $"⚠ Quá hạn (>= {minDays} ngày): {_dsQuaHan.Count} HĐ   |   " +
                $"Tổng nợ: {tongTien:N0} đ   |   >= 30 ngày: {soCanhBaoCatNuoc} HĐ{goiYClick}";
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải danh sách nợ quá hạn: {ex.Message}");
        }
    }

    private void dgvQuaHan_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvQuaHan.Rows[e.RowIndex].DataBoundItem is not CongNoViewDTO cn || e.CellStyle == null)
            return;

        if (cn.SoNgayQuaHan >= 30)
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
            e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
        }
        else
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 247, 237);
            e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
        }
    }

    private void dgvQuaHan_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvQuaHan.CurrentRow?.DataBoundItem is not CongNoViewDTO cn)
            return;

        // UC-14: Khi vai trò là ThuNgan, nhấp đúp dòng hóa đơn quá hạn mở nhanh frmThuTien nạp sẵn mã hóa đơn đó
        if (UserSession.IsThuNgan)
        {
            if (ParentForm is frmMain mainForm)
            {
                mainForm.MoFormThuTien(cn.MaHoaDon);
            }
            else
            {
                using var frm = new frmThuTien(cn.MaHoaDon);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this);
                TaiDanhSachQuaHan();
            }
            return;
        }

        using var frmChiTiet = new frmChiTietHoaDon(cn.MaHoaDon);
        frmChiTiet.ShowDialog(this);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiDanhSachQuaHan();
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiDanhSachQuaHan();
        }
    }

    private void btnLoc_Click(object? sender, EventArgs e) => TaiDanhSachQuaHan();

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiHelper.ExportDataGridViewToCsv(dgvQuaHan, "DanhSachCongNoQuaHan");
    }

    private void frmCongNoQuaHan_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDanhSachQuaHan();
        }
        else if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            txtTuKhoa.Focus();
            txtTuKhoa.SelectAll();
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.P)
        {
            e.SuppressKeyPress = true;
            btnInDanhSachNhacNo_Click(sender, EventArgs.Empty);
        }
    }

    private void btnInDanhSachNhacNo_Click(object? sender, EventArgs e)
    {
        if (_dsQuaHan.Count == 0)
        {
            UiHelper.ShowWarning("Hiện không có hóa đơn nợ quá hạn nào trong danh sách để in.");
            return;
        }

        _printIndex = 0;
        using var printDoc = new PrintDocument();
        printDoc.DefaultPageSettings.Landscape = true;
        printDoc.DocumentName = "DanhSachNhacNoQuaHan";
        printDoc.PrintPage += PrintDoc_InDanhSachNhacNo;

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = "Xem trước trang in - Danh sách Nhắc nợ / Tạm ngừng cấp nước"
        };
        preview.ShowDialog(this);
    }

    private void PrintDoc_InDanhSachNhacNo(object sender, PrintPageEventArgs e)
    {
        Graphics g = e.Graphics!;
        Rectangle b = e.MarginBounds;
        int x = b.Left;
        int y = b.Top;
        int w = b.Width;

        using var fComp = new Font("Segoe UI", 11F, FontStyle.Bold);
        using var fTitle = new Font("Segoe UI", 15F, FontStyle.Bold);
        using var fHead = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        using var fCell = new Font("Segoe UI", 9F, FontStyle.Regular);
        using var pen = new Pen(Color.FromArgb(71, 85, 105), 1F);
        using var brushHead = new SolidBrush(Color.FromArgb(254, 226, 226));

        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        if (_printIndex == 0)
        {
            g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fComp, Brushes.Black, x, y);
            g.DrawString($"Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm}", fCell, Brushes.Black, x + w - 200, y);
            y += 28;

            g.DrawString("DANH SÁCH KHÁCH HÀNG NỢ QUÁ HẠN NHẮC NỢ / TẠM NGỪNG CẤP NƯỚC",
                fTitle, Brushes.Black, new RectangleF(x, y, w, 30), sfCenter);
            y += 30;
            g.DrawString($"Tuyến lọc: {cboTuyen.Text}   |   Mức quá hạn tối thiểu: >= {(int)nudMinNgayQuaHan.Value} ngày",
                fCell, Brushes.Black, new RectangleF(x, y, w, 24), sfCenter);
            y += 28;
        }

        int[] cw =
        [
            (int)(w * 0.04), // STT
            (int)(w * 0.11), // Mã HĐ
            (int)(w * 0.08), // Mã KH
            (int)(w * 0.17), // Tên KH
            (int)(w * 0.22), // Địa chỉ
            (int)(w * 0.10), // SĐT
            (int)(w * 0.09), // Hạn TT
            (int)(w * 0.08), // Quá hạn
            w - (int)(w * 0.04) - (int)(w * 0.11) - (int)(w * 0.08) - (int)(w * 0.17)
              - (int)(w * 0.22) - (int)(w * 0.10) - (int)(w * 0.09) - (int)(w * 0.08) // Số tiền nợ
        ];
        string[] cols = ["STT", "Mã HĐ", "Mã KH", "Tên khách hàng", "Địa chỉ", "SĐT", "Hạn TT", "Quá hạn", "Số tiền nợ (đ)"];

        int rh = 28;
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

        while (_printIndex < _dsQuaHan.Count)
        {
            if (y + rh > b.Bottom - 70)
            {
                e.HasMorePages = true;
                return;
            }

            CongNoViewDTO item = _dsQuaHan[_printIndex];
            string[] vals =
            [
                (_printIndex + 1).ToString(),
                item.MaHoaDon,
                item.MaKH,
                item.TenKhachHang,
                item.DiaChi,
                item.SoDienThoai ?? "",
                item.HanThanhToan.ToString("dd/MM/yyyy"),
                $"{item.SoNgayQuaHan} ngày",
                item.TongTien.ToString("N0")
            ];

            cx = x;
            for (int i = 0; i < vals.Length; i++)
            {
                var r = new Rectangle(cx, y, cw[i], rh);
                g.DrawRectangle(pen, r);
                var pad = new RectangleF(cx + 4, y, cw[i] - 8, rh);
                StringFormat fmt = i switch
                {
                    0 or 1 or 2 or 5 or 6 => sfCenter,
                    7 or 8 => sfRight,
                    _ => sfLeft
                };
                g.DrawString(vals[i], fCell, Brushes.Black, pad, fmt);
                cx += cw[i];
            }

            y += rh;
            _printIndex++;
        }

        y += 16;
        decimal tongCong = _dsQuaHan.Sum(i => i.TongTien);
        g.DrawString($"Tổng cộng: {_dsQuaHan.Count} hóa đơn quá hạn   —   Tổng số tiền nợ: {tongCong:N0} VNĐ",
            fHead, Brushes.Black, x, y);
        y += 24;
        if (y + 30 <= b.Bottom)
        {
            g.DrawString("Người lập danh sách", fHead, Brushes.Black, x + w - 260, y);
        }

        e.HasMorePages = false;
    }
}
