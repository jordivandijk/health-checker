namespace Homelab.HealthChecker.Models;

public class Preferences
{
    public int RefreshSeconds { get; set; } = 180;
    public bool StartMinimized { get; set; } = false;
    public bool MinimizeToTray { get; set; } = true;
}

