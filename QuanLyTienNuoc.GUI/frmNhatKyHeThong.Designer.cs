namespace QuanLyTienNuoc.GUI;

partial class frmNhatKyHeThong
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
        chkLocNgay = new CheckBox();
        dtpTuNgay = new DateTimePicker();
        lblDen = new Label();
        dtpDenNgay = new DateTimePicker();
        lblHanhDong = new Label();
        cboHanhDong = new ComboBox();
        lblBang = new Label();
        cboBangTacDong = new ComboBox();
        lblTuKhoa = new Label();
        txtTuKhoa = new TextBox();
        lblGioiHan = new Label();
        cboGioiHan = new ComboBox();
        btnTimKiem = new Button();
        btnLamMoi = new Button();
        pnlBottom = new Panel();
        lblChiTietHeader = new Label();
        txtChiTietLog = new TextBox();
        pnlCenter = new Panel();
        dgvNhatKy = new DataGridView();
        lblTongLog = new Label();
        pnlFilter.SuspendLayout();
        pnlBottom.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvNhatKy).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnLamMoi);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(cboGioiHan);
        pnlFilter.Controls.Add(lblGioiHan);
        pnlFilter.Controls.Add(txtTuKhoa);
        pnlFilter.Controls.Add(lblTuKhoa);
        pnlFilter.Controls.Add(cboBangTacDong);
        pnlFilter.Controls.Add(lblBang);
        pnlFilter.Controls.Add(cboHanhDong);
        pnlFilter.Controls.Add(lblHanhDong);
        pnlFilter.Controls.Add(dtpDenNgay);
        pnlFilter.Controls.Add(lblDen);
        pnlFilter.Controls.Add(dtpTuNgay);
        pnlFilter.Controls.Add(chkLocNgay);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 96;

        // chkLocNgay
        chkLocNgay.AutoSize = true;
        chkLocNgay.Font = new Font("Segoe UI", 9.5F);
        chkLocNgay.Location = new Point(16, 16);
        chkLocNgay.Text = "Từ ngày:";
        chkLocNgay.CheckedChanged += chkLocNgay_CheckedChanged;

        // dtpTuNgay
        dtpTuNgay.Enabled = false;
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
        dtpTuNgay.Location = new Point(98, 13);
        dtpTuNgay.Size = new Size(115, 25);

        // lblDen
        lblDen.AutoSize = true;
        lblDen.Font = new Font("Segoe UI", 9.5F);
        lblDen.Location = new Point(220, 17);
        lblDen.Text = "Đến:";

        // dtpDenNgay
        dtpDenNgay.Enabled = false;
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
        dtpDenNgay.Location = new Point(256, 13);
        dtpDenNgay.Size = new Size(115, 25);

        // lblHanhDong
        lblHanhDong.AutoSize = true;
        lblHanhDong.Font = new Font("Segoe UI", 9.5F);
        lblHanhDong.Location = new Point(390, 17);
        lblHanhDong.Text = "Hành động:";

        // cboHanhDong
        cboHanhDong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHanhDong.Font = new Font("Segoe UI", 9.5F);
        cboHanhDong.Location = new Point(470, 13);
        cboHanhDong.Size = new Size(170, 25);

        // lblBang
        lblBang.AutoSize = true;
        lblBang.Font = new Font("Segoe UI", 9.5F);
        lblBang.Location = new Point(655, 17);
        lblBang.Text = "Bảng CSDL:";

        // cboBangTacDong
        cboBangTacDong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBangTacDong.Font = new Font("Segoe UI", 9.5F);
        cboBangTacDong.Location = new Point(734, 13);
        cboBangTacDong.Size = new Size(165, 25);

        // lblTuKhoa
        lblTuKhoa.AutoSize = true;
        lblTuKhoa.Font = new Font("Segoe UI", 9.5F);
        lblTuKhoa.Location = new Point(16, 56);
        lblTuKhoa.Text = "Từ khóa:";

        // txtTuKhoa
        txtTuKhoa.Font = new Font("Segoe UI", 9.5F);
        txtTuKhoa.Location = new Point(98, 52);
        txtTuKhoa.PlaceholderText = "Tìm theo nội dung chi tiết, mã bản ghi, tên người dùng...";
        txtTuKhoa.Size = new Size(340, 25);
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;

        // lblGioiHan
        lblGioiHan.AutoSize = true;
        lblGioiHan.Font = new Font("Segoe UI", 9.5F);
        lblGioiHan.Location = new Point(455, 56);
        lblGioiHan.Text = "Hiển thị tối đa:";

        // cboGioiHan
        cboGioiHan.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGioiHan.Font = new Font("Segoe UI", 9.5F);
        cboGioiHan.Items.AddRange(["200", "500", "1000", "2000"]);
        cboGioiHan.Location = new Point(555, 52);
        cboGioiHan.Size = new Size(85, 25);

        // btnTimKiem
        btnTimKiem.Location = new Point(660, 49);
        btnTimKiem.Size = new Size(115, 32);
        btnTimKiem.Text = "Tra cứu Log";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnLamMoi
        btnLamMoi.Location = new Point(784, 49);
        btnLamMoi.Size = new Size(115, 32);
        btnLamMoi.Text = "Đặt lại lọc";
        btnLamMoi.Click += btnLamMoi_Click;

        // pnlBottom
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(txtChiTietLog);
        pnlBottom.Controls.Add(lblChiTietHeader);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Height = 100;
        pnlBottom.Padding = new Padding(14, 8, 14, 10);

        // lblChiTietHeader
        lblChiTietHeader.AutoSize = true;
        lblChiTietHeader.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblChiTietHeader.ForeColor = Color.FromArgb(30, 58, 138);
        lblChiTietHeader.Location = new Point(14, 8);
        lblChiTietHeader.Text = "Chi tiết bản ghi Nhật ký đang chọn:";

        // txtChiTietLog
        txtChiTietLog.BackColor = Color.FromArgb(248, 250, 252);
        txtChiTietLog.BorderStyle = BorderStyle.FixedSingle;
        txtChiTietLog.Font = new Font("Segoe UI", 9.5F);
        txtChiTietLog.Location = new Point(14, 32);
        txtChiTietLog.Multiline = true;
        txtChiTietLog.ReadOnly = true;
        txtChiTietLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtChiTietLog.Size = new Size(1010, 56);

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvNhatKy);
        pnlCenter.Controls.Add(lblTongLog);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12);

        // dgvNhatKy
        dgvNhatKy.Dock = DockStyle.Fill;
        dgvNhatKy.SelectionChanged += dgvNhatKy_SelectionChanged;

        // lblTongLog
        lblTongLog.Dock = DockStyle.Bottom;
        lblTongLog.Font = new Font("Segoe UI", 9F);
        lblTongLog.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongLog.Height = 24;
        lblTongLog.Text = "Tổng số: 0 bản ghi nhật ký";
        lblTongLog.TextAlign = ContentAlignment.BottomLeft;

        // frmNhatKyHeThong
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1040, 620);
        Controls.Add(pnlCenter);
        Controls.Add(pnlBottom);
        Controls.Add(pnlFilter);
        Name = "frmNhatKyHeThong";
        Text = "Nhật ký Hệ thống (Audit Log)";
        Load += frmNhatKyHeThong_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvNhatKy).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter = null!;
    private CheckBox chkLocNgay = null!;
    private DateTimePicker dtpTuNgay = null!;
    private Label lblDen = null!;
    private DateTimePicker dtpDenNgay = null!;
    private Label lblHanhDong = null!;
    private ComboBox cboHanhDong = null!;
    private Label lblBang = null!;
    private ComboBox cboBangTacDong = null!;
    private Label lblTuKhoa = null!;
    private TextBox txtTuKhoa = null!;
    private Label lblGioiHan = null!;
    private ComboBox cboGioiHan = null!;
    private Button btnTimKiem = null!;
    private Button btnLamMoi = null!;
    private Panel pnlBottom = null!;
    private Label lblChiTietHeader = null!;
    private TextBox txtChiTietLog = null!;
    private Panel pnlCenter = null!;
    private DataGridView dgvNhatKy = null!;
    private Label lblTongLog = null!;
}
