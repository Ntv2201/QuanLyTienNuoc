using System.ComponentModel;
using System.Drawing.Printing;
using QuanLyTienNuoc.BLL;
using QuanLyTienNuoc.DTO;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Ghi chỉ số đồng hồ nước theo tuyến phân công:
/// - Hỗ trợ nhập nhanh bằng phím Enter nhảy dòng kế tiếp trên cột ChiSoMoi
/// - Tự động tính SanLuongTieuThu (BinhThuong, TranVong, Hong gọi SP, ThayMoi cộng LichSuThayDongHo)
/// - Hỗ trợ In bảng danh sách ghi sổ giấy bằng PrintDocument + PrintPreviewDialog
/// </summary>
public partial class frmGhiChiSo : Form
{
    private readonly ChiSoNuocBLL _chiSoBll = new();
    private readonly KyGhiChiSoBLL _kyBll = new();
    private readonly bool _moSanInSo;

    private BindingList<DongGhiChiSoDTO> _danhSachDong = new();
    private bool _isBinding;
    private int _printRowIndex;

    private sealed record SelectItem(string Value, string Text);

    public frmGhiChiSo(bool moSanInSo = false)
    {
        _moSanInSo = moSanInSo;
        InitializeComponent();

        UiHelper.StyleDataGridView(dgvGhiSo, readOnly: false);
        dgvGhiSo.SelectionMode = DataGridViewSelectionMode.CellSelect;
        dgvGhiSo.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;

        UiHelper.StyleButton(btnTaiDanhSach, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnInSoGhi, Color.FromArgb(51, 65, 85));
        UiHelper.StyleButton(btnLuuToanTuyen, UiHelper.SuccessColor);

        CauHinhCotDataGridView();
    }

