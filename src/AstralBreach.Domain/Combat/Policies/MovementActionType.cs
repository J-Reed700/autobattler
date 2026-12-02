namespace AstralBreach.Domain.Combat.Policies;

public enum MovementActionType
{
    Stay = 0,
    Step = 1,
    Blink = 2,

    /// <summary>A skirmisher's dash: a step away from an enemy beside it, which puts the dash on cooldown.</summary>
    Retreat = 3
}
