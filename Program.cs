using Gtk;
using Homelab.HealthChecker.Services;
using Homelab.HealthChecker.Widgets;

namespace Homelab.HealthChecker;

internal static class Program
{
    static void Main(string[] args)
    {
        const string version = "1.0.1";

        Application.Init();

        var settings = SettingsStore.Load(); // or GSettings later
        var window = new MainWindow(settings, version);

        // Start minimized behavior (optional)
        if (settings.Prefs.StartMinimized)
        {
            window.Hide();
        }
        else
        {
            window.ShowAll();
        }
        
        Application.Run();
    }
}