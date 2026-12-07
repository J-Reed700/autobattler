using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run is won. <see cref="CosmeticReward"/> is the trophy the last boss dropped, if any; <see cref="VictoryTier"/>
/// distinguishes Act 3 extraction, Act 4 Mythic extraction, and clearing the Act 5 Void Dimension. Neither is saved,
/// since a won run deletes its save.
/// </summary>
internal sealed record VictoryRoom(CosmeticDefId? CosmeticReward, RunVictoryTier VictoryTier) : RunRoom
{
    public override RunPhase Phase => RunPhase.Victory;
}
