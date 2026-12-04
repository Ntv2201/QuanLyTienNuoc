using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Tiện ích chuẩn hóa giao diện WinForms (Màu sắc, Font tiếng Việt, DataGridView chống nháy)
/// </summary>
public static class UiHelper
{
    private static readonly ConditionalWeakTable<Button, object?> _hookedDisabledPaint = new();
    public static Color SidebarBg => ThemeManager.IsDarkMode ? ThemeManager.DarkSidebarBg : ThemeManager.LightSidebarBg;
    public static Color SidebarHover => ThemeManager.IsDarkMode ? ThemeManager.DarkSidebarHover : ThemeManager.LightSidebarHover;
    public static readonly Color SidebarActive = Color.FromArgb(2, 132, 199);   // Sky 600
    public static readonly Color PrimaryColor = Color.FromArgb(2, 132, 199);    // Sky 600
    public static readonly Color SuccessColor = Color.FromArgb(22, 163, 74);    // Green 600
    public static readonly Color WarningColor = Color.FromArgb(217, 119, 6);    // Amber 600
    public static readonly Color DangerColor = Color.FromArgb(220, 38, 38);     // Red 600
    public static readonly Color NeutralColor = Color.FromArgb(100, 116, 139);  // Slate 500
    public static Color ContentBg => ThemeManager.IsDarkMode ? ThemeManager.DarkContentBg : ThemeManager.LightContentBg;
    public static Color CardBg => ThemeManager.IsDarkMode ? ThemeManager.DarkCardBg : ThemeManager.LightCardBg;
    public static Color TextDark => ThemeManager.IsDarkMode ? ThemeManager.DarkTextPrimary : ThemeManager.LightTextDark;
    public static Color TextMuted => ThemeManager.IsDarkMode ? ThemeManager.DarkTextMuted : ThemeManager.LightTextMuted;

    public static void StyleDataGridView(DataGridView dgv, bool readOnly = true)
    {
        // Bật DoubleBuffered cho DataGridView để cuộn mượt không nhấp nháy
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgv,
            [true]);

        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = readOnly;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 38;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0)
        };

        dgv.RowTemplate.Height = 34;
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            Padding = new Padding(6, 0, 6, 0)
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            Padding = new Padding(6, 0, 6, 0)
        };

        ThemeManager.ApplyDataGridViewTheme(dgv);
    }

    public static void StyleThemeToggleButton(Button btn)
    {
        bool dark = ThemeManager.IsDarkMode;
        btn.Tag = "theme-toggle";
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = dark
            ? Color.FromArgb(71, 85, 105)
            : Color.FromArgb(203, 213, 225);
        btn.BackColor = dark
            ? Color.FromArgb(51, 65, 85)
            : Color.FromArgb(241, 245, 249);
        btn.ForeColor = dark
            ? Color.FromArgb(248, 250, 252)
            : Color.FromArgb(30, 41, 59);
        btn.Cursor = Cursors.Hand;
        btn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        btn.Text = dark ? "☀  Nền sáng" : "🌙  Nền tối";
    }

    public static void StyleButton(Button btn, Color bgColor, Color? foreColor = null)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = bgColor;
        btn.ForeColor = foreColor ?? Color.White;
        btn.Cursor = Cursors.Hand;
        btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);

        if (!_hookedDisabledPaint.TryGetValue(btn, out _))
        {
            _hookedDisabledPaint.Add(btn, null);
            btn.Paint += DisabledButton_Paint;
        }
    }

    private static void DisabledButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn || btn.Enabled)
            return;

        bool dark = ThemeManager.IsDarkMode;
        Color bg = dark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);
        Color border = dark ? Color.FromArgb(71, 85, 105) : Color.FromArgb(203, 213, 225);
        Color fg = dark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);

        using (var bgBrush = new SolidBrush(bg))
            e.Graphics.FillRectangle(bgBrush, btn.ClientRectangle);

        using (var borderPen = new Pen(border))
            e.Graphics.DrawRectangle(borderPen, 0, 0, btn.Width - 1, btn.Height - 1);

        TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        flags |= btn.TextAlign is ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft
            ? TextFormatFlags.Left
            : TextFormatFlags.HorizontalCenter;

        Rectangle textRect = Rectangle.Inflate(btn.ClientRectangle, -Math.Max(6, btn.Padding.Left), -2);
        TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, textRect, fg, flags);
    }

    public static void ShowInfo(string message, string title = "Thông báo") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowWarning(string message, string title = "Cảnh báo") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowError(string message, string title = "Lỗi") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string question, string title = "Xác nhận") =>
        MessageBox.Show(question, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// Bật DoubleBuffered cho Panel vẽ đồ họa GDI+ (Biểu đồ cột / thẻ KPI) để không bị nháy khi co giãn
    /// </summary>
    public static void EnableDoubleBuffer(Control ctrl)
    {
        typeof(Control).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            ctrl,
            [true]);
    }

    /// <summary>
    /// Xuất dữ liệu từ DataGridView ra file CSV chuẩn UTF-8 BOM (mở trực tiếp bằng Microsoft Excel không lỗi tiếng Việt)
    /// </summary>
    public static void ExportDataGridViewToCsv(DataGridView dgv, string suggestedPrefix)
    {
        if (dgv.Rows.Count == 0)
        {
            ShowWarning("Không có dữ liệu trên bảng để xuất ra Excel (.csv).");
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Xuất dữ liệu ra file Excel (.csv chuẩn UTF-8)",
            Filter = "Excel CSV UTF-8 (*.csv)|*.csv",
            FileName = $"{suggestedPrefix}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var visibleCols = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            var sb = new StringBuilder();

            // Dòng tiêu đề cột
            sb.AppendLine(string.Join(",", visibleCols.Select(c => EscapeCsv(c.HeaderText))));

            // Từng dòng dữ liệu
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = visibleCols.Select(col =>
                {
                    object? val = row.Cells[col.Index].FormattedValue ?? row.Cells[col.Index].Value;
                    return EscapeCsv(val?.ToString() ?? string.Empty);
                });
                sb.AppendLine(string.Join(",", cells));
            }

            // Ghi với UTF-8 BOM để Microsoft Excel nhận diện đúng bảng mã tiếng Việt có dấu
            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            if (Confirm($"Đã xuất thành công {dgv.Rows.Count} dòng dữ liệu ra file:\r\n{sfd.FileName}\r\n\r\nBạn có muốn mở file này ngay bây giờ không?",
                    "Xuất Excel thành công"))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = sfd.FileName,
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            ShowError($"Không thể xuất file Excel (.csv): {ex.Message}");
        }
    }

    private static string EscapeCsv(string input)
    {
        string cleaned = input.Replace("\r", " ").Replace("\n", " ").Trim();
        if (cleaned.Contains(',') || cleaned.Contains('"') || cleaned.Contains(';'))
        {
            return $"\"{cleaned.Replace("\"", "\"\"")}\"";
        }
        return cleaned;
    }
}
