using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>At the forge, choosing one service: rest, upgrade, enchant, or permanently ascend a unit.</summary>
internal sealed record ForgeRoom(ForgeCampState Forge) : RunRoom
{
    public override RunPhase Phase => RunPhase.ForgeCamp;
}
