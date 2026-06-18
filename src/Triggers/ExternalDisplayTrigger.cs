namespace Amphetamine.Triggers;

/// <summary>Active while more than one display is connected.</summary>
internal sealed class ExternalDisplayTrigger : ITrigger
{
    public string Name => "连接外接显示器时";

    public bool IsSatisfied() => Screen.AllScreens.Length > 1;
}
