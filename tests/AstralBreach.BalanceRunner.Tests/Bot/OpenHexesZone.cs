using AstralBreach.BalanceRunner.Bot;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>A deployment zone whose only open hexes are the ones a test names, by column and row.</summary>
internal sealed class OpenHexesZone(params (int Col, int Row)[] open) : IPlayerDeployZone
{
    public bool IsOpen(HexCoord hex) => open.Any(o => HexCoord.FromOffset(o.Col, o.Row) == hex);
}
