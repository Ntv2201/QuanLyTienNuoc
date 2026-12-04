namespace QuanLyTienNuoc.GUI;

partial class frmDashboard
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
        pnlWelcome = new Panel();
        lblWelcomeTitle = new Label();
        lblWelcomeSub = new Label();
        btnLamMoi = new Button();
        tlpCards = new TableLayoutPanel();
        pnlCard1 = new Panel();
        pnlBar1 = new Panel();
        lblCard1Title = new Label();
        lblCard1Val = new Label();
        lblCard1Sub = new Label();
        pnlCard2 = new Panel();
        pnlBar2 = new Panel();
        lblCard2Title = new Label();
        lblCard2Val = new Label();
        lblCard2Sub = new Label();
        pnlCard3 = new Panel();
        pnlBar3 = new Panel();
        lblCard3Title = new Label();
        lblCard3Val = new Label();
        lblCard3Sub = new Label();
        pnlCard4 = new Panel();
        pnlBar4 = new Panel();
        lblCard4Title = new Label();
        lblCard4Val = new Label();
        lblCard4Sub = new Label();
        tlpBody = new TableLayoutPanel();
        pnlChartCard = new Panel();
        lblChartTitle = new Label();
        pnlChartCanvas = new Panel();
        pnlRightCard = new Panel();
        lblQuickTitle = new Label();
        flpQuickActions = new FlowLayoutPanel();
        lblShortcutHint = new Label();
        pnlWelcome.SuspendLayout();
        tlpCards.SuspendLayout();
        pnlCard1.SuspendLayout();
        pnlCard2.SuspendLayout();
        pnlCard3.SuspendLayout();
        pnlCard4.SuspendLayout();
        tlpBody.SuspendLayout();
        pnlChartCard.SuspendLayout();
        pnlRightCard.SuspendLayout();
        SuspendLayout();

        // pnlWelcome
        pnlWelcome.BackColor = Color.White;
        pnlWelcome.Controls.Add(btnLamMoi);
        pnlWelcome.Controls.Add(lblWelcomeSub);
        pnlWelcome.Controls.Add(lblWelcomeTitle);
        pnlWelcome.Dock = DockStyle.Top;
        pnlWelcome.Height = 68;

        // lblWelcomeTitle
        lblWelcomeTitle.AutoSize = true;
        lblWelcomeTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
        lblWelcomeTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblWelcomeTitle.Location = new Point(20, 10);
        lblWelcomeTitle.Text = "BẢNG ĐIỀU HÀNH TRỰC TUYẾN";

        // lblWelcomeSub
        lblWelcomeSub.AutoSize = true;
        lblWelcomeSub.Font = new Font("Segoe UI", 9.25F);
        lblWelcomeSub.ForeColor = Color.FromArgb(100, 116, 139);
        lblWelcomeSub.Location = new Point(22, 39);
        lblWelcomeSub.Text = "Số liệu vận hành cấp nước, ghi chỉ số, kiểm duyệt và thu ngân cập nhật thời gian thực từ SQL Server";

        // btnLamMoi
        btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLamMoi.Location = new Point(920, 16);
        btnLamMoi.Size = new Size(165, 36);
        btnLamMoi.Text = "🔄 Làm mới (F5)";
        btnLamMoi.Click += btnLamMoi_Click;

        // tlpCards
        tlpCards.BackColor = Color.FromArgb(241, 245, 249);
        tlpCards.ColumnCount = 4;
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpCards.Controls.Add(pnlCard1, 0, 0);
        tlpCards.Controls.Add(pnlCard2, 1, 0);
        tlpCards.Controls.Add(pnlCard3, 2, 0);
        tlpCards.Controls.Add(pnlCard4, 3, 0);
        tlpCards.Dock = DockStyle.Top;
        tlpCards.Height = 136;
        tlpCards.Padding = new Padding(10, 12, 10, 6);
        tlpCards.RowCount = 1;
        tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Card 1
        pnlCard1.BackColor = Color.White;
        pnlCard1.Controls.Add(lblCard1Sub);
        pnlCard1.Controls.Add(lblCard1Val);
        pnlCard1.Controls.Add(lblCard1Title);
        pnlCard1.Controls.Add(pnlBar1);
        pnlCard1.Dock = DockStyle.Fill;
        pnlCard1.Margin = new Padding(5, 0, 5, 0);

        pnlBar1.BackColor = Color.FromArgb(2, 132, 199);
        pnlBar1.Dock = DockStyle.Top;
        pnlBar1.Height = 4;

        lblCard1Title.AutoSize = true;
        lblCard1Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblCard1Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblCard1Title.Location = new Point(14, 14);
        lblCard1Title.Text = "📅 KỲ ĐANG MỞ & GHI CHỈ SỐ";

        lblCard1Val.AutoSize = true;
        lblCard1Val.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        lblCard1Val.ForeColor = Color.FromArgb(2, 132, 199);
        lblCard1Val.Location = new Point(14, 40);
        lblCard1Val.Text = "---";

        lblCard1Sub.AutoSize = true;
        lblCard1Sub.Font = new Font("Segoe UI", 8.75F);
        lblCard1Sub.ForeColor = Color.FromArgb(71, 85, 105);
        lblCard1Sub.Location = new Point(15, 82);
        lblCard1Sub.Text = "Tiến độ ghi: 0/0 hộ";

        // Card 2
        pnlCard2.BackColor = Color.White;
        pnlCard2.Controls.Add(lblCard2Sub);
        pnlCard2.Controls.Add(lblCard2Val);
        pnlCard2.Controls.Add(lblCard2Title);
        pnlCard2.Controls.Add(pnlBar2);
        pnlCard2.Dock = DockStyle.Fill;
        pnlCard2.Margin = new Padding(5, 0, 5, 0);

        pnlBar2.BackColor = Color.FromArgb(79, 70, 229);
        pnlBar2.Dock = DockStyle.Top;
        pnlBar2.Height = 4;

        lblCard2Title.AutoSize = true;
        lblCard2Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblCard2Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblCard2Title.Location = new Point(14, 14);
        lblCard2Title.Text = "🏘️ KHÁCH HÀNG & ĐỒNG HỒ";

        lblCard2Val.AutoSize = true;
        lblCard2Val.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        lblCard2Val.ForeColor = Color.FromArgb(55, 48, 163);
        lblCard2Val.Location = new Point(14, 40);
        lblCard2Val.Text = "0 hộ";

        lblCard2Sub.AutoSize = true;
        lblCard2Sub.Font = new Font("Segoe UI", 8.75F);
        lblCard2Sub.ForeColor = Color.FromArgb(71, 85, 105);
        lblCard2Sub.Location = new Point(15, 82);
        lblCard2Sub.Text = "Đang dùng: 0 ĐH | Hỏng: 0 ĐH";

        // Card 3
        pnlCard3.BackColor = Color.White;
        pnlCard3.Controls.Add(lblCard3Sub);
        pnlCard3.Controls.Add(lblCard3Val);
        pnlCard3.Controls.Add(lblCard3Title);
        pnlCard3.Controls.Add(pnlBar3);
        pnlCard3.Dock = DockStyle.Fill;
        pnlCard3.Margin = new Padding(5, 0, 5, 0);

        pnlBar3.BackColor = Color.FromArgb(217, 119, 6);
        pnlBar3.Dock = DockStyle.Top;
        pnlBar3.Height = 4;

        lblCard3Title.AutoSize = true;
        lblCard3Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblCard3Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblCard3Title.Location = new Point(14, 14);
        lblCard3Title.Text = "⚠️ CHỈ SỐ CHỜ KIỂM DUYỆT";

        lblCard3Val.AutoSize = true;
        lblCard3Val.Font = new Font("Segoe UI", 15.5F, FontStyle.Bold);
        lblCard3Val.ForeColor = Color.FromArgb(180, 83, 9);
        lblCard3Val.Location = new Point(14, 40);
        lblCard3Val.Text = "0 bản ghi";

        lblCard3Sub.AutoSize = true;
        lblCard3Sub.Font = new Font("Segoe UI", 8.75F);
        lblCard3Sub.ForeColor = Color.FromArgb(71, 85, 105);
        lblCard3Sub.Location = new Point(15, 82);
        lblCard3Sub.Text = "Cảnh báo bất thường: 0";

        // Card 4
        pnlCard4.BackColor = Color.White;
        pnlCard4.Controls.Add(lblCard4Sub);
        pnlCard4.Controls.Add(lblCard4Val);
        pnlCard4.Controls.Add(lblCard4Title);
        pnlCard4.Controls.Add(pnlBar4);
        pnlCard4.Dock = DockStyle.Fill;
        pnlCard4.Margin = new Padding(5, 0, 5, 0);

        pnlBar4.BackColor = Color.FromArgb(220, 38, 38);
        pnlBar4.Dock = DockStyle.Top;
        pnlBar4.Height = 4;

        lblCard4Title.AutoSize = true;
        lblCard4Title.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        lblCard4Title.ForeColor = Color.FromArgb(100, 116, 139);
        lblCard4Title.Location = new Point(14, 14);
        lblCard4Title.Text = "💰 CÔNG NỢ CHƯA THU";

        lblCard4Val.AutoSize = true;
        lblCard4Val.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblCard4Val.ForeColor = Color.FromArgb(220, 38, 38);
        lblCard4Val.Location = new Point(14, 40);
        lblCard4Val.Text = "0 đ";

        lblCard4Sub.AutoSize = true;
        lblCard4Sub.Font = new Font("Segoe UI", 8.75F);
        lblCard4Sub.ForeColor = Color.FromArgb(185, 28, 28);
        lblCard4Sub.Location = new Point(15, 82);
        lblCard4Sub.Text = "0 HĐ chưa thu | 0 quá hạn";

        // tlpBody
        tlpBody.BackColor = Color.FromArgb(241, 245, 249);
        tlpBody.ColumnCount = 2;
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        tlpBody.Controls.Add(pnlChartCard, 0, 0);
        tlpBody.Controls.Add(pnlRightCard, 1, 0);
        tlpBody.Dock = DockStyle.Fill;
        tlpBody.Padding = new Padding(10, 6, 10, 14);
        tlpBody.RowCount = 1;
        tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // pnlChartCard
        pnlChartCard.BackColor = Color.White;
        pnlChartCard.Controls.Add(pnlChartCanvas);
        pnlChartCard.Controls.Add(lblChartTitle);
        pnlChartCard.Dock = DockStyle.Fill;
        pnlChartCard.Margin = new Padding(5);
        pnlChartCard.Padding = new Padding(14, 10, 14, 12);

        lblChartTitle.Dock = DockStyle.Top;
        lblChartTitle.Font = new Font("Segoe UI Semibold", 10.25F, FontStyle.Bold);
        lblChartTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblChartTitle.Height = 30;
        lblChartTitle.Text = "📊 XU HƯỚNG DOANH THU PHÁT SINH VS. ĐÃ THU THEO KỲ";

        pnlChartCanvas.Dock = DockStyle.Fill;
        pnlChartCanvas.Paint += pnlChartCanvas_Paint;
        pnlChartCanvas.Resize += (_, _) => pnlChartCanvas.Invalidate();

        // pnlRightCard
        pnlRightCard.BackColor = Color.White;
        pnlRightCard.Controls.Add(flpQuickActions);
        pnlRightCard.Controls.Add(lblShortcutHint);
        pnlRightCard.Controls.Add(lblQuickTitle);
        pnlRightCard.Dock = DockStyle.Fill;
        pnlRightCard.Margin = new Padding(5);
        pnlRightCard.Padding = new Padding(16, 12, 16, 12);

        lblQuickTitle.Dock = DockStyle.Top;
        lblQuickTitle.Font = new Font("Segoe UI Semibold", 10.25F, FontStyle.Bold);
        lblQuickTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblQuickTitle.Height = 32;
        lblQuickTitle.Text = "⚡ THAO TÁC NGHIỆP VỤ NHANH";

        flpQuickActions.AutoScroll = true;
        flpQuickActions.Dock = DockStyle.Fill;
        flpQuickActions.FlowDirection = FlowDirection.TopDown;
        flpQuickActions.WrapContents = false;
        flpQuickActions.Resize += flpQuickActions_Resize;

        lblShortcutHint.BackColor = Color.FromArgb(248, 250, 252);
        lblShortcutHint.Dock = DockStyle.Bottom;
        lblShortcutHint.Font = new Font("Segoe UI", 8.75F);
        lblShortcutHint.ForeColor = Color.FromArgb(71, 85, 105);
        lblShortcutHint.Height = 76;
        lblShortcutHint.Padding = new Padding(10, 8, 10, 8);
        lblShortcutHint.Text =
            "⌨ Phím tắt chuẩn toàn hệ thống:\r\n" +
            "• [F5]: Làm mới dữ liệu   |   [Ctrl+F]: Tìm kiếm nhanh\r\n" +
            "• [Ctrl+P]: In chứng từ   |   [Ctrl+E]: Xuất Excel (.csv)";

        // frmDashboard
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1105, 640);
        Controls.Add(tlpBody);
        Controls.Add(tlpCards);
        Controls.Add(pnlWelcome);
        KeyPreview = true;
        Name = "frmDashboard";
        Text = "Bảng điều hành tổng quan";
        Load += frmDashboard_Load;
        KeyDown += frmDashboard_KeyDown;
        pnlWelcome.ResumeLayout(false);
        pnlWelcome.PerformLayout();
        tlpCards.ResumeLayout(false);
        pnlCard1.ResumeLayout(false);
        pnlCard1.PerformLayout();
        pnlCard2.ResumeLayout(false);
        pnlCard2.PerformLayout();
        pnlCard3.ResumeLayout(false);
        pnlCard3.PerformLayout();
        pnlCard4.ResumeLayout(false);
        pnlCard4.PerformLayout();
        tlpBody.ResumeLayout(false);
        pnlChartCard.ResumeLayout(false);
        pnlRightCard.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlWelcome;
    private Label lblWelcomeTitle;
    private Label lblWelcomeSub;
    private Button btnLamMoi;
    private TableLayoutPanel tlpCards;
    private Panel pnlCard1;
    private Panel pnlBar1;
    private Label lblCard1Title;
    private Label lblCard1Val;
    private Label lblCard1Sub;
    private Panel pnlCard2;
    private Panel pnlBar2;
    private Label lblCard2Title;
    private Label lblCard2Val;
    private Label lblCard2Sub;
    private Panel pnlCard3;
    private Panel pnlBar3;
    private Label lblCard3Title;
    private Label lblCard3Val;
    private Label lblCard3Sub;
    private Panel pnlCard4;
    private Panel pnlBar4;
    private Label lblCard4Title;
    private Label lblCard4Val;
    private Label lblCard4Sub;
    private TableLayoutPanel tlpBody;
    private Panel pnlChartCard;
    private Label lblChartTitle;
    private Panel pnlChartCanvas;
    private Panel pnlRightCard;
    private Label lblQuickTitle;
    private FlowLayoutPanel flpQuickActions;
    private Label lblShortcutHint;
}
