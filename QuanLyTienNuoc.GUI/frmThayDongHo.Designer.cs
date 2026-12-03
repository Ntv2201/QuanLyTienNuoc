namespace QuanLyTienNuoc.GUI;

partial class frmThayDongHo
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
        grpBienBan = new GroupBox();
        lblKy = new Label();
        cboKyGhiChiSo = new ComboBox();
        lblKH = new Label();
        cboKhachHang = new ComboBox();
        lblDongHoCu = new Label();
        txtDongHoCuInfo = new TextBox();
        lblChiSoChotCu = new Label();
        nudChiSoChotCu = new NumericUpDown();
        lblSeriMoi = new Label();
        txtSoSeriMoi = new TextBox();
        lblSoChuSoMoi = new Label();
        cboSoChuSoMoi = new ComboBox();
        lblChiSoDauMoi = new Label();
        nudChiSoDauMoi = new NumericUpDown();
        lblNgayThay = new Label();
        dtpNgayThay = new DateTimePicker();
        lblLyDo = new Label();
        txtLyDo = new TextBox();
        btnLapBienBan = new Button();
        btnLamMoi = new Button();
        pnlBottom = new Panel();
        pnlHistoryHeader = new Panel();
        lblHistoryTitle = new Label();
        lblLocKy = new Label();
        cboLocKy = new ComboBox();
        txtTimLichSu = new TextBox();
        btnTimLichSu = new Button();
        btnTaiLai = new Button();
        dgvLichSu = new DataGridView();
        lblTongBienBan = new Label();
        pnlTop.SuspendLayout();
        grpBienBan.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoChotCu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudChiSoDauMoi).BeginInit();
        pnlBottom.SuspendLayout();
        pnlHistoryHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.FromArgb(241, 245, 249);
        pnlTop.Controls.Add(grpBienBan);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 258;
        pnlTop.Padding = new Padding(12, 10, 12, 6);

        // grpBienBan
        grpBienBan.BackColor = Color.White;
        grpBienBan.Controls.Add(btnLamMoi);
        grpBienBan.Controls.Add(btnLapBienBan);
        grpBienBan.Controls.Add(txtLyDo);
        grpBienBan.Controls.Add(lblLyDo);
        grpBienBan.Controls.Add(dtpNgayThay);
        grpBienBan.Controls.Add(lblNgayThay);
        grpBienBan.Controls.Add(nudChiSoDauMoi);
        grpBienBan.Controls.Add(lblChiSoDauMoi);
        grpBienBan.Controls.Add(cboSoChuSoMoi);
        grpBienBan.Controls.Add(lblSoChuSoMoi);
        grpBienBan.Controls.Add(txtSoSeriMoi);
        grpBienBan.Controls.Add(lblSeriMoi);
        grpBienBan.Controls.Add(nudChiSoChotCu);
        grpBienBan.Controls.Add(lblChiSoChotCu);
        grpBienBan.Controls.Add(txtDongHoCuInfo);
        grpBienBan.Controls.Add(lblDongHoCu);
        grpBienBan.Controls.Add(cboKhachHang);
        grpBienBan.Controls.Add(lblKH);
        grpBienBan.Controls.Add(cboKyGhiChiSo);
        grpBienBan.Controls.Add(lblKy);
        grpBienBan.Dock = DockStyle.Fill;
        grpBienBan.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        grpBienBan.Text = "LẬP BIÊN BẢN THAY ĐỒNG HỒ GIỮA KỲ (GIAO DỊCH NGUYÊN TỬ SQL TRANSACTION)";

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI", 9.5F);
        lblKy.Location = new Point(18, 34);
        lblKy.Text = "Kỳ đang mở (*):";

        // cboKyGhiChiSo
        cboKyGhiChiSo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKyGhiChiSo.Font = new Font("Segoe UI", 9.5F);
        cboKyGhiChiSo.Location = new Point(145, 30);
        cboKyGhiChiSo.Size = new Size(160, 25);

        // lblKH
        lblKH.AutoSize = true;
        lblKH.Font = new Font("Segoe UI", 9.5F);
        lblKH.Location = new Point(18, 70);
        lblKH.Text = "Khách hàng (*):";

        // cboKhachHang
        cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKhachHang.Font = new Font("Segoe UI", 9.5F);
        cboKhachHang.Location = new Point(145, 66);
        cboKhachHang.Size = new Size(315, 25);
        cboKhachHang.SelectedIndexChanged += cboKhachHang_SelectedIndexChanged;

        // lblDongHoCu
        lblDongHoCu.AutoSize = true;
        lblDongHoCu.Font = new Font("Segoe UI", 9.5F);
        lblDongHoCu.Location = new Point(18, 106);
        lblDongHoCu.Text = "Đồng hồ cũ hiện tại:";

        // txtDongHoCuInfo
        txtDongHoCuInfo.BackColor = Color.FromArgb(241, 245, 249);
        txtDongHoCuInfo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        txtDongHoCuInfo.ForeColor = Color.FromArgb(30, 58, 138);
        txtDongHoCuInfo.Location = new Point(145, 102);
        txtDongHoCuInfo.ReadOnly = true;
        txtDongHoCuInfo.Size = new Size(315, 25);

        // lblChiSoChotCu
        lblChiSoChotCu.AutoSize = true;
        lblChiSoChotCu.Font = new Font("Segoe UI", 9.5F);
        lblChiSoChotCu.Location = new Point(18, 142);
        lblChiSoChotCu.Text = "Chỉ số chốt cũ (*):";

        // nudChiSoChotCu
        nudChiSoChotCu.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        nudChiSoChotCu.Location = new Point(145, 138);
        nudChiSoChotCu.Maximum = new decimal([999999, 0, 0, 0]);
        nudChiSoChotCu.Size = new Size(160, 26);

        // lblNgayThay
        lblNgayThay.AutoSize = true;
        lblNgayThay.Font = new Font("Segoe UI", 9.5F);
        lblNgayThay.Location = new Point(18, 180);
        lblNgayThay.Text = "Ngày thay ĐH:";

        // dtpNgayThay
        dtpNgayThay.CustomFormat = "dd/MM/yyyy";
        dtpNgayThay.Font = new Font("Segoe UI", 9.5F);
        dtpNgayThay.Format = DateTimePickerFormat.Custom;
        dtpNgayThay.Location = new Point(145, 176);
        dtpNgayThay.Size = new Size(160, 25);

        // lblSeriMoi
        lblSeriMoi.AutoSize = true;
        lblSeriMoi.Font = new Font("Segoe UI", 9.5F);
        lblSeriMoi.Location = new Point(495, 34);
        lblSeriMoi.Text = "Số Seri ĐH mới (*):";

        // txtSoSeriMoi
        txtSoSeriMoi.CharacterCasing = CharacterCasing.Upper;
        txtSoSeriMoi.Font = new Font("Segoe UI", 9.5F);
        txtSoSeriMoi.Location = new Point(630, 30);
        txtSoSeriMoi.PlaceholderText = "VD: DH-0009";
        txtSoSeriMoi.Size = new Size(175, 25);

        // lblSoChuSoMoi
        lblSoChuSoMoi.AutoSize = true;
        lblSoChuSoMoi.Font = new Font("Segoe UI", 9.5F);
        lblSoChuSoMoi.Location = new Point(820, 34);
        lblSoChuSoMoi.Text = "Bộ đếm:";

        // cboSoChuSoMoi
        cboSoChuSoMoi.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSoChuSoMoi.Font = new Font("Segoe UI", 9.5F);
        cboSoChuSoMoi.Items.AddRange(["4", "5", "6"]);
        cboSoChuSoMoi.Location = new Point(882, 30);
        cboSoChuSoMoi.Size = new Size(80, 25);

        // lblChiSoDauMoi
        lblChiSoDauMoi.AutoSize = true;
        lblChiSoDauMoi.Font = new Font("Segoe UI", 9.5F);
        lblChiSoDauMoi.Location = new Point(495, 70);
        lblChiSoDauMoi.Text = "Chỉ số đầu mới (*):";

        // nudChiSoDauMoi
        nudChiSoDauMoi.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        nudChiSoDauMoi.Location = new Point(630, 66);
        nudChiSoDauMoi.Maximum = new decimal([999999, 0, 0, 0]);
        nudChiSoDauMoi.Size = new Size(175, 26);

        // lblLyDo
        lblLyDo.AutoSize = true;
        lblLyDo.Font = new Font("Segoe UI", 9.5F);
        lblLyDo.Location = new Point(495, 106);
        lblLyDo.Text = "Lý do thay ĐH (*):";

        // txtLyDo
        txtLyDo.Font = new Font("Segoe UI", 9.5F);
        txtLyDo.Location = new Point(630, 102);
        txtLyDo.Multiline = true;
        txtLyDo.PlaceholderText = "VD: Đồng hồ cũ kẹt kim / mờ mặt kính, thay đồng hồ 5 số mới...";
        txtLyDo.Size = new Size(332, 62);

        // btnLapBienBan
        btnLapBienBan.Location = new Point(630, 174);
        btnLapBienBan.Size = new Size(215, 38);
        btnLapBienBan.Text = "✓ Lưu Biên bản Thay đồng hồ";
        btnLapBienBan.Click += btnLapBienBan_Click;

        // btnLamMoi
        btnLamMoi.Location = new Point(855, 174);
        btnLamMoi.Size = new Size(107, 38);
        btnLamMoi.Text = "Nhập lại";
        btnLamMoi.Click += btnLamMoi_Click;

        // pnlBottom
        pnlBottom.BackColor = Color.FromArgb(241, 245, 249);
        pnlBottom.Controls.Add(dgvLichSu);
        pnlBottom.Controls.Add(lblTongBienBan);
        pnlBottom.Controls.Add(pnlHistoryHeader);
        pnlBottom.Dock = DockStyle.Fill;
        pnlBottom.Padding = new Padding(12, 6, 12, 12);

        // pnlHistoryHeader
        pnlHistoryHeader.BackColor = Color.White;
        pnlHistoryHeader.Controls.Add(btnTaiLai);
        pnlHistoryHeader.Controls.Add(btnTimLichSu);
        pnlHistoryHeader.Controls.Add(txtTimLichSu);
        pnlHistoryHeader.Controls.Add(cboLocKy);
        pnlHistoryHeader.Controls.Add(lblLocKy);
        pnlHistoryHeader.Controls.Add(lblHistoryTitle);
        pnlHistoryHeader.Dock = DockStyle.Top;
        pnlHistoryHeader.Height = 48;

        // lblHistoryTitle
        lblHistoryTitle.AutoSize = true;
        lblHistoryTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        lblHistoryTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblHistoryTitle.Location = new Point(12, 13);
        lblHistoryTitle.Text = "LỊCH SỬ BIÊN BẢN THAY ĐỒNG HỒ ĐÃ LẬP";

        // lblLocKy
        lblLocKy.AutoSize = true;
        lblLocKy.Font = new Font("Segoe UI", 9.5F);
        lblLocKy.Location = new Point(365, 15);
        lblLocKy.Text = "Kỳ:";

        // cboLocKy
        cboLocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKy.Font = new Font("Segoe UI", 9.5F);
        cboLocKy.Location = new Point(395, 11);
        cboLocKy.Size = new Size(135, 25);
        cboLocKy.SelectedIndexChanged += cboLocKy_SelectedIndexChanged;

        // txtTimLichSu
        txtTimLichSu.Font = new Font("Segoe UI", 9.5F);
        txtTimLichSu.Location = new Point(542, 11);
        txtTimLichSu.PlaceholderText = "Tìm Mã KH, Tên KH, Seri cũ/mới...";
        txtTimLichSu.Size = new Size(230, 25);
        txtTimLichSu.KeyDown += txtTimLichSu_KeyDown;

        // btnTimLichSu
        btnTimLichSu.Location = new Point(782, 9);
        btnTimLichSu.Size = new Size(92, 30);
        btnTimLichSu.Text = "Tìm kiếm";
        btnTimLichSu.Click += btnTimLichSu_Click;

        // btnTaiLai
        btnTaiLai.Location = new Point(882, 9);
        btnTaiLai.Size = new Size(88, 30);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // dgvLichSu
        dgvLichSu.Dock = DockStyle.Fill;

        // lblTongBienBan
        lblTongBienBan.Dock = DockStyle.Bottom;
        lblTongBienBan.Font = new Font("Segoe UI", 9F);
        lblTongBienBan.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongBienBan.Height = 24;
        lblTongBienBan.Text = "Tổng số: 0 biên bản thay đồng hồ";
        lblTongBienBan.TextAlign = ContentAlignment.BottomLeft;

        // frmThayDongHo
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 640);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Name = "frmThayDongHo";
        Text = "Lập biên bản Thay đồng hồ giữa kỳ";
        Load += frmThayDongHo_Load;
        pnlTop.ResumeLayout(false);
        grpBienBan.ResumeLayout(false);
        grpBienBan.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudChiSoChotCu).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudChiSoDauMoi).EndInit();
        pnlBottom.ResumeLayout(false);
        pnlHistoryHeader.ResumeLayout(false);
        pnlHistoryHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop;
    private GroupBox grpBienBan;
    private Label lblKy;
    private ComboBox cboKyGhiChiSo;
    private Label lblKH;
    private ComboBox cboKhachHang;
    private Label lblDongHoCu;
    private TextBox txtDongHoCuInfo;
    private Label lblChiSoChotCu;
    private NumericUpDown nudChiSoChotCu;
    private Label lblSeriMoi;
    private TextBox txtSoSeriMoi;
    private Label lblSoChuSoMoi;
    private ComboBox cboSoChuSoMoi;
    private Label lblChiSoDauMoi;
    private NumericUpDown nudChiSoDauMoi;
    private Label lblNgayThay;
    private DateTimePicker dtpNgayThay;
    private Label lblLyDo;
    private TextBox txtLyDo;
    private Button btnLapBienBan;
    private Button btnLamMoi;
    private Panel pnlBottom;
    private Panel pnlHistoryHeader;
    private Label lblHistoryTitle;
    private Label lblLocKy;
    private ComboBox cboLocKy;
    private TextBox txtTimLichSu;
    private Button btnTimLichSu;
    private Button btnTaiLai;
    private DataGridView dgvLichSu;
    private Label lblTongBienBan;
}
