namespace QuanLyTienNuoc.GUI;

partial class frmBaoCaoThongKe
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
        lblNam = new Label();
        cboNam = new ComboBox();
        lblKy = new Label();
        cboKy = new ComboBox();
        btnThongKe = new Button();
        btnXuatExcel = new Button();
        btnInBaoCao = new Button();
        tlpKpi = new TableLayoutPanel();
        pnlKpi1 = new Panel();
        lblKpi1Title = new Label();
        lblKpiSanLuong = new Label();
        lblKpiSanLuongSub = new Label();
        pnlKpi2 = new Panel();
        lblKpi2Title = new Label();
        lblKpiPhatSinh = new Label();
        lblKpiPhatSinhSub = new Label();
        pnlKpi3 = new Panel();
        lblKpi3Title = new Label();
        lblKpiDaThu = new Label();
        lblKpiDaThuSub = new Label();
        pnlKpi4 = new Panel();
        lblKpi4Title = new Label();
        lblKpiCongNo = new Label();
        lblKpiCongNoSub = new Label();
        tlpCharts = new TableLayoutPanel();
        pnlChartLeftWrap = new Panel();
        lblChartLeftTitle = new Label();
        pnlChartTheoKy = new Panel();
        pnlChartRightWrap = new Panel();
        lblChartRightTitle = new Label();
        pnlChartTheoNhom = new Panel();
        pnlCenter = new Panel();
        lblGridHeader = new Label();
        dgvBaoCao = new DataGridView();
        pnlFilter.SuspendLayout();
        tlpKpi.SuspendLayout();
        pnlKpi1.SuspendLayout();
        pnlKpi2.SuspendLayout();
        pnlKpi3.SuspendLayout();
        pnlKpi4.SuspendLayout();
        tlpCharts.SuspendLayout();
        pnlChartLeftWrap.SuspendLayout();
        pnlChartRightWrap.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
        SuspendLayout();

        // pnlFilter
        pnlFilter.BackColor = Color.White;
        pnlFilter.Controls.Add(btnInBaoCao);
        pnlFilter.Controls.Add(btnXuatExcel);
        pnlFilter.Controls.Add(btnThongKe);
        pnlFilter.Controls.Add(cboKy);
        pnlFilter.Controls.Add(lblKy);
        pnlFilter.Controls.Add(cboNam);
        pnlFilter.Controls.Add(lblNam);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 62;

        // lblNam
        lblNam.AutoSize = true;
        lblNam.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblNam.Location = new Point(16, 21);
        lblNam.Text = "Năm báo cáo:";

        // cboNam
        cboNam.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNam.Font = new Font("Segoe UI", 9.5F);
        cboNam.Location = new Point(112, 17);
        cboNam.Size = new Size(145, 25);
        cboNam.SelectedIndexChanged += Filter_Changed;

        // lblKy
        lblKy.AutoSize = true;
        lblKy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblKy.Location = new Point(272, 21);
        lblKy.Text = "Kỳ ghi chỉ số:";

        // cboKy
        cboKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboKy.Font = new Font("Segoe UI", 9.5F);
        cboKy.Location = new Point(365, 17);
        cboKy.Size = new Size(155, 25);
        cboKy.SelectedIndexChanged += Filter_Changed;

        // btnThongKe
        btnThongKe.Location = new Point(532, 15);
        btnThongKe.Size = new Size(125, 34);
        btnThongKe.Text = "🔄 Tổng hợp (F5)";
        btnThongKe.Click += btnThongKe_Click;

        // btnXuatExcel
        btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnXuatExcel.Location = new Point(768, 13);
        btnXuatExcel.Size = new Size(165, 36);
        btnXuatExcel.Text = "📥 Xuất Excel (.csv)";
        btnXuatExcel.Click += btnXuatExcel_Click;

        // btnInBaoCao
        btnInBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnInBaoCao.Location = new Point(942, 13);
        btnInBaoCao.Size = new Size(190, 36);
        btnInBaoCao.Text = "🖨️ In Báo cáo (Ctrl+P)";
        btnInBaoCao.Click += btnInBaoCao_Click;

        // tlpKpi
        tlpKpi.BackColor = Color.FromArgb(241, 245, 249);
        tlpKpi.ColumnCount = 4;
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpKpi.Controls.Add(pnlKpi1, 0, 0);
        tlpKpi.Controls.Add(pnlKpi2, 1, 0);
        tlpKpi.Controls.Add(pnlKpi3, 2, 0);
        tlpKpi.Controls.Add(pnlKpi4, 3, 0);
        tlpKpi.Dock = DockStyle.Top;
        tlpKpi.Height = 118;
        tlpKpi.Padding = new Padding(8, 8, 8, 4);
        tlpKpi.RowCount = 1;
        tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // KPI 1
        pnlKpi1.BackColor = Color.White;
        pnlKpi1.Controls.Add(lblKpiSanLuongSub);
        pnlKpi1.Controls.Add(lblKpiSanLuong);
        pnlKpi1.Controls.Add(lblKpi1Title);
        pnlKpi1.Dock = DockStyle.Fill;
        pnlKpi1.Margin = new Padding(4);

        lblKpi1Title.AutoSize = true;
        lblKpi1Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi1Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi1Title.Location = new Point(14, 10);
        lblKpi1Title.Text = "💧 TỔNG SẢN LƯỢNG TIÊU THỤ";

        lblKpiSanLuong.AutoSize = true;
        lblKpiSanLuong.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblKpiSanLuong.ForeColor = Color.FromArgb(2, 132, 199);
        lblKpiSanLuong.Location = new Point(14, 34);
        lblKpiSanLuong.Text = "0 m³";

        lblKpiSanLuongSub.AutoSize = true;
        lblKpiSanLuongSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiSanLuongSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiSanLuongSub.Location = new Point(15, 72);
        lblKpiSanLuongSub.Text = "Tổng số hóa đơn: 0";

        // KPI 2
        pnlKpi2.BackColor = Color.White;
        pnlKpi2.Controls.Add(lblKpiPhatSinhSub);
        pnlKpi2.Controls.Add(lblKpiPhatSinh);
        pnlKpi2.Controls.Add(lblKpi2Title);
        pnlKpi2.Dock = DockStyle.Fill;
        pnlKpi2.Margin = new Padding(4);

        lblKpi2Title.AutoSize = true;
        lblKpi2Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi2Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi2Title.Location = new Point(14, 10);
        lblKpi2Title.Text = "🧾 TỔNG DOANH THU PHÁT SINH";

        lblKpiPhatSinh.AutoSize = true;
        lblKpiPhatSinh.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblKpiPhatSinh.ForeColor = Color.FromArgb(30, 58, 138);
        lblKpiPhatSinh.Location = new Point(14, 35);
        lblKpiPhatSinh.Text = "0 đ";

        lblKpiPhatSinhSub.AutoSize = true;
        lblKpiPhatSinhSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiPhatSinhSub.ForeColor = Color.FromArgb(71, 85, 105);
        lblKpiPhatSinhSub.Location = new Point(15, 72);
        lblKpiPhatSinhSub.Text = "Bao gồm VAT & Phí BVMT";

        // KPI 3
        pnlKpi3.BackColor = Color.White;
        pnlKpi3.Controls.Add(lblKpiDaThuSub);
        pnlKpi3.Controls.Add(lblKpiDaThu);
        pnlKpi3.Controls.Add(lblKpi3Title);
        pnlKpi3.Dock = DockStyle.Fill;
        pnlKpi3.Margin = new Padding(4);

        lblKpi3Title.AutoSize = true;
        lblKpi3Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi3Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi3Title.Location = new Point(14, 10);
        lblKpi3Title.Text = "✅ DOANH THU ĐÃ THU";

        lblKpiDaThu.AutoSize = true;
        lblKpiDaThu.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblKpiDaThu.ForeColor = Color.FromArgb(22, 163, 74);
        lblKpiDaThu.Location = new Point(14, 35);
        lblKpiDaThu.Text = "0 đ";

        lblKpiDaThuSub.AutoSize = true;
        lblKpiDaThuSub.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblKpiDaThuSub.ForeColor = Color.FromArgb(21, 128, 61);
        lblKpiDaThuSub.Location = new Point(15, 72);
        lblKpiDaThuSub.Text = "Tỷ lệ thu đạt: 0%";

        // KPI 4
        pnlKpi4.BackColor = Color.White;
        pnlKpi4.Controls.Add(lblKpiCongNoSub);
        pnlKpi4.Controls.Add(lblKpiCongNo);
        pnlKpi4.Controls.Add(lblKpi4Title);
        pnlKpi4.Dock = DockStyle.Fill;
        pnlKpi4.Margin = new Padding(4);

        lblKpi4Title.AutoSize = true;
        lblKpi4Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblKpi4Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblKpi4Title.Location = new Point(14, 10);
        lblKpi4Title.Text = "⏳ CÔNG NỢ TỒN ĐỌNG";

        lblKpiCongNo.AutoSize = true;
        lblKpiCongNo.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblKpiCongNo.ForeColor = Color.FromArgb(220, 38, 38);
        lblKpiCongNo.Location = new Point(14, 35);
        lblKpiCongNo.Text = "0 đ";

        lblKpiCongNoSub.AutoSize = true;
        lblKpiCongNoSub.Font = new Font("Segoe UI", 8.5F);
        lblKpiCongNoSub.ForeColor = Color.FromArgb(185, 28, 28);
        lblKpiCongNoSub.Location = new Point(15, 72);
        lblKpiCongNoSub.Text = "Cần đôn đốc thu hồi";

        // tlpCharts
        tlpCharts.BackColor = Color.FromArgb(241, 245, 249);
        tlpCharts.ColumnCount = 2;
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        tlpCharts.Controls.Add(pnlChartLeftWrap, 0, 0);
        tlpCharts.Controls.Add(pnlChartRightWrap, 1, 0);
        tlpCharts.Dock = DockStyle.Top;
        tlpCharts.Height = 198;
        tlpCharts.Padding = new Padding(8, 2, 8, 4);
        tlpCharts.RowCount = 1;
        tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // pnlChartLeftWrap
        pnlChartLeftWrap.BackColor = Color.White;
        pnlChartLeftWrap.Controls.Add(pnlChartTheoKy);
        pnlChartLeftWrap.Controls.Add(lblChartLeftTitle);
        pnlChartLeftWrap.Dock = DockStyle.Fill;
        pnlChartLeftWrap.Margin = new Padding(4);
        pnlChartLeftWrap.Padding = new Padding(12, 8, 12, 8);

        lblChartLeftTitle.Dock = DockStyle.Top;
        lblChartLeftTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblChartLeftTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblChartLeftTitle.Height = 24;
        lblChartLeftTitle.Text = "📊 BIỂU ĐỒ PHÁT SINH & ĐÃ THU THEO KỲ";

        pnlChartTheoKy.Dock = DockStyle.Fill;
        pnlChartTheoKy.Paint += pnlChartTheoKy_Paint;
        pnlChartTheoKy.Resize += (_, _) => pnlChartTheoKy.Invalidate();

        // pnlChartRightWrap
        pnlChartRightWrap.BackColor = Color.White;
        pnlChartRightWrap.Controls.Add(pnlChartTheoNhom);
        pnlChartRightWrap.Controls.Add(lblChartRightTitle);
        pnlChartRightWrap.Dock = DockStyle.Fill;
        pnlChartRightWrap.Margin = new Padding(4);
        pnlChartRightWrap.Padding = new Padding(12, 8, 12, 8);

        lblChartRightTitle.Dock = DockStyle.Top;
        lblChartRightTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblChartRightTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblChartRightTitle.Height = 24;
        lblChartRightTitle.Text = "🧩 CƠ CẤU DOANH THU THEO 4 NHÓM ĐỐI TƯỢNG";

        pnlChartTheoNhom.Dock = DockStyle.Fill;
        pnlChartTheoNhom.Paint += pnlChartTheoNhom_Paint;
        pnlChartTheoNhom.Resize += (_, _) => pnlChartTheoNhom.Invalidate();

        // pnlCenter
        pnlCenter.BackColor = Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(dgvBaoCao);
        pnlCenter.Controls.Add(lblGridHeader);
        pnlCenter.Dock = DockStyle.Fill;
        pnlCenter.Padding = new Padding(12, 2, 12, 12);

        // lblGridHeader
        lblGridHeader.BackColor = Color.White;
        lblGridHeader.Dock = DockStyle.Top;
        lblGridHeader.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        lblGridHeader.ForeColor = Color.FromArgb(15, 23, 42);
        lblGridHeader.Height = 34;
        lblGridHeader.Padding = new Padding(12, 0, 0, 0);
        lblGridHeader.Text = "BẢNG THỐNG KÊ CHI TIẾT THEO KỲ & 4 NHÓM ĐỐI TƯỢNG (vw_ThongKeDoanhThuTheoKy)";
        lblGridHeader.TextAlign = ContentAlignment.MiddleLeft;

        // dgvBaoCao
        dgvBaoCao.Dock = DockStyle.Fill;

        // frmBaoCaoThongKe
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1145, 670);
        Controls.Add(pnlCenter);
        Controls.Add(tlpCharts);
        Controls.Add(tlpKpi);
        Controls.Add(pnlFilter);
        KeyPreview = true;
        Name = "frmBaoCaoThongKe";
        Text = "Báo cáo Thống kê Doanh thu & Công nợ theo kỳ";
        Load += frmBaoCaoThongKe_Load;
        KeyDown += frmBaoCaoThongKe_KeyDown;
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        tlpKpi.ResumeLayout(false);
        pnlKpi1.ResumeLayout(false);
        pnlKpi1.PerformLayout();
        pnlKpi2.ResumeLayout(false);
        pnlKpi2.PerformLayout();
        pnlKpi3.ResumeLayout(false);
        pnlKpi3.PerformLayout();
        pnlKpi4.ResumeLayout(false);
        pnlKpi4.PerformLayout();
        tlpCharts.ResumeLayout(false);
        pnlChartLeftWrap.ResumeLayout(false);
        pnlChartRightWrap.ResumeLayout(false);
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlFilter;
    private Label lblNam;
    private ComboBox cboNam;
    private Label lblKy;
    private ComboBox cboKy;
    private Button btnThongKe;
    private Button btnXuatExcel;
    private Button btnInBaoCao;
    private TableLayoutPanel tlpKpi;
    private Panel pnlKpi1;
    private Label lblKpi1Title;
    private Label lblKpiSanLuong;
    private Label lblKpiSanLuongSub;
    private Panel pnlKpi2;
    private Label lblKpi2Title;
    private Label lblKpiPhatSinh;
    private Label lblKpiPhatSinhSub;
    private Panel pnlKpi3;
    private Label lblKpi3Title;
    private Label lblKpiDaThu;
    private Label lblKpiDaThuSub;
    private Panel pnlKpi4;
    private Label lblKpi4Title;
    private Label lblKpiCongNo;
    private Label lblKpiCongNoSub;
    private TableLayoutPanel tlpCharts;
    private Panel pnlChartLeftWrap;
    private Label lblChartLeftTitle;
    private Panel pnlChartTheoKy;
    private Panel pnlChartRightWrap;
    private Label lblChartRightTitle;
    private Panel pnlChartTheoNhom;
    private Panel pnlCenter;
    private Label lblGridHeader;
    private DataGridView dgvBaoCao;
}
