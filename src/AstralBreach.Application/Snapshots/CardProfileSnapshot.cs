using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A card's name, text and rarity, and the facts the battle judges where it may be played by.</summary>
public sealed record CardProfileSnapshot(
    string Name,
    string Description,
    CardRarity Rarity,
    CardTargeting Targeting)
{
    public CardType CardType => Targeting.CardType;

    public CardTargetRule TargetRule => Targeting.TargetRule;
}
