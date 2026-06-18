using System.Runtime.InteropServices;

namespace Amphetamine.Native;

/// <summary>
/// Thin P/Invoke layer over the Win32 APIs we need to keep the machine awake
/// and to sample overall CPU usage.
/// </summary>
internal static class NativeMethods
{
    [Flags]
    public enum ExecutionState : uint
    {
        /// <summary>Keep the previous flags in effect until the next call.</summary>
        Continuous = 0x80000000,
        /// <summary>Force the system to be in the working state (no sleep).</summary>
        SystemRequired = 0x00000001,
        /// <summary>Force the display to stay on.</summary>
        DisplayRequired = 0x00000002,
        /// <summary>Enables away-mode (media scenarios). Not used by default.</summary>
        AwayModeRequired = 0x00000040,
    }

    /// <summary>
    /// Informs the system of activity so it does not enter sleep / turn off the
    /// display while a session is running. Must be called on the same thread.
    /// </summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern ExecutionState SetThreadExecutionState(ExecutionState esFlags);

    [StructLayout(LayoutKind.Sequential)]
    public struct FILETIME
    {
        public uint Low;
        public uint High;
    }

    /// <summary>
    /// Retrieves system timing information used to compute total CPU utilization.
    /// </summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetSystemTimes(out FILETIME idleTime, out FILETIME kernelTime, out FILETIME userTime);
}
