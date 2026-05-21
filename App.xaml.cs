using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Windows;

namespace WpfApp1
{
    /// <summary>
    /// Interaktivna logika za kontrolu pokretanja i globalnog stanja aplikacije.
    /// </summary>
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Ako se aplikacija vrti unutar Visual Studija (Debugger), preskačemo blokadu
            if (Debugger.IsAttached)
            {
                return;
            }

            // Provjera stvarnih admin prava za gotov .exe program
            if (!IsRunningAsAdmin())
            {
                ProcessStartInfo proc = new ProcessStartInfo
                {
                    UseShellExecute = true,
                    WorkingDirectory = Environment.CurrentDirectory,
                    FileName = Environment.ProcessPath,
                    Verb = "runas"
                };

                try
                {
                    Process.Start(proc);
                }
                catch
                {
                    System.Windows.MessageBox.Show(
                        "Aplikacija zahtijeva administratorska prava za rad senzora!",
                        "Upozorenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                System.Windows.Application.Current.Shutdown();
            }
        }

        private bool IsRunningAsAdmin()
        {
            try
            {
                WindowsIdentity identity = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }
    }
}