using System.Drawing;
using Amphetamine.Power;
using Amphetamine.Sessions;
using Amphetamine.Settings;
using Amphetamine.Startup;
using Amphetamine.Triggers;

namespace Amphetamine.UI;

/// <summary>
/// The application's only window-less UI: a system-tray icon with a context
/// menu. Coordinates the session, triggers, and the wake guard, and keeps the
/// icon / tooltip in sync with the current state.
/// </summary>
internal sealed class TrayApplicationContext : ApplicationContext
{
    private readonly NotifyIcon _tray;
    private readonly ContextMenuStrip _menu = new();

    private readonly WakeGuard _wake = new();
    private readonly SessionManager _session = new();
    private readonly TriggerManager _triggers = new();

    private readonly Icon _iconInactive;
    private readonly Icon _iconActiveDisplay;
    private readonly Icon _iconActiveSystem;

    private AppSettings _settings;
    private bool _keepDisplayNext; // applies to the active session / next session

    public TrayApplicationContext()
    {
        _settings = SettingsStore.Load();
        _keepDisplayNext = _settings.KeepDisplayAwakeByDefault;

        _iconInactive = IconFactory.Create(active: false, displayOn: false);
        _iconActiveDisplay = IconFactory.Create(active: true, displayOn: true);
        _iconActiveSystem = IconFactory.Create(active: true, displayOn: false);

        _tray = new NotifyIcon
        {
            Icon = _iconInactive,
            Visible = true,
            Text = "Amphetamine — 未激活",
            ContextMenuStrip = _menu,
        };
        _tray.MouseClick += OnTrayClick;

        _menu.Opening += (_, _) => BuildMenu();

        _session.Changed += OnStateChanged;
        _session.Ended += OnSessionEnded;
        _triggers.StateChanged += OnStateChanged;

        // Keep the registry in sync with the saved preference, then start triggers.
        StartupManager.SetEnabled(_settings.StartAtLogin);
        _triggers.Configure(_settings);

        UpdateWakeState();
    }

    // ---------------------------------------------------------------- menu ----

