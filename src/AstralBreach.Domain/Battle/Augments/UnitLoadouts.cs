using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>What a unit brings with it into the battle: its card's upgrades and enchantment, and its items.</summary>
internal sealed class UnitLoadouts(UnitEffects effects, AugmentAttachments attachments)
{
    /// <summary>Each item, in order, adds its stats, its starting shield and the augment it grants.</summary>
    public void ApplyItems(Unit unit, IReadOnlyList<ItemDefinition> items)
    {
        foreach (ItemDefinition item in items)
        {
            unit.ApplyItem(item);
            effects.GrantShield(unit.Id, unit.Id, item.StartingShield);
            if (item.GrantedAugmentId is AugmentDefId augmentId)
            {
                attachments.Attach(unit, augmentId);
            }
        }
    }

    /// <summary>The card's upgrades, then its enchantment's stats, starting shield and augment.</summary>
    public void ApplyCard(Unit unit, int upgradeLevel, CardEnchantmentDefinition? enchantment)
    {
        unit.ApplyCardUpgradeStats(upgradeLevel);
        if (enchantment is null)
        {
            return;
        }

        unit.ApplyEnchantmentStats(enchantment);
        effects.GrantShield(unit.Id, unit.Id, enchantment.StartingShield);
        if (enchantment.GrantedAugmentId is AugmentDefId augmentId)
        {
            attachments.Attach(unit, augmentId);
        }
    }
}
