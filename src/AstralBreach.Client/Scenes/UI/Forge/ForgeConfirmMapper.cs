using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>What the forge's confirm bars show for the picks made on what the forge shows.</summary>
internal static class ForgeConfirmMapper
{
    /// <summary>The upgrade tab's bar: ready once a card is picked.</summary>
    /// <exception cref="InvalidOperationException">The picked card isn't one the upgrade tab shows.</exception>
    public static ForgeConfirmModel Upgrade(ForgeCampModel forge, ForgeSelection selection)
    {
        ArgumentNullException.ThrowIfNull(forge);
        ArgumentNullException.ThrowIfNull(selection);
        if (selection.UpgradeCard is not int picked)
        {
            return new ForgeConfirmModel(false, ForgeSelectionText.UpgradeWaiting);
        }

        ForgeUpgradeTileModel tile = forge.UpgradeTiles.FirstOrDefault(shown => shown.Card.RunCardId == picked)
            ?? throw new InvalidOperationException($"The card selected to upgrade ({picked}) is not in the deck.");
        return new ForgeConfirmModel(true, tile.ReadySummary);
    }

    /// <summary>The enchant tab's bar: ready once both a card and an enchantment are picked.</summary>
    public static ForgeConfirmModel Enchant(ForgeCampModel forge, ForgeSelection selection)
    {
        ArgumentNullException.ThrowIfNull(forge);
        ArgumentNullException.ThrowIfNull(selection);
        if (selection.EnchantCard is not int card || selection.Enchantment is not EnchantmentDefId enchantment)
        {
            return new ForgeConfirmModel(false, ForgeSelectionText.EnchantWaiting);
        }

        string cardName = forge.EnchantCards.FirstOrDefault(shown => shown.Card.RunCardId == card)?.Name ?? ForgeSelectionText.UnknownCard;
        string enchantmentName = forge.Enchantments.FirstOrDefault(shown => shown.Id == enchantment)?.Name ?? enchantment.Value;
        return new ForgeConfirmModel(true, ForgeSelectionText.EnchantReady(enchantmentName, cardName));
    }
}
