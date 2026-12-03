using QuanLyTienNuoc.BLL;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Màn hình kiểm thử trực quan xác minh TinhTienNuocBLL khớp 100% với 4 ví dụ chuẩn
/// </summary>
public partial class frmKiemThuTinhTien : Form
{
    public frmKiemThuTinhTien()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvKetQua, readOnly: true);
        UiHelper.StyleButton(btnChayLai, UiHelper.SuccessColor);
        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvKetQua.AutoGenerateColumns = false;
        dgvKetQua.Columns.Clear();

        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.STT),
            HeaderText = "#",
            FillWeight = 35
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.TenKichBan),
            HeaderText = "Kịch bản kiểm thử chuẩn",
            FillWeight = 165
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.SanLuongKyVong),
            HeaderText = "SL Kỳ vọng (m³)",
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.SanLuongThucTe),
            HeaderText = "SL Thực tế (m³)",
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.TongTienKyVong),
            HeaderText = "Tiền kỳ vọng (đ)",
            FillWeight = 88,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.TongTienThucTe),
            HeaderText = "Tiền thực tế (đ)",
            FillWeight = 88,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" }
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.TrangThaiText),
            HeaderText = "Kết quả",
            FillWeight = 85
        });
        dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(KetQuaKiemThuCaseDTO.DienGiaiChiTiet),
            HeaderText = "Diễn giải bóc tách bậc thang",
            FillWeight = 220
        });
    }

    private void frmKiemThuTinhTien_Load(object? sender, EventArgs e) => ChayKiemThu();

    private void btnChayLai_Click(object? sender, EventArgs e) => ChayKiemThu();

    private void ChayKiemThu()
    {
        var ds = KiemThuTinhTienNuocBLL.ChayTatCaKichBanChuan();
        dgvKetQua.DataSource = ds;

        string report = KiemThuTinhTienNuocBLL.XuatBaoCaoVanBan(out bool allPassed);
        txtBaoCaoChiTiet.Text = report;

        int passCount = ds.Count(x => x.DatYeuCau);
        lblKetQuaBanner.ForeColor = allPassed ? UiHelper.SuccessColor : UiHelper.DangerColor;
        lblKetQuaBanner.Text = allPassed
            ? $"✅ KẾT QUẢ: {passCount}/{ds.Count} KỊCH BẢN CHUẨN ĐẠT TUYỆT ĐỐI (KHỚP 100%)"
            : $"❌ CẢNH BÁO: Chỉ đạt {passCount}/{ds.Count} kịch bản!";
    }

    private void dgvKetQua_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvKetQua.Rows[e.RowIndex].DataBoundItem is not KetQuaKiemThuCaseDTO item || e.CellStyle == null)
            return;

        if (item.DatYeuCau)
        {
            e.CellStyle.BackColor = Color.FromArgb(240, 253, 244);
            e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
        }
        else
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
            e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
        }
    }
}
