using System.Drawing;
using Amphetamine.Settings;

namespace Amphetamine.UI;

/// <summary>
/// Settings window with two tabs (General + Triggers). Edits a private copy of
/// the settings and exposes the committed result via <see cref="Result"/> when
/// the dialog returns <see cref="DialogResult.OK"/>.
/// </summary>
internal sealed class SettingsForm : Form
{
    private readonly NumericUpDown _defaultMinutes;
    private readonly CheckBox _keepDisplay;
    private readonly CheckBox _notifications;
    private readonly CheckBox _startAtLogin;

    private readonly CheckBox _trigPower;
    private readonly CheckBox _trigDisplay;
    private readonly CheckBox _trigProcess;
    private readonly TextBox _processNames;
    private readonly CheckBox _trigCpu;
    private readonly NumericUpDown _cpuThreshold;

    public AppSettings Result { get; }

    public SettingsForm(AppSettings current)
    {
        Result = Clone(current);

        Text = "Amphetamine 设置";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(440, 430);

        var tabs = new TabControl { Left = 12, Top = 12, Width = 416, Height = 360 };

        // ---------- General ----------
        var general = new TabPage("常规");
        var lblDur = new Label { Text = "默认会话时长（分钟）：", Left = 16, Top = 24, AutoSize = true };
        _defaultMinutes = new NumericUpDown
        {
            Left = 250, Top = 22, Width = 80, Minimum = 1, Maximum = 1440,
            Value = Clamp(current.DefaultSessionMinutes, 1, 1440)
        };
        _keepDisplay = new CheckBox
        {
            Text = "默认保持显示器唤醒\n（取消勾选则仅阻止系统休眠，但允许息屏 / 锁屏）",
            Left = 16, Top = 58, Width = 390, Height = 44,
            Checked = current.KeepDisplayAwakeByDefault
        };
        _notifications = new CheckBox
        {
            Text = "会话开始 / 结束时显示通知",
            Left = 16, Top = 112, Width = 360, Checked = current.ShowNotifications
        };
        _startAtLogin = new CheckBox
        {
            Text = "开机时自动启动 Amphetamine",
            Left = 16, Top = 142, Width = 360, Checked = current.StartAtLogin
        };
        general.Controls.AddRange(new Control[] { lblDur, _defaultMinutes, _keepDisplay, _notifications, _startAtLogin });

        // ---------- Triggers ----------
        var triggers = new TabPage("触发器");
        var info = new Label
        {
            Text = "满足任一已勾选条件时，自动保持唤醒：",
            Left = 16, Top = 16, AutoSize = true
        };
        _trigPower = new CheckBox
        {
            Text = "接通电源（交流电）时",
            Left = 16, Top = 48, Width = 380, Checked = current.Triggers.WhenOnAcPower
        };
        _trigDisplay = new CheckBox
        {
            Text = "连接外接显示器时",
            Left = 16, Top = 78, Width = 380, Checked = current.Triggers.WhenExternalDisplay
        };
        _trigProcess = new CheckBox
        {
            Text = "以下程序正在运行时：",
            Left = 16, Top = 108, Width = 380, Checked = current.Triggers.WhenProcessRunning
        };
        _processNames = new TextBox
        {
            Left = 36, Top = 134, Width = 360, Text = current.Triggers.ProcessNames,
            PlaceholderText = "进程名，逗号分隔，如：chrome, ffmpeg, obs64"
        };
        _trigCpu = new CheckBox
        {
            Text = "CPU 占用高于：",
            Left = 16, Top = 172, Width = 150, Checked = current.Triggers.WhenCpuAbove
        };
        _cpuThreshold = new NumericUpDown
        {
            Left = 170, Top = 170, Width = 70, Minimum = 1, Maximum = 100,
            Value = Clamp(current.Triggers.CpuThresholdPercent, 1, 100)
        };
        var pct = new Label { Text = "%", Left = 246, Top = 173, AutoSize = true };
        triggers.Controls.AddRange(new Control[]
        {
            info, _trigPower, _trigDisplay, _trigProcess, _processNames, _trigCpu, _cpuThreshold, pct
        });

        tabs.TabPages.Add(general);
        tabs.TabPages.Add(triggers);

        var ok = new Button { Text = "保存", Left = 268, Top = 384, Width = 75, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "取消", Left = 353, Top = 384, Width = 75, DialogResult = DialogResult.Cancel };
        ok.Click += (_, _) => Commit();

        Controls.AddRange(new Control[] { tabs, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }

    private void Commit()
    {
        Result.DefaultSessionMinutes = (int)_defaultMinutes.Value;
        Result.KeepDisplayAwakeByDefault = _keepDisplay.Checked;
        Result.ShowNotifications = _notifications.Checked;
        Result.StartAtLogin = _startAtLogin.Checked;

        Result.Triggers.WhenOnAcPower = _trigPower.Checked;
        Result.Triggers.WhenExternalDisplay = _trigDisplay.Checked;
        Result.Triggers.WhenProcessRunning = _trigProcess.Checked;
        Result.Triggers.ProcessNames = _processNames.Text;
        Result.Triggers.WhenCpuAbove = _trigCpu.Checked;
        Result.Triggers.CpuThresholdPercent = (int)_cpuThreshold.Value;
    }

    private static int Clamp(int value, int min, int max) => Math.Max(min, Math.Min(max, value));

    private static AppSettings Clone(AppSettings s) => new()
    {
        DefaultSessionMinutes = s.DefaultSessionMinutes,
        KeepDisplayAwakeByDefault = s.KeepDisplayAwakeByDefault,
        ShowNotifications = s.ShowNotifications,
        StartAtLogin = s.StartAtLogin,
        QuickDurationsMinutes = new List<int>(s.QuickDurationsMinutes),
        Triggers = new TriggerSettings
        {
            WhenOnAcPower = s.Triggers.WhenOnAcPower,
            WhenExternalDisplay = s.Triggers.WhenExternalDisplay,
            WhenProcessRunning = s.Triggers.WhenProcessRunning,
            ProcessNames = s.Triggers.ProcessNames,
            WhenCpuAbove = s.Triggers.WhenCpuAbove,
            CpuThresholdPercent = s.Triggers.CpuThresholdPercent,
        },
    };
}
