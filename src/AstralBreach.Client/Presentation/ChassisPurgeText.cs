using System.Globalization;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The Void Market's Chassis Purge worded from the run snapshot: the tray's status and toggle in each of its cases, and
/// each deck card as the purge's picker lists it.
/// </summary>
public static class ChassisPurgeText
{
    /// <summary>The tray's status while there is no market.</summary>
    public const string UnavailableStatus = "Void Market unavailable.";

    /// <summary>The tray's toggle while there is no market.</summary>
    public const string UnavailableToggle = "UNAVAILABLE";

    /// <summary>The tray's status once this market's purge is used.</summary>
    public const string UsedStatus = "Already purged a card at this shop.";

    /// <summary>The tray's toggle once this market's purge is used.</summary>
    public const string UsedToggle = "PURGE USED";

    /// <summary>The tray's toggle while the deck is at its minimum size.</summary>
    public const string AtMinimumToggle = "DECK AT MINIMUM";

    /// <summary>The tray's status while the deck is at its minimum size.</summary>
    public static string AtMinimumStatus(int minimumDeckSize) =>
        string.Create(CultureInfo.InvariantCulture, $"Deck at minimum ({minimumDeckSize} cards). Can't purge more.");

    /// <summary>The tray's status while the purge is on offer: what it does, and the deck's size against its minimum.</summary>
    public static string OfferedStatus(int deckSize, int minimumDeckSize) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Remove 1 card permanently.\nDeck: {deckSize} (Min {minimumDeckSize}).");

    /// <summary>The tray's toggle while the purge is on offer: its price, or the Salvage it needs when out of reach.</summary>
    public static string OfferedToggle(int price, bool affordable) =>
        affordable ? $"PURGE CARD — {SalvageAmountText.For(price)}" : $"NEED {SalvageAmountText.For(price)}";

    /// <summary>
    /// A deck card as the purge's picker lists it: its cost and title, its type with the stars of a promoted starting tier,
    /// and the enchantment it carries, each on a line of its own.
    /// </summary>
    public static string DeckCard(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        string type = CardStartingTierText.WithBadge($"{card.Definition.Play.CardType}", card.Loadout.StartingTier);
        string typed = $"{CostedCardNameText.For(card)}\n({type})";
        return EnchantmentBadgeText.ForCard(card) is string enchantment ? $"{typed}\n{enchantment}" : typed;
    }
}
