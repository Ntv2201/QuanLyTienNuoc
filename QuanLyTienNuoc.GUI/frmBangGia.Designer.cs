namespace QuanLyTienNuoc.GUI;

partial class frmBangGia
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
        pnlTop = new Panel();
        grpTaoMoi = new GroupBox();
        lblTen = new Label();
        txtTenBangGia = new TextBox();
        lblHieuLuc = new Label();
        dtpNgayHieuLuc = new DateTimePicker();
        lblVAT = new Label();
        nudTyLeVAT = new NumericUpDown();
        lblBVMT = new Label();
        nudTyLeBVMT = new NumericUpDown();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        chkApDungNgay = new CheckBox();
        btnSoanMoi = new Button();
        btnTaoBangGia = new Button();
        pnlBangGiaList = new Panel();
        lblDsBangGia = new Label();
        btnXoaBangGia = new Button();
        btnKichHoat = new Button();
        dgvBangGia = new DataGridView();
        pnlBottom = new Panel();
        pnlBottomHeader = new Panel();
        lblChiTietTitle = new Label();
        lblGhiChuSuaGia = new Label();
        btnLuuDonGia = new Button();
        dgvChiTietBac = new DataGridView();
        pnlTop.SuspendLayout();
        grpTaoMoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudTyLeVAT).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTyLeBVMT).BeginInit();
        pnlBangGiaList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBangGia).BeginInit();
        pnlBottom.SuspendLayout();
        pnlBottomHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietBac).BeginInit();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.FromArgb(241, 245, 249);
        pnlTop.Controls.Add(pnlBangGiaList);
        pnlTop.Controls.Add(grpTaoMoi);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 274;
        pnlTop.Padding = new Padding(12, 10, 12, 6);

        // grpTaoMoi
        grpTaoMoi.BackColor = Color.White;
        grpTaoMoi.Controls.Add(btnSoanMoi);
        grpTaoMoi.Controls.Add(btnTaoBangGia);
        grpTaoMoi.Controls.Add(chkApDungNgay);
        grpTaoMoi.Controls.Add(txtGhiChu);
        grpTaoMoi.Controls.Add(lblGhiChu);
        grpTaoMoi.Controls.Add(nudTyLeBVMT);
        grpTaoMoi.Controls.Add(lblBVMT);
        grpTaoMoi.Controls.Add(nudTyLeVAT);
        grpTaoMoi.Controls.Add(lblVAT);
        grpTaoMoi.Controls.Add(dtpNgayHieuLuc);
        grpTaoMoi.Controls.Add(lblHieuLuc);
        grpTaoMoi.Controls.Add(txtTenBangGia);
        grpTaoMoi.Controls.Add(lblTen);
        grpTaoMoi.Dock = DockStyle.Right;
        grpTaoMoi.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        grpTaoMoi.Width = 415;
        grpTaoMoi.Text = "Cấu hình tạo Bảng giá nước mới";

        // lblTen
        lblTen.AutoSize = true;
        lblTen.Font = new Font("Segoe UI", 9F);
        lblTen.Location = new Point(14, 28);
        lblTen.Text = "Tên biểu giá (*):";

        // txtTenBangGia
        txtTenBangGia.Font = new Font("Segoe UI", 9.5F);
        txtTenBangGia.Location = new Point(120, 24);
        txtTenBangGia.PlaceholderText = "VD: Biểu giá nước sạch áp dụng năm 2027";
        txtTenBangGia.Size = new Size(278, 25);

        // lblHieuLuc
        lblHieuLuc.AutoSize = true;
        lblHieuLuc.Font = new Font("Segoe UI", 9F);
        lblHieuLuc.Location = new Point(14, 62);
        lblHieuLuc.Text = "Ngày hiệu lực:";

        // dtpNgayHieuLuc
        dtpNgayHieuLuc.CustomFormat = "dd/MM/yyyy";
        dtpNgayHieuLuc.Font = new Font("Segoe UI", 9.5F);
        dtpNgayHieuLuc.Format = DateTimePickerFormat.Custom;
        dtpNgayHieuLuc.Location = new Point(120, 58);
        dtpNgayHieuLuc.Size = new Size(130, 25);

        // lblVAT
        lblVAT.AutoSize = true;
        lblVAT.Font = new Font("Segoe UI", 9F);
        lblVAT.Location = new Point(14, 98);
        lblVAT.Text = "Thuế VAT (%):";

        // nudTyLeVAT
        nudTyLeVAT.DecimalPlaces = 2;
        nudTyLeVAT.Font = new Font("Segoe UI", 9.5F);
        nudTyLeVAT.Location = new Point(120, 94);
        nudTyLeVAT.Maximum = new decimal([100, 0, 0, 0]);
        nudTyLeVAT.Size = new Size(80, 25);
        nudTyLeVAT.Value = new decimal([5, 0, 0, 0]);

        // lblBVMT
        lblBVMT.AutoSize = true;
        lblBVMT.Font = new Font("Segoe UI", 9F);
        lblBVMT.Location = new Point(216, 98);
        lblBVMT.Text = "Phí BVMT (%):";

        // nudTyLeBVMT
        nudTyLeBVMT.DecimalPlaces = 2;
        nudTyLeBVMT.Font = new Font("Segoe UI", 9.5F);
        nudTyLeBVMT.Location = new Point(312, 94);
        nudTyLeBVMT.Maximum = new decimal([100, 0, 0, 0]);
        nudTyLeBVMT.Size = new Size(86, 25);
        nudTyLeBVMT.Value = new decimal([10, 0, 0, 0]);

        // lblGhiChu
        lblGhiChu.AutoSize = true;
        lblGhiChu.Font = new Font("Segoe UI", 9F);
        lblGhiChu.Location = new Point(14, 134);
        lblGhiChu.Text = "Ghi chú:";

        // txtGhiChu
        txtGhiChu.Font = new Font("Segoe UI", 9.5F);
        txtGhiChu.Location = new Point(120, 130);
        txtGhiChu.Size = new Size(278, 25);

        // chkApDungNgay
        chkApDungNgay.AutoSize = true;
        chkApDungNgay.Checked = true;
        chkApDungNgay.Font = new Font("Segoe UI", 9F);
        chkApDungNgay.Location = new Point(120, 164);
        chkApDungNgay.Text = "Kích hoạt áp dụng ngay sau khi tạo";

        // btnSoanMoi
        btnSoanMoi.Location = new Point(14, 198);
        btnSoanMoi.Size = new Size(165, 38);
        btnSoanMoi.Text = "📝 Soạn bộ bậc mới";
        btnSoanMoi.Click += btnSoanMoi_Click;

        // btnTaoBangGia
        btnTaoBangGia.Location = new Point(188, 198);
        btnTaoBangGia.Size = new Size(210, 38);
        btnTaoBangGia.Text = "+ Lưu tạo Bảng giá mới";
        btnTaoBangGia.Click += btnTaoBangGia_Click;

        // pnlBangGiaList
        pnlBangGiaList.BackColor = Color.White;
        pnlBangGiaList.Controls.Add(dgvBangGia);
        pnlBangGiaList.Controls.Add(btnXoaBangGia);
        pnlBangGiaList.Controls.Add(btnKichHoat);
        pnlBangGiaList.Controls.Add(lblDsBangGia);
        pnlBangGiaList.Dock = DockStyle.Fill;
        pnlBangGiaList.Padding = new Padding(10, 42, 10, 10);

        // lblDsBangGia
        lblDsBangGia.AutoSize = true;
        lblDsBangGia.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblDsBangGia.ForeColor = Color.FromArgb(15, 23, 42);
        lblDsBangGia.Location = new Point(12, 11);
        lblDsBangGia.Text = "DANH SÁCH BIỂU GIÁ NƯỚC";

        // btnXoaBangGia
        btnXoaBangGia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnXoaBangGia.Location = new Point(268, 7);
        btnXoaBangGia.Size = new Size(138, 30);
        btnXoaBangGia.Text = "🗑 Xóa bảng giá";
        btnXoaBangGia.Click += btnXoaBangGia_Click;

        // btnKichHoat
        btnKichHoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKichHoat.Location = new Point(414, 7);
        btnKichHoat.Size = new Size(190, 30);
        btnKichHoat.Text = "✓ Kích hoạt áp dụng";
        btnKichHoat.Click += btnKichHoat_Click;

        // dgvBangGia
        dgvBangGia.Dock = DockStyle.Fill;
        dgvBangGia.SelectionChanged += dgvBangGia_SelectionChanged;

        // pnlBottom
        pnlBottom.BackColor = Color.FromArgb(241, 245, 249);
        pnlBottom.Controls.Add(dgvChiTietBac);
        pnlBottom.Controls.Add(pnlBottomHeader);
        pnlBottom.Dock = DockStyle.Fill;
        pnlBottom.Padding = new Padding(12, 6, 12, 12);

        // pnlBottomHeader
        pnlBottomHeader.BackColor = Color.White;
        pnlBottomHeader.Controls.Add(btnLuuDonGia);
        pnlBottomHeader.Controls.Add(lblGhiChuSuaGia);
        pnlBottomHeader.Controls.Add(lblChiTietTitle);
        pnlBottomHeader.Dock = DockStyle.Top;
        pnlBottomHeader.Height = 48;

        // lblChiTietTitle
        lblChiTietTitle.AutoSize = true;
        lblChiTietTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblChiTietTitle.ForeColor = Color.FromArgb(30, 58, 138);
        lblChiTietTitle.Location = new Point(12, 13);
        lblChiTietTitle.Text = "CHI TIẾT BẬC THANG & ĐƠN GIÁ (VNĐ/m³)";

        // lblGhiChuSuaGia
        lblGhiChuSuaGia.AutoSize = true;
        lblGhiChuSuaGia.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblGhiChuSuaGia.ForeColor = Color.FromArgb(100, 116, 139);
        lblGhiChuSuaGia.Location = new Point(345, 15);
        lblGhiChuSuaGia.Text = "(Nhấp đúp cột Đơn giá để chỉnh sửa)";

        // btnLuuDonGia
        btnLuuDonGia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLuuDonGia.Location = new Point(825, 8);
        btnLuuDonGia.Size = new Size(195, 32);
        btnLuuDonGia.Text = "💾 Lưu cập nhật Đơn giá";
        btnLuuDonGia.Click += btnLuuDonGia_Click;

        // dgvChiTietBac
        dgvChiTietBac.Dock = DockStyle.Fill;

        // frmBangGia
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 640);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Name = "frmBangGia";
        Text = "Quản lý Bảng giá nước & Chi tiết bậc thang";
        Load += frmBangGia_Load;
        pnlTop.ResumeLayout(false);
        grpTaoMoi.ResumeLayout(false);
        grpTaoMoi.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudTyLeVAT).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTyLeBVMT).EndInit();
        pnlBangGiaList.ResumeLayout(false);
        pnlBangGiaList.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBangGia).EndInit();
        pnlBottom.ResumeLayout(false);
        pnlBottomHeader.ResumeLayout(false);
        pnlBottomHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietBac).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private GroupBox grpTaoMoi;
    private Label lblTen;
    private TextBox txtTenBangGia;
    private Label lblHieuLuc;
    private DateTimePicker dtpNgayHieuLuc;
    private Label lblVAT;
    private NumericUpDown nudTyLeVAT;
    private Label lblBVMT;
    private NumericUpDown nudTyLeBVMT;
    private Label lblGhiChu;
    private TextBox txtGhiChu;
    private CheckBox chkApDungNgay;
    private Button btnSoanMoi;
    private Button btnTaoBangGia;
    private Panel pnlBangGiaList;
    private Label lblDsBangGia;
    private Button btnXoaBangGia;
    private Button btnKichHoat;
    private DataGridView dgvBangGia;
    private Panel pnlBottom;
    private Panel pnlBottomHeader;
    private Label lblChiTietTitle;
    private Label lblGhiChuSuaGia;
    private Button btnLuuDonGia;
    private DataGridView dgvChiTietBac;
}
