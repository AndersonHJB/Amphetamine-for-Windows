namespace Amphetamine.Triggers;

/// <summary>
/// A condition that, while satisfied, should keep the machine awake
/// automatically (without an explicit user session).
/// </summary>
internal interface ITrigger
{
    /// <summary>Human-readable name, shown in the tray tooltip when active.</summary>
    string Name { get; }

    /// <summary>Returns true while the trigger's condition currently holds.</summary>
    bool IsSatisfied();
}
