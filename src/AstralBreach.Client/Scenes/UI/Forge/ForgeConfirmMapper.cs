using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// What the forge's confirm bars show for the picks made on what the forge shows. A pick is only ever made on a shown
/// choice, and a refresh drops every pick, so a pick the tab doesn't show is a bug, not something to word.
/// </summary>
internal static class ForgeConfirmMapper
{
    /// <summary>The upgrade tab's bar: ready once a card is picked.</summary>
    /// <exception cref="InvalidOperationException">The picked card isn't one the upgrade tab shows.</exception>
    public static ForgeConfirmModel Upgrade(ForgeCampModel forge, ForgeSelection selection)
    {
        ArgumentNullException.ThrowIfNull(forge);
        ArgumentNullException.ThrowIfNull(selection);
        if (selection.UpgradeCard is not RunCardId picked)
        {
            return new ForgeConfirmModel(false, ForgeSelectionText.UpgradeWaiting);
        }

        ForgeUpgradeTileModel tile = forge.UpgradeTiles.FirstOrDefault(shown => shown.Card.RunCardId == picked)
            ?? throw new InvalidOperationException($"The card picked on the upgrade tab ({picked}) isn't one the upgrade tab shows.");
        return new ForgeConfirmModel(true, tile.ReadySummary);
    }

    /// <summary>The enchant tab's bar: ready once both a card and an enchantment are picked.</summary>
    /// <exception cref="InvalidOperationException">The picked card or enchantment isn't one the enchant tab shows.</exception>
    public static ForgeConfirmModel Enchant(ForgeCampModel forge, ForgeSelection selection)
    {
        ArgumentNullException.ThrowIfNull(forge);
        ArgumentNullException.ThrowIfNull(selection);
        if (selection.EnchantCard is not RunCardId card || selection.Enchantment is not EnchantmentDefId enchantment)
        {
            return new ForgeConfirmModel(false, ForgeSelectionText.EnchantWaiting);
        }

        string cardName = forge.EnchantCards.FirstOrDefault(shown => shown.Card.RunCardId == card)?.Name
            ?? throw new InvalidOperationException($"The card picked on the enchant tab ({card}) isn't one the enchant tab shows.");
        string enchantmentName = forge.Enchantments.FirstOrDefault(shown => shown.Id == enchantment)?.Name
            ?? throw new InvalidOperationException($"The enchantment picked on the enchant tab ({enchantment.Value}) isn't one the enchant tab shows.");
        return new ForgeConfirmModel(true, ForgeSelectionText.EnchantReady(enchantmentName, cardName));
    }
}
