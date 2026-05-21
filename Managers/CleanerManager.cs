using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;

namespace WpfApp1
{
    public static class CleanerManager
    {
        // Import za pražnjenje koša za smeće (Native Windows poziv)
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        static extern uint SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI = 0x00000002;
        private const uint SHERB_NOSOUND = 0x00000004;

        public static string RunFullCleanup()
        {
            long totalSaved = 0;
            int filesDeleted = 0;

            // Popis lokacija za čišćenje
            string[] paths = {
                Path.GetTempPath(),                                 // User Temp
                @"C:\Windows\Temp",                                 // System Temp
                @"C:\Windows\Prefetch",                             // Prefetch
                @"C:\Windows\SoftwareDistribution\Download"         // Windows Update Cache
            };

            foreach (string path in paths)
            {
                var result = CleanDirectory(path);
                totalSaved += result.size;
                filesDeleted += result.count;
            }

            // Isprazni koš za smeće
            SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOSOUND);

            return $"{FormatBytes(totalSaved)} očišćeno ({filesDeleted} datoteka)";
        }

        private static (long size, int count) CleanDirectory(string path)
        {
            long size = 0;
            int count = 0;

            if (!Directory.Exists(path)) return (0, 0);

            DirectoryInfo di = new DirectoryInfo(path);

            // Brišemo datoteke
            foreach (FileInfo file in di.GetFiles())
            {
                try
                {
                    size += file.Length;
                    file.Delete();
                    count++;
                }
                catch { /* Datoteka je u upotrebi */ }
            }

            // Brišemo mape
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                try { dir.Delete(true); } catch { }
            }

            return (size, count);
        }

        public static List<string> GetLargeFiles(string drive, int minSizeMb)
        {
            List<string> largeFiles = new List<string>();
            try
            {
                DirectoryInfo di = new DirectoryInfo(drive);
                var files = di.EnumerateFiles("*", SearchOption.TopDirectoryOnly)
                              .Where(f => f.Length > (long)minSizeMb * 1024 * 1024)
                              .OrderByDescending(f => f.Length)
                              .Take(5);

                foreach (var f in files)
                {
                    largeFiles.Add($"{f.Name} ({FormatBytes(f.Length)})");
                }
            }
            catch { largeFiles.Add("Pristup disku ograničen."); }

            return largeFiles;
        }

        private static string FormatBytes(long bytes)
        {
            string[] Suffix = { "B", "KB", "MB", "GB", "TB" };
            int i;
            double dblSByte = bytes;
            for (i = 0; i < Suffix.Length && bytes >= 1024; i++, bytes /= 1024)
            {
                dblSByte = bytes / 1024.0;
            }
            return $"{dblSByte:0.##} {Suffix[i]}";
        }
    }
}