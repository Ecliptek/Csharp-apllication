using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;

namespace WpfApp1
{
    public static class SigurnostManager
    {
        //  FIREWALL & ANTIVIRUS STATUS 
        public static string GetSecuritySummary()
        {
            string firewall = GetFirewallStatus();
            string av = GetAntivirusStatus();
            return $"Firewall: {firewall} | AV: {av}";
        }

        private static string GetFirewallStatus()
        {
            try
            {
                
                using (var searcher = new ManagementObjectSearcher(@"root\StandardCimv2", "SELECT * FROM MSFT_NetFirewallProfile"))
                {
                    foreach (var m in searcher.Get())
                    {
                        if (m["Enabled"].ToString().ToLower() == "true") return "Uključen";
                    }
                }
            }
            catch { }
            return "Isključen";
        }

        private static string GetAntivirusStatus()
        {
            try
            {
                
                string wmipath = @"root\SecurityCenter2";
                using (var searcher = new ManagementObjectSearcher(wmipath, "SELECT displayName FROM AntiVirusProduct"))
                {
                    foreach (var obj in searcher.Get()) return obj["displayName"].ToString();
                }
            }
            catch { return "Nije pronađen"; }
            return "Zaštićeno";
        }

        //  PROCESS KILL-SWITCH 
        public static void KillProcessTree(int processId)
        {
            try
            {
                
                ExecuteCmd($"taskkill /F /T /PID {processId}");
            }
            catch { }
        }

        public static void KillByProcessName(string name)
        {
            foreach (var process in Process.GetProcessesByName(name))
            {
                try { process.Kill(); } catch { }
            }
        }

        // FILE SHREDDER 
        public static void ShredFile(string filePath, int passes = 3)
        {
            if (!File.Exists(filePath)) return;

            try
            {
                long length = new FileInfo(filePath).Length;
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Write))
                {
                    byte[] buffer = new byte[4096];
                    RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();

                    for (int i = 0; i < passes; i++)
                    {
                        stream.Position = 0;
                        long sectors = length / buffer.Length;

                        for (int j = 0; j < sectors; j++)
                        {
                            rng.GetBytes(buffer);
                            stream.Write(buffer, 0, buffer.Length);
                        }
                    }
                }
                File.Delete(filePath);
            }
            catch (Exception ex) { throw new Exception("Greška pri uništavanju: " + ex.Message); }
        }

        //  PRIVACY SHIELD 
        public static void DisableTelemetry()
        {
            
            ExecuteCmd("sc config DiagTrack start= disabled");
            ExecuteCmd("sc stop DiagTrack");
            ExecuteCmd("sc config dmwappushservice start= disabled");
            ExecuteCmd("sc stop dmwappushservice");
        }

        private static void ExecuteCmd(string cmd)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + cmd)
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = true,
                    Verb = "runas"
                };
                Process.Start(psi);
            }
            catch { }
        }
    }
}