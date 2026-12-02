namespace AstralBreach.Domain.Content;

/// <summary>Whose events a trigger answers, by the unit each event is about.</summary>
public enum TriggerScope
{
    /// <summary>Any event of the trigger's kind, whoever it is about.</summary>
    Any = 0,

    /// <summary>Only events about a unit on the trigger's side.</summary>
    Allied = 1,

    /// <summary>Only events about the unit the trigger is on.</summary>
    Owner = 2
}
