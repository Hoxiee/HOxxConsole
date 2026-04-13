using System;

namespace HOxxConsole.Utility
{
    public static class FormatUtility
    {
        public static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024f:N2} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / 1024f / 1024f:N2} MB";
            
            return $"{bytes / 1024f / 1024f / 1024f:N2} GB";
        }

        public static string FormatTimeSpan(float seconds)
        {
            var ts = TimeSpan.FromSeconds(seconds);

            var hours = ts.Hours > 0 ? $"{ts.Hours} hour{(ts.Hours == 1 ? "" : "s")} " : "";
            var minutes = ts.Minutes > 0 ? $"{ts.Minutes} minute{(ts.Minutes == 1 ? "" : "s")} " : "";
            var secs = $"{ts.Seconds} second{(ts.Seconds == 1 ? "" : "s")}";

            return $"{hours}{minutes}{secs}".Trim();
        }

        public static string FormatPercentage(float value)
        {
            return $"{value * 100f:0.00}%";
        }

        public static T ClampToRange<T>(T value, T min, T max) where T : IComparable<T>
        {
            if (value.CompareTo(min) < 0) return min;
            if (value.CompareTo(max) > 0) return max;
            
            return value;
        }
    }
}