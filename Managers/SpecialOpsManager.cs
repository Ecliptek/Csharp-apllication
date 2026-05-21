using System;
using System.Diagnostics;
using System.IO;

namespace WpfApp1
{
    public static class SpecialOpsManager
    {
        public static string RunAiAssassin()
        {
            int killed = 0;
            string[] targets = { "Copilot", "Cortana", "mscortana", "SearchHost", "OfficeClickToRun" };

            foreach (var name in targets)
            {
                try
                {
                    var processes = Process.GetProcessesByName(name);
                    foreach (var p in processes) { p.Kill(); killed++; }
                }
                catch { }
            }
            return $"Uspješno zaustavljeno {killed} AI i telemetrijskih procesa.";
        }

        public static bool ForceUnlockAndDelete(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;

            try
            {
                if (File.Exists(path))
                {
                    // Pokušaj izravno
                    try { File.Delete(path); return true; } catch { }

                    // Nuclear option: CMD prisilno brisanje
                    ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", $"/c taskkill /f /im explorer.exe && del /f /q \"{path}\" && start explorer.exe")
                    {
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    Process.Start(psi);
                    return true;
                }
                return false;
            }
            catch { return false; }
        }
    }
}