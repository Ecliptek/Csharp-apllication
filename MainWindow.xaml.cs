using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += UpdateDashboard;
            _timer.Start();
        }

        private async void UpdateDashboard(object? sender, EventArgs e) // Dodan upitnik na object?
        {
            TxtCpuTemp.Text = "CPU: " + PocetnaManager.GetCpuTemp();
            TxtRamUsage.Text = "RAM: " + PocetnaManager.GetRamUsage();
            TxtUptime.Text = "Uptime: " + PocetnaManager.GetSystemUptime();
            TxtSystemHealth.Text = PocetnaManager.GetSystemHealthStatus();

            if (PanelTools.Visibility == Visibility.Visible)
                SoundBar.Value = AlatiManager.GetSystemVolumeLevel();

            if (PanelOptimizer.Visibility == Visibility.Visible)
                TxtNetLatency.Text = "Ping: " + await Task.Run(() => OptimizerManager.GetNetworkLatency());
        }

        // NAVIGACIJA - Popravljeni StackPanel tipovi
        private void Nav_Monitor(object sender, RoutedEventArgs e) => ShowPanel(PanelMonitor);
        private void Nav_Cleaner(object sender, RoutedEventArgs e) => ShowPanel(PanelCleaner);
        private void Nav_Optimizer(object sender, RoutedEventArgs e) => ShowPanel(PanelOptimizer);
        private void Nav_Hardware(object sender, RoutedEventArgs e) { ShowPanel(PanelHardware); LoadHardwareData(); }
        private void Nav_Security(object sender, RoutedEventArgs e) { ShowPanel(PanelSecurity); LoadSecurityData(); }
        private void Nav_Tools(object sender, RoutedEventArgs e) { ShowPanel(PanelTools); LoadToolsData(); }

        private void ShowPanel(StackPanel p)
        {
            PanelMonitor.Visibility = PanelCleaner.Visibility = PanelOptimizer.Visibility =
            PanelHardware.Visibility = PanelSecurity.Visibility = PanelTools.Visibility = Visibility.Collapsed;
            p.Visibility = Visibility.Visible;
        }

        // AKCIJE
        private void BtnClean_Click(object sender, RoutedEventArgs e)
        {
            TxtCleanResult.Text = "Saved: " + CleanerManager.RunFullCleanup();
            TxtLargeFiles.Text = "Top Files:\n" + string.Join("\n", CleanerManager.GetLargeFiles("C:\\", 100));
        }

        private void GameMode_Toggle(object sender, RoutedEventArgs e) => OptimizerManager.SetGameMode(ChkGameMode.IsChecked == true);

        private void BtnFlushDNS_Click(object sender, RoutedEventArgs e)
        {
            OptimizerManager.OptimizeNetwork();
            MessageBox.Show("Network Optimized!");
        }

        private void LoadHardwareData()
        {
            TxtHardwareSpecs.Text = $"{DijagnostikaManager.GetMotherboardSpecs()}\n{DijagnostikaManager.GetBiosDetails()}\n{DijagnostikaManager.GetRamConfiguration()}\n\n{string.Join("\n", DijagnostikaManager.GetDiskSmartReport())}";
            TxtBatteryHealth.Text = "Battery: " + DijagnostikaManager.GetBatteryReport();
        }

        private void LoadSecurityData() => TxtSecurityStatus.Text = SigurnostManager.GetSecuritySummary();

        private void BtnPrivacy_Click(object sender, RoutedEventArgs e) => SigurnostManager.DisableTelemetry();

        private void BtnKillSwitch_Click(object sender, RoutedEventArgs e) => SigurnostManager.KillByProcessName("Cortana");

        private async void LoadToolsData() => TxtPublicIP.Text = "Public IP: " + await AlatiManager.GetPublicIpAsync();

        private void BtnStress_Click(object sender, RoutedEventArgs e) => AlatiManager.StartStressTest(30);

        private void BtnSetTimer_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TxtShutdownMin.Text, out int m)) AlatiManager.SetShutdown(m);
        }
    }
}