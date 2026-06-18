using Amphetamine.Settings;

namespace Amphetamine.Triggers;

/// <summary>
/// Evaluates the enabled triggers on a timer and exposes whether any of them is
/// currently satisfied. Runs on the UI thread via a WinForms timer.
/// </summary>
internal sealed class TriggerManager : IDisposable
{
    private readonly System.Windows.Forms.Timer _timer;
    private readonly List<ITrigger> _triggers = new();

    public TriggerManager()
    {
        _timer = new System.Windows.Forms.Timer { Interval = 3000 };
        _timer.Tick += (_, _) => Evaluate();
    }

    public bool AnyActive { get; private set; }
    public string? ActiveTriggerName { get; private set; }

    /// <summary>Raised when the set of satisfied triggers changes.</summary>
    public event Action? StateChanged;

    /// <summary>Rebuilds the trigger list from settings and (re)starts polling.</summary>
    public void Configure(AppSettings settings)
    {
        DisposeTriggers();

        var t = settings.Triggers;
        if (t.WhenOnAcPower) _triggers.Add(new PowerTrigger());
        if (t.WhenExternalDisplay) _triggers.Add(new ExternalDisplayTrigger());
        if (t.WhenProcessRunning) _triggers.Add(new ProcessTrigger(t.ProcessNameList));
        if (t.WhenCpuAbove) _triggers.Add(new CpuTrigger(t.CpuThresholdPercent));

        if (_triggers.Count > 0) _timer.Start();
        else _timer.Stop();

        Evaluate();
    }

    private void Evaluate()
    {
        string? active = null;
        foreach (var trigger in _triggers)
        {
            try
            {
                if (trigger.IsSatisfied())
                {
                    active = trigger.Name;
                    break;
                }
            }
            catch
            {
                // A misbehaving trigger should never crash the app.
            }
        }

        bool any = active is not null;
        if (any != AnyActive || active != ActiveTriggerName)
        {
            AnyActive = any;
            ActiveTriggerName = active;
            StateChanged?.Invoke();
        }
    }

    private void DisposeTriggers()
    {
        foreach (var trigger in _triggers)
            (trigger as IDisposable)?.Dispose();
        _triggers.Clear();
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
        DisposeTriggers();
    }
}
