using System.IO;
using System.Windows;
using ShopApp.Services;

namespace ShopApp;

public partial class App : Application
{
    private void OnStartup(object sender, StartupEventArgs e)
    {
        // Диагностический режим: приложение само открывает экраны и сохраняет скриншоты
        // для отчёта по практике. В обычном запуске этот блок не выполняется.
        if (e.Args.Length >= 2 && e.Args[0] == "--screenshots")
        {
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var directory = e.Args[1];
            Directory.CreateDirectory(directory);
            try
            {
                new ScreenshotService().CaptureAll(directory);
            }
            catch (Exception ex)
            {
                File.WriteAllText(Path.Combine(directory, "screenshots_error.txt"), ex.ToString());
            }

            Shutdown();
            return;
        }

        var loginWindow = new Views.LoginWindow();
        loginWindow.Show();
    }
}
