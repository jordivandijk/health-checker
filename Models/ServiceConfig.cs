using Homelab.HealthChecker.Models.Enums;

namespace Homelab.HealthChecker.Models;

public class ServiceConfig
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public bool Enabled { get; set; } = true;
    
    public ServiceType Type { get; set; } = ServiceType.Ping;
}