using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that moves the commander to an open hex: the bot plays it only with an enemy beside the commander, and
/// sends the commander to the open hex of the player's columns whose nearest enemy is farthest away, the rearmost first.
/// </summary>
internal sealed class CommanderEscape : IOrderTactic
{
    public bool Takes(CardDefinition order) => true;

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        if (!view.IsCommanderEngaged)
        {
            return TargetChoice.Skip;
        }

        HexCoord? escape = view.Grid.Hexes
            .Where(h => !view.IsOccupied(h) && view.Grid.IsInStartingZone(Faction.Player, h))
            .OrderByDescending(h => view.Enemies.Min(e => h.DistanceTo(e.Position)))
            .ThenBy(h => Faction.Player.ForwardColumn(h))
            .Select(static h => (HexCoord?)h)
            .FirstOrDefault();

        return escape is { } hex ? TargetChoice.At(hex) : TargetChoice.Skip;
    }
}
