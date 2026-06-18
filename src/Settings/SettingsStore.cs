using System.Text.Json;

namespace Amphetamine.Settings;

/// <summary>
/// Loads and saves <see cref="AppSettings"/> as JSON under
/// %APPDATA%\Amphetamine\settings.json. All failures fall back to defaults so
/// the app always starts.
/// </summary>
internal static class SettingsStore
{
    private static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Amphetamine");

    private static readonly string FilePath = Path.Combine(Dir, "settings.json");

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, Options);
                if (settings is not null)
                {
                    settings.Triggers ??= new TriggerSettings();
                    settings.QuickDurationsMinutes ??= new List<int> { 30, 60, 120, 240 };
                    return settings;
                }
            }
        }
        catch
        {
            // Corrupt or unreadable file -> use defaults.
        }
        return new AppSettings();
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(settings, Options));
        }
        catch
        {
            // Persistence is best-effort; ignore IO errors.
        }
    }
}
