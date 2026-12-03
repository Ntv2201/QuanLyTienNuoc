namespace QuanLyTienNuoc.BLL;

/// <summary>
/// Tiện ích đọc số tiền VNĐ thành chữ tiếng Việt chuẩn kế toán (phục vụ In hóa đơn &amp; In biên nhận thu tiền)
/// </summary>
public static class SoTienBangChuHelper
{
    private static readonly string[] ChuSo =
        ["không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín"];

    private static readonly string[] HangDonVi =
        ["", "nghìn", "triệu", "tỷ", "nghìn tỷ", "triệu tỷ"];

    public static string DocSoTien(decimal soTien)
    {
        long so = (long)Math.Round(Math.Abs(soTien), 0, MidpointRounding.AwayFromZero);
        if (so == 0)
            return "Không đồng chẵn.";

        var nhomBaSo = new List<int>();
        while (so > 0)
        {
            nhomBaSo.Add((int)(so % 1000));
            so /= 1000;
        }

        var parts = new List<string>();
        for (int i = nhomBaSo.Count - 1; i >= 0; i--)
        {
            int block = nhomBaSo[i];
            if (block == 0) continue;

            bool docDayDuHangTram = i < nhomBaSo.Count - 1;
            string blockText = DocBaChuSo(block, docDayDuHangTram);
            string donVi = HangDonVi[i];
            parts.Add(string.IsNullOrEmpty(donVi) ? blockText : $"{blockText} {donVi}");
        }

        string ketQua = string.Join(" ", parts).Trim();
        if (ketQua.Length > 0)
        {
            ketQua = char.ToUpper(ketQua[0]) + ketQua[1..] + " đồng chẵn.";
        }
        return ketQua;
    }

    private static string DocBaChuSo(int so, bool docDayDuTram)
    {
        int tram = so / 100;
        int chuc = (so % 100) / 10;
        int donVi = so % 10;
        var words = new List<string>();

        if (tram > 0 || docDayDuTram)
        {
            words.Add($"{ChuSo[tram]} trăm");
        }

        if (chuc > 1)
        {
            words.Add($"{ChuSo[chuc]} mươi");
            if (donVi == 1) words.Add("mốt");
            else if (donVi == 4) words.Add("tư");
            else if (donVi == 5) words.Add("lăm");
            else if (donVi > 0) words.Add(ChuSo[donVi]);
        }
        else if (chuc == 1)
        {
            words.Add("mười");
            if (donVi == 5) words.Add("lăm");
            else if (donVi > 0) words.Add(ChuSo[donVi]);
        }
        else if (chuc == 0 && donVi > 0)
        {
            if (tram > 0 || docDayDuTram)
                words.Add("lẻ");
            words.Add(ChuSo[donVi]);
        }

        return string.Join(" ", words);
    }
}
