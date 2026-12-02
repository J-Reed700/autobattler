using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Lighting;

/// <summary>Whether a battle's polarity is in play, so the board's lights take its warmth or chill.</summary>
internal static class PolarityPresence
{
    /// <summary>Whether the player has conduit, or fields an Eclipse unit or an active Eclipse trait.</summary>
    public static bool IsActive(BattleSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return snapshot.Resources.Conduit > 0 || HasEclipsePlayerUnit(snapshot.Battlefield);
    }

    private static bool HasEclipsePlayerUnit(BattlefieldSnapshot battlefield) =>
        battlefield.ActiveTraits.Any(trait => trait.Trait == UnitTrait.Eclipse && trait.UniqueUnitCount > 0) ||
        battlefield.Units.Any(unit => unit.Faction == Faction.Player && unit.Profile.Traits is not null && unit.Profile.Traits.Contains(UnitTrait.Eclipse));
}
