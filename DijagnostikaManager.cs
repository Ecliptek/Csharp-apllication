using System;
using System.Collections.Generic;
using System.Management;
using System.Linq;

namespace WpfApp1
{
    public static class DijagnostikaManager
    {
        // HARDWARE SPECS 
        public static string GetMotherboardSpecs()
        {
            string manufacturer = GetWmiProperty("Win32_BaseBoard", "Manufacturer");
            string product = GetWmiProperty("Win32_BaseBoard", "Product");
            return $"{manufacturer} {product}";
        }

        public static string GetRamConfiguration()
        {
            
            string slots = GetWmiProperty("Win32_PhysicalMemoryArray", "MemoryDevices");
            string speed = GetWmiProperty("Win32_PhysicalMemory", "Speed");
            return $"Slotova: {slots} | Brzina: {speed} MHz";
        }

        // BIOS INFO 
        public static string GetBiosDetails()
        {
            string version = GetWmiProperty("Win32_BIOS", "SMBIOSBIOSVersion");
            string vendor = GetWmiProperty("Win32_BIOS", "Manufacturer");
            
            string rawDate = GetWmiProperty("Win32_BIOS", "ReleaseDate");
            string releaseDate = rawDate.Length >= 8 ? $"{rawDate.Substring(6, 2)}.{rawDate.Substring(4, 2)}.{rawDate.Substring(0, 4)}." : "Unknown";

            return $"{vendor} {version} (Datum: {releaseDate})";
        }

        // BATTERY HEALTH
        public static string GetBatteryReport()
        {
            try
            {
                double fullCapacity = 0;
                double designCapacity = 0;

                
                using (var searcher = new ManagementObjectSearcher(@"Root\WMI", "SELECT FullChargedCapacity FROM BatteryFullChargedCapacity"))
                {
                    foreach (var obj in searcher.Get()) fullCapacity = Convert.ToDouble(obj["FullChargedCapacity"]);
                }

                
                using (var searcher = new ManagementObjectSearcher(@"Root\WMI", "SELECT DesignCapacity FROM BatteryStaticData"))
                {
                    foreach (var obj in searcher.Get()) designCapacity = Convert.ToDouble(obj["DesignCapacity"]);
                }

                if (designCapacity > 0)
                {
                    double healthPercent = (fullCapacity / designCapacity) * 100;
                    return $"{Math.Round(healthPercent, 1)}% Zdravlje ({fullCapacity} mWh / {designCapacity} mWh)";
                }
                return "Desktop PC - Nema baterije";
            }
            catch { return "Baterija nije dostupna"; }
        }

        //  S.M.A.R.T. DISK HEALTH 
        public static List<string> GetDiskSmartReport()
        {
            var reports = new List<string>();
            try
            {
                
                using (var searcher = new ManagementObjectSearcher("SELECT Caption, Status FROM Win32_DiskDrive"))
                {
                    foreach (var drive in searcher.Get())
                    {
                        string model = drive["Caption"]?.ToString();
                        string status = drive["Status"]?.ToString(); 
                        reports.Add($"{model} -> [S.M.A.R.T. Status: {status}]");
                    }
                }
            }
            catch (Exception ex) { reports.Add("Greška pri čitanju diska: " + ex.Message); }
            return reports;
        }

        
        private static string GetWmiProperty(string table, string property)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher($"SELECT {property} FROM {table}"))
                {
                    foreach (var obj in searcher.Get())
                        return obj[property]?.ToString()?.Trim() ?? "N/A";
                }
            }
            catch { return "N/A"; }
            return "N/A";
        }
    }
}