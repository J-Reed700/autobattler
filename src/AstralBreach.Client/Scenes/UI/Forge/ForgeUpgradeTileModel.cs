using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A deck card on the upgrade tab, with what its upgrade makes of it.</summary>
/// <param name="Card">The card.</param>
/// <param name="CostNow">The card's cost as it stands.</param>
/// <param name="CostAfter">The card's cost after the upgrade.</param>
/// <param name="UpgradedName">The card's name after the upgrade, e.g. "Railgunner +1".</param>
/// <param name="Rarity">The card's rarity, which colors its rarity badge.</param>
/// <param name="RarityBadge">The card's rarity badge; null for a Starter card, which shows none.</param>
/// <param name="ReadySummary">What the confirm bar says once this card is picked.</param>
internal sealed record ForgeUpgradeTileModel(
    ForgeCardModel Card,
    EnergyCostSnapshot CostNow,
    EnergyCostSnapshot CostAfter,
    string UpgradedName,
    CardRarity Rarity,
    string? RarityBadge,
    string ReadySummary);
