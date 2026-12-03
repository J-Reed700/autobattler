using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>What a unit brings with it into the battle: its card's upgrades and enchantment, and its items.</summary>
internal sealed class UnitLoadouts(UnitEffects effects, AugmentAttachments attachments)
{
    /// <summary>Each item, in order, adds its stats and passives, then gives its opening.</summary>
    public void ApplyItems(Unit unit, IReadOnlyList<ItemDefinition> items)
    {
        foreach (ItemDefinition item in items)
        {
            unit.ApplyItem(item);
            Open(unit, item.Opening);
        }
    }

    /// <summary>The card's upgrades, then its enchantment's stats and opening.</summary>
    public void ApplyCard(Unit unit, int upgradeLevel, CardEnchantmentDefinition? enchantment)
    {
        unit.ApplyCardUpgradeStats(upgradeLevel);
        if (enchantment is null)
        {
            return;
        }

        unit.ApplyEnchantmentStats(enchantment);
        Open(unit, enchantment.Opening);
    }

    /// <summary>The opening's share of mana, then its starting shield, then the augment it grants.</summary>
    private void Open(Unit unit, LoadoutOpening opening)
    {
        unit.AddManaShare(opening.StartingManaPercent);
        effects.GrantShield(unit.Id, unit.Id, opening.StartingShield);
        if (opening.GrantedAugmentId is AugmentDefId augmentId)
        {
            if (!attachments.TryAttach(unit, augmentId))
            {
                throw new InvalidOperationException($"Unit {unit.Id.Value} could not take the augment {augmentId.Value} its loadout grants.");
            }
        }
    }
}
