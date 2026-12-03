namespace QuanLyTienNuoc.GUI;

partial class frmDoiMatKhau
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
        pnlCard = new Panel();
        lblCardTitle = new Label();
        lblUserInfo = new Label();
        lblOldPass = new Label();
        txtMatKhauCu = new TextBox();
        lblNewPass = new Label();
        txtMatKhauMoi = new TextBox();
        lblConfirmPass = new Label();
        txtXacNhan = new TextBox();
        chkHienMatKhau = new CheckBox();
        btnLuu = new Button();
        btnLamMoi = new Button();
        pnlCard.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.BackColor = Color.White;
        pnlCard.BorderStyle = BorderStyle.FixedSingle;
        pnlCard.Controls.Add(btnLamMoi);
        pnlCard.Controls.Add(btnLuu);
        pnlCard.Controls.Add(chkHienMatKhau);
        pnlCard.Controls.Add(txtXacNhan);
        pnlCard.Controls.Add(lblConfirmPass);
        pnlCard.Controls.Add(txtMatKhauMoi);
        pnlCard.Controls.Add(lblNewPass);
        pnlCard.Controls.Add(txtMatKhauCu);
        pnlCard.Controls.Add(lblOldPass);
        pnlCard.Controls.Add(lblUserInfo);
        pnlCard.Controls.Add(lblCardTitle);
        pnlCard.Location = new Point(40, 32);
        pnlCard.Size = new Size(480, 410);

        // lblCardTitle
        lblCardTitle.AutoSize = true;
        lblCardTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblCardTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblCardTitle.Location = new Point(28, 22);
        lblCardTitle.Text = "ĐỔI MẬT KHẨU CÁ NHÂN";

        // lblUserInfo
        lblUserInfo.AutoSize = true;
        lblUserInfo.Font = new Font("Segoe UI", 9.5F);
        lblUserInfo.ForeColor = Color.FromArgb(2, 132, 199);
        lblUserInfo.Location = new Point(30, 56);
        lblUserInfo.Text = "Tài khoản: ...";

        // lblOldPass
        lblOldPass.AutoSize = true;
        lblOldPass.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblOldPass.Location = new Point(30, 96);
        lblOldPass.Text = "Mật khẩu hiện tại (*)";

        // txtMatKhauCu
        txtMatKhauCu.Font = new Font("Segoe UI", 10.5F);
        txtMatKhauCu.Location = new Point(30, 120);
        txtMatKhauCu.PasswordChar = '●';
        txtMatKhauCu.Size = new Size(416, 26);

        // lblNewPass
        lblNewPass.AutoSize = true;
        lblNewPass.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblNewPass.Location = new Point(30, 162);
        lblNewPass.Text = "Mật khẩu mới (tối thiểu 6 ký tự) (*)";

        // txtMatKhauMoi
        txtMatKhauMoi.Font = new Font("Segoe UI", 10.5F);
        txtMatKhauMoi.Location = new Point(30, 186);
        txtMatKhauMoi.PasswordChar = '●';
        txtMatKhauMoi.Size = new Size(416, 26);

        // lblConfirmPass
        lblConfirmPass.AutoSize = true;
        lblConfirmPass.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblConfirmPass.Location = new Point(30, 228);
        lblConfirmPass.Text = "Xác nhận mật khẩu mới (*)";

        // txtXacNhan
        txtXacNhan.Font = new Font("Segoe UI", 10.5F);
        txtXacNhan.Location = new Point(30, 252);
        txtXacNhan.PasswordChar = '●';
        txtXacNhan.Size = new Size(416, 26);

        // chkHienMatKhau
        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Font = new Font("Segoe UI", 9.5F);
        chkHienMatKhau.Location = new Point(30, 290);
        chkHienMatKhau.Text = "Hiển thị các ô mật khẩu";
        chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

        // btnLuu
        btnLuu.Location = new Point(30, 334);
        btnLuu.Size = new Size(210, 40);
        btnLuu.Text = "Cập nhật mật khẩu";
        btnLuu.Click += btnLuu_Click;

        // btnLamMoi
        btnLamMoi.Location = new Point(256, 334);
        btnLamMoi.Size = new Size(190, 40);
        btnLamMoi.Text = "Nhập lại";
        btnLamMoi.Click += btnLamMoi_Click;

        // frmDoiMatKhau
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(860, 560);
        Controls.Add(pnlCard);
        Name = "frmDoiMatKhau";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đổi mật khẩu cá nhân";
        Load += frmDoiMatKhau_Load;
        Resize += frmDoiMatKhau_Resize;
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlCard = null!;
    private Label lblCardTitle = null!;
    private Label lblUserInfo = null!;
    private Label lblOldPass = null!;
    private TextBox txtMatKhauCu = null!;
    private Label lblNewPass = null!;
    private TextBox txtMatKhauMoi = null!;
    private Label lblConfirmPass = null!;
    private TextBox txtXacNhan = null!;
    private CheckBox chkHienMatKhau = null!;
    private Button btnLuu = null!;
    private Button btnLamMoi = null!;
}
