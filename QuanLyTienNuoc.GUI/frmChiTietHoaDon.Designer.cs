namespace QuanLyTienNuoc.GUI;

partial class frmChiTietHoaDon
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
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblTrangThai = new Label();
        pnlInfo = new Panel();
        lblInfoLeft = new Label();
        lblInfoRight = new Label();
        lblLyDoHuy = new Label();
        pnlCenter = new Panel();
        dgvChiTietBac = new DataGridView();
        pnlBottom = new Panel();
        lblTongKet = new Label();
        lblBangChu = new Label();
        btnInHoaDon = new Button();
        btnDong = new Button();
        pnlHeader.SuspendLayout();
        pnlInfo.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietBac).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
        pnlHeader.Controls.Add(lblTrangThai);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 58;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 15);
        lblTitle.Text = "CHI TIẾT HÓA ĐƠN TIỀN NƯỚC";

        // lblTrangThai
        lblTrangThai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTrangThai.BackColor = Color.FromArgb(2, 132, 199);
        lblTrangThai.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.White;
        lblTrangThai.Location = new Point(660, 14);
        lblTrangThai.Size = new Size(155, 30);
        lblTrangThai.Text = "Chưa thu";
        lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;

        // pnlInfo
        pnlInfo.BackColor = Color.White;
        pnlInfo.Controls.Add(lblLyDoHuy);
        pnlInfo.Controls.Add(lblInfoRight);
        pnlInfo.Controls.Add(lblInfoLeft);
        pnlInfo.Dock = DockStyle.Top;
        pnlInfo.Height = 148;
        pnlInfo.Padding = new Padding(20, 12, 20, 10);

        // lblInfoLeft
        lblInfoLeft.Font = new Font("Segoe UI", 9.75F);
        lblInfoLeft.ForeColor = Color.FromArgb(15, 23, 42);
        lblInfoLeft.Location = new Point(20, 12);
        lblInfoLeft.Size = new Size(400, 102);
        lblInfoLeft.Text = "Khách hàng: ...";

        // lblInfoRight
        lblInfoRight.Font = new Font("Segoe UI", 9.75F);
        lblInfoRight.ForeColor = Color.FromArgb(15, 23, 42);
        lblInfoRight.Location = new Point(435, 12);
        lblInfoRight.Size = new Size(385, 102);
        lblInfoRight.Text = "Kỳ hóa đơn: ...";

        // lblLyDoHuy
        lblLyDoHuy.AutoEllipsis = true;
        lblLyDoHuy.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        lblLyDoHuy.ForeColor = Color.FromArgb(220, 38, 38);
        lblLyDoHuy.Location = new Point(20, 118);
        lblLyDoHuy.Size = new Size(795, 22);
        lblLyDoHuy.Text = "";

        // pnlBottom
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(btnDong);
        pnlBottom.Controls.Add(btnInHoaDon);
        pnlBottom.Controls.Add(lblBangChu);
        pnlBottom.Controls.Add(lblTongKet);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Height = 132;

        // lblTongKet
        lblTongKet.Font = new Font("Segoe UI Semibold", 10.25F, FontStyle.Bold);
        lblTongKet.ForeColor = Color.FromArgb(15, 23, 42);
        lblTongKet.Location = new Point(20, 12);
        lblTongKet.Size = new Size(800, 48);
        lblTongKet.Text = "Tiền nước chưa thuế: 0 đ   |   VAT: 0 đ   |   Phí BVMT: 0 đ\r\nTỔNG CỘNG THANH TOÁN: 0 VNĐ";

        // lblBangChu
        lblBangChu.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblBangChu.ForeColor = Color.FromArgb(30, 58, 138);
        lblBangChu.Location = new Point(20, 62);
        lblBangChu.Size = new Size(495, 48);
        lblBangChu.Text = "Số tiền bằng chữ: Không đồng chẵn.";

        // btnInHoaDon
        btnInHoaDon.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnInHoaDon.Location = new Point(525, 76);
        btnInHoaDon.Size = new Size(185, 40);
        btnInHoaDon.Text = "🖨️ Xem trước & In HĐ";
        btnInHoaDon.Click += btnInHoaDon_Click;

        // btnDong
        btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDong.Location = new Point(720, 76);
        btnDong.Size = new Size(96, 40);
        btnDong.Text = "Đóng";
        btnDong.Click += btnDong_Click;

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvChiTietBac);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(16, 12, 16, 12);

        // dgvChiTietBac
        dgvChiTietBac.Dock = DockStyle.Fill;

        // frmChiTietHoaDon
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(840, 560);
        Controls.Add(pnlCenter);
        Controls.Add(pnlBottom);
        Controls.Add(pnlInfo);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmChiTietHoaDon";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bảng kê Chi tiết Hóa đơn Tiền nước";
        Load += frmChiTietHoaDon_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlInfo.ResumeLayout(false);
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvChiTietBac).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblTrangThai;
    private Panel pnlInfo;
    private Label lblInfoLeft;
    private Label lblInfoRight;
    private Label lblLyDoHuy;
    private Panel pnlCenter;
    private DataGridView dgvChiTietBac;
    private Panel pnlBottom;
    private Label lblTongKet;
    private Label lblBangChu;
    private Button btnInHoaDon;
    private Button btnDong;
}
