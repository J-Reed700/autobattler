using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>What a card on offer in the reward's draft shows.</summary>
/// <param name="Id">The card the player adds to the deck by picking it.</param>
/// <param name="Art">The card's type, name and description, and the unit and stage whose portrait it shows.</param>
/// <param name="CostText">The card's Energy cost.</param>
/// <param name="TypeText">The card's type and rarity.</param>
/// <param name="IsHero">Whether the card is a hero, as its offer says, which brasses its type line.</param>
/// <param name="Name">The card's name, with its upgrade level.</param>
/// <param name="IsUpgraded">Whether the card drops upgraded, which brightens its name.</param>
internal sealed record DraftCardModel(
    CardDefId Id,
    CardArtSubject Art,
    string CostText,
    string TypeText,
    bool IsHero,
    string Name,
    bool IsUpgraded)
{
    /// <summary>The card's description, which every card on offer has.</summary>
    /// <exception cref="InvalidOperationException">The art subject carries none.</exception>
    public string Description => Art.Description ?? throw new InvalidOperationException($"The draft card {Id} has no description.");

    /// <summary>The draft card of <paramref name="offer"/>, defined by <paramref name="definition"/>.</summary>
    public static DraftCardModel For(OfferedCardSnapshot offer, CardDefinition definition) =>
        new(
            offer.CardDefId,
            new CardArtSubject(definition.Play.CardType, definition.Play.DeployUnitDefId, definition.Name, definition.Description, offer.StartingStage),
            CardCostText.For(offer.Cost),
            TypeLine(offer, definition),
            offer.IsHero,
            CardNameText.WithUpgrade(definition.Name, offer.UpgradeLevel),
            offer.UpgradeLevel > 0);

    // A Starter card shows no rarity, as on every other card face.
    private static string TypeLine(OfferedCardSnapshot offer, CardDefinition definition)
    {
        string type = BadgeText.For(definition.Play.CardType);
        string withRarity = BadgeText.ForCardRarity(definition.Rarity) is { } rarity ? $"{type} · {rarity}" : type;
        return CardStartingTierText.WithBadge(withRarity, offer.StartingTier);
    }
}
