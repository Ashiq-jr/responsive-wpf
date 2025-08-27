using System.Windows;

namespace ResponsiveWpfApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Set up DPI awareness and responsive font scaling
            ResponsiveHelper.InitializeResponsiveSettings();
        }
    }
}
