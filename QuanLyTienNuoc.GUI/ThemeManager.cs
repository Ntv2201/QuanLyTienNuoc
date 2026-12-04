using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace QuanLyTienNuoc.GUI;

public enum AppTheme
{
    Light,
    Dark
}

/// <summary>
/// Quản lý chuyển đổi giao diện Nền sáng (Light) / Nền tối (Dark) cho toàn bộ ứng dụng WinForms
/// </summary>
public static class ThemeManager
{
    private sealed class ControlSnapshot
    {
        public Color BackColor { get; set; }
        public Color ForeColor { get; set; }
        public FlatStyle? ComboFlatStyle { get; set; }
    }

    private sealed class ColumnStyleSnapshot
    {
        public Color BackColor { get; set; }
        public Color ForeColor { get; set; }
    }

    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaUseImmersiveDarkModeFallback = 19;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private static readonly ConditionalWeakTable<Control, ControlSnapshot> _snapshots = new();
    private static readonly ConditionalWeakTable<DataGridViewColumn, ColumnStyleSnapshot> _colSnapshots = new();
    private static readonly ConditionalWeakTable<DataGridView, object?> _hookedGrids = new();
    private static readonly ConditionalWeakTable<TextBox, object?> _hookedTextBoxes = new();
    private static readonly ConditionalWeakTable<Form, object?> _hookedForms = new();

    private static bool _isApplying;

