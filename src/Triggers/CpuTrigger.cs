using Amphetamine.Native;

namespace Amphetamine.Triggers;

/// <summary>
/// Active while total CPU utilization is at or above a threshold. Utilization is
/// derived from GetSystemTimes deltas between evaluations, so the first call
/// after construction is a priming sample and always reports "not satisfied".
/// </summary>
internal sealed class CpuTrigger : ITrigger
{
    private readonly int _threshold;
    private ulong _prevIdle, _prevKernel, _prevUser;
    private bool _primed;

    public CpuTrigger(int thresholdPercent) => _threshold = Math.Clamp(thresholdPercent, 1, 100);

    public string Name => "CPU 占用高于阈值时";

    public bool IsSatisfied()
    {
        if (!NativeMethods.GetSystemTimes(out var idle, out var kernel, out var user))
            return false;

        ulong i = ToU(idle), k = ToU(kernel), u = ToU(user);

        if (!_primed)
        {
            _prevIdle = i;
            _prevKernel = k;
            _prevUser = u;
            _primed = true;
            return false;
        }

        ulong idleDelta = i - _prevIdle;
        // Kernel time reported by GetSystemTimes includes idle time.
        ulong totalDelta = (k - _prevKernel) + (u - _prevUser);

        _prevIdle = i;
        _prevKernel = k;
        _prevUser = u;

        if (totalDelta == 0) return false;

        double busyPercent = 100.0 * (totalDelta - idleDelta) / totalDelta;
        return busyPercent >= _threshold;
    }

    private static ulong ToU(NativeMethods.FILETIME ft) => ((ulong)ft.High << 32) | ft.Low;
}
