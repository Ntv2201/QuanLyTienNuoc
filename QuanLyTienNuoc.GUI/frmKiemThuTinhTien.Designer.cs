namespace QuanLyTienNuoc.GUI;

partial class frmKiemThuTinhTien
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
        lblTitle = new Label();
        lblKetQuaBanner = new Label();
        btnChayLai = new Button();
        pnlBottom = new Panel();
        lblLogTitle = new Label();
        txtBaoCaoChiTiet = new TextBox();
        pnlCenter = new Panel();
        dgvKetQua = new DataGridView();
        pnlTop.SuspendLayout();
        pnlBottom.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.White;
        pnlTop.Controls.Add(btnChayLai);
        pnlTop.Controls.Add(lblKetQuaBanner);
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 68;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblTitle.Location = new Point(16, 12);
        lblTitle.Text = "KIỂM THỬ TỰ ĐỘNG THUẬT TOÁN TÍNH SẢN LƯỢNG & BẬC THANG TIỀN NƯỚC";

        // lblKetQuaBanner
        lblKetQuaBanner.AutoSize = true;
        lblKetQuaBanner.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblKetQuaBanner.ForeColor = Color.FromArgb(22, 163, 74);
        lblKetQuaBanner.Location = new Point(18, 39);
        lblKetQuaBanner.Text = "Đang kiểm tra 4 kịch bản chuẩn...";

        // btnChayLai
        btnChayLai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnChayLai.Location = new Point(925, 16);
        btnChayLai.Size = new Size(185, 36);
        btnChayLai.Text = "▶ Chạy lại bộ kiểm thử";
        btnChayLai.Click += btnChayLai_Click;

        // pnlBottom
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(txtBaoCaoChiTiet);
        pnlBottom.Controls.Add(lblLogTitle);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Height = 235;
        pnlBottom.Padding = new Padding(14, 8, 14, 12);

        // lblLogTitle
        lblLogTitle.AutoSize = true;
        lblLogTitle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblLogTitle.ForeColor = Color.FromArgb(30, 58, 138);
        lblLogTitle.Location = new Point(14, 8);
        lblLogTitle.Text = "Nhật ký diễn giải phép tính chi tiết từng bậc:";

        // txtBaoCaoChiTiet
        txtBaoCaoChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtBaoCaoChiTiet.BackColor = Color.FromArgb(248, 250, 252);
        txtBaoCaoChiTiet.BorderStyle = BorderStyle.FixedSingle;
        txtBaoCaoChiTiet.Font = new Font("Consolas", 9.5F);
        txtBaoCaoChiTiet.Location = new Point(14, 34);
        txtBaoCaoChiTiet.Multiline = true;
        txtBaoCaoChiTiet.ReadOnly = true;
        txtBaoCaoChiTiet.ScrollBars = ScrollBars.Vertical;
        txtBaoCaoChiTiet.Size = new Size(1096, 188);

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvKetQua);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12);

        // dgvKetQua
        dgvKetQua.Dock = DockStyle.Fill;
        dgvKetQua.CellFormatting += dgvKetQua_CellFormatting;

        // frmKiemThuTinhTien
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1125, 620);
        Controls.Add(pnlCenter);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Name = "frmKiemThuTinhTien";
        Text = "Kiểm thử Thuật toán TinhTienNuocBLL";
        Load += frmKiemThuTinhTien_Load;
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private Label lblTitle;
    private Label lblKetQuaBanner;
    private Button btnChayLai;
    private Panel pnlBottom;
    private Label lblLogTitle;
    private TextBox txtBaoCaoChiTiet;
    private Panel pnlCenter;
    private DataGridView dgvKetQua;
}
