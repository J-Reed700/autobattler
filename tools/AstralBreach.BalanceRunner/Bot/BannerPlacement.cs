using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Where the bot plays a Banner card: on an open deploy hex beside the commander, the frontmost and then the most
/// central, else where a backline unit would go.
/// </summary>
internal sealed class BannerPlacement(IPlayerDeployZone zone, DeployHexChoice deployHexes)
{
    public TargetChoice Choose(BoardView view)
    {
        HexCoord? besideCommander = view.Commander.Position
            .GetNeighbors()
            .Where(h => view.Grid.IsInBounds(h) && zone.IsOpen(h))
            .OrderByDescending(h => Faction.Player.ForwardColumn(h))
            .ThenBy(h => deployHexes.MiddleFirstRows.IndexOf(h.ToOffset().Row))
            .Select(static h => (HexCoord?)h)
            .FirstOrDefault();

        return (besideCommander ?? deployHexes.FirstOpen(deployHexes.BacklineColumns)) is { } hex
            ? TargetChoice.At(hex)
            : TargetChoice.Skip;
    }
}
