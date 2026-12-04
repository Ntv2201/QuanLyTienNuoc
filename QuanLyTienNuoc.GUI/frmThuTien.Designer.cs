namespace QuanLyTienNuoc.GUI;

partial class frmThuTien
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
        lblKy = new Label();
        cboLocKy = new ComboBox();
        lblTuyen = new Label();
        cboLocTuyen = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        btnXuatExcel = new Button();
        pnlRight = new Panel();
        lblQuayTitle = new Label();
        lblMaHDChon = new Label();
        lblThongTinKH = new Label();
        lblSoTienThu = new Label();
        lblBangChu = new Label();
        lblHinhThuc = new Label();
        rdoTienMat = new RadioButton();
        rdoChuyenKhoan = new RadioButton();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        chkInBienNhanNgay = new CheckBox();
        btnThuTien = new Button();
        btnXemChiTietBac = new Button();
        pnlLeftWrap = new Panel();
        pnlCongNoWrap = new Panel();
        lblCongNoHeader = new Label();
        dgvCongNo = new DataGridView();
        pnlLichSuThu = new Panel();
        pnlLichSuHeader = new Panel();
        lblLichSuTitle = new Label();
        btnInLaiBienNhan = new Button();
        dgvPhieuThuGanDay = new DataGridView();
        pnlFilter.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlLeftWrap.SuspendLayout();
        pnlCongNoWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCongNo).BeginInit();
        pnlLichSuThu.SuspendLayout();
        pnlLichSuHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhieuThuGanDay).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnXuatExcel);
        pnlFilter.Controls.Add(btnTaiLai);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(cboLocTuyen);
        pnlFilter.Controls.Add(lblTuyen);
        pnlFilter.Controls.Add(cboLocKy);
        pnlFilter.Controls.Add(lblKy);
        pnlFilter.Controls.Add(txtTimKiem);
        pnlFilter.Controls.Add(lblTim);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 62;

        // lblTim
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTim.Location = new Point(12, 21);
        lblTim.Text = "Tra cứu:";

        // txtTimKiem
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(74, 17);
        txtTimKiem.PlaceholderText = "Mã HĐ, Mã KH, Họ tên, SĐT (Ctrl+F)...";
        txtTimKiem.Size = new Size(215, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI", 9.5F);
        lblKy.Location = new Point(298, 21);
        lblKy.Text = "Kỳ:";

        // cboLocKy
        cboLocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKy.Font = new Font("Segoe UI", 9.5F);
        cboLocKy.Location = new Point(326, 17);
        cboLocKy.Size = new Size(105, 25);
        cboLocKy.SelectedIndexChanged += Filter_Changed;

        // lblTuyen
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI", 9.5F);
        lblTuyen.Location = new Point(440, 21);
        lblTuyen.Text = "Tuyến:";

        // cboLocTuyen
        cboLocTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTuyen.Font = new Font("Segoe UI", 9.5F);
        cboLocTuyen.Location = new Point(488, 17);
        cboLocTuyen.Size = new Size(185, 25);
        cboLocTuyen.SelectedIndexChanged += Filter_Changed;

        // btnTimKiem
        btnTimKiem.Location = new Point(682, 15);
        btnTimKiem.Size = new Size(76, 32);
        btnTimKiem.Text = "Tìm";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.Location = new Point(764, 15);
        btnTaiLai.Size = new Size(88, 32);
        btnTaiLai.Text = "Làm mới";
        btnTaiLai.Click += btnTaiLai_Click;

        // btnXuatExcel
        btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnXuatExcel.Location = new Point(985, 15);
        btnXuatExcel.Size = new Size(146, 32);
        btnXuatExcel.Text = "📥 Xuất Excel";
        btnXuatExcel.Click += btnXuatExcel_Click;

        // pnlRight
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnXemChiTietBac);
        pnlRight.Controls.Add(btnThuTien);
        pnlRight.Controls.Add(chkInBienNhanNgay);
        pnlRight.Controls.Add(txtGhiChu);
        pnlRight.Controls.Add(lblGhiChu);
        pnlRight.Controls.Add(rdoChuyenKhoan);
        pnlRight.Controls.Add(rdoTienMat);
        pnlRight.Controls.Add(lblHinhThuc);
        pnlRight.Controls.Add(lblBangChu);
        pnlRight.Controls.Add(lblSoTienThu);
        pnlRight.Controls.Add(lblThongTinKH);
        pnlRight.Controls.Add(lblMaHDChon);
        pnlRight.Controls.Add(lblQuayTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 370;

        // lblQuayTitle
        lblQuayTitle.AutoSize = true;
        lblQuayTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
        lblQuayTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblQuayTitle.Location = new Point(18, 16);
        lblQuayTitle.Text = "QUẦY THU NGÂN GẠCH NỢ";

        // lblMaHDChon
        lblMaHDChon.BackColor = Color.FromArgb(224, 242, 254);
        lblMaHDChon.Font = new Font("Consolas", 11F, FontStyle.Bold);
        lblMaHDChon.ForeColor = Color.FromArgb(12, 74, 110);
        lblMaHDChon.Location = new Point(18, 48);
        lblMaHDChon.Size = new Size(334, 34);
        lblMaHDChon.Text = "Hóa đơn: (Chưa chọn)";
        lblMaHDChon.TextAlign = ContentAlignment.MiddleCenter;

        // lblThongTinKH
        lblThongTinKH.BackColor = Color.FromArgb(248, 250, 252);
        lblThongTinKH.Font = new Font("Segoe UI", 9.5F);
        lblThongTinKH.ForeColor = Color.FromArgb(30, 41, 59);
        lblThongTinKH.Location = new Point(18, 90);
        lblThongTinKH.Padding = new Padding(10, 8, 10, 8);
        lblThongTinKH.Size = new Size(334, 108);
        lblThongTinKH.Text = "Chọn một hóa đơn chưa thu bên trái để thanh toán...";

        // lblSoTienThu
        lblSoTienThu.BackColor = Color.FromArgb(240, 253, 244);
        lblSoTienThu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblSoTienThu.ForeColor = Color.FromArgb(21, 128, 61);
        lblSoTienThu.Location = new Point(18, 206);
        lblSoTienThu.Size = new Size(334, 42);
        lblSoTienThu.Text = "0 VNĐ";
        lblSoTienThu.TextAlign = ContentAlignment.MiddleCenter;

        // lblBangChu
        lblBangChu.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
        lblBangChu.ForeColor = Color.FromArgb(71, 85, 105);
        lblBangChu.Location = new Point(18, 252);
        lblBangChu.Size = new Size(334, 36);
        lblBangChu.Text = "Bằng chữ: Không đồng chẵn.";

        // lblHinhThuc
        lblHinhThuc.AutoSize = true;
        lblHinhThuc.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblHinhThuc.Location = new Point(18, 294);
        lblHinhThuc.Text = "Hình thức thanh toán (*):";

        // rdoTienMat
        rdoTienMat.AutoSize = true;
        rdoTienMat.Checked = true;
        rdoTienMat.Font = new Font("Segoe UI", 9.5F);
        rdoTienMat.Location = new Point(22, 318);
        rdoTienMat.Text = "💵 Tiền mặt (TienMat)";

        // rdoChuyenKhoan
        rdoChuyenKhoan.AutoSize = true;
        rdoChuyenKhoan.Font = new Font("Segoe UI", 9.5F);
        rdoChuyenKhoan.Location = new Point(184, 318);
        rdoChuyenKhoan.Text = "🏦 Chuyển khoản";

        // lblGhiChu
        lblGhiChu.AutoSize = true;
        lblGhiChu.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblGhiChu.Location = new Point(18, 352);
        lblGhiChu.Text = "Ghi chú phiếu thu:";

        // txtGhiChu
        txtGhiChu.Font = new Font("Segoe UI", 9.5F);
        txtGhiChu.Location = new Point(18, 374);
        txtGhiChu.Multiline = true;
        txtGhiChu.PlaceholderText = "VD: Khách nộp tiền mặt tại quầy / Chuyển khoản UNC...";
        txtGhiChu.Size = new Size(334, 52);

        // chkInBienNhanNgay
        chkInBienNhanNgay.AutoSize = true;
        chkInBienNhanNgay.Checked = true;
        chkInBienNhanNgay.Font = new Font("Segoe UI", 9F);
        chkInBienNhanNgay.Location = new Point(18, 434);
        chkInBienNhanNgay.Text = "Mở xem trước & In biên nhận ngay sau khi thu";

        // btnThuTien
        btnThuTien.Location = new Point(18, 464);
        btnThuTien.Size = new Size(334, 44);
        btnThuTien.Text = "💰 THU TIỀN & GẠCH NỢ (F9)";
        btnThuTien.Click += btnThuTien_Click;

        // btnXemChiTietBac
        btnXemChiTietBac.Location = new Point(18, 516);
        btnXemChiTietBac.Size = new Size(334, 36);
        btnXemChiTietBac.Text = "🔍 Xem hóa đơn (Chi tiết bậc thang & In)";
        btnXemChiTietBac.Click += btnXemChiTietBac_Click;

        // pnlLeftWrap
        pnlLeftWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlLeftWrap.Controls.Add(pnlCongNoWrap);
        pnlLeftWrap.Controls.Add(pnlLichSuThu);
        pnlLeftWrap.Dock = DockStyle.Fill;
        pnlLeftWrap.Padding = new Padding(12);

        // pnlLichSuThu
        pnlLichSuThu.BackColor = Color.White;
        pnlLichSuThu.Controls.Add(dgvPhieuThuGanDay);
        pnlLichSuThu.Controls.Add(pnlLichSuHeader);
        pnlLichSuThu.Dock = DockStyle.Bottom;
        pnlLichSuThu.Height = 195;

        // pnlLichSuHeader
        pnlLichSuHeader.BackColor = Color.FromArgb(248, 250, 252);
        pnlLichSuHeader.Controls.Add(btnInLaiBienNhan);
        pnlLichSuHeader.Controls.Add(lblLichSuTitle);
        pnlLichSuHeader.Dock = DockStyle.Top;
        pnlLichSuHeader.Height = 38;

        // lblLichSuTitle
        lblLichSuTitle.AutoSize = true;
        lblLichSuTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblLichSuTitle.ForeColor = Color.FromArgb(30, 58, 138);
        lblLichSuTitle.Location = new Point(10, 9);
        lblLichSuTitle.Text = "CÁC PHIẾU THU GẦN ĐÂY (HỖ TRỢ IN LẠI BIÊN NHẬN)";

        // btnInLaiBienNhan
        btnInLaiBienNhan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnInLaiBienNhan.Location = new Point(555, 4);
        btnInLaiBienNhan.Size = new Size(185, 30);
        btnInLaiBienNhan.Text = "🖨️ In biên nhận phiếu chọn";
        btnInLaiBienNhan.Click += btnInLaiBienNhan_Click;

        // dgvPhieuThuGanDay
        dgvPhieuThuGanDay.Dock = DockStyle.Fill;

        // pnlCongNoWrap
        pnlCongNoWrap.BackColor = Color.White;
        pnlCongNoWrap.Controls.Add(dgvCongNo);
        pnlCongNoWrap.Controls.Add(lblCongNoHeader);
        pnlCongNoWrap.Dock = DockStyle.Fill;
        pnlCongNoWrap.Padding = new Padding(0, 0, 0, 10);

        // lblCongNoHeader
        lblCongNoHeader.BackColor = Color.White;
        lblCongNoHeader.Dock = DockStyle.Top;
        lblCongNoHeader.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        lblCongNoHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblCongNoHeader.Height = 34;
        lblCongNoHeader.Padding = new Padding(10, 0, 0, 0);
        lblCongNoHeader.Text = "DANH SÁCH HÓA ĐƠN CHƯA THU (vw_DanhSachCongNo) — Dòng màu đỏ = Nợ quá hạn";
        lblCongNoHeader.TextAlign = ContentAlignment.MiddleLeft;

        // dgvCongNo
        dgvCongNo.Dock = DockStyle.Fill;
        dgvCongNo.SelectionChanged += dgvCongNo_SelectionChanged;
        dgvCongNo.CellDoubleClick += dgvCongNo_CellDoubleClick;
        dgvCongNo.CellFormatting += dgvCongNo_CellFormatting;

        // frmThuTien
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1145, 645);
        Controls.Add(pnlLeftWrap);
        Controls.Add(pnlRight);
        Controls.Add(pnlFilter);
        KeyPreview = true;
        Name = "frmThuTien";
        Text = "Tra cứu Công nợ & Thu tiền Hóa đơn";
        Load += frmThuTien_Load;
        KeyDown += frmThuTien_KeyDown;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        pnlLeftWrap.ResumeLayout(false);
        pnlCongNoWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCongNo).EndInit();
        pnlLichSuThu.ResumeLayout(false);
        pnlLichSuHeader.ResumeLayout(false);
        pnlLichSuHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhieuThuGanDay).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblKy;
    private ComboBox cboLocKy;
    private Label lblTuyen;
    private ComboBox cboLocTuyen;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Button btnXuatExcel;
    private Panel pnlRight;
    private Label lblQuayTitle;
    private Label lblMaHDChon;
    private Label lblThongTinKH;
    private Label lblSoTienThu;
    private Label lblBangChu;
    private Label lblHinhThuc;
    private RadioButton rdoTienMat;
    private RadioButton rdoChuyenKhoan;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private CheckBox chkInBienNhanNgay;
    private Button btnThuTien;
    private Button btnXemChiTietBac;
    private Panel pnlLeftWrap;
    private Panel pnlCongNoWrap;
    private Label lblCongNoHeader;
    private DataGridView dgvCongNo;
    private Panel pnlLichSuThu;
    private Panel pnlLichSuHeader;
    private Label lblLichSuTitle;
    private Button btnInLaiBienNhan;
    private DataGridView dgvPhieuThuGanDay;
}
