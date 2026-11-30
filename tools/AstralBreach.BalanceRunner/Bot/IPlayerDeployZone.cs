using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// The one question about the live battle that the bot's snapshot cannot answer: where a unit or banner may be
/// deployed right now. The session answers it, and tests can stand in for it.
/// </summary>
internal interface IPlayerDeployZone
{
    /// <summary>Whether <paramref name="hex"/> is open and in the player's deployment zone.</summary>
    bool IsOpen(HexCoord hex);
}
