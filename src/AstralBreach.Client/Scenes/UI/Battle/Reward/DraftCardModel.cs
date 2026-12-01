using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>What a card on offer in the reward's draft shows.</summary>
/// <param name="Id">The card the player adds to the deck by picking it.</param>
/// <param name="Definition">The card's definition, whose type and art the card shows.</param>
/// <param name="CostText">The card's Energy cost.</param>
/// <param name="TypeText">The card's type and rarity.</param>
/// <param name="IsHero">Whether the card is heroic, which brasses its type line.</param>
/// <param name="Name">The card's name, with its upgrade level.</param>
/// <param name="IsUpgraded">Whether the card drops upgraded, which brightens its name.</param>
internal sealed record DraftCardModel(
    CardDefId Id,
    CardDefinition Definition,
    string CostText,
    string TypeText,
    bool IsHero,
    string Name,
    bool IsUpgraded)
{
    /// <summary>The draft card of <paramref name="offer"/>, defined by <paramref name="definition"/>.</summary>
    public static DraftCardModel For(OfferedCardSnapshot offer, CardDefinition definition) =>
        new(
            offer.CardDefId,
            definition,
            CardCostText.For(offer.Cost),
            $"{definition.Play.CardType.ToString().ToUpperInvariant()} · {definition.Rarity.ToString().ToUpperInvariant()}",
            definition.Rarity == CardRarity.Heroic,
            CardNameText.WithUpgrade(definition.Name, offer.UpgradeLevel),
            offer.UpgradeLevel > 0);
}
