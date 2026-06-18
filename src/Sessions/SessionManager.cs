namespace Amphetamine.Sessions;

/// <summary>
/// Tracks the currently running "keep awake" session and its countdown.
/// A session is either timed (a finite duration) or indefinite. The countdown
/// is driven by a WinForms timer so all callbacks land on the UI thread.
/// </summary>
internal sealed class SessionManager
{
    private readonly System.Windows.Forms.Timer _timer;
    private DateTime? _endUtc;

    public SessionManager()
    {
        _timer = new System.Windows.Forms.Timer { Interval = 1000 };
        _timer.Tick += OnTick;
    }

    public bool IsActive { get; private set; }
    public bool IsIndefinite { get; private set; }

    /// <summary>Time left for a timed session, or null when inactive/indefinite.</summary>
    public TimeSpan? Remaining
    {
        get
        {
            if (!IsActive || IsIndefinite || _endUtc is null) return null;
            var left = _endUtc.Value - DateTime.UtcNow;
            return left < TimeSpan.Zero ? TimeSpan.Zero : left;
        }
    }

    /// <summary>Raised on every state change (start / stop / countdown tick).</summary>
    public event Action? Changed;

    /// <summary>Raised only when a timed session reaches zero on its own.</summary>
    public event Action? Ended;

    /// <param name="duration">null starts an indefinite session.</param>
    public void Start(TimeSpan? duration)
    {
        IsActive = true;
        if (duration is null)
        {
            IsIndefinite = true;
            _endUtc = null;
            _timer.Stop();
        }
        else
        {
            IsIndefinite = false;
            _endUtc = DateTime.UtcNow + duration.Value;
            _timer.Start();
        }
        Changed?.Invoke();
    }

    public void Stop()
    {
        if (!IsActive) return;
        _timer.Stop();
        IsActive = false;
        IsIndefinite = false;
        _endUtc = null;
        Changed?.Invoke();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (!IsActive || IsIndefinite)
        {
            _timer.Stop();
            return;
        }

        if ((Remaining ?? TimeSpan.Zero) <= TimeSpan.Zero)
        {
            _timer.Stop();
            IsActive = false;
            _endUtc = null;
            Changed?.Invoke();
            Ended?.Invoke();
        }
        else
        {
            Changed?.Invoke();
        }
    }
}
