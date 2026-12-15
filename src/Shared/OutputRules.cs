using System;
using System.Linq;

namespace PrintToImage.Shared
{
    internal static class OutputRules
    {
        internal static string SafeName(string title)
        {
            const string forbidden = "<>:\"/\\|?*";
            var clean = new string((title ?? "Print").Select(c => c < 32 || forbidden.IndexOf(c) >= 0 ? '_' : c).ToArray());
            clean = clean.Substring(0, Math.Min(clean.Length, 80)).Trim().TrimEnd('.');
            if (string.IsNullOrWhiteSpace(clean)) clean = "Print";
            string first = clean.Split('.')[0].ToUpperInvariant();
            if (new[] { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" }.Contains(first)) clean = "Print_" + clean;
            return clean;
        }

        internal static Tuple<uint, uint> Pixels(double widthDip, double heightDip, int dpi)
        {
            if (dpi != 150 && dpi != 300 && dpi != 600) throw new ArgumentOutOfRangeException(nameof(dpi));
            double w = Math.Round(widthDip * dpi / 96.0), h = Math.Round(heightDip * dpi / 96.0);
            if (double.IsNaN(w) || double.IsNaN(h) || w < 1 || h < 1 || w > 16000 || h > 16000 || w * h > 40000000)
                throw new InvalidOperationException("This page is too large at the selected resolution. Try a lower DPI (maximum 40 megapixels per page).");
            return Tuple.Create((uint)w, (uint)h);
        }
    }
}
