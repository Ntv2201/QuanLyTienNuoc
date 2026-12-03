namespace QuanLyTienNuoc.GUI;

partial class frmDuyetChiSo
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlFilter = new Panel();
        lblKy = new Label();
        cboKy = new ComboBox();
        lblTuyen = new Label();
        cboTuyen = new ComboBox();
        lblTrangThai = new Label();
        cboTrangThaiDuyet = new ComboBox();
        chkChiBatThuong = new CheckBox();
        txtTuKhoa = new TextBox();
        btnTimKiem = new Button();
        btnDuyetHangLoat = new Button();
        pnlRight = new Panel();
        lblDoiChieuTitle = new Label();
        lblThongTinKH = new Label();
        lblBinhQuan3Ky = new Label();
        lblLichSuHeader = new Label();
        dgvLichSu3Ky = new DataGridView();
        lblHieuChinhTitle = new Label();
        lblCSMoi = new Label();
        nudChiSoMoi = new NumericUpDown();
        lblSanLuong = new Label();
        nudSanLuong = new NumericUpDown();
        lblTinhTrangHC = new Label();
        cboTinhTrangHC = new ComboBox();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        btnLuuHieuChinh = new Button();
        btnDuyetLe = new Button();
        btnBoDuyet = new Button();
        pnlGridWrap = new Panel();
        dgvChiSo = new DataGridView();
        lblTongSo = new Label();
        pnlFilter.SuspendLayout();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSu3Ky).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudChiSoMoi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudSanLuong).BeginInit();
        pnlGridWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiSo).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnDuyetHangLoat);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(txtTuKhoa);
        pnlFilter.Controls.Add(chkChiBatThuong);
        pnlFilter.Controls.Add(cboTrangThaiDuyet);
        pnlFilter.Controls.Add(lblTrangThai);
        pnlFilter.Controls.Add(cboTuyen);
        pnlFilter.Controls.Add(lblTuyen);
        pnlFilter.Controls.Add(cboKy);
        pnlFilter.Controls.Add(lblKy);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 66;

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI", 9.5F);
        lblKy.Location = new Point(12, 22);
        lblKy.Text = "Kỳ:";

        // cboKy
        cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKy.Font = new Font("Segoe UI", 9.5F);
        cboKy.Location = new Point(42, 18);
        cboKy.Size = new Size(105, 25);
        cboKy.SelectedIndexChanged += Filter_Changed;

        // lblTuyen
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI", 9.5F);
        lblTuyen.Location = new Point(156, 22);
        lblTuyen.Text = "Tuyến:";

        // cboTuyen
        cboTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTuyen.Font = new Font("Segoe UI", 9.5F);
        cboTuyen.Location = new Point(204, 18);
        cboTuyen.Size = new Size(155, 25);
        cboTuyen.SelectedIndexChanged += Filter_Changed;

        // lblTrangThai
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F);
        lblTrangThai.Location = new Point(368, 22);
        lblTrangThai.Text = "TT:";

        // cboTrangThaiDuyet
        cboTrangThaiDuyet.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThaiDuyet.Font = new Font("Segoe UI", 9.5F);
        cboTrangThaiDuyet.Location = new Point(394, 18);
        cboTrangThaiDuyet.Size = new Size(118, 25);
        cboTrangThaiDuyet.SelectedIndexChanged += Filter_Changed;

        // chkChiBatThuong
        chkChiBatThuong.AutoSize = true;
        chkChiBatThuong.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        chkChiBatThuong.ForeColor = Color.FromArgb(180, 83, 9);
        chkChiBatThuong.Location = new Point(522, 21);
        chkChiBatThuong.Text = "⚠ Chỉ dòng bất thường";
        chkChiBatThuong.CheckedChanged += Filter_Changed;

        // txtTuKhoa
        txtTuKhoa.Font = new Font("Segoe UI", 9.5F);
        txtTuKhoa.Location = new Point(690, 18);
        txtTuKhoa.PlaceholderText = "Mã KH, Tên, Seri...";
        txtTuKhoa.Size = new Size(145, 25);
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;

        // btnTimKiem
        btnTimKiem.Location = new Point(842, 16);
        btnTimKiem.Size = new Size(76, 32);
        btnTimKiem.Text = "Lọc";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnDuyetHangLoat
        btnDuyetHangLoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDuyetHangLoat.Location = new Point(926, 14);
        btnDuyetHangLoat.Size = new Size(205, 36);
        btnDuyetHangLoat.Text = "✓✓ Duyệt hàng loạt";
        btnDuyetHangLoat.Click += btnDuyetHangLoat_Click;

        // pnlRight
        pnlRight.AutoScroll = true;
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnBoDuyet);
        pnlRight.Controls.Add(btnDuyetLe);
        pnlRight.Controls.Add(btnLuuHieuChinh);
        pnlRight.Controls.Add(txtGhiChu);
        pnlRight.Controls.Add(lblGhiChu);
        pnlRight.Controls.Add(cboTinhTrangHC);
        pnlRight.Controls.Add(lblTinhTrangHC);
        pnlRight.Controls.Add(nudSanLuong);
        pnlRight.Controls.Add(lblSanLuong);
        pnlRight.Controls.Add(nudChiSoMoi);
        pnlRight.Controls.Add(lblCSMoi);
        pnlRight.Controls.Add(lblHieuChinhTitle);
        pnlRight.Controls.Add(dgvLichSu3Ky);
        pnlRight.Controls.Add(lblLichSuHeader);
        pnlRight.Controls.Add(lblBinhQuan3Ky);
        pnlRight.Controls.Add(lblThongTinKH);
        pnlRight.Controls.Add(lblDoiChieuTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 385;

        // lblDoiChieuTitle
        lblDoiChieuTitle.AutoSize = true;
        lblDoiChieuTitle.Font = new Font("Segoe UI Semibold", 10.75F, FontStyle.Bold);
        lblDoiChieuTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblDoiChieuTitle.Location = new Point(16, 12);
        lblDoiChieuTitle.Text = "ĐỐI CHIẾU & HIỆU CHỈNH CHỈ SỐ (UC-10)";

        // lblThongTinKH
        lblThongTinKH.BackColor = Color.FromArgb(248, 250, 252);
        lblThongTinKH.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblThongTinKH.ForeColor = Color.FromArgb(30, 58, 138);
        lblThongTinKH.Location = new Point(16, 38);
        lblThongTinKH.Padding = new Padding(8, 6, 8, 6);
        lblThongTinKH.Size = new Size(348, 52);
        lblThongTinKH.Text = "Chọn một bản ghi chỉ số bên trái...";

        // lblBinhQuan3Ky
        lblBinhQuan3Ky.BackColor = Color.FromArgb(254, 249, 195);
        lblBinhQuan3Ky.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblBinhQuan3Ky.ForeColor = Color.FromArgb(146, 64, 14);
        lblBinhQuan3Ky.Location = new Point(16, 94);
        lblBinhQuan3Ky.Padding = new Padding(8, 5, 8, 5);
        lblBinhQuan3Ky.Size = new Size(348, 42);
        lblBinhQuan3Ky.Text = "Sản lượng bình quân 3 kỳ trước: 0 m³";

        // lblLichSuHeader
        lblLichSuHeader.AutoSize = true;
        lblLichSuHeader.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblLichSuHeader.Location = new Point(16, 142);
        lblLichSuHeader.Text = "Lịch sử 3 kỳ đã duyệt gần nhất:";

        // dgvLichSu3Ky
        dgvLichSu3Ky.Location = new Point(16, 162);
        dgvLichSu3Ky.Size = new Size(348, 122);

        // lblHieuChinhTitle
        lblHieuChinhTitle.AutoSize = true;
        lblHieuChinhTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblHieuChinhTitle.ForeColor = Color.FromArgb(2, 132, 199);
        lblHieuChinhTitle.Location = new Point(16, 292);
        lblHieuChinhTitle.Text = "Hiệu chỉnh trước khi duyệt (Ghi log SUA_CHISO):";

        // lblCSMoi
        lblCSMoi.AutoSize = true;
        lblCSMoi.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblCSMoi.Location = new Point(16, 316);
        lblCSMoi.Text = "Chỉ số mới:";

        // nudChiSoMoi
        nudChiSoMoi.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        nudChiSoMoi.Location = new Point(16, 336);
        nudChiSoMoi.Maximum = new decimal([999999, 0, 0, 0]);
        nudChiSoMoi.Size = new Size(105, 25);
        nudChiSoMoi.ValueChanged += ThongSoHieuChinh_Changed;

        // lblSanLuong
        lblSanLuong.AutoSize = true;
        lblSanLuong.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSanLuong.Location = new Point(130, 316);
        lblSanLuong.Text = "Sản lượng (m³):";

        // nudSanLuong
        nudSanLuong.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        nudSanLuong.Location = new Point(130, 336);
        nudSanLuong.Maximum = new decimal([999999, 0, 0, 0]);
        nudSanLuong.Size = new Size(98, 25);

        // lblTinhTrangHC
        lblTinhTrangHC.AutoSize = true;
        lblTinhTrangHC.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblTinhTrangHC.Location = new Point(236, 316);
        lblTinhTrangHC.Text = "Tình trạng ĐH:";

        // cboTinhTrangHC
        cboTinhTrangHC.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTinhTrangHC.Font = new Font("Segoe UI", 9F);
        cboTinhTrangHC.Location = new Point(236, 336);
        cboTinhTrangHC.Size = new Size(128, 23);
        cboTinhTrangHC.SelectedIndexChanged += ThongSoHieuChinh_Changed;

        // lblGhiChu
        lblGhiChu.AutoSize = true;
        lblGhiChu.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblGhiChu.Location = new Point(16, 368);
        lblGhiChu.Text = "Ghi chú kiểm duyệt / Giải trình:";

        // txtGhiChu
        txtGhiChu.Font = new Font("Segoe UI", 9.5F);
        txtGhiChu.Location = new Point(16, 388);
        txtGhiChu.Multiline = true;
        txtGhiChu.Size = new Size(348, 52);

        // btnLuuHieuChinh
        btnLuuHieuChinh.Location = new Point(16, 448);
        btnLuuHieuChinh.Size = new Size(168, 38);
        btnLuuHieuChinh.Text = "💾 Lưu hiệu chỉnh";
        btnLuuHieuChinh.Click += btnLuuHieuChinh_Click;

        // btnDuyetLe
        btnDuyetLe.Location = new Point(194, 448);
        btnDuyetLe.Size = new Size(170, 38);
        btnDuyetLe.Text = "✓ Duyệt dòng này";
        btnDuyetLe.Click += btnDuyetLe_Click;

        // btnBoDuyet
        btnBoDuyet.Location = new Point(16, 494);
        btnBoDuyet.Size = new Size(348, 38);
        btnBoDuyet.Text = "↺ Bỏ duyệt (Trả về Chờ duyệt - Chặn nếu đã có HĐ)";
        btnBoDuyet.Click += btnBoDuyet_Click;

        // pnlGridWrap
        pnlGridWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlGridWrap.Controls.Add(dgvChiSo);
        pnlGridWrap.Controls.Add(lblTongSo);
        pnlGridWrap.Dock = DockStyle.Fill;
        pnlGridWrap.Padding = new Padding(12);

        // dgvChiSo
        dgvChiSo.Dock = DockStyle.Fill;
        dgvChiSo.SelectionChanged += dgvChiSo_SelectionChanged;
        dgvChiSo.CellFormatting += dgvChiSo_CellFormatting;

        // lblTongSo
        lblTongSo.Dock = DockStyle.Bottom;
        lblTongSo.Font = new Font("Segoe UI", 9F);
        lblTongSo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongSo.Height = 26;
        lblTongSo.Text = "Tổng số: 0 bản ghi | Cảnh báo vàng = Lệch > 50% hoặc ĐH Hỏng / Tràn vòng / Thay mới";
        lblTongSo.TextAlign = ContentAlignment.BottomLeft;

        // frmDuyetChiSo
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1155, 635);
        Controls.Add(pnlGridWrap);
        Controls.Add(pnlRight);
        Controls.Add(pnlFilter);
        Name = "frmDuyetChiSo";
        Text = "Kiểm duyệt Chỉ số nước & Cảnh báo bất thường";
        Load += frmDuyetChiSo_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSu3Ky).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudChiSoMoi).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudSanLuong).EndInit();
        pnlGridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvChiSo).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblKy;
    private ComboBox cboKy;
    private Label lblTuyen;
    private ComboBox cboTuyen;
    private Label lblTrangThai;
    private ComboBox cboTrangThaiDuyet;
    private CheckBox chkChiBatThuong;
    private TextBox txtTuKhoa;
    private Button btnTimKiem;
    private Button btnDuyetHangLoat;
    private Panel pnlRight;
    private Label lblDoiChieuTitle;
    private Label lblThongTinKH;
    private Label lblBinhQuan3Ky;
    private Label lblLichSuHeader;
    private DataGridView dgvLichSu3Ky;
    private Label lblHieuChinhTitle;
    private Label lblCSMoi;
    private NumericUpDown nudChiSoMoi;
    private Label lblSanLuong;
    private NumericUpDown nudSanLuong;
    private Label lblTinhTrangHC;
    private ComboBox cboTinhTrangHC;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private Button btnLuuHieuChinh;
    private Button btnDuyetLe;
    private Button btnBoDuyet;
    private Panel pnlGridWrap;
    private DataGridView dgvChiSo;
    private Label lblTongSo;
}
