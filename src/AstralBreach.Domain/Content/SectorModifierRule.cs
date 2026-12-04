using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>Everything a sector modifier does, stated once: <see cref="SectorModifierRules"/> holds one for each modifier.</summary>
/// <param name="Modifier">The modifier the rule belongs to.</param>
/// <param name="Combat">How the sector changes the battle fought in it.</param>
/// <param name="Salvage">What the sector adds to the Salvage its battle pays.</param>
/// <param name="UpgradesEveryRewardCard">Whether every card the battle offers drops upgraded.</param>
/// <param name="GuaranteesItem">Whether the battle always drops an item.</param>
/// <param name="IsApex">
/// Whether the sector is an apex: its first reward card is heroic when one can be, its drops lean rarer, and both its
/// relic and its item can be claimed.
/// </param>
public sealed record SectorModifierRule(
    SectorModifier Modifier,
    SectorCombatEffect Combat,
    SalvageBonus Salvage,
    bool UpgradesEveryRewardCard,
    bool GuaranteesItem,
    bool IsApex)
{
    /// <summary>The upgrade level every reward card drops at; 0 when the sector does not upgrade them.</summary>
    public int RewardUpgradeLevel => UpgradesEveryRewardCard ? CardUpgradeLevel.Upgraded : 0;
}
