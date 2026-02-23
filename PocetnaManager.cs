using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Diagnostics;

namespace WpfApp1
{
    public static class PocetnaManager
    {
        //  CPU TEMPERATURA 
        public static string GetCpuTemp() => HardwareEngine.Instance.GetCpuTemp();

        // RAM USAGE 
        public static string GetRamUsage() => HardwareEngine.Instance.GetRamUsage();

        // BRZI PREGLED ZDRAVLJA SUSTAVA 
        public static string GetSystemHealthStatus()
        {
            try
            {
                
                string tempRaw = HardwareEngine.Instance.GetCpuTemp().Replace("°C", "").Replace(",", ".");
                if (float.TryParse(tempRaw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float temp))
                {
                    if (temp > 85) return "KRITIČNO: Pregrijavanje procesora!";
                    if (temp > 70) return "UPOZORENJE: Visoka temperatura.";
                }

                
                string diskLoadRaw = HardwareEngine.Instance.GetDiskLoad().Replace("%", "");
                if (float.TryParse(diskLoadRaw, out float diskLoad) && diskLoad > 90)
                {
                    return "OPREZ: Disk je pod maksimalnim opterećenjem.";
                }

                return "STABILNO: Sustav radi optimalno.";
            }
            catch { return "Status: Analiza u tijeku..."; }
        }

        // UPTIME SAT 
        public static string GetSystemUptime()
        {
            var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
            return string.Format("{0}d {1:D2}h {2:D2}m {3:D2}s",
                uptime.Days, uptime.Hours, uptime.Minutes, uptime.Seconds);
        }

        //  MREŽNA STABILNOST 
        public static async Task<string> GetNetworkStability()
        {
            try
            {
                using (Ping p = new Ping())
                {
                    
                    var reply = await p.SendPingAsync("8.8.8.8", 1000);
                    if (reply.Status == IPStatus.Success)
                        return $"{reply.RoundtripTime} ms";
                    else
                        return "Prekid veze";
                }
            }
            catch { return "Offline"; }
        }

        //  GPU INFO 
        public static string GetGpuSummary() => HardwareEngine.Instance.GetGpuInfo();

        // PROCESI WATCHDOG 
        public static int GetProcessCount()
        {
            return Process.GetProcesses().Length;
        }
    }
}