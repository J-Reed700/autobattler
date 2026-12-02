using AstralBreach.Domain.Combat.Entities;

namespace AstralBreach.Domain.Combat;

/// <summary>True damage that kills: more than the unit's health and shield together.</summary>
internal static class LethalDamage
{
    // True damage is never reduced, so health plus shield already kills. The margin only shows in the amount a hit
    // reports, which battle logs and recordings carry, and is kept so they read as they always have.
    private const int OverkillMargin = 10;

    public static int For(Unit unit) => unit.CurrentHp + unit.Shield + OverkillMargin;
}
