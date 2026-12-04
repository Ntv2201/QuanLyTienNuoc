using QuanLyTienNuoc.BLL;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form Đăng nhập hệ thống &amp; Cấu hình nhanh máy chủ SQL Server mạng LAN
/// </summary>
public partial class frmLogin : Form
{
    private readonly NguoiDungBLL _nguoiDungBll = new();
    private readonly CauHinhKetNoiBLL _cauHinhBll = new();

    public frmLogin()
    {
        InitializeComponent();
        UiHelper.StyleButton(btnDangNhap, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnCauHinhServer, Color.FromArgb(51, 65, 85));
        UiHelper.StyleButton(btnThoat, Color.FromArgb(148, 163, 184));
        UiHelper.StyleThemeToggleButton(btnToggleTheme);
    }

    private void frmLogin_Load(object? sender, EventArgs e)
    {
        CapNhatThongTinServerHienTai();
        ApDungThemeGiaoDien();
        txtTenDangNhap.Focus();
    }

    private void ApDungThemeGiaoDien()
    {
        ThemeManager.ApplyTheme(this);
        UiHelper.StyleThemeToggleButton(btnToggleTheme);
    }

    private void btnToggleTheme_Click(object? sender, EventArgs e)
    {
        ThemeManager.ToggleTheme();
        ApDungThemeGiaoDien();
    }

    private void CapNhatThongTinServerHienTai()
    {
        string conn = _cauHinhBll.LayChuoiKetNoiHienTai();
        string serverName = @".\SQLEXPRESS";
        foreach (string seg in conn.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int idx = seg.IndexOf('=');
            if (idx > 0)
            {
                string key = seg[..idx].Trim().ToLowerInvariant();
                if (key is "server" or "data source")
                {
                    serverName = seg[(idx + 1)..].Trim();
                    break;
                }
            }
        }
        lblServerInfo.Text = $"Máy chủ SQL: {serverName}\r\nCSDL: QuanLyTienNuoc";
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '●';
    }

    private void btnDangNhap_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        btnDangNhap.Enabled = false;

        try
        {
            _nguoiDungBll.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);

            Hide();
            using var mainForm = new frmMain();
            mainForm.ShowDialog(this);

            if (mainForm.IsLoggingOut)
            {
                txtMatKhau.Clear();
                ApDungThemeGiaoDien();
                Show();
                CapNhatThongTinServerHienTai();
                txtTenDangNhap.Focus();
                txtTenDangNhap.SelectAll();
            }
            else
            {
                Close();
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            UiHelper.ShowWarning(ex.Message, "Đăng nhập không thành công");
            txtMatKhau.SelectAll();
            txtMatKhau.Focus();
        }
        catch (ArgumentException ex)
        {
            UiHelper.ShowWarning(ex.Message, "Thiếu thông tin");
        }
        catch (Exception ex)
        {
            UiHelper.ShowError(
                $"Không thể kết nối CSDL hoặc xử lý đăng nhập:\r\n{ex.Message}\r\n\r\nGợi ý: Nhấn nút '⚙ Cấu hình Server' để kiểm tra địa chỉ SQL Server.",
                "Lỗi kết nối máy chủ");
        }
        finally
        {
            btnDangNhap.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    private void btnCauHinhServer_Click(object? sender, EventArgs e)
    {
        using var frm = new frmCauHinhKetNoi();
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            CapNhatThongTinServerHienTai();
        }
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }
}
