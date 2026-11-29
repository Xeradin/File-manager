using System;
using System.IO;
using System.Runtime.InteropServices;

namespace FileManager.Models
{
    internal static class ShellOpenWithHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct OPENASINFO
        {
            [MarshalAs(UnmanagedType.LPWStr)]
            public string pcszFile;

            [MarshalAs(UnmanagedType.LPWStr)]
            public string pcszClass;

            public OPENASINFO_FLAGS oaifInFlags;
        }

        [Flags]
        private enum OPENASINFO_FLAGS
        {
            OAIF_ALLOW_REGISTRATION = 0x00000001,
            OAIF_REGISTER_EXT = 0x00000002,
            OAIF_EXEC = 0x00000004,
            OAIF_FORCE_EXEC = 0x00000008,
            OAIF_HIDE_REGISTRATION = 0x00000020,
            OAIF_URL_SCHEME = 0x00000040,
            OAIF_SHOW_OPTIONAL = 0x00000080
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHOpenWithDialog")]
        private static extern int SHOpenWithDialog(IntPtr hwndParent, ref OPENASINFO poafi);

        public static void ShowOpenWithDialog(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            var info = new OPENASINFO
            {
                pcszFile = filePath,
                pcszClass = string.Empty,
                oaifInFlags = OPENASINFO_FLAGS.OAIF_ALLOW_REGISTRATION | OPENASINFO_FLAGS.OAIF_EXEC
            };

            int hr = SHOpenWithDialog(IntPtr.Zero, ref info);
            if (hr < 0)
            {
                Marshal.ThrowExceptionForHR(hr);
            }
        }
    }
}