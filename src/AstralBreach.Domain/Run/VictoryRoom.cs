using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run is won. <see cref="CosmeticReward"/> is the trophy the boss dropped, if any. It is not saved, since a won
/// run deletes its save.
/// </summary>
internal sealed record VictoryRoom(CosmeticDefId? CosmeticReward) : RunRoom
{
    public override RunPhase Phase => RunPhase.Victory;
}
