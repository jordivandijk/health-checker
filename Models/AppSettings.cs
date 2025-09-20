namespace Homelab.HealthChecker.Models;

public class AppSettings
{
    public List<ServiceConfig> Services { get; set; } = new();
    public Preferences Prefs { get; set; } = new();
}