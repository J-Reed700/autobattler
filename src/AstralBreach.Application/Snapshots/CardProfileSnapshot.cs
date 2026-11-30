using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What a card is and how it targets, as printed on it.</summary>
public sealed record CardProfileSnapshot(
    string Name,
    string Description,
    CardType CardType,
    CardRarity Rarity,
    CardTargetRule TargetRule);
