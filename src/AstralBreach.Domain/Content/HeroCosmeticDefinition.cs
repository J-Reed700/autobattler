using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Strictly cosmetic Commander trophy drop awarded on top of Elite and Boss loot.
/// Carries zero combat stats and cannot affect simulation determinism or difficulty.
/// </summary>
/// <param name="Id">The cosmetic's ID.</param>
/// <param name="Name">The name the cosmetic is shown by.</param>
/// <param name="Description">What the cosmetic is, in words.</param>
/// <param name="Slot">Where on the commander the cosmetic is worn.</param>
/// <param name="Rarity">How rare the cosmetic is.</param>
/// <param name="Look">How the cosmetic is drawn.</param>
/// <param name="SourceHint">Where the cosmetic drops, in words.</param>
public sealed record HeroCosmeticDefinition(
    CosmeticDefId Id,
    string Name,
    string Description,
    CosmeticSlot Slot,
    CosmeticRarity Rarity,
    CosmeticLook Look,
    string SourceHint);
