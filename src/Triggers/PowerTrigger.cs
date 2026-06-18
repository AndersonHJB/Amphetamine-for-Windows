namespace Amphetamine.Triggers;

/// <summary>Active while the machine is running on AC (mains) power.</summary>
internal sealed class PowerTrigger : ITrigger
{
    public string Name => "接通电源时";

    public bool IsSatisfied() =>
        SystemInformation.PowerStatus.PowerLineStatus == PowerLineStatus.Online;
}
