using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Tra cứu Nhật ký Hệ thống (Audit Log) phục vụ kiểm toán mọi thao tác nhạy cảm
/// </summary>
public partial class frmNhatKyHeThong : Form
{
    private readonly NhatKyBLL _nhatKyBll = new();

    public frmNhatKyHeThong()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvNhatKy, readOnly: true);
        UiHelper.StyleButton(btnTimKiem, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnLamMoi, UiHelper.NeutralColor);

        cboGioiHan.SelectedIndex = 1; // Mặc định 500 dòng
        dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        dtpDenNgay.Value = DateTime.Today;

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvNhatKy.AutoGenerateColumns = false;
        dgvNhatKy.Columns.Clear();

        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.MaLog),
            HeaderText = "Mã Log",
            FillWeight = 55
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.ThoiGian),
            HeaderText = "Thời gian",
            FillWeight = 105,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" }
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.TenDangNhap),
            HeaderText = "Tài khoản",
            FillWeight = 80
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.HoTenNguoiDung),
            HeaderText = "Người thực hiện",
            FillWeight = 120
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.HanhDong),
            HeaderText = "Hành động",
            FillWeight = 95
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.BangTacDong),
            HeaderText = "Bảng tác động",
            FillWeight = 95
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.MaBanGhi),
            HeaderText = "Mã bản ghi",
            FillWeight = 80
        });
        dgvNhatKy.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(NhatKyHeThongDTO.NoiDungChiTiet),
            HeaderText = "Nội dung chi tiết",
            FillWeight = 220
        });
    }

    private void frmNhatKyHeThong_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Quản trị viên (Admin) mới có quyền xem Nhật ký hệ thống.");
            Enabled = false;
            return;
        }

        NapDanhMucBoLoc();
        TraCuuNhatKy();
    }

    private void NapDanhMucBoLoc()
    {
        try
        {
            var dsHanhDong = new List<string> { "-- Tất cả --" };
            dsHanhDong.AddRange(_nhatKyBll.LayDanhSachHanhDong());
            cboHanhDong.DataSource = dsHanhDong;

            var dsBang = new List<string> { "-- Tất cả --" };
            dsBang.AddRange(_nhatKyBll.LayDanhSachBangTacDong());
            cboBangTacDong.DataSource = dsBang;
        }
        catch
        {
            cboHanhDong.DataSource = new List<string> { "-- Tất cả --" };
            cboBangTacDong.DataSource = new List<string> { "-- Tất cả --" };
        }
    }

    private void TraCuuNhatKy()
    {
        try
        {
            DateTime? tuNgay = chkLocNgay.Checked ? dtpTuNgay.Value.Date : null;
            DateTime? denNgay = chkLocNgay.Checked ? dtpDenNgay.Value.Date : null;

            string? hanhDong = cboHanhDong.SelectedIndex > 0 ? cboHanhDong.SelectedItem?.ToString() : null;
            string? bang = cboBangTacDong.SelectedIndex > 0 ? cboBangTacDong.SelectedItem?.ToString() : null;
            int limit = int.TryParse(cboGioiHan.SelectedItem?.ToString(), out int n) ? n : 500;

            List<NhatKyHeThongDTO> ds = _nhatKyBll.TimKiemNhatKy(tuNgay, denNgay, hanhDong, bang, txtTuKhoa.Text, limit);
            dgvNhatKy.DataSource = ds;
            lblTongLog.Text = $"Hiển thị: {ds.Count} bản ghi nhật ký mới nhất";

            if (ds.Count == 0)
            {
                txtChiTietLog.Text = "Không có bản ghi nhật ký nào khớp với bộ lọc hiện tại.";
            }
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void chkLocNgay_CheckedChanged(object? sender, EventArgs e)
    {
        dtpTuNgay.Enabled = chkLocNgay.Checked;
        dtpDenNgay.Enabled = chkLocNgay.Checked;
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            TraCuuNhatKy();
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e) => TraCuuNhatKy();

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        chkLocNgay.Checked = false;
        txtTuKhoa.Clear();
        if (cboHanhDong.Items.Count > 0) cboHanhDong.SelectedIndex = 0;
        if (cboBangTacDong.Items.Count > 0) cboBangTacDong.SelectedIndex = 0;
        cboGioiHan.SelectedIndex = 1;
        NapDanhMucBoLoc();
        TraCuuNhatKy();
    }

    private void dgvNhatKy_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvNhatKy.CurrentRow?.DataBoundItem is not NhatKyHeThongDTO log)
            return;

        txtChiTietLog.Text =
            $"[#{log.MaLog} | {log.ThoiGian:dd/MM/yyyy HH:mm:ss}] Người thực hiện: {log.HoTenNguoiDung} ({log.TenDangNhap} - {log.VaiTro}) " +
            $"| Hành động: {log.HanhDong} trên bảng {log.BangTacDong} (Mã bản ghi: {log.MaBanGhi ?? "N/A"})\r\n" +
            $"Nội dung: {log.NoiDungChiTiet}";
    }
}
