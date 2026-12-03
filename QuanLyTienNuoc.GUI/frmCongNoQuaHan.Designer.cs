namespace QuanLyTienNuoc.GUI;

partial class frmCongNoQuaHan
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
        lblTuyen = new Label();
        cboTuyen = new ComboBox();
        lblMinNgay = new Label();
        nudMinNgayQuaHan = new NumericUpDown();
        lblNgayUnit = new Label();
        txtTuKhoa = new TextBox();
        btnLoc = new Button();
        btnInDanhSachNhacNo = new Button();
        pnlAlert = new Panel();
        lblThongKeQuaHan = new Label();
        pnlCenter = new Panel();
        dgvQuaHan = new DataGridView();
        pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudMinNgayQuaHan).BeginInit();
        pnlAlert.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvQuaHan).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnInDanhSachNhacNo);
        pnlFilter.Controls.Add(btnLoc);
        pnlFilter.Controls.Add(txtTuKhoa);
        pnlFilter.Controls.Add(lblNgayUnit);
        pnlFilter.Controls.Add(nudMinNgayQuaHan);
        pnlFilter.Controls.Add(lblMinNgay);
        pnlFilter.Controls.Add(cboTuyen);
        pnlFilter.Controls.Add(lblTuyen);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 64;

        // lblTuyen
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTuyen.Location = new Point(14, 21);
        lblTuyen.Text = "Tuyến đọc:";

        // cboTuyen
        cboTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTuyen.Font = new Font("Segoe UI", 9.5F);
        cboTuyen.Location = new Point(92, 17);
        cboTuyen.Size = new Size(220, 25);
        cboTuyen.SelectedIndexChanged += Filter_Changed;

        // lblMinNgay
        lblMinNgay.AutoSize = true;
        lblMinNgay.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblMinNgay.Location = new Point(326, 21);
        lblMinNgay.Text = "Quá hạn tối thiểu:";

        // nudMinNgayQuaHan
        nudMinNgayQuaHan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        nudMinNgayQuaHan.Location = new Point(448, 17);
        nudMinNgayQuaHan.Maximum = new decimal([3650, 0, 0, 0]);
        nudMinNgayQuaHan.Minimum = new decimal([1, 0, 0, 0]);
        nudMinNgayQuaHan.Size = new Size(72, 25);
        nudMinNgayQuaHan.Value = new decimal([1, 0, 0, 0]);
        nudMinNgayQuaHan.ValueChanged += Filter_Changed;

        // lblNgayUnit
        lblNgayUnit.AutoSize = true;
        lblNgayUnit.Font = new Font("Segoe UI", 9.5F);
        lblNgayUnit.Location = new Point(525, 21);
        lblNgayUnit.Text = "ngày";

        // txtTuKhoa
        txtTuKhoa.Font = new Font("Segoe UI", 9.5F);
        txtTuKhoa.Location = new Point(572, 17);
        txtTuKhoa.PlaceholderText = "Mã KH, Tên KH, SĐT...";
        txtTuKhoa.Size = new Size(185, 25);
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;

        // btnLoc
        btnLoc.Location = new Point(766, 15);
        btnLoc.Size = new Size(88, 32);
        btnLoc.Text = "Lọc nợ";
        btnLoc.Click += btnLoc_Click;

        // btnInDanhSachNhacNo
        btnInDanhSachNhacNo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnInDanhSachNhacNo.Location = new Point(868, 13);
        btnInDanhSachNhacNo.Size = new Size(262, 38);
        btnInDanhSachNhacNo.Text = "🖨️ In DS Nhắc nợ / Ngừng cấp nước";
        btnInDanhSachNhacNo.Click += btnInDanhSachNhacNo_Click;

        // pnlAlert
        pnlAlert.BackColor = Color.FromArgb(254, 226, 226);
        pnlAlert.Controls.Add(lblThongKeQuaHan);
        pnlAlert.Dock = DockStyle.Top;
        pnlAlert.Height = 38;
        pnlAlert.Padding = new Padding(14, 0, 14, 0);

        // lblThongKeQuaHan
        lblThongKeQuaHan.Dock = DockStyle.Fill;
        lblThongKeQuaHan.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblThongKeQuaHan.ForeColor = Color.FromArgb(153, 27, 27);
        lblThongKeQuaHan.Text = "Tổng hợp nợ quá hạn: 0 hóa đơn | Tổng tiền quá hạn: 0 VNĐ";
        lblThongKeQuaHan.TextAlign = ContentAlignment.MiddleLeft;

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvQuaHan);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12);

        // dgvQuaHan
        dgvQuaHan.Dock = DockStyle.Fill;
        dgvQuaHan.CellDoubleClick += dgvQuaHan_CellDoubleClick;
        dgvQuaHan.CellFormatting += dgvQuaHan_CellFormatting;

        // frmCongNoQuaHan
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1145, 625);
        Controls.Add(pnlCenter);
        Controls.Add(pnlAlert);
        Controls.Add(pnlFilter);
        Name = "frmCongNoQuaHan";
        Text = "Danh sách Công nợ Quá hạn & Nhắc nợ";
        Load += frmCongNoQuaHan_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudMinNgayQuaHan).EndInit();
        pnlAlert.ResumeLayout(false);
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvQuaHan).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblTuyen;
    private ComboBox cboTuyen;
    private Label lblMinNgay;
    private NumericUpDown nudMinNgayQuaHan;
    private Label lblNgayUnit;
    private TextBox txtTuKhoa;
    private Button btnLoc;
    private Button btnInDanhSachNhacNo;
    private Panel pnlAlert;
    private Label lblThongKeQuaHan;
    private Panel pnlCenter;
    private DataGridView dgvQuaHan;
}
