using System;
using System.Diagnostics;
using System.Management;

namespace WpfApp1
{
    /// <summary>
    /// Klasa zadužena za upravljanje početnim zaslonom i brzim dijagnostičkim podacima sustava.
    /// </summary>
    public static class PocetnaManager
    {
        /// <summary>
        /// Dohvaća temperaturu procesora kao formatirani tekst.
        /// </summary>
        public static string GetCpuTemp()
        {
            try
            {
                float temp = HardwareEngine.Instance.GetCpuValue();

                // Ako je senzor očitao nulu ili manje, znači da nije spreman
                return temp > 0 ? $"{Math.Round(temp)}°C" : "Detecting...";
            }
            catch
            {
                return "Sensor Error";
            }
        }

        /// <summary>
        /// Izračunava zauzeće RAM-a (GB i %) koristeći WMI sustav umjesto VisualBasic referenci.
        /// </summary>
        public static string GetRamUsage()
        {
            try
            {
                double totalMemoryBytes = 0;
                double freeMemoryBytes = 0;

                // Dohvat ukupnog fizičkog RAM-a
                using (var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        totalMemoryBytes = Convert.ToDouble(obj["TotalPhysicalMemory"]);
                    }
                }

                // Dohvat slobodnog RAM-a (Win32_OperatingSystem vraća vrijednost u kilobajtima KB)
                using (var searcher = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        freeMemoryBytes = Convert.ToDouble(obj["FreePhysicalMemory"]) * 1024;
                    }
                }

                if (totalMemoryBytes == 0) return "RAM Error";

                double usedMemoryBytes = totalMemoryBytes - freeMemoryBytes;
                double percentage = (usedMemoryBytes / totalMemoryBytes) * 100;
                double usedGb = usedMemoryBytes / 1024 / 1024 / 1024;

                return $"{usedGb:F1} GB ({Math.Round(percentage)}%)";
            }
            catch
            {
                return "RAM Error";
            }
        }

        /// <summary>
        /// Vraća vrijeme rada sustava (Uptime).
        /// </summary>
        public static string GetSystemUptime()
        {
            try
            {
                // TickCount64 je najsigurnija metoda za Uptime
                TimeSpan ts = TimeSpan.FromMilliseconds(Environment.TickCount64);
                return $"{ts.Days}d {ts.Hours}h {ts.Minutes}m";
            }
            catch
            {
                return "N/A";
            }
        }

        /// <summary>
        /// Procjenjuje stanje sustava na temelju opterećenja procesora.
        /// </summary>
        public static string GetSystemHealthStatus()
        {
            try
            {
                float load = GetSimpleCpuLoad();

                if (load < 40) return "Status: Odlično (Stabilno)";
                if (load < 85) return "Status: Normalno (Zauzeto)";
                return "Status: Kritično (Usporenje!)";
            }
            catch
            {
                return "Status: Monitoring aktivan";
            }
        }

        // Pomoćna metoda za očitavanje procesora (CPU Load)
        private static float GetSimpleCpuLoad()
        {
            try
            {
                using (var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total"))
                {
                    cpuCounter.NextValue();
                    System.Threading.Thread.Sleep(50); // Pauza za preciznost
                    return cpuCounter.NextValue();
                }
            }
            catch
            {
                return 0;
            }
        }
    }
}