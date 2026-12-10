namespace AstralBreach.Domain.Primitives;

/// <summary>Why a unit chose its current target.</summary>
public enum TargetReason
{
    Role = 0,
    Taunted = 1,
    Guarded = 2,
    Threat = 3,
    CommanderHunt = 4,
    CommanderDefense = 5
}
