using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Deck;

public sealed class CardInstance
{
    public CardInstance(
        CardInstanceId id,
        CardDefinition definition,
        int upgradeLevel,
        CardEnchantmentDefinition? enchantment,
        IReadOnlyList<ItemDefinition> equippedItems,
        int startingTier)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(equippedItems);
        Id = id;
        Definition = definition;
        RequireUpgradeLevel(upgradeLevel);
        RequireStartingTier(definition, startingTier);
        UpgradeLevel = upgradeLevel;
        StartingTier = startingTier;
        Enchantment = enchantment;
        EquippedItems = [.. equippedItems];
    }

    /// <summary>A base-tier card with no upgrade, enchantment or gear.</summary>
    public static CardInstance Unmodified(CardInstanceId id, CardDefinition definition) =>
        new(id, definition, upgradeLevel: 0, enchantment: null, equippedItems: [], PromotionTiers.Base);

    public CardInstanceId Id { get; }
    public CardDefinition Definition { get; }
    public int UpgradeLevel { get; }
    public int StartingTier { get; }
    public CardEnchantmentDefinition? Enchantment { get; private set; }
    public IReadOnlyList<ItemDefinition> EquippedItems { get; }
    public UnitId? DeployedUnitId { get; private set; }
    public bool IsFractured { get; private set; }

    public int EffectiveCost => CostAtUpgradeLevel(Definition, UpgradeLevel);

    /// <summary>What the card adds to the X it is cast with; see <see cref="XBonusAtUpgradeLevel"/>.</summary>
    public int XBonus => XBonusAtUpgradeLevel(Definition, UpgradeLevel);

    /// <summary>The Energy the card costs to play at its upgrade level, which is what the Energy rules judge.</summary>
    public CardEnergyCost EnergyCost => new(EffectiveCost, Definition.Cost.IsXCost, XBonus);

    /// <summary>Whether a card can be at <paramref name="upgradeLevel"/>: unupgraded (zero) or <see cref="CardUpgradeLevel.Upgraded"/>.</summary>
    public static bool IsUpgradeLevel(int upgradeLevel) => upgradeLevel is >= 0 and <= CardUpgradeLevel.Upgraded;

    /// <summary>Whether a card at <paramref name="upgradeLevel"/> can take an upgrade to <see cref="CardUpgradeLevel.Upgraded"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static bool CanBeUpgradedFrom(int upgradeLevel)
    {
        RequireUpgradeLevel(upgradeLevel);
        return upgradeLevel < CardUpgradeLevel.Upgraded;
    }

    /// <summary>Whether a card at <paramref name="upgradeLevel"/> has already taken its upgrade.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static bool IsUpgraded(int upgradeLevel) => !CanBeUpgradedFrom(upgradeLevel);

    /// <summary>The Energy the card costs to play at <paramref name="upgradeLevel"/>; see <see cref="CardCost.EnergyAfter"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static int CostAtUpgradeLevel(CardDefinition definition, int upgradeLevel)
    {
        ArgumentNullException.ThrowIfNull(definition);
        RequireUpgradeLevel(upgradeLevel);
        return definition.Cost.EnergyAfter(upgradeLevel);
    }

    /// <summary>What the card adds to the X it is cast with at <paramref name="upgradeLevel"/>; see <see cref="CardCost.XBonusAfter"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static int XBonusAtUpgradeLevel(CardDefinition definition, int upgradeLevel)
    {
        ArgumentNullException.ThrowIfNull(definition);
        RequireUpgradeLevel(upgradeLevel);
        return definition.Cost.XBonusAfter(upgradeLevel);
    }

    public void ApplyEnchantment(CardEnchantmentDefinition enchantment) => Enchantment = enchantment ?? throw new ArgumentNullException(nameof(enchantment));

    public void MarkDeployed(UnitId unitId)
    {
        DeployedUnitId = unitId;
        IsFractured = false;
    }

    public void ClearDeployed()
    {
        DeployedUnitId = null;
    }

    public void MarkFractured()
    {
        DeployedUnitId = null;
        IsFractured = true;
    }

    private static void RequireUpgradeLevel(int upgradeLevel)
    {
        if (!IsUpgradeLevel(upgradeLevel))
        {
            throw new ArgumentOutOfRangeException(
                nameof(upgradeLevel), upgradeLevel, $"A card is unupgraded (0) or upgraded ({CardUpgradeLevel.Upgraded}).");
        }
    }

    private static void RequireStartingTier(CardDefinition definition, int startingTier)
    {
        PromotionTiers.RequireStartingTier(startingTier, nameof(startingTier));

        if (PromotionTiers.IsPromoted(startingTier) && !definition.CanAscend)
        {
            throw new ArgumentOutOfRangeException(
                nameof(startingTier),
                startingTier,
                $"Only Unit cards can start above tier {PromotionTiers.Base}; {definition.Id} is {definition.Play.CardType}.");
        }
    }
}
