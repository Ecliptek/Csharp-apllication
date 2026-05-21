using System;
using System.Collections.Generic;
using System.Management; // Potrebna referenca na System.Management
using System.Linq;

namespace WpfApp1
{
    public static class DijagnostikaManager
    {
        /// <summary>
        /// Dohvaća detaljne informacije o matičnoj ploči.
        /// </summary>
        public static string GetMotherboardSpecs()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Manufacturer, Product, SerialNumber FROM Win32_BaseBoard");
                var board = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

                if (board != null)
                {
                    return $"Matična ploča: {board["Manufacturer"]} {board["Product"]} (S/N: {board["SerialNumber"]})";
                }
                return "Matična ploča: Nepoznato";
            }
            catch { return "Matična ploča: Greška pri očitavanju"; }
        }

        /// <summary>
        /// Dohvaća verziju i proizvođača BIOS-a.
        /// </summary>
        public static string GetBiosDetails()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Caption, Manufacturer, ReleaseDate FROM Win32_BIOS");
                var bios = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

                if (bios != null)
                {
                    string date = bios["ReleaseDate"]?.ToString() ?? "";
                    if (date.Length >= 8) date = date.Insert(4, "-").Insert(7, "-").Substring(0, 10);
                    return $"BIOS: {bios["Manufacturer"]} {bios["Caption"]} (Datum: {date})";
                }
                return "BIOS: Nepoznato";
            }
            catch { return "BIOS: Greška"; }
        }

        /// <summary>
        /// Provjerava S.M.A.R.T. status svih diskova. 
        /// Ovo je "Vow" funkcionalnost koja upozorava ako disk otkazuje.
        /// </summary>
        public static List<string> GetDiskSmartReport()
        {
            List<string> report = new List<string>();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT DeviceID, Status FROM Win32_DiskDrive");
                foreach (ManagementObject drive in searcher.Get())
                {
                    string id = drive["DeviceID"]?.ToString() ?? "Disk";
                    string status = drive["Status"]?.ToString() ?? "Unknown";

                    // Prevođenje statusa za bolji efekt
                    string health = status == "OK" ? "✅ Zdrav" : "⚠️ Upozorenje / Otkazuje";
                    report.Add($"{id}: {health}");
                }
            }
            catch { report.Add("S.M.A.R.T. nedostupan (Pokreni kao Admin)"); }
            return report;
        }

        /// <summary>
        /// Detalji o RAM utorima (broj i brzina).
        /// </summary>
        public static string GetRamSlotsInfo()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Capacity, Speed, DeviceLocator FROM Win32_PhysicalMemory");
                var modules = searcher.Get().Cast<ManagementObject>().ToList();

                string info = $"Utori: {modules.Count} popunjena\n";
                foreach (var m in modules)
                {
                    double capGb = Convert.ToUInt64(m["Capacity"]) / 1024.0 / 1024.0 / 1024.0;
                    info += $"- {m["DeviceLocator"]}: {capGb}GB @ {m["Speed"]}MHz\n";
                }
                return info;
            }
            catch { return "RAM Utori: Podatak nedostupan"; }
        }

        /// <summary>
        /// Dohvaća status baterije (samo za laptope).
        /// </summary>
        public static string GetBatteryReport()
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT EstimatedChargeRemaining, BatteryStatus FROM Win32_Battery");
                var battery = searcher.Get().Cast<ManagementObject>().FirstOrDefault();

                if (battery != null)
                {
                    return $"Baterija: {battery["EstimatedChargeRemaining"]}% (Status: {battery["BatteryStatus"]})";
                }
                return "Baterija: Nije detektirana (Stolno računalo)";
            }
            catch { return "Baterija: Greška"; }
        }
    }
}