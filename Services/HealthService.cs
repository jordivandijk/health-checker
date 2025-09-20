using System.Net.NetworkInformation;
using Gtk;
using Homelab.HealthChecker.Models;

namespace Homelab.HealthChecker.Services;

public class HealthService
{
    public bool PingHost(string host)
    {
        try
        {
            using var ping = new Ping();
            var reply = ping.Send(host, 2000);
            return reply.Status == IPStatus.Success;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> CheckEndpoint(string url)
    {
        try
        {
            using var client = new HttpClient();
            var result = await client.GetAsync(url);
            if (!result.IsSuccessStatusCode) return false;
            var content = await result.Content.ReadAsStringAsync();
            return !string.IsNullOrEmpty(content);
        }
        catch
        {
            return false;
        }
    }
}