namespace QuanLyTienNuoc.GUI;

partial class frmKhachHang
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
        lblLocTuyen = new Label();
        cboLocTuyen = new ComboBox();
        lblLocNhom = new Label();
        cboLocNhom = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocTrangThai = new ComboBox();
        btnTimKiem = new Button();
        btnTaiLai = new Button();
        pnlRight = new Panel();
        lblFormTitle = new Label();
        lblMaKH = new Label();
        txtMaKH = new TextBox();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblDiaChi = new Label();
        txtDiaChi = new TextBox();
        lblSDT = new Label();
        txtSoDienThoai = new TextBox();
        lblCCCD = new Label();
        txtCCCD = new TextBox();
        lblNhom = new Label();
        cboNhomDoiTuong = new ComboBox();
        lblSoHo = new Label();
        nudSoHoDungChung = new NumericUpDown();
        lblTuyen = new Label();
        cboMaTuyen = new ComboBox();
        lblNgayDK = new Label();
        dtpNgayDangKy = new DateTimePicker();
        chkTrangThai = new CheckBox();
        btnNhapMoi = new Button();
        btnThem = new Button();
        btnCapNhat = new Button();
        btnKhoaMo = new Button();
        pnlGridWrap = new Panel();
        dgvKhachHang = new DataGridView();
        lblTongSo = new Label();
        pnlFilter.SuspendLayout();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoHoDungChung).BeginInit();
        pnlGridWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnTaiLai);
        pnlFilter.Controls.Add(btnTimKiem);
        pnlFilter.Controls.Add(cboLocTrangThai);
        pnlFilter.Controls.Add(lblLocTrangThai);
        pnlFilter.Controls.Add(cboLocNhom);
        pnlFilter.Controls.Add(lblLocNhom);
        pnlFilter.Controls.Add(cboLocTuyen);
        pnlFilter.Controls.Add(lblLocTuyen);
        pnlFilter.Controls.Add(txtTimKiem);
        pnlFilter.Controls.Add(lblTim);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 64;

        // lblTim
        lblTim.AutoSize = true;
        lblTim.Font = new Font("Segoe UI", 9.5F);
        lblTim.Location = new Point(12, 21);
        lblTim.Text = "Tìm kiếm:";

        // txtTimKiem
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(78, 17);
        txtTimKiem.PlaceholderText = "Mã KH, họ tên, SĐT, địa chỉ...";
        txtTimKiem.Size = new Size(195, 25);
        txtTimKiem.KeyDown += txtTimKiem_KeyDown;

        // lblLocTuyen
        lblLocTuyen.AutoSize = true;
        lblLocTuyen.Font = new Font("Segoe UI", 9.5F);
        lblLocTuyen.Location = new Point(284, 21);
        lblLocTuyen.Text = "Tuyến:";

        // cboLocTuyen
        cboLocTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTuyen.Font = new Font("Segoe UI", 9.5F);
        cboLocTuyen.Location = new Point(332, 17);
        cboLocTuyen.Size = new Size(165, 25);
        cboLocTuyen.SelectedIndexChanged += Filter_Changed;

        // lblLocNhom
        lblLocNhom.AutoSize = true;
        lblLocNhom.Font = new Font("Segoe UI", 9.5F);
        lblLocNhom.Location = new Point(508, 21);
        lblLocNhom.Text = "Đối tượng:";

        // cboLocNhom
        cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocNhom.Font = new Font("Segoe UI", 9.5F);
        cboLocNhom.Location = new Point(578, 17);
        cboLocNhom.Size = new Size(140, 25);
        cboLocNhom.SelectedIndexChanged += Filter_Changed;

        // lblLocTrangThai
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        lblLocTrangThai.Location = new Point(728, 21);
        lblLocTrangThai.Text = "TT:";

        // cboLocTrangThai
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
        cboLocTrangThai.Location = new Point(756, 17);
        cboLocTrangThai.Size = new Size(115, 25);
        cboLocTrangThai.SelectedIndexChanged += Filter_Changed;

        // btnTimKiem
        btnTimKiem.Location = new Point(880, 15);
        btnTimKiem.Size = new Size(84, 30);
        btnTimKiem.Text = "Tìm";
        btnTimKiem.Click += btnTimKiem_Click;

        // btnTaiLai
        btnTaiLai.Location = new Point(970, 15);
        btnTaiLai.Size = new Size(80, 30);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.Click += btnTaiLai_Click;

        // pnlRight
        pnlRight.AutoScroll = true;
        pnlRight.BackColor = Color.White;
        pnlRight.Controls.Add(btnKhoaMo);
        pnlRight.Controls.Add(btnCapNhat);
        pnlRight.Controls.Add(btnThem);
        pnlRight.Controls.Add(btnNhapMoi);
        pnlRight.Controls.Add(chkTrangThai);
        pnlRight.Controls.Add(dtpNgayDangKy);
        pnlRight.Controls.Add(lblNgayDK);
        pnlRight.Controls.Add(cboMaTuyen);
        pnlRight.Controls.Add(lblTuyen);
        pnlRight.Controls.Add(nudSoHoDungChung);
        pnlRight.Controls.Add(lblSoHo);
        pnlRight.Controls.Add(cboNhomDoiTuong);
        pnlRight.Controls.Add(lblNhom);
        pnlRight.Controls.Add(txtCCCD);
        pnlRight.Controls.Add(lblCCCD);
        pnlRight.Controls.Add(txtSoDienThoai);
        pnlRight.Controls.Add(lblSDT);
        pnlRight.Controls.Add(txtDiaChi);
        pnlRight.Controls.Add(lblDiaChi);
        pnlRight.Controls.Add(txtHoTen);
        pnlRight.Controls.Add(lblHoTen);
        pnlRight.Controls.Add(txtMaKH);
        pnlRight.Controls.Add(lblMaKH);
        pnlRight.Controls.Add(lblFormTitle);
        pnlRight.Dock = DockStyle.Right;
        pnlRight.Width = 356;

        // lblFormTitle
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblFormTitle.Location = new Point(16, 12);
        lblFormTitle.Text = "HỒ SƠ KHÁCH HÀNG";

        // lblMaKH
        lblMaKH.AutoSize = true;
        lblMaKH.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblMaKH.Location = new Point(16, 42);
        lblMaKH.Text = "Mã khách hàng (*)";

        // txtMaKH
        txtMaKH.CharacterCasing = CharacterCasing.Upper;
        txtMaKH.Font = new Font("Segoe UI", 9.5F);
        txtMaKH.Location = new Point(16, 61);
        txtMaKH.Size = new Size(312, 25);

        // lblHoTen
        lblHoTen.AutoSize = true;
        lblHoTen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblHoTen.Location = new Point(16, 92);
        lblHoTen.Text = "Họ tên chủ hộ / Đơn vị (*)";

        // txtHoTen
        txtHoTen.Font = new Font("Segoe UI", 9.5F);
        txtHoTen.Location = new Point(16, 111);
        txtHoTen.Size = new Size(312, 25);

        // lblDiaChi
        lblDiaChi.AutoSize = true;
        lblDiaChi.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblDiaChi.Location = new Point(16, 142);
        lblDiaChi.Text = "Địa chỉ lắp đặt (*)";

        // txtDiaChi
        txtDiaChi.Font = new Font("Segoe UI", 9.5F);
        txtDiaChi.Location = new Point(16, 161);
        txtDiaChi.Size = new Size(312, 25);

        // lblSDT
        lblSDT.AutoSize = true;
        lblSDT.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSDT.Location = new Point(16, 192);
        lblSDT.Text = "Số điện thoại";

        // txtSoDienThoai
        txtSoDienThoai.Font = new Font("Segoe UI", 9.5F);
        txtSoDienThoai.Location = new Point(16, 211);
        txtSoDienThoai.Size = new Size(148, 25);

        // lblCCCD
        lblCCCD.AutoSize = true;
        lblCCCD.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblCCCD.Location = new Point(176, 192);
        lblCCCD.Text = "CCCD / Mã số thuế";

        // txtCCCD
        txtCCCD.Font = new Font("Segoe UI", 9.5F);
        txtCCCD.Location = new Point(176, 211);
        txtCCCD.Size = new Size(152, 25);

        // lblNhom
        lblNhom.AutoSize = true;
        lblNhom.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNhom.Location = new Point(16, 242);
        lblNhom.Text = "Nhóm đối tượng (*)";

        // cboNhomDoiTuong
        cboNhomDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNhomDoiTuong.Font = new Font("Segoe UI", 9.5F);
        cboNhomDoiTuong.Location = new Point(16, 261);
        cboNhomDoiTuong.Size = new Size(200, 25);
        cboNhomDoiTuong.SelectedIndexChanged += cboNhomDoiTuong_SelectedIndexChanged;

        // lblSoHo
        lblSoHo.AutoSize = true;
        lblSoHo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblSoHo.Location = new Point(226, 242);
        lblSoHo.Text = "Số hộ chung";

        // nudSoHoDungChung
        nudSoHoDungChung.Font = new Font("Segoe UI", 9.5F);
        nudSoHoDungChung.Location = new Point(226, 261);
        nudSoHoDungChung.Maximum = new decimal([100, 0, 0, 0]);
        nudSoHoDungChung.Minimum = new decimal([1, 0, 0, 0]);
        nudSoHoDungChung.Size = new Size(102, 25);
        nudSoHoDungChung.Value = new decimal([1, 0, 0, 0]);

        // lblTuyen
        lblTuyen.AutoSize = true;
        lblTuyen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblTuyen.Location = new Point(16, 294);
        lblTuyen.Text = "Tuyến đọc quản lý (*)";

        // cboMaTuyen
        cboMaTuyen.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMaTuyen.Font = new Font("Segoe UI", 9.5F);
        cboMaTuyen.Location = new Point(16, 313);
        cboMaTuyen.Size = new Size(312, 25);

        // lblNgayDK
        lblNgayDK.AutoSize = true;
        lblNgayDK.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblNgayDK.Location = new Point(16, 346);
        lblNgayDK.Text = "Ngày đăng ký";

        // dtpNgayDangKy
        dtpNgayDangKy.CustomFormat = "dd/MM/yyyy";
        dtpNgayDangKy.Font = new Font("Segoe UI", 9.5F);
        dtpNgayDangKy.Format = DateTimePickerFormat.Custom;
        dtpNgayDangKy.Location = new Point(16, 365);
        dtpNgayDangKy.Size = new Size(135, 25);

        // chkTrangThai
        chkTrangThai.AutoSize = true;
        chkTrangThai.Checked = true;
        chkTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        chkTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
        chkTrangThai.Location = new Point(168, 368);
        chkTrangThai.Text = "Đang cấp nước";

        // btnNhapMoi
        btnNhapMoi.Location = new Point(16, 406);
        btnNhapMoi.Size = new Size(150, 36);
        btnNhapMoi.Text = "Làm mới / Mã mới";
        btnNhapMoi.Click += btnNhapMoi_Click;

        // btnThem
        btnThem.Location = new Point(178, 406);
        btnThem.Size = new Size(150, 36);
        btnThem.Text = "+ Thêm khách hàng";
        btnThem.Click += btnThem_Click;

        // btnCapNhat
        btnCapNhat.Location = new Point(16, 450);
        btnCapNhat.Size = new Size(150, 36);
        btnCapNhat.Text = "Lưu cập nhật";
        btnCapNhat.Click += btnCapNhat_Click;

        // btnKhoaMo
        btnKhoaMo.Location = new Point(178, 450);
        btnKhoaMo.Size = new Size(150, 36);
        btnKhoaMo.Text = "Khóa / Mở khóa";
        btnKhoaMo.Click += btnKhoaMo_Click;

        // pnlGridWrap
        pnlGridWrap.BackColor = Color.FromArgb(241, 245, 249);
        pnlGridWrap.Controls.Add(dgvKhachHang);
        pnlGridWrap.Controls.Add(lblTongSo);
        pnlGridWrap.Dock = DockStyle.Fill;
        pnlGridWrap.Padding = new Padding(12);

        // dgvKhachHang
        dgvKhachHang.Dock = DockStyle.Fill;
        dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
        dgvKhachHang.CellFormatting += dgvKhachHang_CellFormatting;

        // lblTongSo
        lblTongSo.Dock = DockStyle.Bottom;
        lblTongSo.Font = new Font("Segoe UI", 9F);
        lblTongSo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTongSo.Height = 26;
        lblTongSo.Text = "Tổng số: 0 khách hàng";
        lblTongSo.TextAlign = ContentAlignment.BottomLeft;

        // frmKhachHang
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1065, 620);
        Controls.Add(pnlGridWrap);
        Controls.Add(pnlRight);
        Controls.Add(pnlFilter);
        Name = "frmKhachHang";
        Text = "Quản lý Khách hàng dùng nước";
        Load += frmKhachHang_Load;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoHoDungChung).EndInit();
        pnlGridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblTim;
    private TextBox txtTimKiem;
    private Label lblLocTuyen;
    private ComboBox cboLocTuyen;
    private Label lblLocNhom;
    private ComboBox cboLocNhom;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnTimKiem;
    private Button btnTaiLai;
    private Panel pnlRight;
    private Label lblFormTitle;
    private Label lblMaKH;
    private TextBox txtMaKH;
    private Label lblHoTen;
    private TextBox txtHoTen;
    private Label lblDiaChi;
    private TextBox txtDiaChi;
    private Label lblSDT;
    private TextBox txtSoDienThoai;
    private Label lblCCCD;
    private TextBox txtCCCD;
    private Label lblNhom;
    private ComboBox cboNhomDoiTuong;
    private Label lblSoHo;
    private NumericUpDown nudSoHoDungChung;
    private Label lblTuyen;
    private ComboBox cboMaTuyen;
    private Label lblNgayDK;
    private DateTimePicker dtpNgayDangKy;
    private CheckBox chkTrangThai;
    private Button btnNhapMoi;
    private Button btnThem;
    private Button btnCapNhat;
    private Button btnKhoaMo;
    private Panel pnlGridWrap;
    private DataGridView dgvKhachHang;
    private Label lblTongSo;
}
