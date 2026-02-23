using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using NAudio.CoreAudioApi;

namespace WpfApp1
{
    public static class AlatiManager
    {
        private static readonly MMDeviceEnumerator _enum = new();
        private static CancellationTokenSource? _cts; // Dodan upitnik za Nullable
        private static readonly HttpClient _httpClient = new(); // Zamjena za WebClient

        public static float GetSystemVolumeLevel()
        {
            try
            {
                using var device = _enum.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                return device.AudioMeterInformation.MasterPeakValue;
            }
            catch { return 0; }
        }

        public static void StartStressTest(int sec)
        {
            _cts = new CancellationTokenSource();
            for (int i = 0; i < Environment.ProcessorCount; i++)
            {
                Task.Run(() => {
                    var sw = Stopwatch.StartNew();
                    while (sw.Elapsed.TotalSeconds < sec && !_cts.IsCancellationRequested)
                    {
                        _ = Math.Sqrt(RandomNumberGenerator.GetInt32(1, 1000000));
                    }
                });
            }
        }

        public static async Task<string> GetPublicIpAsync()
        {
            try { return await _httpClient.GetStringAsync("https://api.ipify.org"); }
            catch { return "Offline"; }
        }

        public static void SetShutdown(int min) => Process.Start("shutdown", $"/s /t {min * 60}");
    }
}