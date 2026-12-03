using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Người dùng &amp; Phân quyền 4 vai trò (Dành riêng cho Admin)
/// </summary>
public partial class frmNguoiDung : Form
{
    private readonly NguoiDungBLL _nguoiDungBll = new();
    private int _selectedMaND = 0;
    private bool _isBinding = false;

    private sealed record ComboItem(string Value, string Text)
    {
        public override string ToString() => Text;
    }

    public frmNguoiDung()
    {
        InitializeComponent();

        UiHelper.StyleDataGridView(dgvNguoiDung, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnTaiLai, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnNhapMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnThem, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnCapNhat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnKhoaMo, UiHelper.WarningColor);
        UiHelper.StyleButton(btnResetMK, Color.FromArgb(71, 85, 105));

        CauHinhCotDataGridView();
        KhoiTaoComboBox();
    }

    private void CauHinhCotDataGridView()
    {
        dgvNguoiDung.AutoGenerateColumns = false;
        dgvNguoiDung.Columns.Clear();

        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.MaND),
            HeaderText = "Mã",
            FillWeight = 45
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.TenDangNhap),
            HeaderText = "Tên đăng nhập",
            FillWeight = 95
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.HoTen),
            HeaderText = "Họ và tên",
            FillWeight = 140
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.TenVaiTro),
            HeaderText = "Vai trò",
            FillWeight = 125
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.SoDienThoai),
            HeaderText = "Điện thoại",
            FillWeight = 90
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.Email),
            HeaderText = "Email",
            FillWeight = 125
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.TenTrangThai),
            HeaderText = "Trạng thái",
            FillWeight = 90
        });
        dgvNguoiDung.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NguoiDungDTO.NgayTao),
            HeaderText = "Ngày tạo",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
    }

    private void KhoiTaoComboBox()
    {
        _isBinding = true;

        var roles = new List<ComboItem>
        {
            new(AppConstants.VaiTro.Admin, "Quản trị viên (Admin)"),
            new(AppConstants.VaiTro.GhiChiSo, "Nhân viên ghi chỉ số"),
            new(AppConstants.VaiTro.KeToan, "Kế toán công nợ & hóa đơn"),
            new(AppConstants.VaiTro.ThuNgan, "Thu ngân quầy thu")
        };
        cboVaiTro.DataSource = roles;
        cboVaiTro.ValueMember = nameof(ComboItem.Value);
        cboVaiTro.DisplayMember = nameof(ComboItem.Text);

        var filterRoles = new List<ComboItem> { new("", "-- Tất cả vai trò --") };
        filterRoles.AddRange(roles);
        cboLocVaiTro.DataSource = filterRoles;
        cboLocVaiTro.ValueMember = nameof(ComboItem.Value);
        cboLocVaiTro.DisplayMember = nameof(ComboItem.Text);

        var filterStatus = new List<ComboItem>
        {
            new("", "-- Tất cả --"),
            new("1", "Đang hoạt động"),
            new("0", "Đã khóa")
        };
        cboLocTrangThai.DataSource = filterStatus;
        cboLocTrangThai.ValueMember = nameof(ComboItem.Value);
        cboLocTrangThai.DisplayMember = nameof(ComboItem.Text);

        _isBinding = false;
    }

    private void frmNguoiDung_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Quản trị viên (Admin) mới có quyền truy cập chức năng này.");
            Enabled = false;
            return;
        }

        TaiDanhSach();
    }

    private void TaiDanhSach()
    {
        try
        {
            string? vaiTro = cboLocVaiTro.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(vaiTro)) vaiTro = null;

            string? statusVal = cboLocTrangThai.SelectedValue?.ToString();
            bool? trangThai = statusVal switch
            {
                "1" => true,
                "0" => false,
                _ => null
            };

            _isBinding = true;
            List<NguoiDungDTO> ds = _nguoiDungBll.LayDanhSach(txtTimKiem.Text, vaiTro, trangThai);
            dgvNguoiDung.DataSource = ds;
            lblTongSo.Text = $"Tổng số: {ds.Count} tài khoản";
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvNguoiDung.ClearSelection();
                dgvNguoiDung.Rows[0].Selected = true;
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
            UiHelper.ShowError($"Không thể tải danh sách người dùng: {ex.Message}");
        }
    }

    private void HienThiChiTiet(NguoiDungDTO nd)
    {
        _selectedMaND = nd.MaND;
        lblFormTitle.Text = $"CẬP NHẬT TÀI KHOẢN #{nd.MaND}";
        txtTenDangNhap.Text = nd.TenDangNhap;
        txtTenDangNhap.ReadOnly = true;
        txtTenDangNhap.BackColor = Color.FromArgb(241, 245, 249);

        txtMatKhauKhoiTao.Text = string.Empty;
        txtMatKhauKhoiTao.Enabled = false;
        txtMatKhauKhoiTao.PlaceholderText = "(Dùng nút Đặt lại mật khẩu bên dưới)";

        txtHoTen.Text = nd.HoTen;
        txtSoDienThoai.Text = nd.SoDienThoai ?? string.Empty;
        txtEmail.Text = nd.Email ?? string.Empty;
        cboVaiTro.SelectedValue = nd.VaiTro;
        bool laTaiKhoanDangNhap = nd.MaND == UserSession.MaND;
        chkTrangThai.Checked = nd.TrangThai;
        chkTrangThai.Enabled = !laTaiKhoanDangNhap;

        btnThem.Enabled = false;
        btnCapNhat.Enabled = true;
        btnKhoaMo.Enabled = !laTaiKhoanDangNhap;
        btnResetMK.Enabled = true;
        btnKhoaMo.Text = laTaiKhoanDangNhap
            ? "Đang đăng nhập"
            : (nd.TrangThai ? "Khóa tài khoản" : "Mở khóa tài khoản");
    }

    private void ChuyenCheDoNhapMoi()
    {
        _selectedMaND = 0;
        lblFormTitle.Text = "THÊM TÀI KHOẢN MỚI";
        txtTenDangNhap.Clear();
        txtTenDangNhap.ReadOnly = false;
        txtTenDangNhap.BackColor = Color.White;

        txtMatKhauKhoiTao.Enabled = true;
        txtMatKhauKhoiTao.Text = "123456";
        txtMatKhauKhoiTao.PlaceholderText = "Nhập mật khẩu khởi tạo (>= 6 ký tự)";

        txtHoTen.Clear();
        txtSoDienThoai.Clear();
        txtEmail.Clear();
        cboVaiTro.SelectedValue = AppConstants.VaiTro.GhiChiSo;
        chkTrangThai.Checked = true;
        chkTrangThai.Enabled = true;

        btnThem.Enabled = true;
        btnCapNhat.Enabled = false;
        btnKhoaMo.Enabled = false;
        btnResetMK.Enabled = false;
        txtTenDangNhap.Focus();
    }

    private void dgvNguoiDung_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvNguoiDung.CurrentRow?.DataBoundItem is not NguoiDungDTO nd)
            return;

        HienThiChiTiet(nd);
    }

    private void dgvNguoiDung_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvNguoiDung.Rows[e.RowIndex].DataBoundItem is not NguoiDungDTO nd)
            return;

        if (!nd.TrangThai && e.CellStyle != null)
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
        cboLocVaiTro.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;
        _isBinding = false;
        TaiDanhSach();
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        dgvNguoiDung.ClearSelection();
        ChuyenCheDoNhapMoi();
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        try
        {
            var nd = new NguoiDungDTO
            {
                TenDangNhap = txtTenDangNhap.Text,
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                Email = txtEmail.Text,
                VaiTro = cboVaiTro.SelectedValue?.ToString() ?? AppConstants.VaiTro.GhiChiSo,
                TrangThai = chkTrangThai.Checked
            };

            _nguoiDungBll.ThemNguoiDung(nd, txtMatKhauKhoiTao.Text);
            UiHelper.ShowInfo($"Đã thêm tài khoản '{nd.TenDangNhap}' thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (_selectedMaND <= 0) return;

        try
        {
            var nd = new NguoiDungDTO
            {
                MaND = _selectedMaND,
                TenDangNhap = txtTenDangNhap.Text,
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                Email = txtEmail.Text,
                VaiTro = cboVaiTro.SelectedValue?.ToString() ?? AppConstants.VaiTro.GhiChiSo,
                TrangThai = chkTrangThai.Checked
            };

            _nguoiDungBll.CapNhatNguoiDung(nd);
            UiHelper.ShowInfo("Đã lưu cập nhật thông tin tài khoản thành công!");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnKhoaMo_Click(object? sender, EventArgs e)
    {
        if (dgvNguoiDung.CurrentRow?.DataBoundItem is not NguoiDungDTO nd)
            return;

        bool trangThaiMoi = !nd.TrangThai;
        string actionName = trangThaiMoi ? "MỞ KHÓA" : "KHÓA";

        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn {actionName} tài khoản '{nd.TenDangNhap}' ({nd.HoTen})?"))
            return;

        try
        {
            _nguoiDungBll.DoiTrangThaiKhoa(nd.MaND, trangThaiMoi);
            UiHelper.ShowInfo($"Đã {actionName.ToLower()} tài khoản '{nd.TenDangNhap}'.");
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnResetMK_Click(object? sender, EventArgs e)
    {
        if (dgvNguoiDung.CurrentRow?.DataBoundItem is not NguoiDungDTO nd)
            return;

        if (!UiHelper.Confirm($"Đặt lại mật khẩu của tài khoản '{nd.TenDangNhap}' về mặc định '123456'?"))
            return;

        try
        {
            _nguoiDungBll.DatLaiMatKhau(nd.MaND, "123456");
            UiHelper.ShowInfo($"Đã đặt lại mật khẩu cho '{nd.TenDangNhap}' về '123456' (SHA-256).");
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }
}
