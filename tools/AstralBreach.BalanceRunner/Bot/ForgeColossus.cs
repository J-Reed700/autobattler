using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// The construct that Forge orders build. The bot forges one before it deploys units, so that a Colossus card drawn
/// later promotes the one already on the board.
/// </summary>
internal static class ForgeColossus
{
    public static UnitDefId Id { get; } = new("forge_colossus_construct");
}
