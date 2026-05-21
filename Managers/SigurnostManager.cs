using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Management;
using Microsoft.Win32;
using System.Linq;

namespace WpfApp1
{
    public static class SigurnostManager
    {
        /// <summary>
        /// Provjerava je li Windows Firewall uključen preko WMI-ja.
        /// </summary>
        public static string GetFirewallStatus()
        {
            try
            {
                // Putanja za SecurityCenter2 varira ovisno o verziji Windowsa, ali ovo je standard za Win 7/10/11
                using var searcher = new ManagementObjectSearcher(@"root\SecurityCenter2", "SELECT * FROM FirewallProduct");
                var instances = searcher.Get().Cast<ManagementObject>().ToList();

                if (instances.Count > 0)
                {
                    var fw = instances[0];
                    return $"Firewall: {fw["displayName"]} (Aktivan)";
                }
                return "Firewall: Nije pronađen ili je isključen!";
            }
            catch { return "Firewall Status: Nedostupno (Pokreni kao Admin)"; }
        }

        /// <summary>
        /// Izlistava sve aplikacije koje se pokreću s Windowsima (Registry Startup).
        /// </summary>
        public static List<string> GetStartupApps()
        {
            List<string> apps = new List<string>();
            string[] registryPaths = {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run"
            };

            foreach (var path in registryPaths)
            {
                using var key = Registry.LocalMachine.OpenSubKey(path);
                if (key != null)
                {
                    foreach (var valueName in key.GetValueNames())
                    {
                        apps.Add($"[System] {valueName}");
                    }
                }
            }

            // Dodaj i User-specific startup
            using var userKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run");
            if (userKey != null)
            {
                foreach (var valueName in userKey.GetValueNames())
                {
                    apps.Add($"[User] {valueName}");
                }
            }

            return apps.Count > 0 ? apps : new List<string> { "Nema pronađenih startup aplikacija." };
        }

        /// <summary>
        /// Gasi Windows Telemetriju i "Spying" servise (Vow efekt za privatnost).
        /// </summary>
        public static void DisableTelemetry()
        {
            // Gasi Connected User Experiences and Telemetry servis
            ExecuteCommand("sc stop DiagTrack");
            ExecuteCommand("sc config DiagTrack start= disabled");

            // Gasi dmwappushservice (WAP Push Message Routing Service)
            ExecuteCommand("sc stop dmwappushservice");
            ExecuteCommand("sc config dmwappushservice start= disabled");
        }

        /// <summary>
        /// Prisilno gasi proces po imenu (npr. "Cortana" ili sumnjivi .exe).
        /// </summary>
        public static bool KillByProcessName(string name)
        {
            try
            {
                var processes = Process.GetProcessesByName(name);
                foreach (var proc in processes)
                {
                    proc.Kill();
                }
                return processes.Length > 0;
            }
            catch { return false; }
        }

        /// <summary>
        /// Vraća kratki sažetak sigurnosti za Monitor panel.
        /// </summary>
        public static string GetSecuritySummary()
        {
            string fw = GetFirewallStatus();
            int startupCount = GetStartupApps().Count;
            return $"{fw}\nStartup programi: {startupCount}";
        }

        private static void ExecuteCommand(string cmd)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    Verb = "runas"
                };
                Process.Start(psi);
            }
            catch { }
        }
    }
}