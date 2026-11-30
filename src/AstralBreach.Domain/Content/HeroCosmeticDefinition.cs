using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// Strictly cosmetic Commander trophy drop awarded on top of Elite and Boss loot.
/// Carries zero combat stats and cannot affect simulation determinism or difficulty.
/// </summary>
public sealed record HeroCosmeticDefinition(
    CosmeticDefId Id,
    string Name,
    string Description,
    CosmeticSlot Slot,
    CosmeticRarity Rarity,
    string VisualStyleKey,
    string PrimaryColorHex,
    string SecondaryColorHex,
    string SourceHint = "Elite & Boss Trophy Drop");
