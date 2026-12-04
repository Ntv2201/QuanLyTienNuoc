using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Tính tiền - Phát hành Hóa đơn hàng loạt (SqlTransaction + Snapshot + ChiTietHoaDon)
/// và Hủy hóa đơn khi trạng thái là ChuaThu (cho KeToan)
/// </summary>
public partial class frmTinhTienHoaDon : Form
{
    private readonly HoaDonBLL _hoaDonBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private readonly TuyenDocBLL _tuyenBll = new();
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmTinhTienHoaDon()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvHoaDon, readOnly: true);

        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnPhatHanhHangLoat, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnXemChiTiet, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnXuatExcel, Color.FromArgb(30, 58, 138));
        UiHelper.StyleButton(btnHuyHoaDon, UiHelper.DangerColor);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvHoaDon.AutoGenerateColumns = false;
        dgvHoaDon.Columns.Clear();

        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.MaHoaDon),
            HeaderText = "Mã hóa đơn",
            FillWeight = 95
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.MaKy),
            HeaderText = "Kỳ",
            FillWeight = 58
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 62
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 135
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TenNhomDoiTuong),
            HeaderText = "Đối tượng",
            FillWeight = 95
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.SoHoTaiKy),
            HeaderText = "Hộ",
            FillWeight = 40
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TongSanLuong),
            HeaderText = "SL (m³)",
            FillWeight = 58,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TienNuocChuaThue),
            HeaderText = "Tiền nước",
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TienVAT),
            HeaderText = "VAT",
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TienPhiBVMT),
            HeaderText = "BVMT",
            FillWeight = 68,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TongTien),
            HeaderText = "Tổng cộng (đ)",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
        dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(HoaDonDTO.TenTrangThaiThanhToan),
            HeaderText = "Trạng thái",
            FillWeight = 82
        });
    }

    private void frmTinhTienHoaDon_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Kế toán hoặc Admin mới có quyền quản lý & phát hành Hóa đơn.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();
        TaiDanhSach();
    }

    private void NapDanhMucBoLoc()
    {
        _isBinding = true;
        try
        {
            var dsKy = new List<SelectItem>();
            foreach (var k in _kyBll.LayDanhSach())
            {
                dsKy.Add(new SelectItem(k.MaKy, k.MaKy));
            }
            cboKy.DataSource = dsKy;
            cboKy.ValueMember = nameof(SelectItem.Value);
            cboKy.DisplayMember = nameof(SelectItem.Text);

            var dsTuyen = new List<SelectItem> { new("", "-- Tất cả tuyến --") };
            dsTuyen.AddRange(_tuyenBll.LayDanhSach().Select(t => new SelectItem(t.MaTuyen, $"{t.MaTuyen} - {t.TenTuyen}")));
            cboTuyen.DataSource = dsTuyen;
            cboTuyen.ValueMember = nameof(SelectItem.Value);
            cboTuyen.DisplayMember = nameof(SelectItem.Text);

            cboTrangThai.DataSource = new List<SelectItem>
            {
                new("", "-- Tất cả --"),
                new(AppConstants.TrangThaiHoaDon.ChuaThu, "Chưa thu"),
                new(AppConstants.TrangThaiHoaDon.DaThu, "Đã thu tiền"),
                new(AppConstants.TrangThaiHoaDon.DaHuy, "Đã hủy")
            };
            cboTrangThai.ValueMember = nameof(SelectItem.Value);
            cboTrangThai.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSach()
    {
        string? maKy = cboKy.SelectedValue?.ToString();
        string? maTuyen = cboTuyen.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(maTuyen)) maTuyen = null;

        string? tt = cboTrangThai.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(tt)) tt = null;

        try
        {
            _isBinding = true;
            List<HoaDonDTO> ds = _hoaDonBll.LayDanhSachHoaDon(maKy, maTuyen, tt, txtTuKhoa.Text);
            dgvHoaDon.DataSource = ds;

            int soChoPhatHanh = !string.IsNullOrWhiteSpace(maKy)
                ? _hoaDonBll.DemChiSoChoPhatHanhHoaDon(maKy, maTuyen)
                : 0;

            btnPhatHanhHangLoat.Text = soChoPhatHanh > 0
                ? $"⚡ Tính tiền & Phát hành HĐ ({soChoPhatHanh} chờ lập)"
                : "⚡ Tính tiền & Phát hành HĐ hàng loạt";

            var hopLe = ds.Where(x => x.TrangThaiThanhToan != AppConstants.TrangThaiHoaDon.DaHuy).ToList();
            decimal tongPhatSinh = hopLe.Sum(x => x.TongTien);
            decimal tongChuaThu = hopLe.Where(x => x.TrangThaiThanhToan == AppConstants.TrangThaiHoaDon.ChuaThu).Sum(x => x.TongTien);
            int tongSL = hopLe.Sum(x => x.TongSanLuong);

            lblThongKeKy.Text =
                $"Chỉ số Đã duyệt chờ lập HĐ: {soChoPhatHanh}   |   Số HĐ hợp lệ: {hopLe.Count}   |   " +
                $"Sản lượng: {tongSL:N0} m³   |   Tổng phát sinh: {tongPhatSinh:N0} đ   |   Còn chưa thu: {tongChuaThu:N0} đ   " +
                "(Nhấp đúp dòng để xem bảng kê từng bậc & In HĐ)";

            _isBinding = false;
            CapNhatTrangThaiNutThaoTac();
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách hóa đơn: {ex.Message}");
        }
    }

    private void CapNhatTrangThaiNutThaoTac()
    {
        if (dgvHoaDon.CurrentRow?.DataBoundItem is HoaDonDTO hd)
        {
            btnXemChiTiet.Enabled = true;
            bool chuaThu = hd.TrangThaiThanhToan == AppConstants.TrangThaiHoaDon.ChuaThu;
            btnHuyHoaDon.Enabled = chuaThu;
            txtLyDoHuy.Enabled = chuaThu;
        }
        else
        {
            btnXemChiTiet.Enabled = false;
            btnHuyHoaDon.Enabled = false;
            txtLyDoHuy.Enabled = false;
        }
    }

    private void dgvHoaDon_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            CapNhatTrangThaiNutThaoTac();
    }

    private void dgvHoaDon_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            MoChiTietHoaDonDangChon();
    }

    private void dgvHoaDon_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvHoaDon.Rows[e.RowIndex].DataBoundItem is not HoaDonDTO hd || e.CellStyle == null)
            return;

        if (hd.TrangThaiThanhToan == AppConstants.TrangThaiHoaDon.DaThu)
        {
            e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
        }
        else if (hd.TrangThaiThanhToan == AppConstants.TrangThaiHoaDon.DaHuy)
        {
            e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
            e.CellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiDanhSach();
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiDanhSach();
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSach();

    private void btnPhatHanhHangLoat_Click(object? sender, EventArgs e)
    {
        string? maKy = cboKy.SelectedValue?.ToString();
        if (string.IsNullOrWhiteSpace(maKy))
        {
            UiHelper.ShowWarning("Vui lòng chọn Kỳ ghi chỉ số cần phát hành hóa đơn.");
            return;
        }

        string? maTuyen = cboTuyen.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(maTuyen)) maTuyen = null;

        int soChoLap = _hoaDonBll.DemChiSoChoPhatHanhHoaDon(maKy, maTuyen);
        if (soChoLap == 0)
        {
            UiHelper.ShowInfo(
                $"Tất cả các chỉ số 'Đã duyệt' của kỳ {maKy} đều đã được phát hành hóa đơn (hoặc chưa có chỉ số nào được duyệt).");
            return;
        }

        string phamVi = maTuyen == null ? "toàn bộ các tuyến" : $"tuyến {maTuyen}";
        if (!UiHelper.Confirm(
                $"Xác nhận tính tiền bậc thang và PHÁT HÀNH HÀNG LOẠT {soChoLap} hóa đơn cho {phamVi} trong kỳ '{maKy}'?"))
        {
            return;
        }

        try
        {
            var (soHD, tongTien) = _hoaDonBll.PhatHanhHoaDonHangLoat(maKy, maTuyen);
            UiHelper.ShowInfo(
                $"Phát hành thành công {soHD} hóa đơn trong kỳ '{maKy}'!\r\n" +
                $"Tổng số tiền phát sinh: {tongTien:N0} VNĐ.",
                "Phát hành thành công");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXemChiTiet_Click(object? sender, EventArgs e) => MoChiTietHoaDonDangChon();

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        UiHelper.ExportDataGridViewToCsv(dgvHoaDon, "DanhSachHoaDonTienNuoc");
    }

    private void frmTinhTienHoaDon_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiDanhSach();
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
    }

    private void MoChiTietHoaDonDangChon()
    {
        if (dgvHoaDon.CurrentRow?.DataBoundItem is not HoaDonDTO hd)
            return;

        using var frm = new frmChiTietHoaDon(hd.MaHoaDon);
        frm.ShowDialog(this);
    }

    private void btnHuyHoaDon_Click(object? sender, EventArgs e)
    {
        if (dgvHoaDon.CurrentRow?.DataBoundItem is not HoaDonDTO hd)
            return;

        if (hd.TrangThaiThanhToan != AppConstants.TrangThaiHoaDon.ChuaThu)
        {
            UiHelper.ShowWarning("Chỉ được phép hủy hóa đơn đang ở trạng thái 'Chưa thu'!");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtLyDoHuy.Text) || txtLyDoHuy.Text.Trim().Length < 5)
        {
            UiHelper.ShowWarning("Vui lòng nhập rõ Lý do hủy hóa đơn (tối thiểu 5 ký tự) vào ô bên cạnh trước khi bấm Hủy.");
            txtLyDoHuy.Focus();
            return;
        }

        if (!UiHelper.Confirm(
                $"Bạn có chắc chắn muốn HỦY hóa đơn '{hd.MaHoaDon}' của khách hàng '{hd.MaKH} - {hd.TenKhachHang}' ({hd.TongTien:N0} đ)?\r\n" +
                $"Lý do hủy: {txtLyDoHuy.Text.Trim()}"))
        {
            return;
        }

        try
        {
            _hoaDonBll.HuyHoaDon(hd.MaHoaDon, txtLyDoHuy.Text);
            txtLyDoHuy.Clear();
            UiHelper.ShowInfo($"Đã hủy hóa đơn '{hd.MaHoaDon}' thành công và ghi nhận Nhật ký hệ thống.");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }
}
