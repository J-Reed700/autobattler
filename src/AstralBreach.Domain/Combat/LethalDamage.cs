using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat;

/// <summary>True damage that kills: exactly the unit's health and shield together, which true damage never reduces.</summary>
internal static class LethalDamage
{
    public static int For(Unit unit) => unit.CurrentHp + unit.Shield;
}
