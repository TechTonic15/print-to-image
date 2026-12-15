using System;
using PrintToImage.Shared;

class Tests
{
    static void Check(bool condition, string name) { if (!condition) throw new Exception(name); }
    static void Reject(Action action, string name) { try { action(); } catch (ArgumentOutOfRangeException) { return; } catch (InvalidOperationException) { return; } throw new Exception(name); }
    static void Main()
    {
        Check(OutputRules.SafeName("..\\a/b:report?") == ".._a_b_report_", "Path separators sanitized");
        Check(OutputRules.SafeName("CON.txt") == "Print_CON.txt", "Reserved names");
        Check(OutputRules.SafeName("... ") == "Print", "Empty name fallback");
        Check(OutputRules.SafeName(new string('a', 200)).Length == 80, "Name length");
        Check(OutputRules.SafeName("تقرير") == "تقرير", "Unicode names retained");
        var pixels = OutputRules.Pixels(816, 1056, 300);
        Check(pixels.Item1 == 2550 && pixels.Item2 == 3300, "Letter size at 300 DPI");
        var landscape = OutputRules.Pixels(1056, 816, 300);
        Check(landscape.Item1 == 3300 && landscape.Item2 == 2550, "Landscape size");
        Reject(() => OutputRules.Pixels(10000, 10000, 600), "Memory limit");
        Reject(() => OutputRules.Pixels(double.NaN, 100, 300), "NaN");
        Reject(() => OutputRules.Pixels(double.PositiveInfinity, 100, 300), "Infinity");
        Reject(() => OutputRules.Pixels(100, 100, 72), "Unsupported DPI");
        Console.WriteLine("11 output-rule checks passed.");
    }
}
