using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Deck;

public sealed class CardInstance
{
    /// <summary>
    /// The level an upgrade takes a card to, and the highest it goes: a card is upgraded once. The forge refuses an
    /// upgraded card and the vault's calibration passes over it.
    /// </summary>
    public const int UpgradedLevel = 1;

    public CardInstance(
        CardInstanceId id,
        CardDefinition definition,
        int upgradeLevel = 0,
        CardEnchantmentDefinition? enchantment = null,
        IReadOnlyList<ItemDefinition>? equippedItems = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Id = id;
        Definition = definition;
        RequireUpgradeLevel(upgradeLevel);
        UpgradeLevel = upgradeLevel;
        Enchantment = enchantment;
        EquippedItems = equippedItems is { Count: > 0 } ? [.. equippedItems] : [];
    }

    public CardInstanceId Id { get; }
    public CardDefinition Definition { get; }
    public int UpgradeLevel { get; }
    public CardEnchantmentDefinition? Enchantment { get; private set; }
    public IReadOnlyList<ItemDefinition> EquippedItems { get; }
    public UnitId? DeployedUnitId { get; private set; }
    public bool IsFractured { get; private set; }

    public int EffectiveCost => CostAtUpgradeLevel(Definition, UpgradeLevel);

    /// <summary>What the card adds to the X it is cast with; see <see cref="XBonusAtUpgradeLevel"/>.</summary>
    public int XBonus => XBonusAtUpgradeLevel(Definition, UpgradeLevel);

    /// <summary>The Energy the card costs to play at its upgrade level, which is what the Energy rules judge.</summary>
    public CardEnergyCost EnergyCost => new(EffectiveCost, Definition.IsXCost, XBonus);

    /// <summary>Whether a card can be at <paramref name="upgradeLevel"/>: unupgraded (zero) or <see cref="UpgradedLevel"/>.</summary>
    public static bool IsUpgradeLevel(int upgradeLevel) => upgradeLevel is >= 0 and <= UpgradedLevel;

    /// <summary>Whether a card at <paramref name="upgradeLevel"/> can take an upgrade to <see cref="UpgradedLevel"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static bool CanBeUpgradedFrom(int upgradeLevel)
    {
        RequireUpgradeLevel(upgradeLevel);
        return upgradeLevel < UpgradedLevel;
    }

    /// <summary>
    /// The Energy the card costs to play at <paramref name="upgradeLevel"/>: each upgrade takes one off its cost, never
    /// below zero. An X-cost card costs no fixed Energy.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static int CostAtUpgradeLevel(CardDefinition definition, int upgradeLevel)
    {
        ArgumentNullException.ThrowIfNull(definition);
        RequireUpgradeLevel(upgradeLevel);
        return definition.IsXCost ? 0 : Math.Max(0, definition.EnergyCost - upgradeLevel);
    }

    /// <summary>
    /// What an X-cost card adds to the X it is cast with at <paramref name="upgradeLevel"/>: one per upgrade. Other cards
    /// have no X.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A card can't be at <paramref name="upgradeLevel"/>; see <see cref="IsUpgradeLevel"/>.</exception>
    public static int XBonusAtUpgradeLevel(CardDefinition definition, int upgradeLevel)
    {
        ArgumentNullException.ThrowIfNull(definition);
        RequireUpgradeLevel(upgradeLevel);
        return definition.IsXCost ? upgradeLevel : 0;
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
                nameof(upgradeLevel), upgradeLevel, $"A card is unupgraded (0) or upgraded ({UpgradedLevel}).");
        }
    }
}
