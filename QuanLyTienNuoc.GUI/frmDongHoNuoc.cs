using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Đồng hồ nước theo khách hàng (Gắn mới kiểm tra 1 đồng hồ DangDung/KH, Báo hỏng, Mở Thay đồng hồ)
/// </summary>
public partial class frmDongHoNuoc : Form
{
    private readonly DongHoNuocBLL _dongHoBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private int _selectedMaDongHo;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmDongHoNuoc()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvDongHo, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnNhapMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnGanMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnCapNhat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnBaoHong, UiHelper.DangerColor);
        UiHelper.StyleButton(btnMoThayDongHo, Color.FromArgb(30, 58, 138));

        cboSoChuSo.SelectedIndex = 1; // Mặc định 5 chữ số
        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvDongHo.AutoGenerateColumns = false;
        dgvDongHo.Columns.Clear();

        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.MaDongHo),
            HeaderText = "Mã ĐH",
            FillWeight = 50
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.SoSeri),
            HeaderText = "Số Seri",
            FillWeight = 95
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 70
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 150
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.SoChuSoBoDem),
            HeaderText = "Bộ đếm (số)",
            FillWeight = 65
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.ChiSoKhoiTao),
            HeaderText = "Chỉ số đầu",
            FillWeight = 70
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.NgayLapDat),
            HeaderText = "Ngày lắp",
            FillWeight = 80,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvDongHo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongHoNuocDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 85
        });
    }

    private void frmDongHoNuoc_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Bạn không có quyền truy cập chức năng Quản lý Đồng hồ nước.");
            Enabled = false;
            return;
        }

        NapDanhSachComboBox();
        TaiDanhSach();
    }

    private void NapDanhSachComboBox()
    {
        _isBinding = true;
        try
        {
            List<KhachHangDTO> dsKH = _khachHangBll.LayDanhSach();

            var khItems = dsKH
                .Select(k => new SelectItem(k.MaKH, $"{k.MaKH} - {k.HoTen}"))
                .ToList();
            cboKhachHang.DataSource = khItems;
            cboKhachHang.ValueMember = nameof(SelectItem.Value);
            cboKhachHang.DisplayMember = nameof(SelectItem.Text);

            var locKH = new List<SelectItem> { new("", "-- Tất cả khách hàng --") };
            locKH.AddRange(khItems);
            cboLocKH.DataSource = locKH;
            cboLocKH.ValueMember = nameof(SelectItem.Value);
            cboLocKH.DisplayMember = nameof(SelectItem.Text);

            cboLocTrangThai.DataSource = new List<SelectItem>
            {
                new("", "-- Tất cả --"),
                new(AppConstants.TrangThaiDongHo.DangDung, "Đang dùng"),
                new(AppConstants.TrangThaiDongHo.Hong, "Bị hỏng"),
                new(AppConstants.TrangThaiDongHo.DaThay, "Đã thay thế")
            };
            cboLocTrangThai.ValueMember = nameof(SelectItem.Value);
            cboLocTrangThai.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSach()
    {
        try
        {
            string? maKH = cboLocKH.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKH)) maKH = null;

            string? tt = cboLocTrangThai.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(tt)) tt = null;

            _isBinding = true;
            List<DongHoNuocDTO> ds = _dongHoBll.LayDanhSach(txtTimKiem.Text, maKH, tt);
            dgvDongHo.DataSource = ds;
            lblTongSo.Text = $"Tổng số: {ds.Count} đồng hồ nước";
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvDongHo.ClearSelection();
                dgvDongHo.Rows[0].Selected = true;
                HienThiChiTiet(ds[0]);
            }
            else
            {
                ChuyenCheDoGanMoi();
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách đồng hồ: {ex.Message}");
        }
    }

    private void HienThiChiTiet(DongHoNuocDTO dh)
    {
        _selectedMaDongHo = dh.MaDongHo;
        lblFormTitle.Text = $"ĐỒNG HỒ #{dh.MaDongHo} ({dh.SoSeri})";

        cboKhachHang.SelectedValue = dh.MaKH;
        cboKhachHang.Enabled = false;

        txtSoSeri.Text = dh.SoSeri;
        cboSoChuSo.SelectedItem = dh.SoChuSoBoDem.ToString();
        nudChiSoKhoiTao.Value = Math.Clamp(dh.ChiSoKhoiTao, 0, 999999);
        dtpNgayLapDat.Value = dh.NgayLapDat;

        lblTrangThaiBadge.Text = $"TT: {dh.TenTrangThai}";
        lblTrangThaiBadge.ForeColor = dh.TrangThai switch
        {
            AppConstants.TrangThaiDongHo.DangDung => UiHelper.SuccessColor,
            AppConstants.TrangThaiDongHo.Hong => UiHelper.DangerColor,
            _ => UiHelper.NeutralColor
        };

        bool laDaThay = dh.TrangThai == AppConstants.TrangThaiDongHo.DaThay;
        btnGanMoi.Enabled = false;
        btnCapNhat.Enabled = !laDaThay;
        btnBaoHong.Enabled = !laDaThay;

        if (dh.TrangThai == AppConstants.TrangThaiDongHo.Hong)
        {
            btnBaoHong.Text = "↺ Khôi phục Đang dùng";
            btnBaoHong.BackColor = UiHelper.SuccessColor;
        }
        else
        {
            btnBaoHong.Text = "⚠ Báo hỏng đồng hồ";
            btnBaoHong.BackColor = UiHelper.DangerColor;
        }
    }

    private void ChuyenCheDoGanMoi()
    {
        _selectedMaDongHo = 0;
        lblFormTitle.Text = "GẮN ĐỒNG HỒ MỚI CHO KHÁCH HÀNG";

        cboKhachHang.Enabled = true;
        if (cboKhachHang.Items.Count > 0 && cboKhachHang.SelectedIndex < 0)
            cboKhachHang.SelectedIndex = 0;

        txtSoSeri.Clear();
        cboSoChuSo.SelectedItem = "5";
        nudChiSoKhoiTao.Value = 0;
        dtpNgayLapDat.Value = DateTime.Today;
        lblTrangThaiBadge.Text = "TT: Gắn mới (Đang dùng)";
        lblTrangThaiBadge.ForeColor = UiHelper.PrimaryColor;

        btnGanMoi.Enabled = true;
        btnCapNhat.Enabled = false;
        btnBaoHong.Enabled = false;
        btnBaoHong.Text = "⚠ Báo hỏng đồng hồ";
        btnBaoHong.BackColor = UiHelper.DangerColor;
        txtSoSeri.Focus();
    }

    private void dgvDongHo_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvDongHo.CurrentRow?.DataBoundItem is not DongHoNuocDTO dh)
            return;
        HienThiChiTiet(dh);
    }

    private void dgvDongHo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDongHo.Rows[e.RowIndex].DataBoundItem is not DongHoNuocDTO dh || e.CellStyle == null)
            return;

        if (dh.TrangThai == AppConstants.TrangThaiDongHo.Hong)
            e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
        else if (dh.TrangThai == AppConstants.TrangThaiDongHo.DaThay)
            e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiDanhSach();
    }

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiDanhSach();
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TaiDanhSach();

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        txtTimKiem.Clear();
        if (cboLocKH.Items.Count > 0) cboLocKH.SelectedIndex = 0;
        if (cboLocTrangThai.Items.Count > 0) cboLocTrangThai.SelectedIndex = 0;
        _isBinding = false;
        NapDanhSachComboBox();
        TaiDanhSach();
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        dgvDongHo.ClearSelection();
        ChuyenCheDoGanMoi();
    }

    private DongHoNuocDTO DocDuLieuTuForm()
    {
        int soChuSo = int.TryParse(cboSoChuSo.SelectedItem?.ToString(), out int s) ? s : 5;
        return new DongHoNuocDTO
        {
            MaDongHo = _selectedMaDongHo,
            MaKH = cboKhachHang.SelectedValue?.ToString() ?? string.Empty,
            SoSeri = txtSoSeri.Text,
            SoChuSoBoDem = soChuSo,
            ChiSoKhoiTao = (int)nudChiSoKhoiTao.Value,
            NgayLapDat = dtpNgayLapDat.Value.Date
        };
    }

    private void btnGanMoi_Click(object? sender, EventArgs e)
    {
        try
        {
            DongHoNuocDTO dh = DocDuLieuTuForm();
            _dongHoBll.GanDongHoMoiChoKhachHang(dh);
            UiHelper.ShowInfo($"Đã gắn đồng hồ '{dh.SoSeri}' cho khách hàng '{dh.MaKH}' thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (_selectedMaDongHo <= 0) return;

        try
        {
            DongHoNuocDTO dh = DocDuLieuTuForm();
            _dongHoBll.CapNhatThongTinDongHo(dh);
            UiHelper.ShowInfo("Đã cập nhật thông tin đồng hồ thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnBaoHong_Click(object? sender, EventArgs e)
    {
        if (dgvDongHo.CurrentRow?.DataBoundItem is not DongHoNuocDTO dh)
            return;

        try
        {
            if (dh.TrangThai == AppConstants.TrangThaiDongHo.DangDung)
            {
                if (!UiHelper.Confirm($"Xác nhận cập nhật đồng hồ '{dh.SoSeri}' (KH: {dh.MaKH} - {dh.TenKhachHang}) sang trạng thái BỊ HỎNG?"))
                    return;

                _dongHoBll.CapNhatTrangThaiHong(dh.MaDongHo);
                UiHelper.ShowInfo($"Đã đánh dấu đồng hồ '{dh.SoSeri}' là Bị hỏng.\r\nBạn có thể bấm '🔄 Lập biên bản Thay đồng hồ giữa kỳ' để gắn đồng hồ thay thế.");
            }
            else if (dh.TrangThai == AppConstants.TrangThaiDongHo.Hong)
            {
                if (!UiHelper.Confirm($"Khôi phục đồng hồ '{dh.SoSeri}' trở lại trạng thái Đang dùng?"))
                    return;

                _dongHoBll.KhoiPhucTrangThaiDangDung(dh.MaDongHo);
                UiHelper.ShowInfo($"Đã khôi phục đồng hồ '{dh.SoSeri}' về trạng thái Đang dùng.");
            }

            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnMoThayDongHo_Click(object? sender, EventArgs e)
    {
        string? maKHChon = (dgvDongHo.CurrentRow?.DataBoundItem as DongHoNuocDTO)?.MaKH
            ?? cboKhachHang.SelectedValue?.ToString();

        if (ParentForm is frmMain mainForm)
        {
            mainForm.MoFormThayDongHo(maKHChon);
        }
        else
        {
            using var frm = new frmThayDongHo(maKHChon);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog(this);
            TaiDanhSach();
        }
    }
}
