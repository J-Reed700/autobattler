using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A card's name, text and rarity, whether it is a hero as <see cref="CardDefinition.IsHero"/> judges it, and the facts
/// the battle judges where it may be played by.
/// </summary>
public sealed record CardProfileSnapshot(
    string Name,
    string Description,
    CardRarity Rarity,
    bool IsHero,
    CardTargeting Targeting,
    CardArtKind? ArtKind = null)
{
    public CardType CardType => Targeting.CardType;

    public CardTargetRule TargetRule => Targeting.TargetRule;
}
