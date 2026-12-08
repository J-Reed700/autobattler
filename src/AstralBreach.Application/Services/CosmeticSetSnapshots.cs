using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>The one mapping from the Domain's evaluation of worn cosmetics to the set snapshot a client shows.</summary>
public static class CosmeticSetSnapshots
{
    /// <summary>The resonant set that <paramref name="equipped"/> completes enough of, or null when none does.</summary>
    public static ActiveCosmeticSetSnapshot? Evaluate(
        IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> equipped,
        IContentCatalog catalog) =>
        CosmeticSetRules.Evaluate(equipped, catalog) is { } active
            ? new ActiveCosmeticSetSnapshot(active.SetId, active.EquippedCount, active.TotalPieces, active.IsComplete)
            : null;
}
