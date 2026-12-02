using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Trading at the Void Market.</summary>
internal sealed record ShopRoom(ShopState Shop) : RunRoom
{
    public override RunPhase Phase => RunPhase.VoidMarket;
}
