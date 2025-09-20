using Homelab.HealthChecker.Models;

namespace Homelab.HealthChecker.Services.Interfaces;

public interface ITrayService
{
    void Update(bool allHealthy);
    void Dispose();
}