    private void OnTrayClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            BuildMenu();
            _menu.Show(Cursor.Position);
        }
    }

    private void BuildMenu()
    {
        _menu.Items.Clear();

        _menu.Items.Add(new ToolStripMenuItem(DescribeStatus()) { Enabled = false });
        _menu.Items.Add(new ToolStripSeparator());

        foreach (var minutes in _settings.QuickDurationsMinutes)
        {
            int m = minutes;
            var item = new ToolStripMenuItem(FormatDuration(m));
            item.Click += (_, _) => StartSession(TimeSpan.FromMinutes(m));
            _menu.Items.Add(item);
        }

        var indefinite = new ToolStripMenuItem("无限期");
        indefinite.Click += (_, _) => StartSession(null);
        _menu.Items.Add(indefinite);

        var custom = new ToolStripMenuItem("自定义时长…");
        custom.Click += (_, _) => StartCustomSession();
        _menu.Items.Add(custom);

        _menu.Items.Add(new ToolStripSeparator());

        var stop = new ToolStripMenuItem("结束当前会话") { Enabled = _session.IsActive };
        stop.Click += (_, _) => _session.Stop();
        _menu.Items.Add(stop);

        var keepDisplay = new ToolStripMenuItem("保持显示器唤醒") { Checked = _keepDisplayNext };
        keepDisplay.Click += (_, _) => ToggleKeepDisplay();
        _menu.Items.Add(keepDisplay);

        _menu.Items.Add(new ToolStripSeparator());

        var startup = new ToolStripMenuItem("开机自启") { Checked = _settings.StartAtLogin };
        startup.Click += (_, _) => ToggleStartup();
        _menu.Items.Add(startup);

        var settings = new ToolStripMenuItem("设置…");
        settings.Click += (_, _) => OpenSettings();
        _menu.Items.Add(settings);

        var about = new ToolStripMenuItem("关于 Amphetamine");
        about.Click += (_, _) => ShowAbout();
        _menu.Items.Add(about);

        _menu.Items.Add(new ToolStripSeparator());

        var exit = new ToolStripMenuItem("退出");
        exit.Click += (_, _) => ExitApp();
        _menu.Items.Add(exit);
    }

    // ------------------------------------------------------------- actions ----

    private void StartSession(TimeSpan? duration)
    {
        _session.Start(duration);
        if (_settings.ShowNotifications)
        {
            Notify("会话已开始", duration is null
                ? "将无限期保持唤醒。"
                : $"将保持唤醒 {FormatDuration((int)Math.Round(duration.Value.TotalMinutes))}。");
        }
    }

    private void StartCustomSession()
    {
        using var dialog = new DurationDialog();
        if (dialog.ShowDialog() == DialogResult.OK)
            StartSession(dialog.SelectedDuration);
    }

    private void ToggleKeepDisplay()
    {
        _keepDisplayNext = !_keepDisplayNext;
        UpdateWakeState();
    }

    private void ToggleStartup()
    {
        _settings.StartAtLogin = !_settings.StartAtLogin;
        StartupManager.SetEnabled(_settings.StartAtLogin);
        SettingsStore.Save(_settings);
    }

    private void OpenSettings()
    {
        using var form = new SettingsForm(_settings);
        if (form.ShowDialog() != DialogResult.OK) return;

        _settings = form.Result;
        if (!_session.IsActive)
            _keepDisplayNext = _settings.KeepDisplayAwakeByDefault;

        SettingsStore.Save(_settings);
        StartupManager.SetEnabled(_settings.StartAtLogin);
        _triggers.Configure(_settings);
        UpdateWakeState();
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            "Amphetamine for Windows\n版本 1.0.0\n\n" +
            "在系统托盘中保持你的电脑、显示器和硬盘随时唤醒。\n" +
            "灵感来自 macOS 上的 Amphetamine。",
            "关于 Amphetamine", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ExitApp()
    {
        _wake.Release();
        _tray.Visible = false;

        _triggers.Dispose();
        _tray.Dispose();
        _menu.Dispose();
        _iconInactive.Dispose();
        _iconActiveDisplay.Dispose();
        _iconActiveSystem.Dispose();

        ExitThread();
    }

    // --------------------------------------------------------------- state ----

    private void OnStateChanged() => UpdateWakeState();

    private void OnSessionEnded()
    {
        if (_settings.ShowNotifications)
            Notify("会话已结束", "已恢复正常的电源管理。");
    }

    private void UpdateWakeState()
    {
        bool sessionActive = _session.IsActive;
        bool triggerActive = _triggers.AnyActive;
        bool awake = sessionActive || triggerActive;

        bool display;
        if (sessionActive) display = _keepDisplayNext;
        else if (triggerActive) display = _settings.KeepDisplayAwakeByDefault;
        else display = false;

        _wake.Apply(awake, display);

        Icon desired = !awake
            ? _iconInactive
            : display ? _iconActiveDisplay : _iconActiveSystem;
        if (!ReferenceEquals(_tray.Icon, desired))
            _tray.Icon = desired;

        _tray.Text = Truncate("Amphetamine — " + DescribeStatus(), 63);
    }

    // --------------------------------------------------------------- text ----

    private string DescribeStatus()
    {
        if (_session.IsActive)
        {
            if (_session.IsIndefinite) return "会话进行中（无限期）";
            var remaining = _session.Remaining ?? TimeSpan.Zero;
            return $"会话进行中 — 剩余 {FormatRemaining(remaining)}";
        }
        if (_triggers.AnyActive)
            return $"触发器已激活：{_triggers.ActiveTriggerName}";
        return "未激活";
    }

    private static string FormatDuration(int minutes)
    {
        if (minutes < 60) return $"{minutes} 分钟";
        int h = minutes / 60, m = minutes % 60;
        return m == 0 ? $"{h} 小时" : $"{h} 小时 {m} 分钟";
    }

    private static string FormatRemaining(TimeSpan t)
    {
        return t.TotalHours >= 1
            ? $"{(int)t.TotalHours}:{t.Minutes:D2}:{t.Seconds:D2}"
            : $"{t.Minutes:D2}:{t.Seconds:D2}";
    }

    private static string Truncate(string s, int max) =>
        s.Length <= max ? s : s[..max];

    private void Notify(string title, string text)
    {
        _tray.BalloonTipTitle = title;
        _tray.BalloonTipText = text;
        _tray.ShowBalloonTip(3000);
    }
}
