namespace QuanLyTienNuoc.GUI;

partial class frmDongHoNuoc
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
        lblTim = new Label();
        txtTimKiem = new TextBox();
        lblLocKH = new Label();
        cboLocKH = new ComboBox();
        lblLocTT = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlRight = new Panel();
        lblFormTitle = new Label();
        lblKH = new Label();
        cboKhachHang = new ComboBox();
        lblSeri = new Label();
        txtSoSeri = new TextBox();
        lblSoChuSo = new Label();
        cboSoChuSo = new ComboBox();
        lblChiSoDau = new Label();
        nudChiSoKhoiTao = new NumericUpDown();
        lblNgayLap = new Label();
        dtpNgayLapDat = new DateTimePicker();
        lblTrangThaiBadge = new Label();
        btnNhapMoi = new Button();
        btnGanMoi = new Button();
        btnCapNhat = new Button();
        btnBaoHong = new Button();
        btnMoThayDongHo = new Button();
        pnlGridWrap = new Panel();
        dgvDongHo = new DataGridView();
        lblTongSo = new Label();
        pnlFilter.SuspendLayout();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoKhoiTao).BeginInit();
        pnlGridWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDongHo).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnTaiLai);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(cboLocTrangThai);
        pnlFilter.Controls.Add(lblLocTT);
        pnlFilter.Controls.Add(cboLocKH);
        pnlFilter.Controls.Add(lblLocKH);
        pnlFilter.Controls.Add(txtTimKiem);
        pnlFilter.Controls.Add(lblTim);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 62;

        // lblTim
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI", 9.5F);
        lblTim.Location = new Point(14, 21);
        lblTim.Text = "Từ khóa:";

        // txtTimKiem
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(76, 17);
        txtTimKiem.PlaceholderText = "Số Seri, Mã KH, Tên KH...";
        txtTimKiem.Size = new Size(185, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // lblLocKH
        lblLocKH.AutoSize = true;
        lblLocKH.Font = new Font("Segoe UI", 9.5F);
        lblLocKH.Location = new Point(274, 21);
        lblLocKH.Text = "Khách hàng:";

        // cboLocKH
        cboLocKH.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKH.Font = new Font("Segoe UI", 9.5F);
        cboLocKH.Location = new Point(356, 17);
        cboLocKH.Size = new Size(215, 25);
        cboLocKH.SelectedIndexChanged += Filter_Changed;

        // lblLocTT
        lblLocTT.AutoSize = true;
        lblLocTT.Font = new Font("Segoe UI", 9.5F);
        lblLocTT.Location = new Point(584, 21);
        lblLocTT.Text = "Trạng thái:";

        // cboLocTrangThai
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(656, 17);
        cboLocTrangThai.Size = new Size(135, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        // btnTimKiem
        btnTimKiem.Location = new Point(802, 15);
        btnTimKiem.Size = new Size(92, 30);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.Location = new Point(902, 15);
        btnTaiLai.Size = new Size(88, 30);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // pnlRight
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnMoThayDongHo);
        pnlRight.Controls.Add(btnBaoHong);
        pnlRight.Controls.Add(btnCapNhat);
        pnlRight.Controls.Add(btnGanMoi);
        pnlRight.Controls.Add(btnNhapMoi);
        pnlRight.Controls.Add(lblTrangThaiBadge);
        pnlRight.Controls.Add(dtpNgayLapDat);
        pnlRight.Controls.Add(lblNgayLap);
        pnlRight.Controls.Add(nudChiSoKhoiTao);
        pnlRight.Controls.Add(lblChiSoDau);
        pnlRight.Controls.Add(cboSoChuSo);
        pnlRight.Controls.Add(lblSoChuSo);
        pnlRight.Controls.Add(txtSoSeri);
        pnlRight.Controls.Add(lblSeri);
        pnlRight.Controls.Add(cboKhachHang);
        pnlRight.Controls.Add(lblKH);
        pnlRight.Controls.Add(lblFormTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 356;

        // lblFormTitle
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFormTitle.Location = new Point(18, 16);
        lblFormTitle.Text = "THÔNG TIN ĐỒNG HỒ NƯỚC";

        // lblKH
        lblKH.AutoSize = true;
        lblKH.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKH.Location = new Point(18, 50);
        lblKH.Text = "Khách hàng sở hữu (*)";

        // cboKhachHang
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 9.5F);
        cboKhachHang.Location = new Point(18, 70);
        cboKhachHang.Size = new Size(316, 25);

        // lblSeri
        lblSeri.AutoSize = true;
        lblSeri.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSeri.Location = new Point(18, 108);
        lblSeri.Text = "Số Seri đồng hồ (*) (VD: DH-0009)";

        // txtSoSeri
        txtSoSeri.CharacterCasing = CharacterCasing.Upper;
        txtSoSeri.Font = new Font("Segoe UI", 9.5F);
        txtSoSeri.Location = new Point(18, 128);
        txtSoSeri.Size = new Size(316, 25);

        // lblSoChuSo
        lblSoChuSo.AutoSize = true;
        lblSoChuSo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSoChuSo.Location = new Point(18, 166);
        lblSoChuSo.Text = "Số chữ số bộ đếm (*)";

        // cboSoChuSo
        cboSoChuSo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSoChuSo.Font = new Font("Segoe UI", 9.5F);
        cboSoChuSo.Items.AddRange(["4", "5", "6"]);
        cboSoChuSo.Location = new Point(18, 186);
        cboSoChuSo.Size = new Size(146, 25);

        // lblChiSoDau
        lblChiSoDau.AutoSize = true;
        lblChiSoDau.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblChiSoDau.Location = new Point(182, 166);
        lblChiSoDau.Text = "Chỉ số khởi tạo (*)";

        // nudChiSoKhoiTao
        nudChiSoKhoiTao.Font = new Font("Segoe UI", 9.5F);
        nudChiSoKhoiTao.Location = new Point(182, 186);
        nudChiSoKhoiTao.Maximum = new decimal([999999, 0, 0, 0]);
        nudChiSoKhoiTao.Size = new Size(152, 25);

        // lblNgayLap
        lblNgayLap.AutoSize = true;
        lblNgayLap.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNgayLap.Location = new Point(18, 224);
        lblNgayLap.Text = "Ngày lắp đặt";

        // dtpNgayLapDat
        dtpNgayLapDat.CustomFormat = "dd/MM/yyyy";
        dtpNgayLapDat.Font = new Font("Segoe UI", 9.5F);
        dtpNgayLapDat.Format = DateTimePickerFormat.Custom;
        dtpNgayLapDat.Location = new Point(18, 244);
        dtpNgayLapDat.Size = new Size(146, 25);

        // lblTrangThaiBadge
        lblTrangThaiBadge.BackColor = Color.FromArgb(241, 245, 249);
        lblTrangThaiBadge.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTrangThaiBadge.ForeColor = Color.FromArgb(22, 163, 74);
        lblTrangThaiBadge.Location = new Point(182, 242);
        lblTrangThaiBadge.Size = new Size(152, 28);
        lblTrangThaiBadge.Text = "TT: Đang dùng";
        lblTrangThaiBadge.TextAlign = ContentAlignment.MiddleCenter;

        // btnNhapMoi
        btnNhapMoi.Location = new Point(18, 294);
        btnNhapMoi.Size = new Size(152, 38);
        btnNhapMoi.Text = "Làm mới ô nhập";
        btnNhapMoi.Click += btnNhapMoi_Click;

        // btnGanMoi
        btnGanMoi.Location = new Point(182, 294);
        btnGanMoi.Size = new Size(152, 38);
        btnGanMoi.Text = "+ Gắn đồng hồ mới";
        btnGanMoi.Click += btnGanMoi_Click;

        // btnCapNhat
        btnCapNhat.Location = new Point(18, 342);
        btnCapNhat.Size = new Size(152, 38);
        btnCapNhat.Text = "Lưu sửa thông tin";
        btnCapNhat.Click += btnCapNhat_Click;

        // btnBaoHong
        btnBaoHong.Location = new Point(182, 342);
        btnBaoHong.Size = new Size(152, 38);
        btnBaoHong.Text = "⚠ Báo hỏng đồng hồ";
        btnBaoHong.Click += btnBaoHong_Click;

        // btnMoThayDongHo
        btnMoThayDongHo.Location = new Point(18, 392);
        btnMoThayDongHo.Size = new Size(316, 40);
        btnMoThayDongHo.Text = "🔄 Lập biên bản Thay đồng hồ giữa kỳ...";
        btnMoThayDongHo.Click += btnMoThayDongHo_Click;

        // pnlGridWrap
        pnlGridWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlGridWrap.Controls.Add(dgvDongHo);
        pnlGridWrap.Controls.Add(lblTongSo);
        pnlGridWrap.Dock = DockStyle.Fill;
        pnlGridWrap.Padding = new Padding(12);

        // dgvDongHo
        dgvDongHo.Dock = DockStyle.Fill;
        dgvDongHo.SelectionChanged += dgvDongHo_SelectionChanged;
        dgvDongHo.CellFormatting += dgvDongHo_CellFormatting;

        // lblTongSo
        lblTongSo.Dock = DockStyle.Bottom;
        lblTongSo.Font = new Font("Segoe UI", 9F);
        lblTongSo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongSo.Height = 26;
        lblTongSo.Text = "Tổng số: 0 đồng hồ";
        lblTongSo.TextAlign = ContentAlignment.BottomLeft;

        // frmDongHoNuoc
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 620);
        Controls.Add(pnlGridWrap);
        Controls.Add(pnlRight);
        Controls.Add(pnlFilter);
        Name = "frmDongHoNuoc";
        Text = "Quản lý Đồng hồ nước";
        Load += frmDongHoNuoc_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoKhoiTao).EndInit();
        pnlGridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDongHo).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocKH;
    private ComboBox cboLocKH;
    private Label lblLocTT;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlRight;
    private Label lblFormTitle;
    private Label lblKH;
    private ComboBox cboKhachHang;
    private Label lblSeri;
    private TextBox txtSoSeri;
    private Label lblSoChuSo;
    private ComboBox cboSoChuSo;
    private Label lblChiSoDau;
    private NumericUpDown nudChiSoKhoiTao;
    private Label lblNgayLap;
    private DateTimePicker dtpNgayLapDat;
    private Label lblTrangThaiBadge;
    private Button btnNhapMoi;
    private Button btnGanMoi;
    private Button btnCapNhat;
    private Button btnBaoHong;
    private Button btnMoThayDongHo;
    private Panel pnlGridWrap;
    private DataGridView dgvDongHo;
    private Label lblTongSo;
}
