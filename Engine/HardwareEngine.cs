using LibreHardwareMonitor.Hardware;
using System;
using System.Linq;

namespace WpfApp1
{
    public class HardwareEngine : IDisposable
    {
        // Singleton - jedna instanca za cijelu aplikaciju
        public static HardwareEngine Instance { get; } = new HardwareEngine();

        private readonly Computer _computer;

        public HardwareEngine()
        {
            _computer = new Computer
            {
                IsCpuEnabled = true,
                IsMemoryEnabled = true,
                IsGpuEnabled = true,
                IsStorageEnabled = true,
                IsMotherboardEnabled = true
            };

            try { _computer.Open(); } catch { }
        }

        // --- SIROVE VRIJEDNOSTI (Za logiku i if-uvjete) ---

        /// <summary>
        /// Vraća temperaturu procesora kao broj (float). 
        /// Rješava grešku: Operator '>' cannot be applied to string and int.
        /// </summary>
        public float GetCpuValue()
        {
            try
            {
                var cpu = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu);
                if (cpu == null) return 0;

                cpu.Update();
                var s = cpu.Sensors.FirstOrDefault(x => x.SensorType == SensorType.Temperature &&
                        (x.Name.Contains("Package") || x.Name.Contains("Tctl") || x.Name.Contains("Core")));

                return s?.Value ?? 0;
            }
            catch { return 0; }
        }

        // --- STRING VRIJEDNOSTI (Samo za prikaz u UI-u) ---

        /// <summary>
        /// Vraća formatiranu temperaturu (npr. "45.2°C").
        /// </summary>
        public string GetCpuTemp()
        {
            float val = GetCpuValue();
            return val > 0 ? $"{val:F1}°C" : "N/A";
        }

        /// <summary>
        /// Alias za kompatibilnost s ostatkom koda.
        /// </summary>
        public string GetCpuPackageTemp() => GetCpuTemp();

        /// <summary>
        /// Vraća korištenje RAM-a u GB.
        /// </summary>
        public string GetRamUsage()
        {
            try
            {
                var ram = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Memory);
                if (ram == null) return "N/A";

                ram.Update();
                var used = ram.Sensors.FirstOrDefault(s => s.Name == "Memory Used");
                return used != null ? $"{used.Value:F1} GB" : "N/A";
            }
            catch { return "Err"; }
        }

        /// <summary>
        /// Vraća info o GPU (Temp i Load).
        /// </summary>
        public string GetGpuFullInfo()
        {
            try
            {
                var gpu = _computer.Hardware.FirstOrDefault(h =>
                    h.HardwareType == HardwareType.GpuNvidia ||
                    h.HardwareType == HardwareType.GpuAmd ||
                    h.HardwareType == HardwareType.GpuIntel);

                if (gpu == null) return "N/A";

                gpu.Update();
                var temp = gpu.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Temperature);
                var load = gpu.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load && s.Name.Contains("Core"));

                return $"{(temp?.Value ?? 0):F0}°C (Load: {(load?.Value ?? 0):F0}%)";
            }
            catch { return "N/A"; }
        }

        /// <summary>
        /// Vraća opterećenje diska u %.
        /// </summary>
        public string GetDiskLoad()
        {
            try
            {
                var storage = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Storage);
                if (storage == null) return "0%";

                storage.Update();
                var load = storage.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load);
                return $"{(load?.Value ?? 0):F0}%";
            }
            catch { return "0%"; }
        }

        // Čišćenje resursa
        public void Dispose() => _computer.Close();
    }
}