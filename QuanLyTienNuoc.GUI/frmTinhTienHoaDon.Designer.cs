namespace QuanLyTienNuoc.GUI;

partial class frmTinhTienHoaDon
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
        lblKy = new Label();
        cboKy = new ComboBox();
        lblTuyen = new Label();
        cboTuyen = new ComboBox();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        txtTuKhoa = new TextBox();
        btnTimKiem = new Button();
        btnPhatHanhHangLoat = new Button();
        pnlSummary = new Panel();
        lblThongKeKy = new Label();
        pnlBottom = new Panel();
        btnXemChiTiet = new Button();
        btnXuatExcel = new Button();
        lblLyDoHuy = new Label();
        txtLyDoHuy = new TextBox();
        btnHuyHoaDon = new Button();
        pnlCenter = new Panel();
        dgvHoaDon = new DataGridView();
        pnlTop.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlBottom.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.White;
        pnlTop.Controls.Add(btnPhatHanhHangLoat);
        pnlTop.Controls.Add(btnTimKiem);
        pnlTop.Controls.Add(txtTuKhoa);
        pnlTop.Controls.Add(cboTrangThai);
        pnlTop.Controls.Add(lblTrangThai);
        pnlTop.Controls.Add(cboTuyen);
        pnlTop.Controls.Add(lblTuyen);
        pnlTop.Controls.Add(cboKy);
        pnlTop.Controls.Add(lblKy);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 64;

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblKy.Location = new Point(12, 21);
        lblKy.Text = "Kỳ:";

        // cboKy
        cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKy.Font = new Font("Segoe UI", 9.5F);
        cboKy.Location = new Point(42, 17);
        cboKy.Size = new Size(105, 25);
        cboKy.SelectedIndexChanged += Filter_Changed;

        // lblTuyen
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI", 9.5F);
        lblTuyen.Location = new Point(156, 21);
        lblTuyen.Text = "Tuyến:";

        // cboTuyen
        cboTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTuyen.Font = new Font("Segoe UI", 9.5F);
        cboTuyen.Location = new Point(204, 17);
        cboTuyen.Size = new Size(160, 25);
        cboTuyen.SelectedIndexChanged += Filter_Changed;

        // lblTrangThai
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F);
        lblTrangThai.Location = new Point(374, 21);
        lblTrangThai.Text = "TT:";

        // cboTrangThai
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboTrangThai.Location = new Point(400, 17);
        cboTrangThai.Size = new Size(125, 25);
        cboTrangThai.SelectedIndexChanged += Filter_Changed;

        // txtTuKhoa
        txtTuKhoa.Font = new Font("Segoe UI", 9.5F);
        txtTuKhoa.Location = new Point(536, 17);
        txtTuKhoa.PlaceholderText = "Mã HĐ, Mã KH, Tên KH...";
        txtTuKhoa.Size = new Size(175, 25);
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;

        // btnTimKiem
        btnTimKiem.Location = new Point(720, 15);
        btnTimKiem.Size = new Size(76, 32);
        btnTimKiem.Text = "Lọc";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnPhatHanhHangLoat
        btnPhatHanhHangLoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPhatHanhHangLoat.Location = new Point(808, 13);
        btnPhatHanhHangLoat.Size = new Size(320, 38);
        btnPhatHanhHangLoat.Text = "⚡ Tính tiền & Phát hành HĐ hàng loạt";
        btnPhatHanhHangLoat.Click += btnPhatHanhHangLoat_Click;

        // pnlSummary
        pnlSummary.BackColor = Color.FromArgb(224, 242, 254);
        pnlSummary.Controls.Add(lblThongKeKy);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Height = 36;
        pnlSummary.Padding = new Padding(14, 0, 14, 0);

        // lblThongKeKy
        lblThongKeKy.Dock = DockStyle.Fill;
        lblThongKeKy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblThongKeKy.ForeColor = Color.FromArgb(12, 74, 110);
        lblThongKeKy.Text = "Đang tải thống kê kỳ...";
        lblThongKeKy.TextAlign = ContentAlignment.MiddleLeft;

        // pnlBottom
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(btnHuyHoaDon);
        pnlBottom.Controls.Add(txtLyDoHuy);
        pnlBottom.Controls.Add(lblLyDoHuy);
        pnlBottom.Controls.Add(btnXuatExcel);
        pnlBottom.Controls.Add(btnXemChiTiet);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Height = 62;

        // btnXemChiTiet
        btnXemChiTiet.Location = new Point(14, 12);
        btnXemChiTiet.Size = new Size(215, 38);
        btnXemChiTiet.Text = "🔍 Xem chi tiết & In HĐ";
        btnXemChiTiet.Click += btnXemChiTiet_Click;

        // btnXuatExcel
        btnXuatExcel.Location = new Point(236, 12);
        btnXuatExcel.Size = new Size(165, 38);
        btnXuatExcel.Text = "📥 Xuất Excel (.csv)";
        btnXuatExcel.Click += btnXuatExcel_Click;

        // lblLyDoHuy
        lblLyDoHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLyDoHuy.AutoSize = true;
        lblLyDoHuy.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblLyDoHuy.Location = new Point(455, 21);
        lblLyDoHuy.Text = "Lý do hủy HĐ:";

        // txtLyDoHuy
        txtLyDoHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtLyDoHuy.Font = new Font("Segoe UI", 9.5F);
        txtLyDoHuy.Location = new Point(552, 18);
        txtLyDoHuy.PlaceholderText = "Nhập lý do hủy (chỉ áp dụng cho HĐ Chưa thu)...";
        txtLyDoHuy.Size = new Size(375, 25);

        // btnHuyHoaDon
        btnHuyHoaDon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHuyHoaDon.Location = new Point(938, 12);
        btnHuyHoaDon.Size = new Size(190, 38);
        btnHuyHoaDon.Text = "✖ Hủy hóa đơn (Chưa thu)";
        btnHuyHoaDon.Click += btnHuyHoaDon_Click;

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvHoaDon);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12);

        // dgvHoaDon
        dgvHoaDon.Dock = DockStyle.Fill;
        dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
        dgvHoaDon.CellDoubleClick += dgvHoaDon_CellDoubleClick;
        dgvHoaDon.CellFormatting += dgvHoaDon_CellFormatting;

        // frmTinhTienHoaDon
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1145, 635);
        Controls.Add(pnlCenter);
        Controls.Add(pnlBottom);
        Controls.Add(pnlSummary);
        Controls.Add(pnlTop);
        KeyPreview = true;
        Name = "frmTinhTienHoaDon";
        Text = "Tính tiền - Phát hành & Quản lý Hóa đơn";
        Load += frmTinhTienHoaDon_Load;
        KeyDown += frmTinhTienHoaDon_KeyDown;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlSummary.ResumeLayout(false);
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblKy;
    private ComboBox cboKy;
    private Label lblTuyen;
    private ComboBox cboTuyen;
    private Label lblTrangThai;
    private ComboBox cboTrangThai;
    private TextBox txtTuKhoa;
    private Button btnTimKiem;
    private Button btnPhatHanhHangLoat;
    private Panel pnlSummary;
    private Label lblThongKeKy;
    private Panel pnlBottom;
    private Button btnXemChiTiet;
    private Button btnXuatExcel;
    private Label lblLyDoHuy;
    private TextBox txtLyDoHuy;
    private Button btnHuyHoaDon;
    private Panel pnlCenter;
    private DataGridView dgvHoaDon;
}
