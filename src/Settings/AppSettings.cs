namespace Amphetamine.Settings;

/// <summary>Configuration for the automatic-wake triggers.</summary>
internal sealed class TriggerSettings
{
    public bool WhenOnAcPower { get; set; }
    public bool WhenExternalDisplay { get; set; }
    public bool WhenProcessRunning { get; set; }

    /// <summary>Comma/semicolon/newline separated process names.</summary>
    public string ProcessNames { get; set; } = "";

    public bool WhenCpuAbove { get; set; }
    public int CpuThresholdPercent { get; set; } = 50;

    public IEnumerable<string> ProcessNameList =>
        ProcessNames.Split(
            new[] { ',', ';', '\n', '\r' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

/// <summary>Top-level persisted application settings.</summary>
internal sealed class AppSettings
{
    public int DefaultSessionMinutes { get; set; } = 60;
    public bool KeepDisplayAwakeByDefault { get; set; } = true;
    public bool ShowNotifications { get; set; } = true;
    public bool StartAtLogin { get; set; } = false;

    /// <summary>Durations (in minutes) offered directly in the tray menu.</summary>
    public List<int> QuickDurationsMinutes { get; set; } = new() { 30, 60, 120, 240 };

    public TriggerSettings Triggers { get; set; } = new();
}
