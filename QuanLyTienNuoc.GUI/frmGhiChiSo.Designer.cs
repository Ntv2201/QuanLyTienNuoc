namespace QuanLyTienNuoc.GUI;

partial class frmGhiChiSo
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
        cboKyDangMo = new ComboBox();
        lblTuyen = new Label();
        cboTuyenPhanCong = new ComboBox();
        btnTaiDanhSach = new Button();
        chkTuDongLuuEnter = new CheckBox();
        btnInSoGhi = new Button();
        btnLuuToanTuyen = new Button();
        pnlCenter = new Panel();
        dgvGhiSo = new DataGridView();
        pnlFooter = new Panel();
        lblHuongDan = new Label();
        lblThongKe = new Label();
        pnlTop.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGhiSo).BeginInit();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.White;
        pnlTop.Controls.Add(btnLuuToanTuyen);
        pnlTop.Controls.Add(btnInSoGhi);
        pnlTop.Controls.Add(chkTuDongLuuEnter);
        pnlTop.Controls.Add(btnTaiDanhSach);
        pnlTop.Controls.Add(cboTuyenPhanCong);
        pnlTop.Controls.Add(lblTuyen);
        pnlTop.Controls.Add(cboKyDangMo);
        pnlTop.Controls.Add(lblKy);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 66;

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblKy.Location = new Point(14, 22);
        lblKy.Text = "Kỳ đang mở:";

        // cboKyDangMo
        cboKyDangMo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKyDangMo.Font = new Font("Segoe UI", 9.5F);
        cboKyDangMo.Location = new Point(102, 18);
        cboKyDangMo.Size = new Size(125, 25);
        cboKyDangMo.SelectedIndexChanged += BoLoc_Changed;

        // lblTuyen
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTuyen.Location = new Point(240, 22);
        lblTuyen.Text = "Tuyến phân công:";

        // cboTuyenPhanCong
        cboTuyenPhanCong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTuyenPhanCong.Font = new Font("Segoe UI", 9.5F);
        cboTuyenPhanCong.Location = new Point(358, 18);
        cboTuyenPhanCong.Size = new Size(195, 25);
        cboTuyenPhanCong.SelectedIndexChanged += BoLoc_Changed;

        // btnTaiDanhSach
        btnTaiDanhSach.Location = new Point(562, 16);
        btnTaiDanhSach.Size = new Size(88, 32);
        btnTaiDanhSach.Text = "Nạp (F5)";
        btnTaiDanhSach.Click += btnTaiDanhSach_Click;

        // chkTuDongLuuEnter
        chkTuDongLuuEnter.AutoSize = true;
        chkTuDongLuuEnter.Checked = true;
        chkTuDongLuuEnter.Font = new Font("Segoe UI", 9F);
        chkTuDongLuuEnter.ForeColor = Color.FromArgb(21, 128, 61);
        chkTuDongLuuEnter.Location = new Point(660, 22);
        chkTuDongLuuEnter.Text = "Tự lưu khi nhấn Enter";

        // btnInSoGhi
        btnInSoGhi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnInSoGhi.Location = new Point(888, 14);
        btnInSoGhi.Size = new Size(160, 36);
        btnInSoGhi.Text = "🖨️ In sổ ghi (Ctrl+P)";
        btnInSoGhi.Click += btnInSoGhi_Click;

        // btnLuuToanTuyen
        btnLuuToanTuyen.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLuuToanTuyen.Location = new Point(1056, 14);
        btnLuuToanTuyen.Size = new Size(175, 36);
        btnLuuToanTuyen.Text = "💾 Lưu tuyến (Ctrl+S)";
        btnLuuToanTuyen.Click += btnLuuToanTuyen_Click;

        // pnlFooter
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(lblThongKe);
        pnlFooter.Controls.Add(lblHuongDan);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 42;
        pnlFooter.Padding = new Padding(14, 0, 14, 0);

        // lblHuongDan
        lblHuongDan.AutoSize = true;
        lblHuongDan.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblHuongDan.ForeColor = Color.FromArgb(30, 58, 138);
        lblHuongDan.Location = new Point(14, 12);
        lblHuongDan.Text = "💡 Mẹo nhập nhanh: Gõ Chỉ số mới -> nhấn phím [Enter] để tự tính Sản lượng và nhảy thẳng xuống dòng kế tiếp.";

        // lblThongKe
        lblThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblThongKe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblThongKe.ForeColor = Color.FromArgb(15, 23, 42);
        lblThongKe.Location = new Point(830, 11);
        lblThongKe.Size = new Size(400, 22);
        lblThongKe.Text = "Tổng: 0 KH | Đã ghi: 0 | Đã duyệt: 0";
        lblThongKe.TextAlign = ContentAlignment.MiddleRight;

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvGhiSo);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12);

        // dgvGhiSo
        dgvGhiSo.Dock = DockStyle.Fill;
        dgvGhiSo.CellBeginEdit += dgvGhiSo_CellBeginEdit;
        dgvGhiSo.CellEndEdit += dgvGhiSo_CellEndEdit;
        dgvGhiSo.CurrentCellDirtyStateChanged += dgvGhiSo_CurrentCellDirtyStateChanged;
        dgvGhiSo.CellFormatting += dgvGhiSo_CellFormatting;
        dgvGhiSo.DataError += dgvGhiSo_DataError;

        // frmGhiChiSo
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1245, 650);
        Controls.Add(pnlCenter);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTop);
        KeyPreview = true;
        Name = "frmGhiChiSo";
        Text = "Ghi chỉ số đồng hồ nước & In sổ ghi chỉ số";
        Load += frmGhiChiSo_Load;
        KeyDown += frmGhiChiSo_KeyDown;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvGhiSo).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblKy;
    private ComboBox cboKyDangMo;
    private Label lblTuyen;
    private ComboBox cboTuyenPhanCong;
    private Button btnTaiDanhSach;
    private CheckBox chkTuDongLuuEnter;
    private Button btnInSoGhi;
    private Button btnLuuToanTuyen;
    private Panel pnlCenter;
    private DataGridView dgvGhiSo;
    private Panel pnlFooter;
    private Label lblHuongDan;
    private Label lblThongKe;
}
