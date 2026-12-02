using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Choosing one of the Reliquary Vault's caches.</summary>
internal sealed record VaultRoom(VaultCacheState Vault) : RunRoom
{
    public override RunPhase Phase => RunPhase.TreasureVault;
}
