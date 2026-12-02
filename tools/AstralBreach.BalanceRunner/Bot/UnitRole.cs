using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>The part a unit plays in the bot's plans, read from its profile.</summary>
internal static class UnitRole
{
    /// <summary>Whether <paramref name="unit"/> is a frontliner: a Vanguard or a Bulwark, which the bot sends at the enemy first.</summary>
    public static bool IsFrontliner(UnitSnapshot unit) =>
        unit.Profile.MovementArchetype is MovementArchetype.Vanguard or MovementArchetype.Bulwark;
}
