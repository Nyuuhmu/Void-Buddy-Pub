using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Void_Buddy.Internals {

    public static class Helpers {

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_LAYERED = 0x80000;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        public static void DisableHitTesting(this Window window) {
            var hwnd = new WindowInteropHelper(window).Handle;
            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT | WS_EX_LAYERED);
        }

        public static void EnableHitTesting(this Window window) {
            var hwnd = new WindowInteropHelper(window).Handle;
            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle & ~WS_EX_TRANSPARENT);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Looks through the provided Entry, searches and extracts the requested Property.
        /// </summary>
        /// <returns>String of the requested Property's Value.</returns>
        public static string FindPropertyInEntry(string _entry, string _property) {
            if (!_entry.ToLower().Contains(_property)) return string.Empty;

            int strStart = _entry.IndexOf($"\"{_property}\":", StringComparison.OrdinalIgnoreCase) + (_property.Length + 3); // 3 = Length of of the Symbols around the Property ("":)
            int strEnd = _entry.IndexOf(",", strStart);
            int strLength = strEnd - strStart;

            // Handle Values at the end of the Entry Data
            if (strLength <= 0) {
                strEnd = _entry.IndexOf("}", strStart);
                strLength = strEnd - strStart;
            }

            return _entry.Substring(strStart, strEnd - strStart).Replace("\"", "").Trim();
        }

        /// <summary>
        /// Looks through the provided Entry, searches (case insensitive) and extracts the requested json-formatted Data without modifying it.
        /// </summary>
        /// <returns>String of the requested json-formatted Data. Includes the Name of the Property.</returns>
        public static string FindJsonPropertyInEntry(string _entry, string _property) {
            if (!_entry.ToLower().Contains(_property)) return string.Empty;

            int strStart = _entry.IndexOf($"\"{_property}\":[", StringComparison.OrdinalIgnoreCase);
            int strEnd = _entry.IndexOf("],", strStart) + 1; // 1 = Include the ] Symbol
            int strLength = strEnd - strStart;

            return _entry.Substring(strStart, strEnd - strStart);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}
