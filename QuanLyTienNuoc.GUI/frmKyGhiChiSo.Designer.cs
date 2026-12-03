namespace QuanLyTienNuoc.GUI;

partial class frmKyGhiChiSo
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
        pnlRight = new Panel();
        lblFormTitle = new Label();
        lblThang = new Label();
        nudThang = new NumericUpDown();
        lblNam = new Label();
        nudNam = new NumericUpDown();
        lblMaKy = new Label();
        txtMaKy = new TextBox();
        lblNgayBD = new Label();
        dtpNgayBatDau = new DateTimePicker();
        lblNgayKT = new Label();
        dtpNgayKetThuc = new DateTimePicker();
        lblHanTT = new Label();
        dtpHanThanhToan = new DateTimePicker();
        lblTrangThaiBadge = new Label();
        btnDeXuatMoi = new Button();
        btnMoKyMoi = new Button();
        btnCapNhat = new Button();
        btnChotKy = new Button();
        pnlGridWrap = new Panel();
        pnlHeaderGrid = new Panel();
        lblListTitle = new Label();
        btnTaiLai = new Button();
        dgvKyGhi = new DataGridView();
        lblTongSo = new Label();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudThang).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudNam).BeginInit();
        pnlGridWrap.SuspendLayout();
        pnlHeaderGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKyGhi).BeginInit();
        SuspendLayout();

        // pnlRight
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnChotKy);
        pnlRight.Controls.Add(btnCapNhat);
        pnlRight.Controls.Add(btnMoKyMoi);
        pnlRight.Controls.Add(btnDeXuatMoi);
        pnlRight.Controls.Add(lblTrangThaiBadge);
        pnlRight.Controls.Add(dtpHanThanhToan);
        pnlRight.Controls.Add(lblHanTT);
        pnlRight.Controls.Add(dtpNgayKetThuc);
        pnlRight.Controls.Add(lblNgayKT);
        pnlRight.Controls.Add(dtpNgayBatDau);
        pnlRight.Controls.Add(lblNgayBD);
        pnlRight.Controls.Add(txtMaKy);
        pnlRight.Controls.Add(lblMaKy);
        pnlRight.Controls.Add(nudNam);
        pnlRight.Controls.Add(lblNam);
        pnlRight.Controls.Add(nudThang);
        pnlRight.Controls.Add(lblThang);
        pnlRight.Controls.Add(lblFormTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 365;

        // lblFormTitle
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFormTitle.Location = new Point(20, 18);
        lblFormTitle.Text = "THÔNG TIN KỲ GHI CHỈ SỐ";

        // lblThang
        lblThang.AutoSize = true;
        lblThang.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblThang.Location = new Point(20, 56);
        lblThang.Text = "Tháng (*)";

        // nudThang
        nudThang.Font = new Font("Segoe UI", 10F);
        nudThang.Location = new Point(20, 76);
        nudThang.Maximum = new decimal([12, 0, 0, 0]);
        nudThang.Minimum = new decimal([1, 0, 0, 0]);
        nudThang.Size = new Size(90, 25);
        nudThang.Value = new decimal([12, 0, 0, 0]);
        nudThang.ValueChanged += ThangNam_ValueChanged;

        // lblNam
        lblNam.AutoSize = true;
        lblNam.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNam.Location = new Point(124, 56);
        lblNam.Text = "Năm (*)";

        // nudNam
        nudNam.Font = new Font("Segoe UI", 10F);
        nudNam.Location = new Point(124, 76);
        nudNam.Maximum = new decimal([2100, 0, 0, 0]);
        nudNam.Minimum = new decimal([2020, 0, 0, 0]);
        nudNam.Size = new Size(100, 25);
        nudNam.Value = new decimal([2026, 0, 0, 0]);
        nudNam.ValueChanged += ThangNam_ValueChanged;

        // lblMaKy
        lblMaKy.AutoSize = true;
        lblMaKy.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblMaKy.Location = new Point(238, 56);
        lblMaKy.Text = "Mã kỳ (YYYY-MM)";

        // txtMaKy
        txtMaKy.BackColor = Color.FromArgb(241, 245, 249);
        txtMaKy.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
        txtMaKy.ForeColor = Color.FromArgb(2, 132, 199);
        txtMaKy.Location = new Point(238, 76);
        txtMaKy.ReadOnly = true;
        txtMaKy.Size = new Size(106, 25);
        txtMaKy.TextAlign = HorizontalAlignment.Center;

        // lblNgayBD
        lblNgayBD.AutoSize = true;
        lblNgayBD.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNgayBD.Location = new Point(20, 116);
        lblNgayBD.Text = "Ngày bắt đầu kỳ (*)";

        // dtpNgayBatDau
        dtpNgayBatDau.CustomFormat = "dd/MM/yyyy";
        dtpNgayBatDau.Font = new Font("Segoe UI", 9.5F);
        dtpNgayBatDau.Format = DateTimePickerFormat.Custom;
        dtpNgayBatDau.Location = new Point(20, 136);
        dtpNgayBatDau.Size = new Size(324, 25);

        // lblNgayKT
        lblNgayKT.AutoSize = true;
        lblNgayKT.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNgayKT.Location = new Point(20, 172);
        lblNgayKT.Text = "Ngày kết thúc kỳ (*)";

        // dtpNgayKetThuc
        dtpNgayKetThuc.CustomFormat = "dd/MM/yyyy";
        dtpNgayKetThuc.Font = new Font("Segoe UI", 9.5F);
        dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;
        dtpNgayKetThuc.Location = new Point(20, 192);
        dtpNgayKetThuc.Size = new Size(324, 25);

        // lblHanTT
        lblHanTT.AutoSize = true;
        lblHanTT.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblHanTT.Location = new Point(20, 228);
        lblHanTT.Text = "Hạn thanh toán hóa đơn (*)";

        // dtpHanThanhToan
        dtpHanThanhToan.CustomFormat = "dd/MM/yyyy";
        dtpHanThanhToan.Font = new Font("Segoe UI", 9.5F);
        dtpHanThanhToan.Format = DateTimePickerFormat.Custom;
        dtpHanThanhToan.Location = new Point(20, 248);
        dtpHanThanhToan.Size = new Size(324, 25);

        // lblTrangThaiBadge
        lblTrangThaiBadge.BackColor = Color.FromArgb(241, 245, 249);
        lblTrangThaiBadge.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTrangThaiBadge.ForeColor = Color.FromArgb(22, 163, 74);
        lblTrangThaiBadge.Location = new Point(20, 288);
        lblTrangThaiBadge.Size = new Size(324, 32);
        lblTrangThaiBadge.Text = "Trạng thái: Đang mở";
        lblTrangThaiBadge.TextAlign = ContentAlignment.MiddleCenter;

        // btnDeXuatMoi
        btnDeXuatMoi.Location = new Point(20, 336);
        btnDeXuatMoi.Size = new Size(156, 38);
        btnDeXuatMoi.Text = "Đề xuất kỳ kế tiếp";
        btnDeXuatMoi.Click += btnDeXuatMoi_Click;

        // btnMoKyMoi
        btnMoKyMoi.Location = new Point(188, 336);
        btnMoKyMoi.Size = new Size(156, 38);
        btnMoKyMoi.Text = "+ Mở kỳ ghi số mới";
        btnMoKyMoi.Click += btnMoKyMoi_Click;

        // btnCapNhat
        btnCapNhat.Location = new Point(20, 384);
        btnCapNhat.Size = new Size(324, 38);
        btnCapNhat.Text = "Lưu cập nhật ngày / hạn thanh toán";
        btnCapNhat.Click += btnCapNhat_Click;

        // btnChotKy
        btnChotKy.Location = new Point(20, 432);
        btnChotKy.Size = new Size(324, 42);
        btnChotKy.Text = "🔒 Chốt sổ kỳ đang chọn (DaChot)";
        btnChotKy.Click += btnChotKy_Click;

        // pnlGridWrap
        pnlGridWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlGridWrap.Controls.Add(dgvKyGhi);
        pnlGridWrap.Controls.Add(lblTongSo);
        pnlGridWrap.Controls.Add(pnlHeaderGrid);
        pnlGridWrap.Dock = DockStyle.Fill;
        pnlGridWrap.Padding = new Padding(12);

        // pnlHeaderGrid
        pnlHeaderGrid.BackColor = Color.White;
        pnlHeaderGrid.Controls.Add(btnTaiLai);
        pnlHeaderGrid.Controls.Add(lblListTitle);
        pnlHeaderGrid.Dock = DockStyle.Top;
        pnlHeaderGrid.Height = 48;

        // lblListTitle
        lblListTitle.AutoSize = true;
        lblListTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblListTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblListTitle.Location = new Point(14, 13);
        lblListTitle.Text = "DANH SÁCH CÁC KỲ GHI CHỈ SỐ NƯỚC";

        // btnTaiLai
        btnTaiLai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTaiLai.Location = new Point(565, 9);
        btnTaiLai.Size = new Size(96, 30);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // dgvKyGhi
        dgvKyGhi.Dock = DockStyle.Fill;
        dgvKyGhi.SelectionChanged += dgvKyGhi_SelectionChanged;
        dgvKyGhi.CellFormatting += dgvKyGhi_CellFormatting;

        // lblTongSo
        lblTongSo.Dock = DockStyle.Bottom;
        lblTongSo.Font = new Font("Segoe UI", 9F);
        lblTongSo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongSo.Height = 26;
        lblTongSo.Text = "Tổng số: 0 kỳ ghi chỉ số";
        lblTongSo.TextAlign = ContentAlignment.BottomLeft;

        // frmKyGhiChiSo
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 620);
        Controls.Add(pnlGridWrap);
        Controls.Add(pnlRight);
        Name = "frmKyGhiChiSo";
        Text = "Quản lý Kỳ ghi chỉ số hàng tháng";
        Load += frmKyGhiChiSo_Load;
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudThang).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudNam).EndInit();
        pnlGridWrap.ResumeLayout(false);
        pnlHeaderGrid.ResumeLayout(false);
        pnlHeaderGrid.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKyGhi).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlRight;
    private Label lblFormTitle;
    private Label lblThang;
    private NumericUpDown nudThang;
    private Label lblNam;
    private NumericUpDown nudNam;
    private Label lblMaKy;
    private TextBox txtMaKy;
    private Label lblNgayBD;
    private DateTimePicker dtpNgayBatDau;
    private Label lblNgayKT;
    private DateTimePicker dtpNgayKetThuc;
    private Label lblHanTT;
    private DateTimePicker dtpHanThanhToan;
    private Label lblTrangThaiBadge;
    private Button btnDeXuatMoi;
    private Button btnMoKyMoi;
    private Button btnCapNhat;
    private Button btnChotKy;
    private Panel pnlGridWrap;
    private Panel pnlHeaderGrid;
    private Label lblListTitle;
    private Button btnTaiLai;
    private DataGridView dgvKyGhi;
    private Label lblTongSo;
}
