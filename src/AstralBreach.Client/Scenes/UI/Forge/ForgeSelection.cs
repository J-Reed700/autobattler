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

    /// <summary>Drops every pick.</summary>
    public void Clear()
    {
        UpgradeCard = null;
        EnchantCard = null;
        Enchantment = null;
    }

    public void PickUpgradeCard(RunCardId runCardId) => UpgradeCard = runCardId;

    public void PickEnchantCard(RunCardId runCardId) => EnchantCard = runCardId;

    public void PickEnchantment(EnchantmentDefId enchantment) => Enchantment = enchantment;
}
