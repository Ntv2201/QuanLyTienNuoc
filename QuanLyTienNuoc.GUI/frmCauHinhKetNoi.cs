using QuanLyTienNuoc.BLL;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Form cấu hình nhanh chuỗi kết nối SQL Server phục vụ triển khai mạng LAN Client-Server
/// </summary>
public partial class frmCauHinhKetNoi : Form
{
    private readonly CauHinhKetNoiBLL _cauHinhBll = new();

    public frmCauHinhKetNoi()
    {
        InitializeComponent();
        UiHelper.StyleButton(btnTaoChuoi, Color.FromArgb(51, 65, 85));
        UiHelper.StyleButton(btnTest, UiHelper.PrimaryColor);
        UiHelper.StyleButton(btnDefault, UiHelper.NeutralColor);
        UiHelper.StyleButton(btnSave, UiHelper.SuccessColor);
        UiHelper.StyleButton(btnClose, Color.FromArgb(148, 163, 184));
    }

    private void frmCauHinhKetNoi_Load(object? sender, EventArgs e)
    {
        ThemeManager.ApplyTheme(this);
        string currentConn = _cauHinhBll.LayChuoiKetNoiHienTai();
        txtConnectionString.Text = currentConn;
        PhanTichChuoiKetNoiLenForm(currentConn);
    }

    private void PhanTichChuoiKetNoiLenForm(string connStr)
    {
        try
        {
            var pairs = connStr.Split(';', StringSplitOptions.RemoveEmptyEntries);
            string server = @".\SQLEXPRESS";
            string db = "QuanLyTienNuoc";
            bool winAuth = true;
            string user = "";
            string pass = "";

            foreach (string p in pairs)
            {
                int idx = p.IndexOf('=');
                if (idx <= 0) continue;
                string key = p[..idx].Trim().ToLowerInvariant();
                string val = p[(idx + 1)..].Trim();

                if (key is "server" or "data source")
                    server = val;
                else if (key is "database" or "initial catalog")
                    db = val;
                else if (key is "trusted_connection" or "integrated security")
                    winAuth = val.Equals("true", StringComparison.OrdinalIgnoreCase) || val.Equals("sspi", StringComparison.OrdinalIgnoreCase);
                else if (key is "user id" or "uid")
                {
                    user = val;
                    winAuth = false;
                }
                else if (key is "password" or "pwd")
                {
                    pass = val;
                }
            }

            txtServer.Text = server;
            txtDatabase.Text = db;
            rdoWindowsAuth.Checked = winAuth;
            rdoSqlAuth.Checked = !winAuth;
            txtSqlUser.Text = user;
            txtSqlPass.Text = pass;
        }
        catch
        {
            txtServer.Text = @".\SQLEXPRESS";
            txtDatabase.Text = "QuanLyTienNuoc";
        }
    }

    private void AuthMode_CheckedChanged(object? sender, EventArgs e)
    {
        bool useSqlAuth = rdoSqlAuth.Checked;
        txtSqlUser.Enabled = useSqlAuth;
        txtSqlPass.Enabled = useSqlAuth;
    }

    private void btnTaoChuoi_Click(object? sender, EventArgs e)
    {
        try
        {
            txtConnectionString.Text = _cauHinhBll.TaoChuoiKetNoi(
                txtServer.Text,
                txtDatabase.Text,
                rdoWindowsAuth.Checked,
                txtSqlUser.Text,
                txtSqlPass.Text);

            lblStatus.ForeColor = UiHelper.PrimaryColor;
            lblStatus.Text = "Đã cập nhật chuỗi kết nối bên dưới. Hãy nhấn 'Kiểm tra kết nối' hoặc 'Lưu cấu hình'.";
        }
        catch (Exception ex)
        {
            UiHelper.ShowWarning(ex.Message);
        }
    }

    private void btnTest_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        lblStatus.ForeColor = UiHelper.TextMuted;
        lblStatus.Text = "Đang kiểm tra kết nối tới SQL Server...";
        Application.DoEvents();

        try
        {
            bool ok = _cauHinhBll.KiemTraKetNoi(txtConnectionString.Text, out string msg);
            lblStatus.ForeColor = ok ? UiHelper.SuccessColor : UiHelper.DangerColor;
            lblStatus.Text = msg;

            if (ok)
                UiHelper.ShowInfo(msg, "Kết nối thành công");
            else
                UiHelper.ShowError(msg, "Kết nối thất bại");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnDefault_Click(object? sender, EventArgs e)
    {
        string def = _cauHinhBll.LayChuoiKetNoiMacDinh();
        txtConnectionString.Text = def;
        PhanTichChuoiKetNoiLenForm(def);
        lblStatus.ForeColor = UiHelper.PrimaryColor;
        lblStatus.Text = "Đã khôi phục chuỗi kết nối mặc định (.\\SQLEXPRESS). Nhấn 'Lưu cấu hình' để áp dụng.";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            _cauHinhBll.LuuChuoiKetNoi(txtConnectionString.Text);
            UiHelper.ShowInfo("Đã lưu cấu hình kết nối máy chủ SQL Server thành công!", "Thành công");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiHelper.ShowError($"Không thể lưu cấu hình: {ex.Message}");
        }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
