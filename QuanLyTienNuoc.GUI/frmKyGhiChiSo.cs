using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Mở / Cập nhật / Chốt Kỳ ghi chỉ số hàng tháng (cho KeToan / Admin)
/// </summary>
public partial class frmKyGhiChiSo : Form
{
    private readonly KyGhiChiSoBLL _kyBll = new();
    private bool _isBinding;
    private string? _selectedMaKy;

    public frmKyGhiChiSo()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvKyGhi, readOnly: true);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnDeXuatMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnMoKyMoi, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnCapNhat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnChotKy, UiHelper.DangerColor);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvKyGhi.AutoGenerateColumns = false;
        dgvKyGhi.Columns.Clear();

        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.MaKy),
            HeaderText = "Mã kỳ",
            FillWeight = 80
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.Thang),
            HeaderText = "Tháng",
            FillWeight = 55
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.Nam),
            HeaderText = "Năm",
            FillWeight = 65
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.NgayBatDau),
            HeaderText = "Ngày bắt đầu",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.NgayKetThuc),
            HeaderText = "Ngày kết thúc",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.HanThanhToan),
            HeaderText = "Hạn thanh toán",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvKyGhi.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KyGhiChiSoDTO.TenTrangThaiKy),
            HeaderText = "Trạng thái sổ",
            FillWeight = 90
        });
    }

    private void frmKyGhiChiSo_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Bạn không có quyền quản lý Kỳ ghi chỉ số.");
            Enabled = false;
            return;
        }

        TaiDanhSach();
    }

    private void TaiDanhSach()
    {
        try
        {
            _isBinding = true;
            List<KyGhiChiSoDTO> ds = _kyBll.LayDanhSach();
            dgvKyGhi.DataSource = ds;
            lblTongSo.Text = $"Tổng số: {ds.Count} kỳ ghi chỉ số";
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvKyGhi.ClearSelection();
                dgvKyGhi.Rows[0].Selected = true;
                HienThiChiTiet(ds[0]);
            }
            else
            {
                ChuyenCheDoDeXuatKyMoi(DateTime.Today.Month, DateTime.Today.Year);
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách kỳ ghi số: {ex.Message}");
        }
    }

    private void HienThiChiTiet(KyGhiChiSoDTO ky)
    {
        _isBinding = true;
        _selectedMaKy = ky.MaKy;
        lblFormTitle.Text = $"CHI TIẾT KỲ: {ky.MaKy}";

        nudThang.Value = ky.Thang;
        nudNam.Value = ky.Nam;
        nudThang.Enabled = false;
        nudNam.Enabled = false;
        txtMaKy.Text = ky.MaKy;

        dtpNgayBatDau.Value = ky.NgayBatDau;
        dtpNgayKetThuc.Value = ky.NgayKetThuc;
        dtpHanThanhToan.Value = ky.HanThanhToan;

        bool dangMo = ky.TrangThaiKy == AppConstants.TrangThaiKy.DangMo;
        dtpNgayBatDau.Enabled = dangMo;
        dtpNgayKetThuc.Enabled = dangMo;
        dtpHanThanhToan.Enabled = dangMo;

        lblTrangThaiBadge.Text = $"Trạng thái: {ky.TenTrangThaiKy}";
        lblTrangThaiBadge.ForeColor = dangMo ? UiHelper.SuccessColor : UiHelper.NeutralColor;

        btnMoKyMoi.Enabled = false;
        btnCapNhat.Enabled = dangMo;
        btnChotKy.Enabled = dangMo;
        _isBinding = false;
    }

    private void ChuyenCheDoDeXuatKyMoi(int thang, int nam)
    {
        _isBinding = true;
        _selectedMaKy = null;
        lblFormTitle.Text = "MỞ KỲ GHI CHỈ SỐ MỚI";

        nudThang.Enabled = true;
        nudNam.Enabled = true;
        nudThang.Value = Math.Clamp(thang, 1, 12);
        nudNam.Value = Math.Clamp(nam, 2020, 2100);

        CapNhatMocNgayTheoThangNam((int)nudThang.Value, (int)nudNam.Value);

        dtpNgayBatDau.Enabled = true;
        dtpNgayKetThuc.Enabled = true;
        dtpHanThanhToan.Enabled = true;

        lblTrangThaiBadge.Text = "Trạng thái: Sẵn sàng mở mới (DangMo)";
        lblTrangThaiBadge.ForeColor = UiHelper.PrimaryColor;

        btnMoKyMoi.Enabled = true;
        btnCapNhat.Enabled = false;
        btnChotKy.Enabled = false;
        _isBinding = false;
    }

    private void CapNhatMocNgayTheoThangNam(int thang, int nam)
    {
        txtMaKy.Text = $"{nam:D4}-{thang:D2}";
        var dauThang = new DateTime(nam, thang, 1);
        var cuoiThang = dauThang.AddMonths(1).AddDays(-1);
        var hanTT = dauThang.AddMonths(1).AddDays(14); // Mặc định ngày 15 tháng kế tiếp

        dtpNgayBatDau.Value = dauThang;
        dtpNgayKetThuc.Value = cuoiThang;
        dtpHanThanhToan.Value = hanTT;
    }

    private void ThangNam_ValueChanged(object? sender, EventArgs e)
    {
        if (!_isBinding && _selectedMaKy == null)
        {
            CapNhatMocNgayTheoThangNam((int)nudThang.Value, (int)nudNam.Value);
        }
    }

    private void dgvKyGhi_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvKyGhi.CurrentRow?.DataBoundItem is not KyGhiChiSoDTO ky)
            return;
        HienThiChiTiet(ky);
    }

    private void dgvKyGhi_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvKyGhi.Rows[e.RowIndex].DataBoundItem is not KyGhiChiSoDTO ky || e.CellStyle == null)
            return;

        if (ky.TrangThaiKy == AppConstants.TrangThaiKy.DangMo)
        {
            e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
            e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }
    }

    private void btnDeXuatMoi_Click(object? sender, EventArgs e)
    {
        dgvKyGhi.ClearSelection();
        int nextMonth = DateTime.Today.Month;
        int nextYear = DateTime.Today.Year;

        if (dgvKyGhi.DataSource is List<KyGhiChiSoDTO> ds && ds.Count > 0)
        {
            var latest = ds[0];
            var nextDate = new DateTime(latest.Nam, latest.Thang, 1).AddMonths(1);
            nextMonth = nextDate.Month;
            nextYear = nextDate.Year;
        }

        ChuyenCheDoDeXuatKyMoi(nextMonth, nextYear);
    }

    private void btnMoKyMoi_Click(object? sender, EventArgs e)
    {
        try
        {
            string maKy = _kyBll.MoKyMoi(
                (int)nudThang.Value,
                (int)nudNam.Value,
                dtpNgayBatDau.Value,
                dtpNgayKetThuc.Value,
                dtpHanThanhToan.Value);

            UiHelper.ShowInfo($"Đã mở kỳ ghi chỉ số mới '{maKy}' thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_selectedMaKy)) return;

        try
        {
            _kyBll.CapNhatKyDangMo(
                _selectedMaKy,
                dtpNgayBatDau.Value,
                dtpNgayKetThuc.Value,
                dtpHanThanhToan.Value);

            UiHelper.ShowInfo($"Đã cập nhật thông tin kỳ '{_selectedMaKy}' thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnChotKy_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_selectedMaKy)) return;

        try
        {
            // UC-08: Kiểm tra và cảnh báo nếu còn ChiSoNuoc ở trạng thái ChoDuyet hoặc đã duyệt nhưng chưa có hóa đơn hiệu lực
            var (soChoDuyet, soChuaLapHD) = _kyBll.KiemTraCanhBaoTruocKhiChotKy(_selectedMaKy);
            if (soChoDuyet > 0 || soChuaLapHD > 0)
            {
                DialogResult ans = MessageBox.Show(
                    $"⚠ CẢNH BÁO TỒN ĐỌNG TRƯỚC KHI CHỐT KỲ '{_selectedMaKy}' (UC-08):\r\n\r\n" +
                    $"• Số bản ghi chỉ số đang Chờ duyệt (ChoDuyet): {soChoDuyet}\r\n" +
                    $"• Số bản ghi Đã duyệt nhưng chưa có Hóa đơn hiệu lực: {soChuaLapHD}\r\n\r\n" +
                    "Sau khi chốt kỳ (DaChot), nhân viên ghi số sẽ không thể nhập/sửa chỉ số kỳ này nữa.\r\n" +
                    "Bạn có chắc chắn vẫn muốn tiếp tục CHỐT SỔ kỳ này không?",
                    "Cảnh báo trước khi chốt kỳ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (ans != DialogResult.Yes)
                    return;
            }
            else
            {
                if (!UiHelper.Confirm(
                        $"Bạn có chắc chắn muốn CHỐT SỔ kỳ '{_selectedMaKy}' (DaChot)?\r\n" +
                        "(Toàn bộ chỉ số trong kỳ đã được duyệt và phát hành hóa đơn đầy đủ)"))
                {
                    return;
                }
            }

            _kyBll.ChotKyGhiChiSo(_selectedMaKy, daXacNhanCanhBao: true);
            UiHelper.ShowInfo($"Đã chốt sổ kỳ '{_selectedMaKy}' thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnTaiLai_Click(object? sender, EventArgs e) => TaiDanhSach();
}
