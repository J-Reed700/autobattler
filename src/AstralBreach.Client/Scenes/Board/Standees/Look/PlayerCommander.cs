using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// Picks out the player's commander: the unit whose standee the roster dresses in the hero cosmetics, and whose rim a
/// frame among them colors.
/// </summary>
internal static class PlayerCommander
{
    public static bool Is(UnitSnapshot unit) => unit.Profile.UnitClass == UnitClass.Commander && unit.Faction == Faction.Player;
}
