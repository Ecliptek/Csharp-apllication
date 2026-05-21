using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Linq;

// Rješavanje "Ambiguous reference" grešaka
using MessageBox = System.Windows.MessageBox;
using Application = System.Windows.Application;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();

            // Timer osvježava UI svake 2 sekunde
            _timer.Interval = TimeSpan.FromSeconds(2);
            _timer.Tick += UpdateDashboard;
            _timer.Start();

            // Postavi početni prikaz na Monitor
            ShowPanel(PanelMonitor);
        }

        private async void UpdateDashboard(object? sender, EventArgs e)
        {
            try
            {
                // MONITOR - Osvježavanje glavnih senzora
                TxtCpuTemp.Text = PocetnaManager.GetCpuTemp();
                TxtRamUsage.Text = PocetnaManager.GetRamUsage();
                TxtUptime.Text = "Uptime: " + PocetnaManager.GetSystemUptime();
                TxtSystemHealth.Text = PocetnaManager.GetSystemHealthStatus();

                // TOOLS - Razina zvuka (samo dok je panel aktivan)
                if (PanelTools.Visibility == Visibility.Visible)
                {
                    SoundBar.Value = AlatiManager.GetSystemVolumeLevel();
                }

                // OPTIMIZER - Mrežna latencija
                if (PanelOptimizer.Visibility == Visibility.Visible)
                {
                    string pingResult = await Task.Run(() => OptimizerManager.GetNetworkLatency());
                    TxtNetLatency.Text = "Latency: " + pingResult;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Update Error: " + ex.Message);
            }
        }

        // --- NAVIGACIJA (Logika prebacivanja panela) ---
        private void Nav_Monitor(object sender, RoutedEventArgs e) => ShowPanel(PanelMonitor);
        private void Nav_Cleaner(object sender, RoutedEventArgs e) => ShowPanel(PanelCleaner);
        private void Nav_Optimizer(object sender, RoutedEventArgs e) => ShowPanel(PanelOptimizer);
        private void Nav_Hardware(object sender, RoutedEventArgs e) { ShowPanel(PanelHardware); LoadHardwareData(); }
        private void Nav_Security(object sender, RoutedEventArgs e) { ShowPanel(PanelSecurity); LoadSecurityData(); }
        private void Nav_SpecialOps(object sender, RoutedEventArgs e) => ShowPanel(PanelSpecialOps);
        private void Nav_Tools(object sender, RoutedEventArgs e) { ShowPanel(PanelTools); LoadToolsData(); }

        private void ShowPanel(StackPanel p)
        {
            // Sakrij apsolutno sve panele uključujući i nove
            PanelMonitor.Visibility = PanelCleaner.Visibility = PanelOptimizer.Visibility =
            PanelHardware.Visibility = PanelSecurity.Visibility = PanelTools.Visibility =
            PanelSpecialOps.Visibility = Visibility.Collapsed;

            // Prikaži samo onaj koji je tražen
            p.Visibility = Visibility.Visible;
        }

        // --- AKCIJE I GUMBI ---

        private void BtnClean_Click(object sender, RoutedEventArgs e)
        {
            TxtCleanResult.Text = "Cleaning system files...";
            string result = CleanerManager.RunFullCleanup();
            TxtCleanResult.Text = "Result: " + result;

            var largeFiles = CleanerManager.GetLargeFiles("C:\\", 100);
            TxtLargeFiles.Text = "Top Space Hogs:\n" + string.Join("\n", largeFiles);
        }

        private void GameMode_Toggle(object sender, RoutedEventArgs e)
        {
            bool isActive = ChkGameMode.IsChecked == true;
            OptimizerManager.SetGameMode(isActive);
            MessageBox.Show(isActive ? "Game Mode: Enabled" : "Game Mode: Disabled", "Optimization");
        }

        private void BtnFlushDNS_Click(object sender, RoutedEventArgs e)
        {
            OptimizerManager.OptimizeNetwork();
            MessageBox.Show("DNS Cache Flushed Successfully!", "Network Optimizer", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void LoadHardwareData()
        {
            string smartReport = string.Join("\n", DijagnostikaManager.GetDiskSmartReport());
            TxtHardwareSpecs.Text =
                $"{DijagnostikaManager.GetMotherboardSpecs()}\n" +
                $"{DijagnostikaManager.GetBiosDetails()}\n" +
                $"{DijagnostikaManager.GetRamSlotsInfo()}\n\n" +
                $"--- STORAGE HEALTH ---\n{smartReport}";

            TxtBatteryHealth.Text = DijagnostikaManager.GetBatteryReport();
        }

        private void LoadSecurityData()
        {
            TxtSecurityStatus.Text = SigurnostManager.GetSecuritySummary();
        }

        private void BtnPrivacy_Click(object sender, RoutedEventArgs e)
        {
            SigurnostManager.DisableTelemetry();
            MessageBox.Show("Windows Telemetry Disabled.", "Privacy");
        }

        private void BtnKillSwitch_Click(object sender, RoutedEventArgs e)
        {
            if (SigurnostManager.KillByProcessName("Cortana"))
                MessageBox.Show("Process terminated.");
            else
                MessageBox.Show("Process not found or already dead.");
        }

        // --- SPECIAL OPS AKCIJE ---

        private void BtnAiAssassin_Click(object sender, RoutedEventArgs e)
        {
            string result = SpecialOpsManager.RunAiAssassin();
            MessageBox.Show(result, "AI Assassin Report", MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }

        private void BtnUnlockFile_Click(object sender, RoutedEventArgs e)
        {
            string putanja = TxtUnlockPath.Text;
            if (string.IsNullOrWhiteSpace(putanja))
            {
                MessageBox.Show("Molim unesite putanju do datoteke.");
                return;
            }

            bool success = SpecialOpsManager.ForceUnlockAndDelete(putanja);
            if (success)
                MessageBox.Show("Datoteka uspješno eliminirana!", "File Unlocker");
            else
                MessageBox.Show("Greška pri otključavanju. Provjerite putanju.", "Error");
        }

        // --- TOOLS AKCIJE ---

        private async void LoadToolsData()
        {
            TxtPublicIP.Text = "Public IP: Fetching...";
            string ip = await AlatiManager.GetPublicIpAsync();
            TxtPublicIP.Text = "Public IP: " + ip;
        }

        private async void BtnStress_Click(object sender, RoutedEventArgs e)
        {
            // Početni podaci za izvještaj
            float startTemp = HardwareEngine.Instance.GetCpuValue();

            MessageBox.Show("CPU Stress Test započinje (30s). Sustav može postati nestabilan.", "Gladiator Test", MessageBoxButton.OK, MessageBoxImage.Warning);

            // Pokreni test
            AlatiManager.StartStressTest(30);

            // Čekaj da test završi (30s + 2s rezerve)
            await Task.Delay(32000);

            // Krajnji podaci
            float endTemp = HardwareEngine.Instance.GetCpuValue();
            bool isThrottled = endTemp > 90; // Primjer logike

            string report = "--- GLADIATOR STRESS REPORT ---\n\n" +
                $"Početna Temp: {startTemp:F1}°C\n" +
                $"Maksimalna Temp: {endTemp:F1}°C\n" +
                $"Termalni status: {(isThrottled ? "⚠️ KRITIČNO (Throttling)" : "✅ STABILNO")}\n\n" +
                "Savjet: " + (isThrottled ? "Očistite hladnjake!" : "Vaš silicij je u top formi.");

            MessageBox.Show(report, "Test Verdict", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnSetTimer_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtShutdownMin.Text, out int m))
            {
                AlatiManager.SetShutdownTimer(m);
                MessageBox.Show($"Shutdown scheduled in {m} minutes.");
            }
            else
            {
                MessageBox.Show("Please enter a valid number of minutes.");
            }
        }
    }
}