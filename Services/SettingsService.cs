using System.Text.Json;
using System.Text.Json.Serialization;
using Homelab.HealthChecker.Models;

namespace Homelab.HealthChecker.Services;

public class SettingsStore
{
    private const string AppDirName = "GnomeProjects/Homelab.HealthChecker";
    private const string FileName = "settings.json";

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string GetConfigDir()
    {
        var xdg = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        if (string.IsNullOrWhiteSpace(xdg))
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            xdg = Path.Combine(home, ".config");
        }

        return Path.Combine(xdg, AppDirName);
    }

    public static string GetSettingsPath() => Path.Combine(GetConfigDir(), FileName);

    public static AppSettings Load()
    {
        try
        {
            var path = GetSettingsPath();
            if (!File.Exists(path)) return new AppSettings();
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<AppSettings>(json, JsonOpts) ?? new AppSettings();
        }
        catch
        {
            // If the file is corrupt, don't brick the app.
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(GetConfigDir());
        var tmp = GetSettingsPath() + ".tmp";
        var final = GetSettingsPath();
        var json = JsonSerializer.Serialize(settings, JsonOpts);
        File.WriteAllText(tmp, json);
        File.Move(tmp, final, overwrite: true);
    }
}