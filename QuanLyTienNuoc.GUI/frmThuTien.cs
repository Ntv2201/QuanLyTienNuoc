using System.Drawing.Printing;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Tra cứu Công nợ từ vw_DanhSachCongNo (tô đỏ dòng SoNgayQuaHan &gt; 0),
/// Thu tiền trọn gói 1 lần qua sp_ThuTienHoaDon (bắt SqlException chống thu trùng) và In biên nhận
/// </summary>
public partial class frmThuTien : Form
{
    private readonly ThanhToanBLL _thanhToanBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private readonly TuyenDocBLL _tuyenBll = new();
    private readonly string? _preselectedMaHoaDon;

    private bool _isBinding;
    private ThanhToanDTO? _phieuThuDangIn;

    private sealed record SelectItem(string Value, string Text);

    public frmThuTien(string? preselectedMaHoaDon = null)
    {
        _preselectedMaHoaDon = preselectedMaHoaDon;
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvCongNo, readOnly: true);
        UiHelper.StyleDataGridView(dgvPhieuThuGanDay, readOnly: true);
        dgvPhieuThuGanDay.ColumnHeadersHeight = 30;
        dgvPhieuThuGanDay.RowTemplate.Height = 28;

        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(30, 58, 138));
        UiHelper.StyleButton(btnThuTien, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnXemChiTietBac, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnInLaiBienNhan, Color.FromArgb(51, 65, 85));

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvCongNo.AutoGenerateColumns = false;
        dgvCongNo.Columns.Clear();
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.MaHoaDon),
            HeaderText = "Mã hóa đơn",
            FillWeight = 95
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.MaKy),
            HeaderText = "Kỳ",
            FillWeight = 58
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 62
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TenKhachHang),
            HeaderText = "Họ tên khách hàng",
            FillWeight = 135
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.SoDienThoai),
            HeaderText = "Điện thoại",
            FillWeight = 82
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TongSanLuong),
            HeaderText = "SL (m³)",
            FillWeight = 55,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TongTien),
            HeaderText = "Số tiền nợ (đ)",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.HanThanhToan),
            HeaderText = "Hạn TT",
            FillWeight = 78,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.SoNgayQuaHan),
            HeaderText = "Quá hạn (ngày)",
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvCongNo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(CongNoViewDTO.TinhTrangNo),
            HeaderText = "Tình trạng",
            FillWeight = 78
        });

        dgvPhieuThuGanDay.AutoGenerateColumns = false;
        dgvPhieuThuGanDay.Columns.Clear();
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.MaThanhToan),
            HeaderText = "Số PT",
            FillWeight = 50
        });
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.NgayThu),
            HeaderText = "Thời gian thu",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
        });
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.MaHoaDon),
            HeaderText = "Mã HĐ",
            FillWeight = 95
        });
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TenKhachHang),
            HeaderText = "Khách hàng",
            FillWeight = 135
        });
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.SoTienThu),
            HeaderText = "Số tiền thu (đ)",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TenHinhThucThu),
            HeaderText = "Hình thức",
            FillWeight = 85
        });
        dgvPhieuThuGanDay.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ThanhToanDTO.TenThuNgan),
            HeaderText = "Thu ngân",
            FillWeight = 100
        });
    }

    private void frmThuTien_Load(object? sender, EventArgs e)
    {
        ThemeManager.ApplyTheme(this);
        if (!UserSession.IsThuNgan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Thu ngân hoặc Quản trị viên mới có quyền truy cập Quầy thu tiền.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();

        if (!string.IsNullOrWhiteSpace(_preselectedMaHoaDon))
        {
            txtTimKiem.Text = _preselectedMaHoaDon.Trim();
        }

        TaiDanhSachCongNoVaPhieuThu();
    }

    private void NapDanhMucBoLoc()
    {
        _isBinding = true;
        try
        {
            var dsKy = new List<SelectItem> { new("", "-- Tất cả kỳ --") };
            dsKy.AddRange(_kyBll.LayDanhSach().Select(k => new SelectItem(k.MaKy, k.MaKy)));
            cboLocKy.DataSource = dsKy;
            cboLocKy.ValueMember = nameof(SelectItem.Value);
            cboLocKy.DisplayMember = nameof(SelectItem.Text);

            var dsTuyen = new List<SelectItem> { new("", "-- Tất cả tuyến đọc --") };
            dsTuyen.AddRange(_tuyenBll.LayDanhSach().Select(t => new SelectItem(t.TenTuyen, $"{t.MaTuyen} - {t.TenTuyen}")));
            cboLocTuyen.DataSource = dsTuyen;
            cboLocTuyen.ValueMember = nameof(SelectItem.Value);
            cboLocTuyen.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSachCongNoVaPhieuThu()
    {
        try
        {
            string? maKy = cboLocKy.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKy)) maKy = null;

            string? tenTuyen = cboLocTuyen.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(tenTuyen)) tenTuyen = null;

            _isBinding = true;
            List<CongNoViewDTO> dsNo = _thanhToanBll.TraCuuCongNo(txtTimKiem.Text, maKy, tenTuyen);
            dgvCongNo.DataSource = dsNo;

            List<ThanhToanDTO> dsThu = _thanhToanBll.LayPhieuThuGanDay(50, txtTimKiem.Text);
            dgvPhieuThuGanDay.DataSource = dsThu;
            _isBinding = false;

            int soQuaHan = dsNo.Count(x => x.SoNgayQuaHan > 0);
            decimal tongNo = dsNo.Sum(x => x.TongTien);
            lblCongNoHeader.Text =
                $"DANH SÁCH CÔNG NỢ CHƯA THU ({dsNo.Count} HĐ | Quá hạn: {soQuaHan} HĐ | Tổng nợ: {tongNo:N0} đ) — Tô đỏ = Nợ quá hạn";

            if (dsNo.Count > 0)
            {
                dgvCongNo.ClearSelection();
                int selectIdx = 0;
                if (!string.IsNullOrWhiteSpace(_preselectedMaHoaDon))
                {
                    int found = dsNo.FindIndex(x =>
                        string.Equals(x.MaHoaDon, _preselectedMaHoaDon.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (found >= 0) selectIdx = found;
                }
                dgvCongNo.Rows[selectIdx].Selected = true;
                HienThiHoaDonChon(dsNo[selectIdx]);
            }
            else
            {
                XoaTrangKhungThu();
                btnXemChiTietBac.Enabled = dsThu.Count > 0;
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải dữ liệu công nợ: {ex.Message}");
        }
    }

    private void HienThiHoaDonChon(CongNoViewDTO cn)
    {
        lblMaHDChon.Text = $"Hóa đơn: {cn.MaHoaDon} (Kỳ {cn.MaKy})";
        string quaHanTxt = cn.SoNgayQuaHan > 0
            ? $"⚠ Quá hạn {cn.SoNgayQuaHan} ngày (Hạn: {cn.HanThanhToan:dd/MM/yyyy})"
            : $"Trong hạn (Hạn: {cn.HanThanhToan:dd/MM/yyyy})";

        lblThongTinKH.Text =
            $"Khách hàng: {cn.MaKH} - {cn.TenKhachHang}\r\n" +
            $"Địa chỉ: {cn.DiaChi}\r\n" +
            $"SĐT: {cn.SoDienThoai ?? "N/A"}  |  Sản lượng: {cn.TongSanLuong:N0} m³\r\n" +
            $"Tình trạng: {quaHanTxt}";

        lblSoTienThu.Text = $"{cn.TongTien:N0} VNĐ";
        lblSoTienThu.ForeColor = cn.SoNgayQuaHan > 0 ? UiHelper.DangerColor : UiHelper.SuccessColor;
        lblBangChu.Text = $"Bằng chữ: {SoTienBangChuHelper.DocSoTien(cn.TongTien)}";

        btnThuTien.Enabled = true;
        btnXemChiTietBac.Enabled = true;
    }

    private void XoaTrangKhungThu()
    {
        lblMaHDChon.Text = "Hóa đơn: (Không có nợ)";
        lblThongTinKH.Text = "Không có hóa đơn chưa thu nào trong danh sách lọc hiện tại.";
        lblSoTienThu.Text = "0 VNĐ";
        lblBangChu.Text = "Bằng chữ: Không đồng chẵn.";
        btnThuTien.Enabled = false;
        btnXemChiTietBac.Enabled = false;
    }

    /// <summary>
    /// Tô đỏ các dòng có SoNgayQuaHan &gt; 0 trên lưới Công nợ
    /// </summary>
    private void dgvCongNo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvCongNo.Rows[e.RowIndex].DataBoundItem is not CongNoViewDTO cn || e.CellStyle == null)
            return;

        if (cn.SoNgayQuaHan > 0)
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
            e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
        }
    }

    private void dgvCongNo_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvCongNo.CurrentRow?.DataBoundItem is not CongNoViewDTO cn)
            return;
        HienThiHoaDonChon(cn);
    }

    private void dgvCongNo_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            btnXemChiTietBac_Click(sender, EventArgs.Empty);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiDanhSachCongNoVaPhieuThu();
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiDanhSachCongNoVaPhieuThu();
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSachCongNoVaPhieuThu();

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        txtTimKiem.Clear();
        if (cboLocKy.Items.Count > 0) cboLocKy.SelectedIndex = 0;
        if (cboLocTuyen.Items.Count > 0) cboLocTuyen.SelectedIndex = 0;
        _isBinding = false;
        TaiDanhSachCongNoVaPhieuThu();
    }

    private void btnThuTien_Click(object? sender, EventArgs e)
    {
        if (dgvCongNo.CurrentRow?.DataBoundItem is not CongNoViewDTO cn)
            return;

        string hinhThuc = rdoChuyenKhoan.Checked
            ? AppConstants.HinhThucThu.ChuyenKhoan
            : AppConstants.HinhThucThu.TienMat;
        string tenHinhThuc = rdoChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt";

        if (!UiHelper.Confirm(
                $"Xác nhận THU TIỀN TRỌN GÓI 1 LẦN cho hóa đơn '{cn.MaHoaDon}'?\r\n\r\n" +
                $"• Khách hàng: {cn.MaKH} - {cn.TenKhachHang}\r\n" +
                $"• Số tiền thu: {cn.TongTien:N0} VNĐ\r\n" +
                $"• Hình thức: {tenHinhThuc}"))
        {
            return;
        }

        try
        {
            ThanhToanDTO phieuThu = _thanhToanBll.ThuTienHoaDon(cn.MaHoaDon, hinhThuc, txtGhiChu.Text);
            txtGhiChu.Clear();

            UiHelper.ShowInfo(
                $"Đã gạch nợ thành công hóa đơn '{phieuThu.MaHoaDon}' (Số phiếu thu #{phieuThu.MaThanhToan})!",
                "Thu tiền thành công");

            TaiDanhSachCongNoVaPhieuThu();

            if (chkInBienNhanNgay.Checked)
            {
                MoXemTruocInBienNhan(phieuThu);
            }
        }
        catch (InvalidOperationException ex)
        {
            // Bao gồm trường hợp thu ngân máy khác vừa thu trùng (bắt từ SqlException)
            UiHelper.ShowWarning(ex.Message, "Cảnh báo giao dịch đồng thời");
            TaiDanhSachCongNoVaPhieuThu();
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể thực hiện thu tiền: {ex.Message}");
        }
    }

    private void btnXemChiTietBac_Click(object? sender, EventArgs e)
    {
        string? maHD = (dgvCongNo.CurrentRow?.DataBoundItem as CongNoViewDTO)?.MaHoaDon
            ?? (dgvPhieuThuGanDay.CurrentRow?.DataBoundItem as ThanhToanDTO)?.MaHoaDon;

        if (string.IsNullOrWhiteSpace(maHD))
        {
            UiHelper.ShowWarning("Vui lòng chọn một hóa đơn để xem chi tiết.");
            return;
        }

        using var frm = new frmChiTietHoaDon(maHD);
        frm.ShowDialog(this);
    }

    private void btnInLaiBienNhan_Click(object? sender, EventArgs e)
    {
        if (dgvPhieuThuGanDay.CurrentRow?.DataBoundItem is not ThanhToanDTO pt)
        {
            UiHelper.ShowWarning("Vui lòng chọn một phiếu thu ở danh sách dưới cùng để in biên nhận.");
            return;
        }

        MoXemTruocInBienNhan(pt);
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiHelper.ExportDataGridViewToCsv(dgvCongNo, "DanhSachCongNoChuaThu");
    }

    private void frmThuTien_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDanhSachCongNoVaPhieuThu();
        }
        else if (e.KeyCode == Keys.F9 && btnThuTien.Enabled)
        {
            e.SuppressKeyPress = true;
            btnThuTien_Click(sender, EventArgs.Empty);
        }
        else if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.F3)
        {
            e.SuppressKeyPress = true;
            txtTimKiem.Focus();
            txtTimKiem.SelectAll();
        }
        else if (e.Control && e.KeyCode == Keys.E)
        {
            e.SuppressKeyPress = true;
            btnXuatExcel_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.P)
        {
            e.SuppressKeyPress = true;
            btnInLaiBienNhan_Click(sender, EventArgs.Empty);
        }
    }

    private void MoXemTruocInBienNhan(ThanhToanDTO phieuThu)
    {
        _phieuThuDangIn = phieuThu;
        using var printDoc = new PrintDocument();
        printDoc.DocumentName = $"BienNhan_{phieuThu.MaHoaDon}";
        printDoc.PrintPage += PrintDoc_InBienNhan;

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = $"Biên nhận thu tiền nước #{phieuThu.MaThanhToan} ({phieuThu.MaHoaDon})"
        };
        preview.ShowDialog(this);
    }

    private void PrintDoc_InBienNhan(object sender, PrintPageEventArgs e)
    {
        if (_phieuThuDangIn == null) return;
        ThanhToanDTO pt = _phieuThuDangIn;
        Graphics g = e.Graphics!;
        Rectangle b = e.MarginBounds;
        int x = b.Left;
        int y = b.Top;
        int w = b.Width;

        using var fComp = new Font("Segoe UI", 11F, FontStyle.Bold);
        using var fTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        using var fBold = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        using var fBody = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        using var fAmount = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        using var fItalic = new Font("Segoe UI", 10F, FontStyle.Italic);
        using var penBox = new Pen(Color.FromArgb(30, 58, 138), 1.5F);
        var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        // Vẽ khung biên nhận gọn đẹp nửa trang A4
        var outerRect = new Rectangle(x, y, w, 410);
        g.DrawRectangle(penBox, outerRect);

        int ix = x + 24;
        int iy = y + 18;
        int iw = w - 48;

        g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fComp, Brushes.Black, ix, iy);
        g.DrawString($"Số phiếu thu: PT-{pt.MaThanhToan:D6}", fBold, Brushes.Black, ix + iw - 210, iy);
        iy += 24;
        g.DrawString("Mẫu biên nhận thanh toán tiền nước sạch", fItalic, Brushes.Black, ix, iy);
        g.DrawString($"Ngày thu: {pt.NgayThu:dd/MM/yyyy HH:mm}", fBody, Brushes.Black, ix + iw - 210, iy);
        iy += 38;

        g.DrawString("BIÊN NHẬN THU TIỀN NƯỚC SẠCH", fTitle, Brushes.Black, new RectangleF(ix, iy, iw, 32), sfCenter);
        iy += 42;

        g.DrawString($"Họ và tên người nộp / Khách hàng:  {pt.TenKhachHang}   (Mã KH: {pt.MaKH})", fBold, Brushes.Black, ix, iy);
        iy += 28;
        g.DrawString($"Địa chỉ sử dụng nước:  {pt.DiaChi}", fBody, Brushes.Black, ix, iy);
        iy += 28;
        g.DrawString($"Nội dung thu:  Thanh toán hóa đơn tiền nước số {pt.MaHoaDon} — Kỳ {pt.MaKy} (Sản lượng: {pt.TongSanLuong:N0} m³)",
            fBody, Brushes.Black, ix, iy);
        iy += 28;
        g.DrawString($"Hình thức thanh toán:  {pt.TenHinhThucThu}" +
                     (string.IsNullOrWhiteSpace(pt.GhiChu) ? "" : $"   |   Ghi chú: {pt.GhiChu}"),
            fBody, Brushes.Black, ix, iy);
        iy += 32;

        g.DrawString($"SỐ TIỀN ĐÃ THU:   {pt.SoTienThu:N0} VNĐ", fAmount, Brushes.Black, ix, iy);
        iy += 30;
        g.DrawString($"Viết bằng chữ:  {SoTienBangChuHelper.DocSoTien(pt.SoTienThu)}", fItalic, Brushes.Black, ix, iy);
        iy += 38;

        g.DrawString("Người nộp tiền", fBold, Brushes.Black, new RectangleF(ix + 30, iy, 200, 24), sfCenter);
        g.DrawString("Thu ngân lập phiếu", fBold, Brushes.Black, new RectangleF(ix + iw - 240, iy, 220, 24), sfCenter);
        iy += 58;
        g.DrawString(pt.TenThuNgan ?? "", fBody, Brushes.Black, new RectangleF(ix + iw - 240, iy, 220, 24), sfCenter);

        e.HasMorePages = false;
    }
}
