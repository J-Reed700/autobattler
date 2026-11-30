using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>The deployment zone of a live battle, as its session rules it.</summary>
internal sealed class SessionDeployZone(BattleSession session) : IPlayerDeployZone
{
    public bool IsOpen(HexCoord hex) => session.IsValidPlayerDeployHex(hex);
}
