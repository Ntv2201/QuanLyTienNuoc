using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Lập biên bản Thay đồng hồ giữa kỳ dùng SqlTransaction (Vai trò KeToan / Admin)
/// </summary>
public partial class frmThayDongHo : Form
{
    private readonly ThayDongHoBLL _thayDongHoBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly string? _preselectedMaKH;
    private int _currentMaDongHoCu;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmThayDongHo(string? preselectedMaKH = null)
    {
        _preselectedMaKH = preselectedMaKH;
        InitializeComponent();

        UiHelper.StyleDataGridView(dgvLichSu, readOnly: true);
        UiHelper.StyleButton(btnLapBienBan, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnLamMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnTimLichSu, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);

        cboSoChuSoMoi.SelectedIndex = 1; // Mặc định 5 số
        dtpNgayThay.Value = DateTime.Today;

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvLichSu.AutoGenerateColumns = false;
        dgvLichSu.Columns.Clear();

        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.MaThay),
            HeaderText = "Mã phiếu",
            FillWeight = 55
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.MaKy),
            HeaderText = "Kỳ",
            FillWeight = 60
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 65
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.TenKhachHang),
            HeaderText = "Tên khách hàng",
            FillWeight = 130
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.SoSeriCu),
            HeaderText = "Seri ĐH cũ",
            FillWeight = 85
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.ChiSoChotCu),
            HeaderText = "CS chốt cũ",
            FillWeight = 70
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.SoSeriMoi),
            HeaderText = "Seri ĐH mới",
            FillWeight = 85
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.ChiSoDauMoi),
            HeaderText = "CS đầu mới",
            FillWeight = 70
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.NgayThay),
            HeaderText = "Ngày thay",
            FillWeight = 80,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.TenNVThucHien),
            HeaderText = "NV lập phiếu",
            FillWeight = 100
        });
        dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(LichSuThayDongHoDTO.LyDo),
            HeaderText = "Lý do thay",
            FillWeight = 160
        });
    }

    private void frmThayDongHo_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Bạn không có quyền lập biên bản Thay đồng hồ.");
            Enabled = false;
            return;
        }

        NapDanhMuc();

        if (!string.IsNullOrWhiteSpace(_preselectedMaKH))
        {
            cboKhachHang.SelectedValue = _preselectedMaKH;
        }

        NapThongTinDongHoCuTheoKH();
        TaiLichSuThayDongHo();
    }

    private void NapDanhMuc()
    {
        _isBinding = true;
        try
        {
            var dsKyMo = _thayDongHoBll.LayDanhSachKyGhiChiSo(chiLayKyDangMo: true)
                .Select(k => new SelectItem(k.MaKy, $"{k.MaKy} (Đang mở)"))
                .ToList();
            cboKyGhiChiSo.DataSource = dsKyMo;
            cboKyGhiChiSo.ValueMember = nameof(SelectItem.Value);
            cboKyGhiChiSo.DisplayMember = nameof(SelectItem.Text);

            var dsTatCaKy = new List<SelectItem> { new("", "-- Tất cả kỳ --") };
            dsTatCaKy.AddRange(_thayDongHoBll.LayDanhSachKyGhiChiSo(chiLayKyDangMo: false)
                .Select(k => new SelectItem(k.MaKy, k.MaKy)));
            cboLocKy.DataSource = dsTatCaKy;
            cboLocKy.ValueMember = nameof(SelectItem.Value);
            cboLocKy.DisplayMember = nameof(SelectItem.Text);

            var dsKH = _khachHangBll.LayDanhSach(trangThai: true)
                .Select(k => new SelectItem(k.MaKH, $"{k.MaKH} - {k.HoTen}"))
                .ToList();
            cboKhachHang.DataSource = dsKH;
            cboKhachHang.ValueMember = nameof(SelectItem.Value);
            cboKhachHang.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void NapThongTinDongHoCuTheoKH()
    {
        string? maKH = cboKhachHang.SelectedValue?.ToString();
        if (string.IsNullOrWhiteSpace(maKH))
        {
            _currentMaDongHoCu = 0;
            txtDongHoCuInfo.Text = "Chưa chọn khách hàng";
            btnLapBienBan.Enabled = false;
            return;
        }

        try
        {
            var (dhCu, chiSoGanNhat) = _thayDongHoBll.LayDongHoHienTaiVaChiSo(maKH);
            if (dhCu == null)
            {
                _currentMaDongHoCu = 0;
                txtDongHoCuInfo.Text = "Khách hàng chưa có đồng hồ cũ (Hãy gắn mới ở mục Đồng hồ)";
                txtDongHoCuInfo.ForeColor = UiHelper.DangerColor;
                btnLapBienBan.Enabled = false;
            }
            else
            {
                _currentMaDongHoCu = dhCu.MaDongHo;
                txtDongHoCuInfo.Text = $"{dhCu.SoSeri} ({dhCu.SoChuSoBoDem} số - {dhCu.TenTrangThai}) | CS gần nhất: {chiSoGanNhat}";
                txtDongHoCuInfo.ForeColor = Color.FromArgb(30, 58, 138);
                nudChiSoChotCu.Value = Math.Clamp(chiSoGanNhat, 0, 999999);
                btnLapBienBan.Enabled = cboKyGhiChiSo.Items.Count > 0;
            }
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể đọc thông tin đồng hồ cũ: {ex.Message}");
        }
    }

    private void TaiLichSuThayDongHo()
    {
        try
        {
            string? maKy = cboLocKy.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKy)) maKy = null;

            List<LichSuThayDongHoDTO> ds = _thayDongHoBll.LayDanhSachLichSu(txtTimLichSu.Text, maKy);
            dgvLichSu.DataSource = ds;
            lblTongBienBan.Text = $"Tổng số: {ds.Count} biên bản thay đồng hồ";
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể tải lịch sử thay đồng hồ: {ex.Message}");
        }
    }

    private void cboKhachHang_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
            NapThongTinDongHoCuTheoKH();
    }

    private void btnLapBienBan_Click(object? sender, EventArgs e)
    {
        string maKH = cboKhachHang.SelectedValue?.ToString() ?? string.Empty;
        string maKy = cboKyGhiChiSo.SelectedValue?.ToString() ?? string.Empty;
        int soChuSoMoi = int.TryParse(cboSoChuSoMoi.SelectedItem?.ToString(), out int s) ? s : 5;

        if (!UiHelper.Confirm(
                $"Xác nhận lập biên bản thay đồng hồ cho khách hàng '{maKH}' trong kỳ '{maKy}'?\r\n\r\n" +
                $"• Chốt đồng hồ cũ ở chỉ số: {(int)nudChiSoChotCu.Value}\r\n" +
                $"• Gắn đồng hồ mới Seri '{txtSoSeriMoi.Text.Trim().ToUpperInvariant()}' với chỉ số đầu: {(int)nudChiSoDauMoi.Value}"))
        {
            return;
        }

        try
        {
            int maThay = _thayDongHoBll.LapBienBanThayDongHo(
                maKH,
                maKy,
                _currentMaDongHoCu,
                (int)nudChiSoChotCu.Value,
                txtSoSeriMoi.Text,
                soChuSoMoi,
                (int)nudChiSoDauMoi.Value,
                dtpNgayThay.Value.Date,
                txtLyDo.Text);

            UiHelper.ShowInfo(
                $"Đã lập biên bản thay đồng hồ #{maThay} thành công!\r\n" +
                "Hệ thống đã tự động chuyển đồng hồ cũ sang 'Đã thay', kích hoạt đồng hồ mới 'Đang dùng' và ghi Nhật ký hệ thống.",
                "Giao dịch thành công");

            XoaTrangO_DongHoMoi();
            NapThongTinDongHoCuTheoKH();
            TaiLichSuThayDongHo();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        XoaTrangO_DongHoMoi();
        NapThongTinDongHoCuTheoKH();
    }

    private void XoaTrangO_DongHoMoi()
    {
        txtSoSeriMoi.Clear();
        cboSoChuSoMoi.SelectedItem = "5";
        nudChiSoDauMoi.Value = 0;
        dtpNgayThay.Value = DateTime.Today;
        txtLyDo.Clear();
        txtSoSeriMoi.Focus();
    }

    private void cboLocKy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiLichSuThayDongHo();
    }

    private void txtTimLichSu_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TaiLichSuThayDongHo();
        }
    }

    private void btnTimLichSu_Click(object? sender, EventArgs e) => TaiLichSuThayDongHo();

    private void btnTaiLai_Click(object? sender, EventArgs e)
    {
        _isBinding = true;
        txtTimLichSu.Clear();
        if (cboLocKy.Items.Count > 0) cboLocKy.SelectedIndex = 0;
        _isBinding = false;
        NapDanhMuc();
        NapThongTinDongHoCuTheoKH();
        TaiLichSuThayDongHo();
    }
}
