using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A kind of card: what it costs, what it targets and what playing it does.</summary>
/// <param name="Id">The card's ID.</param>
/// <param name="Name">The name the card is shown by.</param>
/// <param name="Description">What the card does, in words.</param>
/// <param name="FactionTag">The faction the card belongs to, or <see cref="FactionTags.Neutral"/>.</param>
/// <param name="Cost">What the card costs to play.</param>
/// <param name="Play">What the card is played on and what playing it does.</param>
/// <param name="Rarity">How rare the card is.</param>
public sealed record CardDefinition(
    CardDefId Id,
    string Name,
    string Description,
    string FactionTag,
    CardCost Cost,
    CardPlay Play,
    CardRarity Rarity = CardRarity.Common);
