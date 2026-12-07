using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// The player's picks on the forge's upgrade and enchant tabs. They last across tab switches, and every refresh of the
/// forge drops them.
/// </summary>
internal sealed class ForgeSelection
{
    /// <summary>The run card id of the card picked to upgrade, if one is.</summary>
    public RunCardId? UpgradeCard { get; private set; }

    /// <summary>The run card id of the card picked to enchant, if one is.</summary>
    public RunCardId? EnchantCard { get; private set; }

    /// <summary>The enchantment picked to bind, if one is.</summary>
    public EnchantmentDefId? Enchantment { get; private set; }

    /// <summary>The Forge Ascension tribute option picked out of the offered payment methods, if one is.</summary>
    public ForgeAscensionTributeKind? AscendTribute { get; private set; }

    /// <summary>The unit card picked to permanently ascend, if one is.</summary>
    public RunCardId? AscendTarget { get; private set; }

    /// <summary>The sacrifice picked to pay the Forge's Ascension tribute, if one is.</summary>
    public ForgeAscendSacrificeKey? AscendSacrifice { get; private set; }

    /// <summary>Drops every pick.</summary>
    public void Clear()
    {
        UpgradeCard = null;
        EnchantCard = null;
        Enchantment = null;
        AscendTribute = null;
        AscendTarget = null;
        AscendSacrifice = null;
    }

    public void PickUpgradeCard(RunCardId runCardId) => UpgradeCard = runCardId;

    public void PickEnchantCard(RunCardId runCardId) => EnchantCard = runCardId;

    public void PickEnchantment(EnchantmentDefId enchantment) => Enchantment = enchantment;

    public void PickAscendTribute(ForgeAscensionTributeKind tribute)
    {
        if (AscendTribute != tribute)
        {
            AscendTribute = tribute;
            AscendTarget = null;
            AscendSacrifice = null;
        }
    }

    public void PickAscendTarget(RunCardId runCardId)
    {
        if (AscendTarget != runCardId)
        {
            AscendTarget = runCardId;
            if (AscendSacrifice is { CardId: not null })
            {
                AscendSacrifice = null;
            }
        }
    }

    public void PickAscendSacrifice(ForgeAscendSacrificeKey key) => AscendSacrifice = key;
}
