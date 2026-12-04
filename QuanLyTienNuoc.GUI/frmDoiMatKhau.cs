using QuanLyTienNuoc.BLL;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Đổi mật khẩu cá nhân (dùng cho mọi vai trò đăng nhập)
/// </summary>
public partial class frmDoiMatKhau : Form
{
    private readonly NguoiDungBLL _nguoiDungBll = new();

    public frmDoiMatKhau()
    {
        InitializeComponent();
        UiHelper.StyleButton(btnLuu, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnLamMoi, UiHelper.NeutralColor);
    }

    private void frmDoiMatKhau_Load(object? sender, EventArgs e)
    {
        ThemeManager.ApplyTheme(this);
        CanGiuaThe();
        var current = UserSession.CurrentUser;
        if (current != null)
        {
            lblUserInfo.Text = $"Tài khoản: {current.TenDangNhap} — {current.HoTen} ({current.TenVaiTro})";
        }
        txtMatKhauCu.Focus();
    }

    private void frmDoiMatKhau_Resize(object? sender, EventArgs e)
    {
        CanGiuaThe();
    }

    private void CanGiuaThe()
    {
        pnlCard.Left = Math.Max(24, (ClientSize.Width - pnlCard.Width) / 2);
        pnlCard.Top = Math.Max(24, (ClientSize.Height - pnlCard.Height) / 2);
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        char mask = chkHienMatKhau.Checked ? '\0' : '●';
        txtMatKhauCu.PasswordChar = mask;
        txtMatKhauMoi.PasswordChar = mask;
        txtXacNhan.PasswordChar = mask;
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        var current = UserSession.CurrentUser;
        if (current == null)
        {
            UiHelper.ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
            return;
        }

        try
        {
            _nguoiDungBll.DoiMatKhau(
                current.MaND,
                txtMatKhauCu.Text,
                txtMatKhauMoi.Text,
                txtXacNhan.Text);

            UiHelper.ShowInfo("Đổi mật khẩu thành công! Mật khẩu mới đã được mã hóa SHA-256.", "Thành công");
            XoaTrangO();

            if (TopLevel && Modal)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        XoaTrangO();
    }

    private void XoaTrangO()
    {
        txtMatKhauCu.Clear();
        txtMatKhauMoi.Clear();
        txtXacNhan.Clear();
        txtMatKhauCu.Focus();
    }
}
