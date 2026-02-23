using LibreHardwareMonitor.Hardware;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace WpfApp1 
{
    public class HardwareEngine : IDisposable
    {
        
        public static HardwareEngine Instance { get; } = new HardwareEngine();

        private readonly Computer _computer;

        public HardwareEngine()
        {
            _computer = new Computer { IsCpuEnabled = true, IsMemoryEnabled = true };
            try
            {
                _computer.Open();
            }
            catch (Exception ex)
            {
                // Ovo će spriječiti da se cijela aplikacija sruši ako driver ne učita
                Debug.WriteLine("Driver error: " + ex.Message);
            }
        }

        public string GetCpuTemp()
        {
            
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                foreach (var hardware in _computer.Hardware)
                {
                    if (hardware.HardwareType == HardwareType.Cpu)
                    {
                        hardware.Update();

                        var sensors = hardware.Sensors
                            .Where(s => s.SensorType == SensorType.Temperature)
                            .ToList();

                        if (sensors.Count == 0 || sensors.All(s => s.Value == 0 || s.Value == null))
                        {
                            hardware.Update();
                        }

                        
                        var mainSensor = sensors.FirstOrDefault(s => s.Name.Contains("Tctl"))
                                      ?? sensors.FirstOrDefault(s => s.Name.Contains("Package"))
                                      ?? sensors.FirstOrDefault(s => s.Name.Contains("Core"));

                        if (mainSensor?.Value > 0)
                        {
                            return $"{mainSensor.Value:F1}°C";
                        }

                        var fallback = sensors.FirstOrDefault(s => s.Value > 0);
                        if (fallback != null) return $"{fallback.Value:F1}°C";
                    }
                }
            }
            catch { return "Err: Update"; }

            return "0.0°C";
        }

        public string GetRamUsage()
        {
            foreach (var hardware in _computer.Hardware.Where(h => h.HardwareType == HardwareType.Memory))
            {
                hardware.Update();
                var used = hardware.Sensors.FirstOrDefault(s => s.Name == "Memory Used");
                if (used?.Value != null) return $"{used.Value:F1} GB";
            }
            return "N/A";
        }

        public string GetGpuInfo()
        {
            var gpu = _computer.Hardware.FirstOrDefault(h =>
                h.HardwareType == HardwareType.GpuNvidia || h.HardwareType == HardwareType.GpuAmd);

            if (gpu != null)
            {
                gpu.Update();
                var temp = gpu.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Temperature);
                return temp != null ? $"{temp.Value:F0}°C" : "Detecting...";
            }
            return "Integrated";
        }

        public string GetDiskLoad()
        {
            var drive = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Storage);
            if (drive != null)
            {
                drive.Update();
                var load = drive.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load);
                return load != null ? $"{load.Value:F0}%" : "Idle";
            }
            return "0%";
        }

        public void Dispose()
        {
            _computer.Close();
        }
    }
}