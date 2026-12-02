using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Fighting the current node's encounter; the battle itself runs outside the run until it is completed.</summary>
internal sealed record BattleRoom : RunRoom
{
    public static BattleRoom Entered { get; } = new();

    public override RunPhase Phase => RunPhase.InBattle;
}
