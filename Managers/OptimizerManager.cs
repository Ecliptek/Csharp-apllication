using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace WpfApp1
{
    public static class OptimizerManager
    {
        // Import za oslobađanje radne memorije (Working Set)
        [DllImport("psapi.dll")]
        static extern int EmptyWorkingSet(IntPtr hwProc);

        /// <summary>
        /// Postavlja Game Mode: Visok plan napajanja i isključivanje nepotrebnih vizualnih efekata.
        /// </summary>
        public static void SetGameMode(bool active)
        {
            if (active)
            {
                // High Performance Power Plan
                ExecuteCmd("powercfg /setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
                // Isključivanje prozirnosti taskbara (primjer registry promjene)
                ExecuteCmd(@"reg add HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize /v EnableTransparency /t REG_DWORD /d 0 /f");
            }
            else
            {
                // Balanced Power Plan
                ExecuteCmd("powercfg /setactive 381b4222-f694-41f0-9685-ff5bb260df2e");
                ExecuteCmd(@"reg add HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize /v EnableTransparency /t REG_DWORD /d 1 /f");
            }
        }

        /// <summary>
        /// Oslobađa RAM tako što forsira aplikacije da vrate nekorištenu memoriju sustavu.
        /// </summary>
        public static string RAMBooster()
        {
            try
            {
                Process[] processes = Process.GetProcesses();
                int optimizedCount = 0;
                foreach (Process proc in processes)
                {
                    try
                    {
                        EmptyWorkingSet(proc.Handle);
                        optimizedCount++;
                    }
                    catch { /* Neki procesi su zaštićeni */ }
                }
                return $"Optimizirano {optimizedCount} procesa.";
            }
            catch { return "Greška pri optimizaciji RAM-a."; }
        }

        /// <summary>
        /// Duboka optimizacija mreže (DNS, TCP, Winsock).
        /// </summary>
        public static void OptimizeNetwork()
        {
            // Flush DNS
            ExecuteCmd("ipconfig /flushdns");
            // Resetiranje mrežnog stacka
            ExecuteCmd("netsh winsock reset");
            // Onemogućavanje "Nagle's Algorithm" za manji ping u igrama
            ExecuteCmd("netsh int tcp set global autotuninglevel=disabled");
        }

        /// <summary>
        /// Provjerava latenciju prema Google DNS-u.
        /// </summary>
        public static string GetNetworkLatency()
        {
            try
            {
                using (Ping p = new Ping())
                {
                    var reply = p.Send("8.8.8.8", 1000); //
                    if (reply.Status == IPStatus.Success)
                    {
                        long lat = reply.RoundtripTime;
                        string status = lat < 50 ? "Odlično" : lat < 150 ? "Dobro" : "Loše";
                        return $"{lat}ms ({status})";
                    }
                    return "Timeout";
                }
            }
            catch { return "Offline"; }
        }

        private static void ExecuteCmd(string command)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + command)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    Verb = "runas" // Zahtijeva admin ovlasti
                };
                Process.Start(psi);
            }
            catch { }
        }
    }
}