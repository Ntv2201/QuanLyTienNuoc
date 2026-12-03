using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Kiểm duyệt Chỉ số nước (cho KeToan - UC-10):
/// - Tô màu vàng các dòng có CanhBaoBatThuong = 1
/// - Đối chiếu lịch sử 3 kỳ trước
/// - Hiệu chỉnh ChiSoMoi / SanLuongTieuThu trước khi duyệt (ghi NhatKyHeThong 'SUA_CHISO')
/// - Duyệt lẻ, Duyệt hàng loạt và nút Bỏ duyệt trả về ChoDuyet (chặn nếu đã có hóa đơn hiệu lực)
/// </summary>
public partial class frmDuyetChiSo : Form
{
    private readonly ChiSoNuocBLL _chiSoBll = new();
    private readonly TinhTienNuocBLL _tinhTienBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private readonly TuyenDocBLL _tuyenBll = new();
    private bool _isBinding;
    private bool _isUpdatingDetail;

    private sealed record SelectItem(string Value, string Text);

    public frmDuyetChiSo()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvChiSo, readOnly: true);
        UiHelper.StyleDataGridView(dgvLichSu3Ky, readOnly: true);
        dgvLichSu3Ky.ColumnHeadersHeight = 28;
        dgvLichSu3Ky.RowTemplate.Height = 26;

        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnDuyetHangLoat, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnLuuHieuChinh, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnDuyetLe, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnBoDuyet, UiHelper.WarningColor);

        cboTinhTrangHC.DataSource = new List<SelectItem>
        {
            new(AppConstants.TinhTrangGhiChiSo.BinhThuong, "Bình thường"),
            new(AppConstants.TinhTrangGhiChiSo.TranVong, "Tràn vòng"),
            new(AppConstants.TinhTrangGhiChiSo.Hong, "Đồng hồ hỏng"),
            new(AppConstants.TinhTrangGhiChiSo.ThayMoi, "Thay mới giữa kỳ"),
            new(AppConstants.TinhTrangGhiChiSo.VangNha, "Vắng nhà")
        };
        cboTinhTrangHC.ValueMember = nameof(SelectItem.Value);
        cboTinhTrangHC.DisplayMember = nameof(SelectItem.Text);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvChiSo.AutoGenerateColumns = false;
        dgvChiSo.Columns.Clear();
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 62
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.TenKhachHang),
            HeaderText = "Họ tên khách hàng",
            FillWeight = 130
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.SoSeri),
            HeaderText = "Số Seri",
            FillWeight = 75
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.ChiSoCu),
            HeaderText = "CS Cũ",
            FillWeight = 60,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.ChiSoMoi),
            HeaderText = "CS Mới",
            FillWeight = 60,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.SanLuongTieuThu),
            HeaderText = "SL (m³)",
            FillWeight = 62,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.TenTinhTrangDongHo),
            HeaderText = "Tình trạng",
            FillWeight = 90
        });
        dgvChiSo.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.CanhBaoBatThuong),
            HeaderText = "Bất thường",
            FillWeight = 58
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.TenTrangThaiDuyet),
            HeaderText = "Trạng thái",
            FillWeight = 75
        });
        dgvChiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.GhiChu),
            HeaderText = "Ghi chú",
            FillWeight = 130
        });

        dgvLichSu3Ky.AutoGenerateColumns = false;
        dgvLichSu3Ky.Columns.Clear();
        dgvLichSu3Ky.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.MaKy),
            HeaderText = "Kỳ",
            FillWeight = 70
        });
        dgvLichSu3Ky.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.ChiSoCu),
            HeaderText = "CS Cũ",
            FillWeight = 65
        });
        dgvLichSu3Ky.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.ChiSoMoi),
            HeaderText = "CS Mới",
            FillWeight = 65
        });
        dgvLichSu3Ky.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.SanLuongTieuThu),
            HeaderText = "SL (m³)",
            FillWeight = 65
        });
        dgvLichSu3Ky.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiSoNuocDTO.TenTinhTrangDongHo),
            HeaderText = "TT",
            FillWeight = 85
        });
    }

    private void frmDuyetChiSo_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Kế toán hoặc Admin mới có quyền kiểm duyệt chỉ số nước.");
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
            var dsKy = _kyBll.LayDanhSach(chiLayKyDangMo: false)
                .Select(k => new SelectItem(k.MaKy, $"{k.MaKy} ({k.TenTrangThaiKy})"))
                .ToList();
            cboKy.DataSource = dsKy;
            cboKy.ValueMember = nameof(SelectItem.Value);
            cboKy.DisplayMember = nameof(SelectItem.Text);

            var dsTuyen = new List<SelectItem> { new("", "-- Tất cả tuyến --") };
            dsTuyen.AddRange(_tuyenBll.LayDanhSach().Select(t => new SelectItem(t.MaTuyen, $"{t.MaTuyen} - {t.TenTuyen}")));
            cboTuyen.DataSource = dsTuyen;
            cboTuyen.ValueMember = nameof(SelectItem.Value);
            cboTuyen.DisplayMember = nameof(SelectItem.Text);

            cboTrangThaiDuyet.DataSource = new List<SelectItem>
            {
                new(AppConstants.TrangThaiDuyet.ChoDuyet, "Chờ duyệt"),
                new("", "-- Tất cả --"),
                new(AppConstants.TrangThaiDuyet.DaDuyet, "Đã duyệt")
            };
            cboTrangThaiDuyet.ValueMember = nameof(SelectItem.Value);
            cboTrangThaiDuyet.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiDanhSach()
    {
        string? maKy = cboKy.SelectedValue?.ToString();
        if (string.IsNullOrWhiteSpace(maKy))
        {
            dgvChiSo.DataSource = null;
            return;
        }

        try
        {
            string? maTuyen = cboTuyen.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maTuyen)) maTuyen = null;

            string? tt = cboTrangThaiDuyet.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(tt)) tt = null;

            _isBinding = true;
            List<ChiSoNuocDTO> ds = _chiSoBll.LayDanhSachDuyet(
                maKy,
                maTuyen,
                tt,
                chkChiBatThuong.Checked,
                txtTuKhoa.Text);
            dgvChiSo.DataSource = ds;

            int soChoDuyet = ds.Count(x => x.TrangThaiDuyet == AppConstants.TrangThaiDuyet.ChoDuyet);
            int soBatThuong = ds.Count(x => x.CanhBaoBatThuong);
            lblTongSo.Text = $"Hiển thị: {ds.Count} bản ghi | Chờ duyệt: {soChoDuyet} | Cảnh báo bất thường (tô vàng): {soBatThuong}";
            btnDuyetHangLoat.Enabled = soChoDuyet > 0;
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvChiSo.ClearSelection();
                dgvChiSo.Rows[0].Selected = true;
                HienThiDoiChieu(ds[0]);
            }
            else
            {
                XoaTrangDoiChieu();
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách chỉ số: {ex.Message}");
        }
    }

    private void HienThiDoiChieu(ChiSoNuocDTO cs)
    {
        _isUpdatingDetail = true;
        try
        {
            lblThongTinKH.Text =
                $"{cs.MaKH} - {cs.TenKhachHang}\r\n" +
                $"ĐH: {cs.SoSeri} ({cs.SoChuSoBoDem} số) | CS Cũ: {cs.ChiSoCu:N0} | TT: {cs.TenTrangThaiDuyet}";

            nudChiSoMoi.Value = Math.Clamp(cs.ChiSoMoi, 0, 999999);
            nudSanLuong.Value = Math.Clamp(cs.SanLuongTieuThu, 0, 999999);
            cboTinhTrangHC.SelectedValue = cs.TinhTrangDongHo;
            txtGhiChu.Text = cs.GhiChu ?? string.Empty;

            bool choDuyet = cs.TrangThaiDuyet == AppConstants.TrangThaiDuyet.ChoDuyet;
            nudChiSoMoi.Enabled = choDuyet;
            nudSanLuong.Enabled = choDuyet;
            cboTinhTrangHC.Enabled = choDuyet;
            btnLuuHieuChinh.Enabled = choDuyet;
            btnDuyetLe.Enabled = choDuyet;
            btnBoDuyet.Enabled = !choDuyet;

            var (lichSu3Ky, bq3Ky, phieuThay) = _chiSoBll.LayThongTinDoiChieu(cs);
            dgvLichSu3Ky.DataSource = lichSu3Ky;

            string thayInfo = phieuThay != null
                ? $"\r\nPhiếu thay ĐH: chốt cũ {phieuThay.ChiSoChotCu}, đầu mới {phieuThay.ChiSoDauMoi}"
                : string.Empty;
            lblBinhQuan3Ky.Text = $"Bình quân 3 kỳ trước: {bq3Ky:N0} m³ / kỳ{thayInfo}";
        }
        catch
        {
            dgvLichSu3Ky.DataSource = null;
        }
        finally
        {
            _isUpdatingDetail = false;
        }
    }

    private void XoaTrangDoiChieu()
    {
        _isUpdatingDetail = true;
        lblThongTinKH.Text = "Không có bản ghi nào khớp bộ lọc.";
        lblBinhQuan3Ky.Text = "Bình quân 3 kỳ trước: 0 m³";
        dgvLichSu3Ky.DataSource = null;
        nudChiSoMoi.Value = 0;
        nudSanLuong.Value = 0;
        txtGhiChu.Clear();
        nudChiSoMoi.Enabled = false;
        nudSanLuong.Enabled = false;
        cboTinhTrangHC.Enabled = false;
        btnLuuHieuChinh.Enabled = false;
        btnDuyetLe.Enabled = false;
        btnBoDuyet.Enabled = false;
        _isUpdatingDetail = false;
    }

    private void ThongSoHieuChinh_Changed(object? sender, EventArgs e)
    {
        if (_isBinding || _isUpdatingDetail || dgvChiSo.CurrentRow?.DataBoundItem is not ChiSoNuocDTO cs)
            return;

        string tt = cboTinhTrangHC.SelectedValue?.ToString() ?? cs.TinhTrangDongHo;
        int csMoi = (int)nudChiSoMoi.Value;

        try
        {
            var kq = _tinhTienBll.TinhSanLuongTuCSDL(cs.MaDongHo, cs.MaKy, tt, cs.ChiSoCu, csMoi, cs.SoChuSoBoDem);
            _isUpdatingDetail = true;
            nudSanLuong.Value = Math.Clamp(kq.SanLuongTieuThu, 0, 999999);
            _isUpdatingDetail = false;
        }
        catch
        {
            _isUpdatingDetail = false;
        }
    }

    private void dgvChiSo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvChiSo.Rows[e.RowIndex].DataBoundItem is not ChiSoNuocDTO cs || e.CellStyle == null)
            return;

        if (cs.CanhBaoBatThuong)
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
            e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }

    private void dgvChiSo_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvChiSo.CurrentRow?.DataBoundItem is not ChiSoNuocDTO cs)
            return;
        HienThiDoiChieu(cs);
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

    private void btnLuuHieuChinh_Click(object? sender, EventArgs e)
    {
        if (dgvChiSo.CurrentRow?.DataBoundItem is not ChiSoNuocDTO cs)
            return;

        string ttMoi = cboTinhTrangHC.SelectedValue?.ToString() ?? cs.TinhTrangDongHo;
        int csMoi = (int)nudChiSoMoi.Value;
        int slMoi = (int)nudSanLuong.Value;

        try
        {
            _chiSoBll.HieuChinhChiSoTruocDuyet(cs.MaChiSo, csMoi, slMoi, ttMoi, txtGhiChu.Text);
            UiHelper.ShowInfo("Đã lưu hiệu chỉnh chỉ số/sản lượng và ghi Nhật ký hệ thống (SUA_CHISO)!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnDuyetLe_Click(object? sender, EventArgs e)
    {
        if (dgvChiSo.CurrentRow?.DataBoundItem is not ChiSoNuocDTO cs)
            return;

        string ttMoi = cboTinhTrangHC.SelectedValue?.ToString() ?? cs.TinhTrangDongHo;
        int csMoi = (int)nudChiSoMoi.Value;
        int slMoi = (int)nudSanLuong.Value;

        try
        {
            _chiSoBll.DuyetLeChiSo(cs.MaChiSo, txtGhiChu.Text, csMoi, slMoi, ttMoi);
            UiHelper.ShowInfo($"Đã duyệt chỉ số của khách hàng '{cs.MaKH} - {cs.TenKhachHang}' ({slMoi} m³).");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnBoDuyet_Click(object? sender, EventArgs e)
    {
        if (dgvChiSo.CurrentRow?.DataBoundItem is not ChiSoNuocDTO cs)
            return;

        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn BỎ DUYỆT chỉ số của khách hàng '{cs.MaKH} - {cs.TenKhachHang}' để trả về trạng thái Chờ duyệt?"))
            return;

        try
        {
            _chiSoBll.BoDuyetChiSo(cs.MaChiSo);
            UiHelper.ShowInfo($"Đã bỏ duyệt chỉ số của khách hàng '{cs.MaKH}'. Bạn có thể lọc sang 'Chờ duyệt' để hiệu chỉnh lại.");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnDuyetHangLoat_Click(object? sender, EventArgs e)
    {
        if (dgvChiSo.DataSource is not List<ChiSoNuocDTO> ds)
            return;

        var idsChoDuyet = ds
            .Where(x => x.TrangThaiDuyet == AppConstants.TrangThaiDuyet.ChoDuyet)
            .Select(x => x.MaChiSo)
            .ToList();

        if (idsChoDuyet.Count == 0)
        {
            UiHelper.ShowWarning("Không có bản ghi Chờ duyệt nào trong danh sách hiện tại.");
            return;
        }

        int soCanhBao = ds.Count(x => x.TrangThaiDuyet == AppConstants.TrangThaiDuyet.ChoDuyet && x.CanhBaoBatThuong);
        string canhBaoExtra = soCanhBao > 0
            ? $"\r\n(Bao gồm {soCanhBao} bản ghi đang có cờ Cảnh báo bất thường màu vàng)"
            : string.Empty;

        if (!UiHelper.Confirm($"Xác nhận DUYỆT HÀNG LOẠT {idsChoDuyet.Count} bản ghi chỉ số đang hiển thị?{canhBaoExtra}"))
            return;

        try
        {
            string maKy = cboKy.SelectedValue?.ToString() ?? string.Empty;
            int count = _chiSoBll.DuyetHangLoat(maKy, idsChoDuyet);
            UiHelper.ShowInfo($"Đã duyệt hàng loạt thành công {count} bản ghi chỉ số nước!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }
}
