using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of one <see cref="RunCardEntry"/> in the run deck.
/// </summary>
internal sealed class RunCardDto
{
    public required RunCardId RunCardId { get; init; }
    public required CardDefId CardDefId { get; init; }
    public required int UpgradeLevel { get; init; }
    public required int StartingTier { get; init; }
    public required EnchantmentDefId? EnchantmentId { get; init; }
    public required IReadOnlyList<ItemDefId> EquippedItemIds { get; init; }

    public static RunCardDto FromDomain(RunCardEntry card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return new RunCardDto
        {
            RunCardId = card.RunCardId,
            CardDefId = card.CardDefId,
            UpgradeLevel = card.UpgradeLevel,
            StartingTier = card.StartingTier,
            EnchantmentId = card.EnchantmentId,
            EquippedItemIds = card.EquippedItemIds
        };
    }

    public RunCardEntry ToDomain() => new(RunCardId, CardDefId, UpgradeLevel, StartingTier, EnchantmentId, EquippedItemIds);
}
