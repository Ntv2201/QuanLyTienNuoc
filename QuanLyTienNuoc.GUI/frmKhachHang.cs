using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Khách hàng dùng nước (Vai trò KeToan / Admin)
/// </summary>
public partial class frmKhachHang : Form
{
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly TuyenDocBLL _tuyenDocBll = new();
    private string? _selectedMaKH;
    private bool _isBinding;

    private sealed record SelectItem(string Value, string Text);

    public frmKhachHang()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvKhachHang, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnNhapMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnThem, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnCapNhat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnKhoaMo, UiHelper.WarningColor);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvKhachHang.AutoGenerateColumns = false;
        dgvKhachHang.Columns.Clear();

        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.MaKH),
            HeaderText = "Mã KH",
            FillWeight = 65
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.HoTen),
            HeaderText = "Họ tên / Đơn vị",
            FillWeight = 135
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.DiaChi),
            HeaderText = "Địa chỉ",
            FillWeight = 145
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.SoDienThoai),
            HeaderText = "Điện thoại",
            FillWeight = 85
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.TenNhomDoiTuong),
            HeaderText = "Đối tượng",
            FillWeight = 105
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.SoHoDungChung),
            HeaderText = "Số hộ",
            FillWeight = 48
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.MaTuyen),
            HeaderText = "Tuyến",
            FillWeight = 52
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.SoSeriDongHoDangDung),
            HeaderText = "Đồng hồ Đang dùng",
            FillWeight = 85
        });
        dgvKhachHang.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KhachHangDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 80
        });
    }

    private void frmKhachHang_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsKeToan && !UserSession.IsAdmin)
        {
            UiHelper.ShowError("Bạn không có quyền truy cập chức năng Quản lý Khách hàng.");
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
            var nhomList = new List<SelectItem>
            {
                new(AppConstants.NhomDoiTuong.SinhHoat, "Sinh hoạt hộ dân"),
                new(AppConstants.NhomDoiTuong.HanhChinh, "Hành chính sự nghiệp"),
                new(AppConstants.NhomDoiTuong.SanXuat, "Sản xuất vật chất"),
                new(AppConstants.NhomDoiTuong.KinhDoanh, "Kinh doanh dịch vụ")
            };
            cboNhomDoiTuong.DataSource = nhomList;
            cboNhomDoiTuong.ValueMember = nameof(SelectItem.Value);
            cboNhomDoiTuong.DisplayMember = nameof(SelectItem.Text);

            var locNhom = new List<SelectItem> { new("", "-- Tất cả nhóm --") };
            locNhom.AddRange(nhomList);
            cboLocNhom.DataSource = locNhom;
            cboLocNhom.ValueMember = nameof(SelectItem.Value);
            cboLocNhom.DisplayMember = nameof(SelectItem.Text);

            List<TuyenDocDTO> dsTuyen = _tuyenDocBll.LayDanhSach();
            var tuyenEdit = dsTuyen
                .Select(t => new SelectItem(t.MaTuyen, $"{t.MaTuyen} - {t.TenTuyen}"))
                .ToList();
            cboMaTuyen.DataSource = tuyenEdit;
            cboMaTuyen.ValueMember = nameof(SelectItem.Value);
            cboMaTuyen.DisplayMember = nameof(SelectItem.Text);

            var locTuyen = new List<SelectItem> { new("", "-- Tất cả tuyến --") };
            locTuyen.AddRange(tuyenEdit);
            cboLocTuyen.DataSource = locTuyen;
            cboLocTuyen.ValueMember = nameof(SelectItem.Value);
            cboLocTuyen.DisplayMember = nameof(SelectItem.Text);

            cboLocTrangThai.DataSource = new List<SelectItem>
            {
                new("", "-- Tất cả --"),
                new("1", "Đang cấp nước"),
                new("0", "Đã khóa")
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
            string? maTuyen = cboLocTuyen.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maTuyen)) maTuyen = null;

            string? nhom = cboLocNhom.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(nhom)) nhom = null;

            string? st = cboLocTrangThai.SelectedValue?.ToString();
            bool? trangThai = st switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };

            _isBinding = true;
            List<KhachHangDTO> ds = _khachHangBll.LayDanhSach(txtTimKiem.Text, maTuyen, nhom, trangThai);
            dgvKhachHang.DataSource = ds;
            lblTongSo.Text = $"Tổng số: {ds.Count} khách hàng";
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvKhachHang.ClearSelection();
                dgvKhachHang.Rows[0].Selected = true;
                HienThiChiTiet(ds[0]);
            }
            else
            {
                ChuyenCheDoNhapMoi();
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách khách hàng: {ex.Message}");
        }
    }

    private void HienThiChiTiet(KhachHangDTO kh)
    {
        _selectedMaKH = kh.MaKH;
        lblFormTitle.Text = $"CẬP NHẬT KHÁCH HÀNG: {kh.MaKH}";

        txtMaKH.Text = kh.MaKH;
        txtMaKH.ReadOnly = true;
        txtMaKH.BackColor = Color.FromArgb(241, 245, 249);

        txtHoTen.Text = kh.HoTen;
        txtDiaChi.Text = kh.DiaChi;
        txtSoDienThoai.Text = kh.SoDienThoai ?? string.Empty;
        txtCCCD.Text = kh.CCCD_MST ?? string.Empty;
        cboNhomDoiTuong.SelectedValue = kh.NhomDoiTuong;
        CapNhatTrangThaiO_SoHoDungChung();
        nudSoHoDungChung.Value = Math.Clamp(kh.SoHoDungChung, 1, 100);

        cboMaTuyen.SelectedValue = kh.MaTuyen;
        dtpNgayDangKy.Value = kh.NgayDangKy;
        chkTrangThai.Checked = kh.TrangThai;

        btnThem.Enabled = false;
        btnCapNhat.Enabled = true;
        btnKhoaMo.Enabled = true;
        btnKhoaMo.Text = kh.TrangThai ? "Khóa khách hàng" : "Mở khóa KH";
    }

    private void ChuyenCheDoNhapMoi()
    {
        _selectedMaKH = null;
        lblFormTitle.Text = "THÊM KHÁCH HÀNG MỚI";

        txtMaKH.ReadOnly = false;
        txtMaKH.BackColor = Color.White;
        try
        {
            txtMaKH.Text = _khachHangBll.GoiYMaKhachHangMoi();
        }
        catch
        {
            txtMaKH.Clear();
        }

        txtHoTen.Clear();
        txtDiaChi.Clear();
        txtSoDienThoai.Clear();
        txtCCCD.Clear();
        cboNhomDoiTuong.SelectedValue = AppConstants.NhomDoiTuong.SinhHoat;
        nudSoHoDungChung.Value = 1;
        CapNhatTrangThaiO_SoHoDungChung();

        if (cboMaTuyen.Items.Count > 0) cboMaTuyen.SelectedIndex = 0;
        dtpNgayDangKy.Value = DateTime.Today;
        chkTrangThai.Checked = true;

        btnThem.Enabled = true;
        btnCapNhat.Enabled = false;
        btnKhoaMo.Enabled = false;
        txtHoTen.Focus();
    }

    /// <summary>
    /// Quy tắc nghiệp vụ: Chỉ bật ô Số hộ dùng chung (&gt; 1) khi chọn nhóm SinhHoat
    /// </summary>
    private void CapNhatTrangThaiO_SoHoDungChung()
    {
        string nhom = cboNhomDoiTuong.SelectedValue?.ToString() ?? AppConstants.NhomDoiTuong.SinhHoat;
        bool laSinhHoat = string.Equals(nhom, AppConstants.NhomDoiTuong.SinhHoat, StringComparison.OrdinalIgnoreCase);

        if (!laSinhHoat)
        {
            nudSoHoDungChung.Value = 1;
            nudSoHoDungChung.Enabled = false;
        }
        else
        {
            nudSoHoDungChung.Enabled = true;
        }
    }

    private void cboNhomDoiTuong_SelectedIndexChanged(object? sender, EventArgs e)
    {
        CapNhatTrangThaiO_SoHoDungChung();
    }

    private void dgvKhachHang_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvKhachHang.CurrentRow?.DataBoundItem is not KhachHangDTO kh)
            return;
        HienThiChiTiet(kh);
    }

    private void dgvKhachHang_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvKhachHang.Rows[e.RowIndex].DataBoundItem is not KhachHangDTO kh)
            return;

        if (!kh.TrangThai && e.CellStyle != null)
        {
            e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
        }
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
        if (cboLocTuyen.Items.Count > 0) cboLocTuyen.SelectedIndex = 0;
        if (cboLocNhom.Items.Count > 0) cboLocNhom.SelectedIndex = 0;
        if (cboLocTrangThai.Items.Count > 0) cboLocTrangThai.SelectedIndex = 0;
        _isBinding = false;
        NapDanhSachComboBox();
        TaiDanhSach();
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        dgvKhachHang.ClearSelection();
        ChuyenCheDoNhapMoi();
    }

    private KhachHangDTO DocDuLieuTuForm()
    {
        return new KhachHangDTO
        {
            MaKH = txtMaKH.Text,
            HoTen = txtHoTen.Text,
            DiaChi = txtDiaChi.Text,
            SoDienThoai = txtSoDienThoai.Text,
            CCCD_MST = txtCCCD.Text,
            NhomDoiTuong = cboNhomDoiTuong.SelectedValue?.ToString() ?? AppConstants.NhomDoiTuong.SinhHoat,
            SoHoDungChung = (int)nudSoHoDungChung.Value,
            MaTuyen = cboMaTuyen.SelectedValue?.ToString() ?? string.Empty,
            NgayDangKy = dtpNgayDangKy.Value.Date,
            TrangThai = chkTrangThai.Checked
        };
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        try
        {
            KhachHangDTO kh = DocDuLieuTuForm();
            _khachHangBll.ThemKhachHang(kh);
            UiHelper.ShowInfo($"Đã thêm khách hàng '{kh.MaKH} - {kh.HoTen}' thành công!\r\nTiếp theo, bạn có thể gắn đồng hồ nước cho khách hàng ở mục Quản lý Đồng hồ.");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_selectedMaKH)) return;

        try
        {
            KhachHangDTO kh = DocDuLieuTuForm();
            kh.MaKH = _selectedMaKH;

            // UC-06: Khi chuyển KhachHang.TrangThai = 0 (Ngừng cấp nước), kiểm tra công nợ ChuaThu
            if (!kh.TrangThai &&
                dgvKhachHang.CurrentRow?.DataBoundItem is KhachHangDTO hienTai &&
                hienTai.TrangThai &&
                !XacNhanNgungCapNuocKhiConNo(kh.MaKH, kh.HoTen))
            {
                return;
            }

            _khachHangBll.CapNhatKhachHang(kh);
            UiHelper.ShowInfo("Đã lưu cập nhật thông tin khách hàng thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnKhoaMo_Click(object? sender, EventArgs e)
    {
        if (dgvKhachHang.CurrentRow?.DataBoundItem is not KhachHangDTO kh)
            return;

        bool moi = !kh.TrangThai;

        // UC-06: Nếu chuyển sang Ngừng cấp nước (TrangThai = 0) mà còn hóa đơn ChuaThu thì cảnh báo xác nhận đặc biệt
        if (!moi)
        {
            if (!XacNhanNgungCapNuocKhiConNo(kh.MaKH, kh.HoTen))
                return;
        }
        else
        {
            if (!UiHelper.Confirm($"Bạn có chắc chắn muốn MỞ CẤP NƯỚC LẠI đối với khách hàng '{kh.MaKH} - {kh.HoTen}'?"))
                return;
        }

        try
        {
            _khachHangBll.DoiTrangThaiKhoa(kh.MaKH, moi);
            UiHelper.ShowInfo($"Đã cập nhật trạng thái khách hàng '{kh.MaKH}'.");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private bool XacNhanNgungCapNuocKhiConNo(string maKH, string hoTen)
    {
        var (soHDChuaThu, tongNo) = _khachHangBll.KiemTraCongNoChuaThu(maKH);
        if (soHDChuaThu > 0)
        {
            return MessageBox.Show(
                $"⚠ CẢNH BÁO CÔNG NỢ CHƯA THU (UC-06):\r\n\r\n" +
                $"Khách hàng '{maKH} - {hoTen}' hiện vẫn còn {soHDChuaThu} hóa đơn CHƯA THU với tổng số tiền nợ là {tongNo:N0} VNĐ!\r\n\r\n" +
                "Bạn có chắc chắn vẫn muốn chuyển khách hàng này sang trạng thái Ngừng cấp nước (Khóa) không?",
                "Cảnh báo khách hàng còn hóa đơn chưa thu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        return UiHelper.Confirm($"Bạn có chắc chắn muốn KHÓA NGỪNG CẤP NƯỚC đối với khách hàng '{maKH} - {hoTen}'?");
    }
}
