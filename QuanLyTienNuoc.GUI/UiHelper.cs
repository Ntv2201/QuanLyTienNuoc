using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace QuanLyTienNuoc.GUI;

/// <summary>
/// Tiện ích chuẩn hóa giao diện WinForms (Màu sắc, Font tiếng Việt, DataGridView chống nháy)
/// </summary>
public static class UiHelper
{
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);        // Slate 900
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);     // Slate 800
    public static readonly Color SidebarActive = Color.FromArgb(2, 132, 199);   // Sky 600
    public static readonly Color PrimaryColor = Color.FromArgb(2, 132, 199);    // Sky 600
    public static readonly Color SuccessColor = Color.FromArgb(22, 163, 74);    // Green 600
    public static readonly Color WarningColor = Color.FromArgb(217, 119, 6);    // Amber 600
    public static readonly Color DangerColor = Color.FromArgb(220, 38, 38);     // Red 600
    public static readonly Color NeutralColor = Color.FromArgb(100, 116, 139);  // Slate 500
    public static readonly Color ContentBg = Color.FromArgb(241, 245, 249);     // Slate 100
    public static readonly Color CardBg = Color.White;
    public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

    public static void StyleDataGridView(DataGridView dgv, bool readOnly = true)
    {
        // Bật DoubleBuffered cho DataGridView để cuộn mượt không nhấp nháy
        typeof(DataGridView).InvokeMember(
            "DoubleBuffered",
            BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
            null,
            dgv,
            [true]);

        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = Color.FromArgb(226, 232, 240);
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
            BackColor = Color.FromArgb(30, 58, 138),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0)
        };

        dgv.RowTemplate.Height = 34;
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextDark,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            SelectionBackColor = Color.FromArgb(224, 242, 254),
            SelectionForeColor = Color.FromArgb(12, 74, 110),
            Padding = new Padding(6, 0, 6, 0)
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = TextDark,
            SelectionBackColor = Color.FromArgb(224, 242, 254),
            SelectionForeColor = Color.FromArgb(12, 74, 110),
            Padding = new Padding(6, 0, 6, 0)
        };
    }

    public static void StyleButton(Button btn, Color bgColor, Color? foreColor = null)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = bgColor;
        btn.ForeColor = foreColor ?? Color.White;
        btn.Cursor = Cursors.Hand;
        btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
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
