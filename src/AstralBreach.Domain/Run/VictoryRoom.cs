using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The run is won. <see cref="CosmeticReward"/> is the trophy the last boss dropped, if any; <see cref="IsMythicVictory"/>
/// distinguishes clearing the Act 4 Mythic Breach from extracting after Act 3. Neither is saved, since a won run deletes its save.
/// </summary>
internal sealed record VictoryRoom(CosmeticDefId? CosmeticReward, bool IsMythicVictory) : RunRoom
{
    public override RunPhase Phase => RunPhase.Victory;
}
