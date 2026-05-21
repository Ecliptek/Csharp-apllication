using System;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace WpfApp1
{
    /// <summary>
    /// Klasa zadužena za upravljanje dodatnim alatima, mrežnim funkcijama i testovima stabilnosti.
    /// </summary>
    public static class AlatiManager
    {
        private static CancellationTokenSource? _stressCts;
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// Dohvaća javnu IP adresu korisnika preko vanjskog API-ja.
        /// </summary>
        /// <returns>Tekstualni zapis IP adrese ili status offline rada.</returns>
        public static async Task<string> GetPublicIpAsync()
        {
            try
            {
                return await _httpClient.GetStringAsync("https://api.ipify.org");
            }
            catch
            {
                return "Offline / Error";
            }
        }

        /// <summary>
        /// Očitava trenutnu razinu vršne glasnoće zadanog audio izlaza koristeći odgođenu inicijalizaciju.
        /// </summary>
        /// <returns>Vrijednost u rasponu od 0.0 do 1.0.</returns>
        public static float GetSystemVolumeLevel()
        {
            try
            {
                using var enumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
                using var device = enumerator.GetDefaultAudioEndpoint(
                    NAudio.CoreAudioApi.DataFlow.Render,
                    NAudio.CoreAudioApi.Role.Multimedia);

                return device.AudioMeterInformation.MasterPeakValue;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Pokreće asinkroni stres test procesora na svim dostupnim jezgrama.
        /// </summary>
        /// <param name="seconds">Trajanje testa izraženo u sekundama.</param>
        public static void StartStressTest(int seconds)
        {
            _stressCts?.Cancel();
            _stressCts = new CancellationTokenSource();

            for (int i = 0; i < Environment.ProcessorCount; i++)
            {
                Task.Run(() =>
                {
                    var sw = Stopwatch.StartNew();
                    while (sw.Elapsed.TotalSeconds < seconds && !_stressCts.Token.IsCancellationRequested)
                    {
                        _ = Math.Sqrt(RandomNumberGenerator.GetInt32(1, 1000000)) * Math.Sin(sw.Elapsed.TotalSeconds);
                    }
                }, _stressCts.Token);
            }
        }

        /// <summary>
        /// Prekida aktivni stres test procesora.
        /// </summary>
        public static void StopStressTest()
        {
            _stressCts?.Cancel();
        }

        /// <summary>
        /// Zakazuje ili poništava automatsko gašenje operacijskog sustava Windows.
        /// </summary>
        /// <param name="minutes">Vrijeme do gašenja u minutama. Vrijednost 0 poništava gašenje.</param>
        public static void SetShutdownTimer(int minutes)
        {
            if (minutes > 0)
            {
                Process.Start(new ProcessStartInfo("shutdown", $"/s /t {minutes * 60} /f")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            else
            {
                Process.Start(new ProcessStartInfo("shutdown", "/a")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
        }

        /// <summary>
        /// Otvara mapu u kojoj je aplikacija instalirana unutar File Explorera.
        /// </summary>
        public static void OpenAppLocation()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            Process.Start("explorer.exe", path);
        }
    }
}