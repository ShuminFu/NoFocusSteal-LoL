using System;
using System.IO;
using System.Text;

namespace NoFocusSteal;

/// <summary>
/// Diagnostic log of mouse button-downs and lobby focus decisions.
/// Separate from focus-log.csv so the existing columns stay unchanged.
/// </summary>
internal static class ClickDiag
{
    private static readonly object Gate = new object();

    public static string PathName => Path.Combine(Settings.DataDir, "click-log.csv");

    public static void Write(string kind, string detail)
    {
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(Settings.DataDir);
                bool header = !File.Exists(PathName);
                using var w = new StreamWriter(PathName, true, new UTF8Encoding(true));
                if (header)
                    w.WriteLine("Time,Kind,Detail");
                w.WriteLine(string.Join(",",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    Csv(kind),
                    Csv(detail)));
            }
        }
        catch
        {
            // Diagnostics must never break focus handling.
        }
    }

    public static string DescribeWindow(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return "(none)";
        try
        {
            var info = WindowInfo.Capture(hwnd);
            string title = string.IsNullOrEmpty(info.Title) ? "" : " title=" + info.Title;
            string cls = string.IsNullOrEmpty(info.ClassName) ? "" : " class=" + info.ClassName;
            return info.ExeName + title + cls;
        }
        catch
        {
            return "hwnd";
        }
    }

    private static string Csv(string s)
    {
        if (s == null) return "";
        if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
        return s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }
}
