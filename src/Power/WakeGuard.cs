using Amphetamine.Native;

namespace Amphetamine.Power;

/// <summary>
/// Single source of truth for the machine's "stay awake" state. Wraps
/// <see cref="NativeMethods.SetThreadExecutionState"/>.
///
/// IMPORTANT: SetThreadExecutionState affects the calling thread, and the
/// ES_CONTINUOUS flag keeps the request alive until it is reset or the thread
/// exits. This class must therefore always be driven from the UI thread, which
/// lives for the whole lifetime of the application.
/// </summary>
internal sealed class WakeGuard
{
    public bool KeepSystemAwake { get; private set; }
    public bool KeepDisplayAwake { get; private set; }

    /// <summary>
    /// Applies the desired awake state. Calling this with both flags false
    /// returns the machine to normal power management.
    /// </summary>
    public void Apply(bool keepSystemAwake, bool keepDisplayAwake)
    {
        KeepSystemAwake = keepSystemAwake;
        KeepDisplayAwake = keepSystemAwake && keepDisplayAwake;

        var state = NativeMethods.ExecutionState.Continuous;
        if (KeepSystemAwake)
        {
            state |= NativeMethods.ExecutionState.SystemRequired;
            if (KeepDisplayAwake)
                state |= NativeMethods.ExecutionState.DisplayRequired;
        }

        NativeMethods.SetThreadExecutionState(state);
    }

    /// <summary>Returns the machine to normal power management.</summary>
    public void Release() => Apply(false, false);
}
