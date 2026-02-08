using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        
        private HardwareEngine _engine = new HardwareEngine();
        private DispatcherTimer _timer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();

            
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (s, e) => UpdateUI();
            _timer.Start();

            
            this.Closing += (s, e) => _engine.Dispose();
        }

        
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            UpdateUI();
        }

        
        private void UpdateUI()
        {
            try
            {
                
                string cpuData = _engine.GetCpuTemp();
                string ramData = _engine.GetRamUsage();
                string gpuData = _engine.GetGpuInfo();
                string diskData = _engine.GetDiskLoad();

                
                TxtCpuTemp.Text = cpuData;
                UpdateCpuVisuals(cpuData);

                
                if (TxtRamUsage != null) TxtRamUsage.Text = ramData;
                if (TxtGpuInfo != null) TxtGpuInfo.Text = gpuData;
                if (TxtDiskLoad != null) TxtDiskLoad.Text = diskData;
            }
            catch (Exception ex)
            {
                
                TxtCpuTemp.Text = "Err";
            }
        }

        private void UpdateCpuVisuals(string cpuData)
        {
            
            string numericPart = cpuData.Replace("°C", "").Trim();

            if (float.TryParse(numericPart, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float temp))
            {
                // Update the Progress Bar
                ProgCpuTemp.Value = temp;

                
                if (temp > 80) TxtCpuTemp.Foreground = Brushes.Red;
                else if (temp > 65) TxtCpuTemp.Foreground = Brushes.Orange;
                else TxtCpuTemp.Foreground = (Brush)new BrushConverter().ConvertFrom("#409EFF");
            }
        }
    }
}