    private void CauHinhCotDataGridView()
    {
        dgvGhiSo.AutoGenerateColumns = false;
        dgvGhiSo.Columns.Clear();

        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.STT),
            HeaderText = "STT",
            ReadOnly = true,
            FillWeight = 38
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.MaKH),
            HeaderText = "Mã KH",
            ReadOnly = true,
            FillWeight = 62
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.TenKhachHang),
            HeaderText = "Họ tên khách hàng",
            ReadOnly = true,
            FillWeight = 125
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.DiaChi),
            HeaderText = "Địa chỉ",
            ReadOnly = true,
            FillWeight = 135
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.SoSeri),
            HeaderText = "Số Seri ĐH",
            ReadOnly = true,
            FillWeight = 75
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.ChiSoCu),
            HeaderText = "Chỉ số cũ",
            ReadOnly = true,
            FillWeight = 65,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                BackColor = Color.FromArgb(241, 245, 249)
            }
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colChiSoMoi",
            DataPropertyName = nameof(DongGhiChiSoDTO.ChiSoMoi),
            HeaderText = "Chỉ số mới [Nhập]",
            ReadOnly = false,
            FillWeight = 82,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(3, 105, 161),
                BackColor = Color.FromArgb(240, 249, 255)
            }
        });

        var colTinhTrang = new DataGridViewComboBoxColumn
        {
            Name = "colTinhTrang",
            DataPropertyName = nameof(DongGhiChiSoDTO.TinhTrangDongHo),
            HeaderText = "Tình trạng ĐH",
            ReadOnly = false,
            FillWeight = 95,
            FlatStyle = FlatStyle.Flat,
            DisplayMember = nameof(SelectItem.Text),
            ValueMember = nameof(SelectItem.Value),
            DataSource = new List<SelectItem>
            {
                new(AppConstants.TinhTrangGhiChiSo.BinhThuong, "Bình thường"),
                new(AppConstants.TinhTrangGhiChiSo.TranVong, "Tràn vòng"),
                new(AppConstants.TinhTrangGhiChiSo.Hong, "Đồng hồ hỏng"),
                new(AppConstants.TinhTrangGhiChiSo.ThayMoi, "Thay mới giữa kỳ"),
                new(AppConstants.TinhTrangGhiChiSo.VangNha, "Vắng nhà")
            }
        };
        dgvGhiSo.Columns.Add(colTinhTrang);

        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.SanLuongTieuThu),
            HeaderText = "Sản lượng (m³)",
            ReadOnly = true,
            FillWeight = 72,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
            }
        });
        dgvGhiSo.Columns.Add(new DataGridViewCheckBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.CanhBaoBatThuong),
            HeaderText = "Cảnh báo",
            ReadOnly = true,
            FillWeight = 52
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(DongGhiChiSoDTO.TenTrangThaiDuyet),
            HeaderText = "TT Duyệt",
            ReadOnly = true,
            FillWeight = 68
        });
        dgvGhiSo.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colGhiChu",
            DataPropertyName = nameof(DongGhiChiSoDTO.GhiChu),
            HeaderText = "Ghi chú [Nhập]",
            ReadOnly = false,
            FillWeight = 135
        });
    }

    private void frmGhiChiSo_Load(object? sender, EventArgs e)
    {
        NapDanhMucKyVaTuyen();
        TaiBangGhiSo();

        if (_moSanInSo && _danhSachDong.Count > 0)
        {
            BeginInvoke(MoXemTruocInSoGhi);
        }
    }

    private void NapDanhMucKyVaTuyen()
    {
        _isBinding = true;
        try
        {
            var dsKyMo = _kyBll.LayDanhSach(chiLayKyDangMo: true)
                .Select(k => new SelectItem(k.MaKy, k.MaKy))
                .ToList();
            cboKyDangMo.DataSource = dsKyMo;
            cboKyDangMo.ValueMember = nameof(SelectItem.Value);
            cboKyDangMo.DisplayMember = nameof(SelectItem.Text);

            var dsTuyen = _chiSoBll.LayTuyenDocTheoQuyenNguoiDung()
                .Select(t => new SelectItem(t.MaTuyen, $"{t.MaTuyen} - {t.TenTuyen}"))
                .ToList();
            cboTuyenPhanCong.DataSource = dsTuyen;
            cboTuyenPhanCong.ValueMember = nameof(SelectItem.Value);
            cboTuyenPhanCong.DisplayMember = nameof(SelectItem.Text);
        }
        finally
        {
            _isBinding = false;
        }
    }

    private void TaiBangGhiSo()
    {
        string? maKy = cboKyDangMo.SelectedValue?.ToString();
        string? maTuyen = cboTuyenPhanCong.SelectedValue?.ToString();

        if (string.IsNullOrWhiteSpace(maKy) || string.IsNullOrWhiteSpace(maTuyen))
        {
            _danhSachDong = new BindingList<DongGhiChiSoDTO>();
            dgvGhiSo.DataSource = _danhSachDong;
            CapNhatThongKeChanTrang();
            return;
        }

        try
        {
            var list = _chiSoBll.LayBangGhiSoTheoTuyen(maKy, maTuyen);
            _danhSachDong = new BindingList<DongGhiChiSoDTO>(list);
            dgvGhiSo.DataSource = _danhSachDong;
            CapNhatThongKeChanTrang();

            // Đặt con trỏ vào dòng đầu tiên chưa ghi để sẵn sàng nhập nhanh
            int colChiSoMoi = dgvGhiSo.Columns["colChiSoMoi"]!.Index;
            for (int i = 0; i < _danhSachDong.Count; i++)
            {
                if (!_danhSachDong[i].DaDuyet && !_danhSachDong[i].ChiSoMoi.HasValue)
                {
                    dgvGhiSo.CurrentCell = dgvGhiSo.Rows[i].Cells[colChiSoMoi];
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể nạp danh sách ghi số: {ex.Message}");
        }
    }

    private void CapNhatThongKeChanTrang()
    {
        int tong = _danhSachDong.Count;
        int daGhi = _danhSachDong.Count(x => x.MaChiSo.HasValue || x.ChiSoMoi.HasValue);
        int daDuyet = _danhSachDong.Count(x => x.DaDuyet);
        lblThongKe.Text = $"Tổng: {tong} KH | Đã nhập: {daGhi}/{tong} | Kế toán đã duyệt: {daDuyet}";
    }

    /// <summary>
    /// Xử lý phím Enter nhảy nhanh xuống ô Chỉ số mới của dòng kế tiếp
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter && dgvGhiSo.ContainsFocus && dgvGhiSo.CurrentCell != null)
        {
            int curRow = dgvGhiSo.CurrentCell.RowIndex;
            int curCol = dgvGhiSo.CurrentCell.ColumnIndex;
            int colChiSoMoi = dgvGhiSo.Columns["colChiSoMoi"]!.Index;

            dgvGhiSo.EndEdit();

            // Tìm dòng kế tiếp chưa duyệt để chuyển con trỏ nhập liên hoàn
            for (int nextRow = curRow + 1; nextRow < dgvGhiSo.Rows.Count; nextRow++)
            {
                if (dgvGhiSo.Rows[nextRow].DataBoundItem is DongGhiChiSoDTO nextItem && !nextItem.DaDuyet)
                {
                    int targetCol = curCol == dgvGhiSo.Columns["colGhiChu"]!.Index ? curCol : colChiSoMoi;
                    dgvGhiSo.CurrentCell = dgvGhiSo.Rows[nextRow].Cells[targetCol];
                    dgvGhiSo.BeginEdit(true);
                    return true;
                }
            }

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void dgvGhiSo_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.RowIndex < 0 || dgvGhiSo.Rows[e.RowIndex].DataBoundItem is not DongGhiChiSoDTO dong)
            return;

        if (dong.DaDuyet)
        {
            e.Cancel = true;
        }
    }

    private void dgvGhiSo_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvGhiSo.IsCurrentCellDirty &&
            dgvGhiSo.CurrentCell != null &&
            dgvGhiSo.CurrentCell.OwningColumn.Name == "colTinhTrang")
        {
            dgvGhiSo.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void dgvGhiSo_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvGhiSo.Rows[e.RowIndex].DataBoundItem is not DongGhiChiSoDTO dong || dong.DaDuyet)
            return;

        string colName = dgvGhiSo.Columns[e.ColumnIndex].Name;
        if (colName is not ("colChiSoMoi" or "colTinhTrang" or "colGhiChu"))
            return;

        // Chỉ tính sản lượng khi đã có ChiSoMoi hoặc trạng thái Hong / VangNha
        if (!dong.ChiSoMoi.HasValue &&
            dong.TinhTrangDongHo is not (AppConstants.TinhTrangGhiChiSo.Hong or AppConstants.TinhTrangGhiChiSo.VangNha))
        {
            return;
        }

        try
        {
            if (chkTuDongLuuEnter.Checked)
            {
                _chiSoBll.LuuMotDongChiSo(dong);
            }
            else
            {
                _chiSoBll.TinhSanLuongChoDongNhap(dong);
            }

            dgvGhiSo.InvalidateRow(e.RowIndex);
            CapNhatThongKeChanTrang();
        }
        catch (Exception ex)
        {
            dong.SanLuongTieuThu = 0;
            dgvGhiSo.InvalidateRow(e.RowIndex);
            UiHelper.ShowWarning($"Dòng {dong.STT} ({dong.MaKH}): {ex.Message}");
        }
    }

    private void dgvGhiSo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvGhiSo.Rows[e.RowIndex].DataBoundItem is not DongGhiChiSoDTO dong || e.CellStyle == null)
            return;

        if (dong.DaDuyet)
        {
            e.CellStyle.BackColor = Color.FromArgb(240, 253, 244);
            e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
        }
        else if (dong.CanhBaoBatThuong)
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
            e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }

    private void dgvGhiSo_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
        UiHelper.ShowWarning("Giá trị chỉ số mới phải là một số nguyên hợp lệ (>= 0).");
    }

    private void BoLoc_Changed(object? sender, EventArgs e)
    {
        if (!_isBinding && IsHandleCreated)
            TaiBangGhiSo();
    }

    private void btnTaiDanhSach_Click(object? sender, EventArgs e) => TaiBangGhiSo();

    private void frmGhiChiSo_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            TaiBangGhiSo();
        }
        else if (e.Control && e.KeyCode == Keys.S)
        {
            e.SuppressKeyPress = true;
            btnLuuToanTuyen_Click(sender, EventArgs.Empty);
        }
        else if (e.Control && e.KeyCode == Keys.P)
        {
            e.SuppressKeyPress = true;
            btnInSoGhi_Click(sender, EventArgs.Empty);
        }
    }

    private void btnLuuToanTuyen_Click(object? sender, EventArgs e)
    {
        dgvGhiSo.EndEdit();

        string? maKy = cboKyDangMo.SelectedValue?.ToString();
        string? maTuyen = cboTuyenPhanCong.SelectedValue?.ToString();
        if (string.IsNullOrWhiteSpace(maKy) || string.IsNullOrWhiteSpace(maTuyen))
        {
            UiHelper.ShowWarning("Vui lòng chọn Kỳ đang mở và Tuyến đọc.");
            return;
        }

        try
        {
            int count = _chiSoBll.LuuBangChiSoToanTuyen(maKy, maTuyen, _danhSachDong);
            dgvGhiSo.Refresh();
            CapNhatThongKeChanTrang();
            UiHelper.ShowInfo($"Đã lưu thành công {count} bản ghi chỉ số nước của tuyến '{maTuyen}' kỳ '{maKy}'!");
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnInSoGhi_Click(object? sender, EventArgs e)
    {
        if (_danhSachDong.Count == 0)
        {
            UiHelper.ShowWarning("Không có dữ liệu khách hàng trên tuyến để in sổ ghi giấy.");
            return;
        }
        MoXemTruocInSoGhi();
    }

    /// <summary>
    /// In bảng danh sách ghi sổ giấy bằng PrintDocument + PrintPreviewDialog tích hợp sẵn của WinForms
    /// </summary>
    private void MoXemTruocInSoGhi()
    {
        _printRowIndex = 0;
        using var printDoc = new PrintDocument();
        printDoc.DefaultPageSettings.Landscape = true;
        printDoc.DocumentName = $"SoGhiChiSo_{cboKyDangMo.Text}_{cboTuyenPhanCong.SelectedValue}";
        printDoc.PrintPage += PrintDoc_InSoGhiGiay;

        using var preview = new PrintPreviewDialog
        {
            Document = printDoc,
            WindowState = FormWindowState.Maximized,
            ShowIcon = false,
            Text = "Xem trước trang in - Sổ ghi chỉ số nước hiện trường"
        };
        preview.ShowDialog(this);
    }

    private void PrintDoc_InSoGhiGiay(object sender, PrintPageEventArgs e)
    {
        Graphics g = e.Graphics!;
        Rectangle bounds = e.MarginBounds;
        int x = bounds.Left;
        int y = bounds.Top;
        int totalWidth = bounds.Width;

        using var fontCompany = new Font("Segoe UI", 11F, FontStyle.Bold);
        using var fontTitle = new Font("Segoe UI", 15F, FontStyle.Bold);
        using var fontSub = new Font("Segoe UI", 10F, FontStyle.Regular);
        using var fontHeader = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var fontCell = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        using var penBorder = new Pen(Color.FromArgb(71, 85, 105), 1F);
        using var brushHeaderBg = new SolidBrush(Color.FromArgb(226, 232, 240));

        if (_printRowIndex == 0)
        {
            g.DrawString("CÔNG TY CỔ PHẦN CẤP NƯỚC SẠCH ĐÔ THỊ", fontCompany, Brushes.Black, x, y);
            g.DrawString($"Ngày in: {DateTime.Now:dd/MM/yyyy HH:mm}", fontSub, Brushes.Black, x + totalWidth - 210, y);
            y += 28;

            var sfCenter = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("DANH SÁCH SỔ GHI CHỈ SỐ ĐỒNG HỒ NƯỚC HÀNG THÁNG", fontTitle, Brushes.Black,
                new RectangleF(x, y, totalWidth, 30), sfCenter);
            y += 32;

            string tenNV = UserSession.CurrentUser?.HoTen ?? "";
            g.DrawString(
                $"Kỳ ghi chỉ số: {cboKyDangMo.Text}    |    Tuyến đọc: {cboTuyenPhanCong.Text}    |    Nhân viên thực hiện: {tenNV}",
                fontSub,
                Brushes.Black,
                new RectangleF(x, y, totalWidth, 24),
                sfCenter);
            y += 30;
        }

        // Độ rộng 8 cột của sổ ghi giấy
        int[] colWidths =
        [
            (int)(totalWidth * 0.05), // STT
            (int)(totalWidth * 0.09), // Mã KH
            (int)(totalWidth * 0.19), // Họ tên
            (int)(totalWidth * 0.24), // Địa chỉ
            (int)(totalWidth * 0.11), // Số Seri
            (int)(totalWidth * 0.09), // Chỉ số cũ
            (int)(totalWidth * 0.10), // Chỉ số mới (ô trống ghi tay)
            totalWidth - (int)(totalWidth * 0.05) - (int)(totalWidth * 0.09) - (int)(totalWidth * 0.19)
                       - (int)(totalWidth * 0.24) - (int)(totalWidth * 0.11) - (int)(totalWidth * 0.09) - (int)(totalWidth * 0.10) // Ghi chú
        ];
        string[] headers = ["STT", "Mã KH", "Họ tên khách hàng", "Địa chỉ lắp đặt", "Số Seri", "CS Cũ", "CS Mới", "Ghi chú / TT"];

        int rowHeight = 30;
        int curX = x;
        var sfMidLeft = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        var sfMidCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        var sfMidRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        // Vẽ Header bảng
        for (int c = 0; c < headers.Length; c++)
        {
            var rect = new Rectangle(curX, y, colWidths[c], rowHeight);
            g.FillRectangle(brushHeaderBg, rect);
            g.DrawRectangle(penBorder, rect);
            g.DrawString(headers[c], fontHeader, Brushes.Black, rect, sfMidCenter);
            curX += colWidths[c];
        }
        y += rowHeight;

        // Vẽ từng dòng khách hàng
        while (_printRowIndex < _danhSachDong.Count)
        {
            if (y + rowHeight > bounds.Bottom - 70)
            {
                e.HasMorePages = true;
                return;
            }

            DongGhiChiSoDTO item = _danhSachDong[_printRowIndex];
            string[] values =
            [
                item.STT.ToString(),
                item.MaKH,
                item.TenKhachHang,
                item.DiaChi,
                item.SoSeri,
                item.ChiSoCu.ToString("N0"),
                item.ChiSoMoi.HasValue ? item.ChiSoMoi.Value.ToString("N0") : "",
                item.CoThayDongHoTrongKy ? "Thay ĐH giữa kỳ" : (item.GhiChu ?? "")
            ];

            curX = x;
            for (int c = 0; c < values.Length; c++)
            {
                var rect = new Rectangle(curX, y, colWidths[c], rowHeight);
                g.DrawRectangle(penBorder, rect);
                var textRect = new RectangleF(curX + 4, y, colWidths[c] - 8, rowHeight);

                StringFormat fmt = c switch
                {
                    0 or 1 or 4 => sfMidCenter,
                    5 or 6 => sfMidRight,
                    _ => sfMidLeft
                };
                g.DrawString(values[c], fontCell, Brushes.Black, textRect, fmt);
                curX += colWidths[c];
            }

            y += rowHeight;
            _printRowIndex++;
        }

        // Chân trang ký nhận
        y += 20;
        if (y + 50 <= bounds.Bottom)
        {
            g.DrawString($"Tổng số hộ trên tuyến: {_danhSachDong.Count} hộ", fontHeader, Brushes.Black, x, y);
            g.DrawString("Nhân viên ghi chỉ số (Ký, ghi rõ họ tên)", fontHeader, Brushes.Black, x + totalWidth - 300, y);
        }

        e.HasMorePages = false;
    }
}
