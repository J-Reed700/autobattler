using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A kind of card: what it costs, what it targets and what playing it does.</summary>
/// <param name="Id">The card's ID.</param>
/// <param name="Name">The name the card is shown by.</param>
/// <param name="Description">What the card does, in words.</param>
/// <param name="FactionTag">The faction the card belongs to, or <see cref="FactionTag.Neutral"/>.</param>
/// <param name="Cost">What the card costs to play.</param>
/// <param name="Play">What the card is played on and what playing it does.</param>
/// <param name="Rarity">How rare the card is.</param>
public sealed record CardDefinition(
    CardDefId Id,
    string Name,
    string Description,
    FactionTag FactionTag,
    CardCost Cost,
    CardPlay Play,
    CardRarity Rarity = CardRarity.Common)
{
    /// <summary>The diorama art shown for Order and Augment cards; null for Unit and Banner cards, which show their unit.</summary>
    public CardArtKind? ArtKind { get; init; }

    /// <summary>Whether the card is a starter card, which a commander begins with and no reward, shelf or armory offers.</summary>
    public bool IsStarter => Rarity == CardRarity.Starter;

    /// <summary>Whether the card can start above the base tier and be ascended there: only Unit cards.</summary>
    public bool CanAscend => Play.CardType == CardType.Unit;

    /// <summary>Whether the card is a hero: a Heroic card, or one that deploys a legendary hero whatever its rarity.</summary>
    /// <param name="units">Every unit definition, by ID.</param>
    /// <exception cref="KeyNotFoundException">The card deploys a unit <paramref name="units"/> doesn't define.</exception>
    public bool IsHero(IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        ArgumentNullException.ThrowIfNull(units);
        bool deploysALegendaryHero = Play.DeployUnitDefId is { } unitId && units[unitId].Profile.IsLegendaryHero;
        return Rarity == CardRarity.Heroic || deploysALegendaryHero;
    }
}
