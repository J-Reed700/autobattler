using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>Deck cards in each state an upgrade can find them, as the run snapshot shows them.</summary>
internal static class TestDeckCards
{
    /// <summary>The upgrade level a card reaches, as the snapshot carries it.</summary>
    public const int UpgradedLevel = 1;

    /// <summary>A fixed cost the upgrade lowers: 2, then 1.</summary>
    public static readonly RunCardSnapshot Costly = Card(id: 1, new(2, false, 0), new(1, false, 0));

    /// <summary>A cost of 0 the upgrade can't lower.</summary>
    public static readonly RunCardSnapshot Free = Card(id: 2, new(0, false, 0), new(0, false, 0));

    /// <summary>An X-cost card the upgrade gives X+1.</summary>
    public static readonly RunCardSnapshot XCost = Card(id: 3, new(0, true, 0), new(0, true, 1));

    /// <summary>A card that has taken its upgrade.</summary>
    public static readonly RunCardSnapshot Upgraded = Card(id: 4, new(1, false, 0), upgraded: null);

    private static RunCardSnapshot Card(int id, EnergyCostSnapshot cost, EnergyCostSnapshot? upgraded) => new(
        new RunCardId(id),
        new CardDefinition(new CardDefId($"card_test_{id}"), "Test Card", "A test card.", FactionTag.Neutral, new CardCost(cost.EffectiveCost, IsXCost: cost.IsXCost),
            new CardPlay(CardType.Order, CardTargetRule.None)),
        IsHero: false,
        cost,
        new RunCardForgeSnapshot(upgraded is null ? null : new CardUpgradeSnapshot(UpgradedLevel, upgraded), CanTakeEnchantment: false, CanAscend: false),
        new RunCardLoadoutSnapshot(
            UpgradeLevel: upgraded is null ? UpgradedLevel : 0,
            StartingTier: PromotionTiers.Base,
            Enchantment: null,
            new RunCardGearSnapshot(CanCarryItems: false, EquippedItemIds: [])),
        DeployedStats: null);
}
