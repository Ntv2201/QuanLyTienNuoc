namespace QuanLyTienNuoc.GUI;

partial class frmTuyenDoc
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
        lblLocNV = new Label();
        cboLocNV = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlRight = new Panel();
        lblFormTitle = new Label();
        lblMaTuyen = new Label();
        txtMaTuyen = new TextBox();
        lblTenTuyen = new Label();
        txtTenTuyen = new TextBox();
        lblKhuVuc = new Label();
        txtKhuVuc = new TextBox();
        lblNVPhuTrach = new Label();
        cboNVPhuTrach = new ComboBox();
        chkTrangThai = new CheckBox();
        btnNhapMoi = new Button();
        btnThem = new Button();
        btnCapNhat = new Button();
        btnNgungKichHoat = new Button();
        pnlGridWrap = new Panel();
        dgvTuyenDoc = new DataGridView();
        lblTongSo = new Label();
        pnlFilter.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlGridWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTuyenDoc).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnTaiLai);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(cboLocTrangThai);
        pnlFilter.Controls.Add(lblLocTrangThai);
        pnlFilter.Controls.Add(cboLocNV);
        pnlFilter.Controls.Add(lblLocNV);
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
        txtTimKiem.PlaceholderText = "Mã tuyến, tên tuyến, khu vực...";
        txtTimKiem.Size = new Size(190, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // lblLocNV
        lblLocNV.AutoSize = true;
        lblLocNV.Font = new Font("Segoe UI", 9.5F);
        lblLocNV.Location = new Point(280, 21);
        lblLocNV.Text = "NV ghi số:";

        // cboLocNV
        cboLocNV.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocNV.Font = new Font("Segoe UI", 9.5F);
        cboLocNV.Location = new Point(350, 17);
        cboLocNV.Size = new Size(175, 25);
        cboLocNV.SelectedIndexChanged += Filter_Changed;

        // lblLocTrangThai
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        lblLocTrangThai.Location = new Point(538, 21);
        lblLocTrangThai.Text = "Trạng thái:";

        // cboLocTrangThai
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(608, 17);
        cboLocTrangThai.Size = new Size(135, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        // btnTimKiem
        btnTimKiem.Location = new Point(756, 15);
        btnTimKiem.Size = new Size(96, 30);
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.Location = new Point(860, 15);
        btnTaiLai.Size = new Size(92, 30);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // pnlRight
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnNgungKichHoat);
        pnlRight.Controls.Add(btnCapNhat);
        pnlRight.Controls.Add(btnThem);
        pnlRight.Controls.Add(btnNhapMoi);
        pnlRight.Controls.Add(chkTrangThai);
        pnlRight.Controls.Add(cboNVPhuTrach);
        pnlRight.Controls.Add(lblNVPhuTrach);
        pnlRight.Controls.Add(txtKhuVuc);
        pnlRight.Controls.Add(lblKhuVuc);
        pnlRight.Controls.Add(txtTenTuyen);
        pnlRight.Controls.Add(lblTenTuyen);
        pnlRight.Controls.Add(txtMaTuyen);
        pnlRight.Controls.Add(lblMaTuyen);
        pnlRight.Controls.Add(lblFormTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 350;

        // lblFormTitle
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFormTitle.Location = new Point(18, 16);
        lblFormTitle.Text = "THÔNG TIN TUYẾN ĐỌC";

        // lblMaTuyen
        lblMaTuyen.AutoSize = true;
        lblMaTuyen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblMaTuyen.Location = new Point(18, 52);
        lblMaTuyen.Text = "Mã tuyến đọc (*) (VD: T03)";

        // txtMaTuyen
        txtMaTuyen.CharacterCasing = CharacterCasing.Upper;
        txtMaTuyen.Font = new Font("Segoe UI", 9.5F);
        txtMaTuyen.Location = new Point(18, 72);
        txtMaTuyen.Size = new Size(310, 25);

        // lblTenTuyen
        lblTenTuyen.AutoSize = true;
        lblTenTuyen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblTenTuyen.Location = new Point(18, 110);
        lblTenTuyen.Text = "Tên tuyến đọc (*)";

        // txtTenTuyen
        txtTenTuyen.Font = new Font("Segoe UI", 9.5F);
        txtTenTuyen.Location = new Point(18, 130);
        txtTenTuyen.Size = new Size(310, 25);

        // lblKhuVuc
        lblKhuVuc.AutoSize = true;
        lblKhuVuc.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKhuVuc.Location = new Point(18, 168);
        lblKhuVuc.Text = "Khu vực địa bàn";

        // txtKhuVuc
        txtKhuVuc.Font = new Font("Segoe UI", 9.5F);
        txtKhuVuc.Location = new Point(18, 188);
        txtKhuVuc.Size = new Size(310, 25);

        // lblNVPhuTrach
        lblNVPhuTrach.AutoSize = true;
        lblNVPhuTrach.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNVPhuTrach.Location = new Point(18, 226);
        lblNVPhuTrach.Text = "Nhân viên ghi chỉ số phụ trách";

        // cboNVPhuTrach
        cboNVPhuTrach.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNVPhuTrach.Font = new Font("Segoe UI", 9.5F);
        cboNVPhuTrach.Location = new Point(18, 246);
        cboNVPhuTrach.Size = new Size(310, 25);

        // chkTrangThai
        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
        chkTrangThai.Location = new Point(18, 286);
        chkTrangThai.Text = "Tuyến đọc đang hoạt động";

        // btnNhapMoi
        btnNhapMoi.Location = new Point(18, 326);
        btnNhapMoi.Size = new Size(150, 38);
        btnNhapMoi.Text = "Làm mới ô nhập";
        btnNhapMoi.Click += btnNhapMoi_Click;

        // btnThem
        btnThem.Location = new Point(178, 326);
        btnThem.Size = new Size(150, 38);
        btnThem.Text = "+ Thêm tuyến";
        btnThem.Click += btnThem_Click;

        // btnCapNhat
        btnCapNhat.Location = new Point(18, 374);
        btnCapNhat.Size = new Size(150, 38);
        btnCapNhat.Text = "Lưu cập nhật";
        btnCapNhat.Click += btnCapNhat_Click;

        // btnNgungKichHoat
        btnNgungKichHoat.Location = new Point(178, 374);
        btnNgungKichHoat.Size = new Size(150, 38);
        btnNgungKichHoat.Text = "Ngừng hoạt động";
        btnNgungKichHoat.Click += btnNgungKichHoat_Click;

        // pnlGridWrap
        pnlGridWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlGridWrap.Controls.Add(dgvTuyenDoc);
        pnlGridWrap.Controls.Add(lblTongSo);
        pnlGridWrap.Dock = DockStyle.Fill;
        pnlGridWrap.Padding = new Padding(12);

        // dgvTuyenDoc
        dgvTuyenDoc.Dock = DockStyle.Fill;
        dgvTuyenDoc.SelectionChanged += dgvTuyenDoc_SelectionChanged;
        dgvTuyenDoc.CellFormatting += dgvTuyenDoc_CellFormatting;

        // lblTongSo
        lblTongSo.Dock = DockStyle.Bottom;
        lblTongSo.Font = new Font("Segoe UI", 9F);
        lblTongSo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongSo.Height = 26;
        lblTongSo.Text = "Tổng số: 0 tuyến đọc";
        lblTongSo.TextAlign = ContentAlignment.BottomLeft;

        // frmTuyenDoc
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1060, 620);
        Controls.Add(pnlGridWrap);
        Controls.Add(pnlRight);
        Controls.Add(pnlFilter);
        Name = "frmTuyenDoc";
        Text = "Quản lý Tuyến đọc & Phân công nhân viên";
        Load += frmTuyenDoc_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        pnlGridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTuyenDoc).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocNV;
    private ComboBox cboLocNV;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlRight;
    private Label lblFormTitle;
    private Label lblMaTuyen;
    private TextBox txtMaTuyen;
    private Label lblTenTuyen;
    private TextBox txtTenTuyen;
    private Label lblKhuVuc;
    private TextBox txtKhuVuc;
    private Label lblNVPhuTrach;
    private ComboBox cboNVPhuTrach;
    private CheckBox chkTrangThai;
    private Button btnNhapMoi;
    private Button btnThem;
    private Button btnCapNhat;
    private Button btnNgungKichHoat;
    private Panel pnlGridWrap;
    private DataGridView dgvTuyenDoc;
    private Label lblTongSo;
}
