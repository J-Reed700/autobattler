using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>At the forge, choosing one service: rest, upgrade or enchant.</summary>
internal sealed record ForgeRoom : RunRoom
{
    public static ForgeRoom Entered { get; } = new();

    public override RunPhase Phase => RunPhase.ForgeCamp;
}
