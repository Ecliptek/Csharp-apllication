using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Management;

namespace WpfApp1
{
    public static class CleanerManager
    {
        
        [DllImport("shell32.dll")]
        static extern int SHEmptyRecycleBin(IntPtr hwnd, string root, uint flags);

        //  PC CLEANER 
        public static string RunFullCleanup()
        {
            long totalSpaceSaved = 0;

            // Popis lokacija za čišćenje
            string[] tempPaths = {
                Path.GetTempPath(),                                         // User Temp
                Environment.GetFolderPath(Environment.SpecialFolder.Windows) + @"\Temp", // Windows Temp
                Environment.GetFolderPath(Environment.SpecialFolder.InternetCache),     // Browser Cache
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Local\Temp"
            };

            foreach (string path in tempPaths)
            {
                totalSpaceSaved += CleanFolder(new DirectoryInfo(path));
            }

            
            SHEmptyRecycleBin(IntPtr.Zero, null, 1 | 2 | 4);

            return $"{totalSpaceSaved / (1024 * 1024)} MB";
        }

        private static long CleanFolder(DirectoryInfo di)
        {
            long size = 0;
            if (!di.Exists) return 0;

            foreach (FileInfo file in di.GetFiles())
            {
                try { size += file.Length; file.Delete(); } catch { }
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                try { size += GetDirectorySize(dir); dir.Delete(true); } catch { }
            }
            return size;
        }

        private static long GetDirectorySize(DirectoryInfo di)
        {
            try { return di.EnumerateFiles("*", SearchOption.AllDirectories).Sum(fi => fi.Length); }
            catch { return 0; }
        }

        //  LARGE FILE FINDER 
        public static List<string> GetLargeFiles(string drivePath, long minSizeMb = 100)
        {
            List<string> largeFiles = new List<string>();
            try
            {
                DirectoryInfo di = new DirectoryInfo(drivePath);
                
                var files = di.GetFiles("*.*", SearchOption.TopDirectoryOnly) // TopDirectoryOnly radi brzine, može se staviti AllDirectories
                            .Where(f => f.Length > minSizeMb * 1024 * 1024)
                            .OrderByDescending(f => f.Length)
                            .Take(10);

                foreach (var f in files)
                {
                    largeFiles.Add($"{f.Name} | {f.Length / (1024 * 1024)} MB");
                }
            }
            catch { largeFiles.Add("Pristup odbijen ili greška."); }

            return largeFiles;
        }

        //UNINSTALLER 
        public static List<AppInfo> GetInstalledApps()
        {
            List<AppInfo> apps = new List<AppInfo>();
            try
            {
                // Koristimo WMI za povlačenje instaliranih programa
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Name, Version, InstallLocation FROM Win32_Product");
                foreach (ManagementObject obj in searcher.Get())
                {
                    apps.Add(new AppInfo
                    {
                        Name = obj["Name"]?.ToString() ?? "Nepoznato",
                        Version = obj["Version"]?.ToString() ?? "N/A"
                    });
                }
            }
            catch { }
            return apps.OrderBy(a => a.Name).ToList();
        }

        public static void UninstallApp(string appName)
        {
            try
            {
                // Pokreće Windows uninstaller 
                Process.Start("control.exe", "appwiz.cpl");
            }
            catch { }
        }
    }

    public class AppInfo
    {
        public string Name { get; set; }
        public string Version { get; set; }
    }
}