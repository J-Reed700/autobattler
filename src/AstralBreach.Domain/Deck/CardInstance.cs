using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Deck;

public sealed class CardInstance
{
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
        UpgradeLevel = Math.Max(0, upgradeLevel);
        Enchantment = enchantment;
        EquippedItems = equippedItems is { Count: > 0 } ? [.. equippedItems] : [];
    }

    public CardInstanceId Id { get; }
    public CardDefinition Definition { get; }
    public int UpgradeLevel { get; private set; }
    public CardEnchantmentDefinition? Enchantment { get; private set; }
    public IReadOnlyList<ItemDefinition> EquippedItems { get; }
    public UnitId? DeployedUnitId { get; private set; }
    public bool IsFractured { get; private set; }

    public int EffectiveCost => Definition.IsXCost
        ? 0
        : Math.Max(0, Definition.EnergyCost - (UpgradeLevel > 0 ? 1 : 0));

    public void Upgrade() => UpgradeLevel++;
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
}
