using System;
using System.Diagnostics;
using System.Net.NetworkInformation;

namespace WpfApp1
{
    public static class OptimizerManager
    {
        public static void SetGameMode(bool active)
        {
            // Osnovna optimizacija: High Performance Power Plan
            string command = active ? "powercfg /setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c" : "powercfg /setactive 381b4222-f694-41f0-9685-ff5bb260df2e";
            ExecuteCmd(command);
        }

        public static string GetNetworkLatency()
        {
            try
            {
                using (Ping p = new Ping())
                {
                    var reply = p.Send("8.8.8.8", 1000);
                    return reply.Status == IPStatus.Success ? $"{reply.RoundtripTime}ms" : "Timeout";
                }
            }
            catch { return "Offline"; }
        }

        public static void OptimizeNetwork()
        {
            ExecuteCmd("ipconfig /flushdns");
            ExecuteCmd("netsh winsock reset");
        }

        private static void ExecuteCmd(string c)
        {
            try { Process.Start(new ProcessStartInfo("cmd.exe", "/c " + c) { CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden, Verb = "runas" }); } catch { }
        }
    }
}