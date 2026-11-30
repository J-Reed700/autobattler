using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Requisitioning one thing at the Armory Relay.</summary>
internal sealed record ArmoryRoom(ArmoryRelayState Armory) : RunRoom
{
    public override RunPhase Phase => RunPhase.ArmoryRelay;
}
