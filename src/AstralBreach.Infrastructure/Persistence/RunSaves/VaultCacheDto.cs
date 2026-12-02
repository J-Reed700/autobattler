using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>Save-file shape of an open Treasure Vault (<see cref="VaultCacheState"/>).</summary>
internal sealed class VaultCacheDto
{
    public required ItemDefId? OfferedItemId { get; init; }
    public required RelicDefId? OfferedRelicId { get; init; }
    public required int SalvageOffer { get; init; }

    public static VaultCacheDto FromDomain(VaultCacheState vault)
    {
        ArgumentNullException.ThrowIfNull(vault);
        return new VaultCacheDto
        {
            OfferedItemId = vault.OfferedItemId,
            OfferedRelicId = vault.OfferedRelicId,
            SalvageOffer = vault.SalvageOffer
        };
    }

    public VaultCacheState ToDomain() => new(OfferedItemId, OfferedRelicId, SalvageOffer);
}