    private static string ThemeConfigPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "QuanLyTienNuoc",
        "theme.txt");

    // Bảng màu Light
    public static readonly Color LightContentBg = Color.FromArgb(241, 245, 249);
    public static readonly Color LightCardBg = Color.White;
    public static readonly Color LightTextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color LightTextMuted = Color.FromArgb(100, 116, 139);
    public static readonly Color LightSidebarBg = Color.FromArgb(15, 23, 42);
    public static readonly Color LightSidebarHover = Color.FromArgb(30, 41, 59);
    public static readonly Color LightSidebarPanelBg = Color.FromArgb(12, 19, 36);
    public static readonly Color LightSidebarButtonBg = Color.FromArgb(30, 41, 59);

    // Bảng màu Dark (Slate Dark - độ tương phản cao)
    public static readonly Color DarkContentBg = Color.FromArgb(15, 23, 42);
    public static readonly Color DarkCardBg = Color.FromArgb(30, 41, 59);
    public static readonly Color DarkSurfaceAlt = Color.FromArgb(45, 58, 79);
    public static readonly Color DarkInputBg = Color.FromArgb(15, 23, 42);
    public static readonly Color DarkInputReadOnlyBg = Color.FromArgb(51, 65, 85);
    public static readonly Color DarkGridBg = Color.FromArgb(30, 41, 59);
    public static readonly Color DarkGridAltRowBg = Color.FromArgb(38, 52, 74);
    public static readonly Color DarkGridHeaderBg = Color.FromArgb(17, 24, 39);
    public static readonly Color DarkGridLine = Color.FromArgb(51, 65, 85);
    public static readonly Color DarkTextPrimary = Color.FromArgb(248, 250, 252);
    public static readonly Color DarkTextSecondary = Color.FromArgb(226, 232, 240);
    public static readonly Color DarkTextMuted = Color.FromArgb(203, 213, 225);
    public static readonly Color DarkSidebarBg = Color.FromArgb(10, 15, 28);
    public static readonly Color DarkSidebarHover = Color.FromArgb(30, 41, 59);
    public static readonly Color DarkSidebarPanelBg = Color.FromArgb(7, 11, 22);
    public static readonly Color DarkSidebarButtonBg = Color.FromArgb(24, 34, 54);

    public static AppTheme CurrentTheme { get; private set; } = LoadSavedTheme();
    public static bool IsDarkMode => CurrentTheme == AppTheme.Dark;

    public static AppTheme ToggleTheme()
    {
        AppTheme next = IsDarkMode ? AppTheme.Light : AppTheme.Dark;
        SetTheme(next);
        return next;
    }

    public static void SetTheme(AppTheme theme)
    {
        CurrentTheme = theme;
        SaveTheme(theme);
    }

    private static AppTheme LoadSavedTheme()
    {
        try
        {
            if (File.Exists(ThemeConfigPath))
            {
                string raw = File.ReadAllText(ThemeConfigPath).Trim();
                if (Enum.TryParse<AppTheme>(raw, ignoreCase: true, out var parsed))
                    return parsed;
            }
        }
        catch
        {
            // Bỏ qua lỗi đọc file cấu hình theme cá nhân
        }

        return AppTheme.Light;
    }

    private static void SaveTheme(AppTheme theme)
    {
        try
        {
            string? dir = Path.GetDirectoryName(ThemeConfigPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(ThemeConfigPath, theme.ToString());
        }
        catch
        {
            // Không làm gián đoạn ứng dụng nếu không ghi được file cấu hình
        }
    }

    public static void ApplyTheme(Control root)
    {
        if (root == null || root.IsDisposed)
            return;

        bool wasApplying = _isApplying;
        _isApplying = true;
        try
        {
            if (root is Form form)
            {
                if (!_hookedForms.TryGetValue(form, out _))
                {
                    _hookedForms.Add(form, null);
                    form.HandleCreated += (_, _) => ApplyTitleBarTheme(form);
                }

                if (form.IsHandleCreated)
                    ApplyTitleBarTheme(form);
            }

            // Phải chụp màu Light gốc của toàn bộ cây control trước khi đổi BackColor của container cha
            CaptureSnapshotsRecursive(root);
            ApplyControlRecursive(root);
        }
        finally
        {
            _isApplying = wasApplying;
        }
    }

    private static void CaptureSnapshotsRecursive(Control ctrl)
    {
        if (ctrl.Tag?.ToString() == "theme-skip")
            return;

        CaptureSnapshot(ctrl);
        if (ctrl is DataGridView)
            return;

        foreach (Control child in ctrl.Controls)
        {
            CaptureSnapshotsRecursive(child);
        }
    }

    private static void ApplyControlRecursive(Control ctrl)
    {
        if (ctrl.Tag?.ToString() == "theme-skip")
            return;

        var snap = CaptureSnapshot(ctrl);

        if (ctrl is DataGridView dgv)
        {
            ApplyDataGridViewTheme(dgv);
            return;
        }

        if (ctrl is Button btn)
        {
            if (btn.Tag?.ToString() != "theme-toggle")
            {
                if (IsDarkMode)
                {
                    if (IsLightNeutralSurface(snap.BackColor))
                    {
                        btn.BackColor = DarkCardBg;
                        btn.ForeColor = DarkTextPrimary;
                    }
                    else if (snap.BackColor.GetBrightness() > 0.55f && GetChroma(snap.BackColor) <= 50)
                    {
                        btn.BackColor = Color.FromArgb(71, 85, 105);
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = snap.BackColor;
                        btn.ForeColor = snap.ForeColor;
                    }
                }
                else
                {
                    btn.BackColor = snap.BackColor;
                    btn.ForeColor = snap.ForeColor;
                }
            }
            btn.Invalidate();
        }
        else if (ctrl is TextBoxBase textInput)
        {
            if (textInput is TextBox tb && !_hookedTextBoxes.TryGetValue(tb, out _))
            {
                _hookedTextBoxes.Add(tb, null);
                tb.BackColorChanged += TextBox_BackColorChanged;
            }

            if (IsDarkMode)
            {
                bool useReadOnlyBg = textInput.ReadOnly || IsNearlyContentSlate(snap.BackColor);
                textInput.BackColor = useReadOnlyBg ? DarkInputReadOnlyBg : DarkInputBg;
                textInput.ForeColor = DarkTextPrimary;
            }
            else
            {
                textInput.BackColor = snap.BackColor;
                textInput.ForeColor = snap.ForeColor;
            }
        }
        else if (ctrl is ComboBox cbo)
        {
            if (IsDarkMode)
            {
                cbo.FlatStyle = FlatStyle.Flat;
                cbo.BackColor = DarkInputBg;
                cbo.ForeColor = DarkTextPrimary;
            }
            else
            {
                if (snap.ComboFlatStyle.HasValue)
                    cbo.FlatStyle = snap.ComboFlatStyle.Value;
                cbo.BackColor = snap.BackColor;
                cbo.ForeColor = snap.ForeColor;
            }
        }
        else if (ctrl is NumericUpDown nud)
        {
            if (IsDarkMode)
            {
                nud.BackColor = DarkInputBg;
                nud.ForeColor = DarkTextPrimary;
            }
            else
            {
                nud.BackColor = snap.BackColor;
                nud.ForeColor = snap.ForeColor;
            }
        }
        else if (ctrl is CheckBox or RadioButton or GroupBox)
        {
            if (IsDarkMode)
            {
                if (snap.BackColor != Color.Transparent && snap.BackColor.A > 0)
                    ctrl.BackColor = MapContainerBgToDark(snap.BackColor);
                ctrl.ForeColor = MapTextFgToDark(snap.ForeColor);
            }
            else
            {
                ctrl.BackColor = snap.BackColor;
                ctrl.ForeColor = snap.ForeColor;
            }
        }
        else if (ctrl is Label lbl)
        {
            if (IsDarkMode)
            {
                bool isDarkOrAccentBadge = snap.BackColor != Color.Transparent
                    && snap.BackColor.A > 0
                    && snap.BackColor.GetBrightness() <= 0.65f
                    && snap.ForeColor.GetBrightness() >= 0.65f;

                if (isDarkOrAccentBadge)
                {
                    lbl.BackColor = snap.BackColor;
                    lbl.ForeColor = snap.ForeColor;
                }
                else
                {
                    if (snap.BackColor != Color.Transparent && snap.BackColor.A > 0)
                        lbl.BackColor = MapContainerBgToDark(snap.BackColor);
                    lbl.ForeColor = MapTextFgToDark(snap.ForeColor);
                }
            }
            else
            {
                lbl.BackColor = snap.BackColor;
                lbl.ForeColor = snap.ForeColor;
            }
        }
        else
        {
            if (IsDarkMode)
            {
                if (snap.BackColor != Color.Transparent && snap.BackColor.A > 0)
                    ctrl.BackColor = MapContainerBgToDark(snap.BackColor);

                if (snap.ForeColor.GetBrightness() < 0.58f)
                    ctrl.ForeColor = MapTextFgToDark(snap.ForeColor);
            }
            else
            {
                ctrl.BackColor = snap.BackColor;
                ctrl.ForeColor = snap.ForeColor;
            }
        }

        foreach (Control child in ctrl.Controls)
        {
            ApplyControlRecursive(child);
        }
    }

    public static void ApplyDataGridViewTheme(DataGridView dgv)
    {
        if (!_hookedGrids.TryGetValue(dgv, out _))
        {
            _hookedGrids.Add(dgv, null);
            dgv.CellFormatting += DataGridView_ThemeCellFormatting;
        }

        if (IsDarkMode)
        {
            dgv.BackgroundColor = DarkGridBg;
            dgv.GridColor = DarkGridLine;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = DarkGridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = DarkTextPrimary;

            dgv.DefaultCellStyle.BackColor = DarkGridBg;
            dgv.DefaultCellStyle.ForeColor = DarkTextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(3, 105, 161);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = DarkGridAltRowBg;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = DarkTextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(3, 105, 161);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }
        else
        {
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(226, 232, 240);

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = LightTextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(12, 74, 110);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = LightTextDark;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(12, 74, 110);
        }

        foreach (DataGridViewColumn col in dgv.Columns)
        {
            if (!_colSnapshots.TryGetValue(col, out var colSnap))
            {
                colSnap = new ColumnStyleSnapshot
                {
                    BackColor = col.DefaultCellStyle.BackColor,
                    ForeColor = col.DefaultCellStyle.ForeColor
                };
                _colSnapshots.Add(col, colSnap);
            }

            if (IsDarkMode)
            {
                if (colSnap.BackColor != Color.Empty)
                    col.DefaultCellStyle.BackColor = MapContainerBgToDark(colSnap.BackColor);
                if (colSnap.ForeColor != Color.Empty)
                    col.DefaultCellStyle.ForeColor = MapTextFgToDark(colSnap.ForeColor);
            }
            else
            {
                col.DefaultCellStyle.BackColor = colSnap.BackColor;
                col.DefaultCellStyle.ForeColor = colSnap.ForeColor;
            }
        }

        dgv.Invalidate();
    }

    private static void DataGridView_ThemeCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (!IsDarkMode || e.CellStyle == null || e.RowIndex < 0)
            return;

        if (e.CellStyle.BackColor != Color.Empty && e.CellStyle.BackColor.GetBrightness() > 0.65f)
            e.CellStyle.BackColor = MapContainerBgToDark(e.CellStyle.BackColor);

        if (e.CellStyle.ForeColor != Color.Empty && e.CellStyle.ForeColor.GetBrightness() < 0.55f)
            e.CellStyle.ForeColor = MapTextFgToDark(e.CellStyle.ForeColor);
    }

    private static void TextBox_BackColorChanged(object? sender, EventArgs e)
    {
        if (_isApplying || sender is not TextBox tb)
            return;

        if (!_snapshots.TryGetValue(tb, out var snap))
            return;

        Color newColor = tb.BackColor;
        snap.BackColor = newColor;

        if (!IsDarkMode)
            return;

        if (IsNearlyWhite(newColor) || IsNearlyContentSlate(newColor))
        {
            _isApplying = true;
            try
            {
                tb.BackColor = tb.ReadOnly || IsNearlyContentSlate(newColor)
                    ? DarkInputReadOnlyBg
                    : DarkInputBg;
            }
            finally
            {
                _isApplying = false;
            }
        }
    }

    private static ControlSnapshot CaptureSnapshot(Control ctrl)
    {
        if (_snapshots.TryGetValue(ctrl, out var existing))
            return existing;

        var snap = new ControlSnapshot
        {
            BackColor = ctrl.BackColor,
            ForeColor = ctrl.ForeColor,
            ComboFlatStyle = ctrl is ComboBox cbo ? cbo.FlatStyle : null
        };
        _snapshots.Add(ctrl, snap);
        return snap;
    }

    private static void ApplyTitleBarTheme(Form form)
    {
        try
        {
            int useDark = IsDarkMode ? 1 : 0;
            if (DwmSetWindowAttribute(form.Handle, DwmwaUseImmersiveDarkMode, ref useDark, sizeof(int)) != 0)
            {
                DwmSetWindowAttribute(form.Handle, DwmwaUseImmersiveDarkModeFallback, ref useDark, sizeof(int));
            }
        }
        catch
        {
            // Bỏ qua trên các phiên bản Windows không hỗ trợ DWM attribute
        }
    }

    private static int GetChroma(Color c) =>
        Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B));

    private static bool IsLightNeutralSurface(Color c) =>
        c.GetBrightness() > 0.72f && GetChroma(c) <= 50;

    private static bool IsNearlyWhite(Color c) =>
        c.R >= 250 && c.G >= 250 && c.B >= 250;

    private static bool IsNearlyContentSlate(Color c) =>
        c.R >= 235 && c.R <= 246 && c.G >= 240 && c.G <= 249 && c.B >= 244 && c.B <= 252;

    private static Color MapContainerBgToDark(Color light)
    {
        if (light.GetBrightness() <= 0.40f)
            return light;

        if (IsNearlyWhite(light))
            return DarkCardBg;

        if (IsNearlyContentSlate(light) || light == SystemColors.Control)
            return DarkContentBg;

        if (GetChroma(light) <= 50)
            return DarkSurfaceAlt;

        // Nền pastel có màu (xanh, vàng, đỏ nhạt...): giữ tông màu nhưng hạ độ sáng xuống nền tối
        return HslToColor(light.GetHue(), Math.Min(light.GetSaturation(), 0.48f), 0.22f);
    }

    private static Color MapTextFgToDark(Color fg)
    {
        float brightness = fg.GetBrightness();
        if (brightness >= 0.68f)
            return fg;

        if (GetChroma(fg) <= 50)
        {
            if (brightness < 0.25f) return DarkTextPrimary;
            if (brightness < 0.36f) return DarkTextSecondary;
            return DarkTextMuted;
        }

        // Chữ màu đậm (đỏ, xanh lá, xanh dương, cam...): nâng độ sáng lên dễ đọc trên nền tối
        return HslToColor(fg.GetHue(), Math.Clamp(fg.GetSaturation(), 0.60f, 0.88f), 0.76f);
    }

    private static Color HslToColor(float hue, float saturation, float lightness)
    {
        float q = lightness < 0.5f
            ? lightness * (1f + saturation)
            : lightness + saturation - lightness * saturation;
        float p = 2f * lightness - q;
        float hk = hue / 360f;

        float r = HueToRgb(p, q, hk + 1f / 3f);
        float g = HueToRgb(p, q, hk);
        float b = HueToRgb(p, q, hk - 1f / 3f);

        return Color.FromArgb(
            Math.Clamp((int)Math.Round(r * 255f), 0, 255),
            Math.Clamp((int)Math.Round(g * 255f), 0, 255),
            Math.Clamp((int)Math.Round(b * 255f), 0, 255));
    }

    private static float HueToRgb(float p, float q, float t)
    {
        if (t < 0f) t += 1f;
        if (t > 1f) t -= 1f;
        if (t < 1f / 6f) return p + (q - p) * 6f * t;
        if (t < 1f / 2f) return q;
        if (t < 2f / 3f) return p + (q - p) * (2f / 3f - t) * 6f;
        return p;
    }
}
