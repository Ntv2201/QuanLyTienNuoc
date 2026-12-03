using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Tuyến đọc và gán Nhân viên GhiChiSo phụ trách (Vai trò Admin)
/// </summary>
public partial class frmTuyenDoc : Form
{
    private readonly TuyenDocBLL _tuyenDocBll = new();
    private string? _selectedMaTuyen;
    private bool _isBinding;

    private sealed record NhanVienItem(int MaND, string DisplayText);
    private sealed record StatusItem(string Value, string Text);

    public frmTuyenDoc()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvTuyenDoc, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnNhapMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnThem, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnCapNhat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnNgungKichHoat, UiHelper.WarningColor);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvTuyenDoc.AutoGenerateColumns = false;
        dgvTuyenDoc.Columns.Clear();

        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.MaTuyen),
            HeaderText = "Mã tuyến",
            FillWeight = 65
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.TenTuyen),
            HeaderText = "Tên tuyến đọc",
            FillWeight = 160
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.KhuVuc),
            HeaderText = "Khu vực địa bàn",
            FillWeight = 130
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.TenNVPhuTrach),
            HeaderText = "Nhân viên Ghi chỉ số",
            FillWeight = 130
        });
        dgvTuyenDoc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(TuyenDocDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 95
        });
    }

    private void frmTuyenDoc_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Quản trị viên (Admin) mới có quyền quản lý Tuyến đọc.");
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
            List<NguoiDungDTO> dsGhiSo = _tuyenDocBll.LayDanhSachNhanVienGhiChiSo(chiLayDangHoatDong: false);

            var nvEditList = new List<NhanVienItem> { new(0, "-- Chưa phân công --") };
            foreach (var nv in dsGhiSo.Where(x => x.TrangThai))
            {
                nvEditList.Add(new NhanVienItem(nv.MaND, $"{nv.HoTen} ({nv.TenDangNhap})"));
            }
            cboNVPhuTrach.DataSource = nvEditList;
            cboNVPhuTrach.ValueMember = nameof(NhanVienItem.MaND);
            cboNVPhuTrach.DisplayMember = nameof(NhanVienItem.DisplayText);

            var nvFilterList = new List<NhanVienItem> { new(0, "-- Tất cả NV ghi số --") };
            foreach (var nv in dsGhiSo)
            {
                nvFilterList.Add(new NhanVienItem(nv.MaND, $"{nv.HoTen} ({nv.TenDangNhap})"));
            }
            cboLocNV.DataSource = nvFilterList;
            cboLocNV.ValueMember = nameof(NhanVienItem.MaND);
            cboLocNV.DisplayMember = nameof(NhanVienItem.DisplayText);

            cboLocTrangThai.DataSource = new List<StatusItem>
            {
                new("", "-- Tất cả --"),
                new("1", "Đang hoạt động"),
                new("0", "Ngừng hoạt động")
            };
            cboLocTrangThai.ValueMember = nameof(StatusItem.Value);
            cboLocTrangThai.DisplayMember = nameof(StatusItem.Text);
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
            int? maNV = cboLocNV.SelectedValue is int id && id > 0 ? id : null;
            string? st = cboLocTrangThai.SelectedValue?.ToString();
            bool? trangThai = st switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };

            _isBinding = true;
            List<TuyenDocDTO> ds = _tuyenDocBll.LayDanhSach(txtTimKiem.Text, maNV, trangThai);
            dgvTuyenDoc.DataSource = ds;
            lblTongSo.Text = $"Tổng số: {ds.Count} tuyến đọc";
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvTuyenDoc.ClearSelection();
                dgvTuyenDoc.Rows[0].Selected = true;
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
            UiHelper.ShowError($"Không thể tải danh sách tuyến đọc: {ex.Message}");
        }
    }

    private void HienThiChiTiet(TuyenDocDTO td)
    {
        _selectedMaTuyen = td.MaTuyen;
        lblFormTitle.Text = $"CẬP NHẬT TUYẾN: {td.MaTuyen}";

        txtMaTuyen.Text = td.MaTuyen;
        txtMaTuyen.ReadOnly = true;
        txtMaTuyen.BackColor = Color.FromArgb(241, 245, 249);

        txtTenTuyen.Text = td.TenTuyen;
        txtKhuVuc.Text = td.KhuVuc ?? string.Empty;
        cboNVPhuTrach.SelectedValue = td.MaNVPhuTrach ?? 0;
        if (cboNVPhuTrach.SelectedIndex < 0) cboNVPhuTrach.SelectedIndex = 0;
        chkTrangThai.Checked = td.TrangThai;

        btnThem.Enabled = false;
        btnCapNhat.Enabled = true;
        btnNgungKichHoat.Enabled = true;
        btnNgungKichHoat.Text = td.TrangThai ? "Ngừng hoạt động" : "Kích hoạt lại";
    }

    private void ChuyenCheDoNhapMoi()
    {
        _selectedMaTuyen = null;
        lblFormTitle.Text = "THÊM TUYẾN ĐỌC MỚI";

        txtMaTuyen.Clear();
        txtMaTuyen.ReadOnly = false;
        txtMaTuyen.BackColor = Color.White;

        txtTenTuyen.Clear();
        txtKhuVuc.Clear();
        if (cboNVPhuTrach.Items.Count > 0) cboNVPhuTrach.SelectedIndex = 0;
        chkTrangThai.Checked = true;

        btnThem.Enabled = true;
        btnCapNhat.Enabled = false;
        btnNgungKichHoat.Enabled = false;
        txtMaTuyen.Focus();
    }

    private void dgvTuyenDoc_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvTuyenDoc.CurrentRow?.DataBoundItem is not TuyenDocDTO td)
            return;
        HienThiChiTiet(td);
    }

    private void dgvTuyenDoc_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvTuyenDoc.Rows[e.RowIndex].DataBoundItem is not TuyenDocDTO td)
            return;

        if (!td.TrangThai && e.CellStyle != null)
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
        if (cboLocNV.Items.Count > 0) cboLocNV.SelectedIndex = 0;
        if (cboLocTrangThai.Items.Count > 0) cboLocTrangThai.SelectedIndex = 0;
        _isBinding = false;
        NapDanhSachComboBox();
        TaiDanhSach();
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        dgvTuyenDoc.ClearSelection();
        ChuyenCheDoNhapMoi();
    }

    private TuyenDocDTO DocDuLieuTuForm()
    {
        int? maNV = cboNVPhuTrach.SelectedValue is int id && id > 0 ? id : null;
        return new TuyenDocDTO
        {
            MaTuyen = txtMaTuyen.Text,
            TenTuyen = txtTenTuyen.Text,
            KhuVuc = txtKhuVuc.Text,
            MaNVPhuTrach = maNV,
            TrangThai = chkTrangThai.Checked
        };
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        try
        {
            TuyenDocDTO td = DocDuLieuTuForm();
            _tuyenDocBll.ThemTuyenDoc(td);
            UiHelper.ShowInfo($"Đã thêm tuyến đọc '{td.MaTuyen} - {td.TenTuyen}' thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_selectedMaTuyen)) return;

        try
        {
            TuyenDocDTO td = DocDuLieuTuForm();
            td.MaTuyen = _selectedMaTuyen;
            _tuyenDocBll.CapNhatTuyenDoc(td);
            UiHelper.ShowInfo("Cập nhật thông tin tuyến đọc thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnNgungKichHoat_Click(object? sender, EventArgs e)
    {
        if (dgvTuyenDoc.CurrentRow?.DataBoundItem is not TuyenDocDTO td)
            return;

        bool moi = !td.TrangThai;
        string tenThaoTac = moi ? "KÍCH HOẠT LẠI" : "NGỪNG HOẠT ĐỘNG";
        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn {tenThaoTac} tuyến đọc '{td.MaTuyen} - {td.TenTuyen}'?"))
            return;

        try
        {
            _tuyenDocBll.DoiTrangThaiTuyenDoc(td.MaTuyen, moi);
            UiHelper.ShowInfo($"Đã cập nhật trạng thái tuyến '{td.MaTuyen}'.");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }
}
