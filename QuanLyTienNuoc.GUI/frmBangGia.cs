using System.ComponentModel;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Quản lý Bảng giá nước &amp; Chi tiết bậc giá (cho Admin):
/// Xem/tạo mới BangGiaNuoc + ChiTietBacGia, cấu hình VAT/BVMT, Kích hoạt áp dụng bằng SqlTransaction + NhatKyHeThong
/// </summary>
public partial class frmBangGia : Form
{
    private readonly BangGiaNuocBLL _bangGiaBll = new();
    private bool _isBinding;
    private bool _isDraftNewMode;
    private int _selectedMaBangGia;

    public frmBangGia()
    {
        InitializeComponent();
        UiHelper.StyleDataGridView(dgvBangGia, readOnly: true);
        UiHelper.StyleDataGridView(dgvChiTietBac, readOnly: false);

        UiHelper.StyleButton(btnSoanMoi, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnTaoBangGia, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnXoaBangGia, UiHelper.DangerColor);
        UiHelper.StyleButton(btnKichHoat, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnLuuDonGia, UiHelper.WarningColor);

        CauHinhCotLuoi();
    }

    private void CauHinhCotLuoi()
    {
        dgvBangGia.AutoGenerateColumns = false;
        dgvBangGia.Columns.Clear();
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.MaBangGia),
            HeaderText = "Mã",
            FillWeight = 45
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TenBangGia),
            HeaderText = "Tên biểu giá",
            FillWeight = 190
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.NgayHieuLuc),
            HeaderText = "Hiệu lực",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TyLeVAT),
            HeaderText = "VAT (%)",
            FillWeight = 65
        });
        dgvBangGia.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.TyLePhiBVMT),
            HeaderText = "BVMT (%)",
            FillWeight = 70
        });
        dgvBangGia.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(BangGiaNuocDTO.DangApDung),
            HeaderText = "Đang áp dụng",
            FillWeight = 80
        });

        dgvChiTietBac.AutoGenerateColumns = false;
        dgvChiTietBac.Columns.Clear();
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.TenNhomDoiTuong),
            HeaderText = "Nhóm đối tượng",
            ReadOnly = true,
            FillWeight = 150
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.BacThu),
            HeaderText = "Bậc thứ",
            ReadOnly = true,
            FillWeight = 65
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(ChiTietBacGiaDTO.KhoangMucHienThi),
            HeaderText = "Định mức tiêu thụ (1 hộ chuẩn)",
            ReadOnly = true,
            FillWeight = 160
        });
        dgvChiTietBac.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colDonGia",
            DataPropertyName = nameof(ChiTietBacGiaDTO.DonGia),
            HeaderText = "Đơn giá (VNĐ/m³) [Cho phép nhập]",
            ReadOnly = false,
            FillWeight = 135,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 105, 161)
            }
        });
    }

    private void frmBangGia_Load(object? sender, EventArgs e)
    {
        if (!UserSession.IsAdmin)
        {
            UiHelper.ShowError("Chỉ Quản trị viên (Admin) mới có quyền quản lý Bảng giá nước.");
            Enabled = false;
            return;
        }

        dtpNgayHieuLuc.Value = DateTime.Today;
        TaiDanhSachBangGia();
    }

    private void TaiDanhSachBangGia()
    {
        try
        {
            _isBinding = true;
            _isDraftNewMode = false;
            List<BangGiaNuocDTO> ds = _bangGiaBll.LayDanhSachBangGia();
            dgvBangGia.DataSource = ds;
            _isBinding = false;

            if (ds.Count > 0)
            {
                dgvBangGia.ClearSelection();
                dgvBangGia.Rows[0].Selected = true;
                NapChiTietBangGia(ds[0]);
            }
            else
            {
                ChuyenCheDoSoanMoi();
            }
        }
        catch (Exception ex)
        {
            _isBinding = false;
            UiHelper.ShowError($"Không thể tải danh sách bảng giá: {ex.Message}");
        }
    }

    private void NapChiTietBangGia(BangGiaNuocDTO bg)
    {
        _isDraftNewMode = false;
        _selectedMaBangGia = bg.MaBangGia;
        bool daLapHoaDon = _bangGiaBll.KiemTraDaPhatSinhHoaDon(bg.MaBangGia);

        var dsBac = new BindingList<ChiTietBacGiaDTO>(_bangGiaBll.LayChiTietTheoBangGia(bg.MaBangGia));
        dgvChiTietBac.DataSource = dsBac;

        dgvChiTietBac.Columns["colDonGia"]!.ReadOnly = daLapHoaDon;
        btnLuuDonGia.Enabled = !daLapHoaDon;
        btnXoaBangGia.Enabled = !daLapHoaDon && !bg.DangApDung;
        btnKichHoat.Enabled = !bg.DangApDung;

        lblChiTietTitle.Text = $"CHI TIẾT BẬC GIÁ CỦA BIỂU GIÁ #{bg.MaBangGia}";
        lblGhiChuSuaGia.ForeColor = daLapHoaDon ? UiHelper.DangerColor : UiHelper.SuccessColor;
        lblGhiChuSuaGia.Text = daLapHoaDon
            ? "🔒 Đã tồn tại trong Hóa đơn — Vô hiệu hóa sửa/xóa. Hãy bấm '📝 Soạn bộ bậc mới' để tạo đợt giá mới!"
            : "✏️ Chưa phát sinh Hóa đơn — Cho phép sửa đơn giá hoặc xóa bảng giá nháp.";
    }

    private void ChuyenCheDoSoanMoi()
    {
        _isDraftNewMode = true;
        dgvBangGia.ClearSelection();

        List<ChiTietBacGiaDTO> draft = _selectedMaBangGia > 0
            ? _bangGiaBll.LayChiTietTheoBangGia(_selectedMaBangGia)
                .Select(x => new ChiTietBacGiaDTO
                {
                    NhomDoiTuong = x.NhomDoiTuong,
                    BacThu = x.BacThu,
                    TuMuc = x.TuMuc,
                    DenMuc = x.DenMuc,
                    DonGia = x.DonGia
                }).ToList()
            : _bangGiaBll.TaoDanhSachBacMacDinh();

        if (draft.Count == 0)
            draft = _bangGiaBll.TaoDanhSachBacMacDinh();

        dgvChiTietBac.DataSource = new BindingList<ChiTietBacGiaDTO>(draft);
        dgvChiTietBac.Columns["colDonGia"]!.ReadOnly = false;
        btnLuuDonGia.Enabled = false;
        btnXoaBangGia.Enabled = false;
        btnKichHoat.Enabled = false;

        lblChiTietTitle.Text = "SOẠN THẢO BỘ BẬC GIÁ CHO BIỂU GIÁ MỚI";
        lblGhiChuSuaGia.ForeColor = UiHelper.PrimaryColor;
        lblGhiChuSuaGia.Text = "✏️ Hãy sửa cột Đơn giá bên dưới, điền Tên biểu giá ở góc phải rồi bấm '+ Lưu tạo Bảng giá mới'.";
        txtTenBangGia.Focus();
    }

    private void dgvBangGia_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBinding || dgvBangGia.CurrentRow?.DataBoundItem is not BangGiaNuocDTO bg)
            return;
        NapChiTietBangGia(bg);
    }

    private void btnSoanMoi_Click(object? sender, EventArgs e)
    {
        ChuyenCheDoSoanMoi();
    }

    private void btnTaoBangGia_Click(object? sender, EventArgs e)
    {
        dgvChiTietBac.EndEdit();

        try
        {
            List<ChiTietBacGiaDTO> dsBac;
            if (_isDraftNewMode && dgvChiTietBac.DataSource is BindingList<ChiTietBacGiaDTO> draftList && draftList.Count > 0)
            {
                dsBac = draftList.Select(x => new ChiTietBacGiaDTO
                {
                    NhomDoiTuong = x.NhomDoiTuong,
                    BacThu = x.BacThu,
                    TuMuc = x.TuMuc,
                    DenMuc = x.DenMuc,
                    DonGia = x.DonGia
                }).ToList();
            }
            else if (_selectedMaBangGia > 0)
            {
                dsBac = _bangGiaBll.LayChiTietTheoBangGia(_selectedMaBangGia)
                    .Select(x => new ChiTietBacGiaDTO
                    {
                        NhomDoiTuong = x.NhomDoiTuong,
                        BacThu = x.BacThu,
                        TuMuc = x.TuMuc,
                        DenMuc = x.DenMuc,
                        DonGia = x.DonGia
                    }).ToList();
                if (dsBac.Count == 0) dsBac = _bangGiaBll.TaoDanhSachBacMacDinh();
            }
            else
            {
                dsBac = _bangGiaBll.TaoDanhSachBacMacDinh();
            }

            var bgMoi = new BangGiaNuocDTO
            {
                TenBangGia = txtTenBangGia.Text,
                NgayHieuLuc = dtpNgayHieuLuc.Value.Date,
                TyLeVAT = nudTyLeVAT.Value,
                TyLePhiBVMT = nudTyLeBVMT.Value,
                DangApDung = chkApDungNgay.Checked,
                GhiChu = txtGhiChu.Text
            };

            int maMoi = _bangGiaBll.ThemBangGiaMoi(bgMoi, dsBac);
            txtTenBangGia.Clear();
            txtGhiChu.Clear();
            UiHelper.ShowInfo($"Đã tạo mới Bảng giá #{maMoi} thành công!");
            TaiDanhSachBangGia();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnLuuDonGia_Click(object? sender, EventArgs e)
    {
        if (_selectedMaBangGia <= 0 || _isDraftNewMode) return;
        dgvChiTietBac.EndEdit();

        if (dgvChiTietBac.DataSource is not BindingList<ChiTietBacGiaDTO> list)
            return;

        try
        {
            _bangGiaBll.CapNhatDonGiaCacBac(_selectedMaBangGia, null, list.ToList());
            UiHelper.ShowInfo("Đã lưu cập nhật đơn giá các bậc thành công!");
            TaiDanhSachBangGia();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnXoaBangGia_Click(object? sender, EventArgs e)
    {
        if (dgvBangGia.CurrentRow?.DataBoundItem is not BangGiaNuocDTO bg)
            return;

        if (!UiHelper.Confirm($"Bạn có chắc chắn muốn xóa bảng giá nháp '{bg.TenBangGia}' (chưa phát sinh hóa đơn)?"))
            return;

        try
        {
            _bangGiaBll.XoaBangGia(bg.MaBangGia);
            UiHelper.ShowInfo($"Đã xóa bảng giá '{bg.TenBangGia}' thành công!");
            TaiDanhSachBangGia();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnKichHoat_Click(object? sender, EventArgs e)
    {
        if (dgvBangGia.CurrentRow?.DataBoundItem is not BangGiaNuocDTO bg)
            return;

        if (!UiHelper.Confirm(
                $"Xác nhận kích hoạt áp dụng biểu giá '{bg.TenBangGia}'?\r\n" +
                "(Hệ thống sẽ tự động tắt biểu giá cũ, bật biểu giá mới trong SqlTransaction và ghi Nhật ký hệ thống)"))
        {
            return;
        }

        try
        {
            _bangGiaBll.KichHoatApDung(bg.MaBangGia);
            UiHelper.ShowInfo($"Đã kích hoạt biểu giá '{bg.TenBangGia}' thành công!");
            TaiDanhSachBangGia();
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }
}
