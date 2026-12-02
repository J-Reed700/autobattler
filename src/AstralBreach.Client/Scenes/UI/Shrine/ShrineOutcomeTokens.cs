using System.Globalization;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// What a shrine choice changes, as its card's summary line spells it: the hull, max hull and Salvage it adds or takes,
/// then what it grants the loadout and does to the deck.
/// </summary>
internal static class ShrineOutcomeTokens
{
    /// <summary>
    /// The outcomes of <paramref name="choice"/>. A Salvage cost the run can't afford (<paramref name="affordable"/> false)
    /// shows in red.
    /// </summary>
    public static IReadOnlyList<ShrineTokenModel> For(AnomalyChoiceDefinition choice, bool affordable)
    {
        ArgumentNullException.ThrowIfNull(choice);
        var tokens = new List<ShrineTokenModel>();
        AddResourceTokens(tokens, choice.Resources, affordable);
        AddGrantTokens(tokens, choice.Loadout, choice.Deck);
        return tokens;
    }

    private static void AddResourceTokens(List<ShrineTokenModel> tokens, AnomalyResourceChange resources, bool affordable)
    {
        if (resources.HpDelta != 0)
        {
            tokens.Add(new ShrineTokenModel(Signed(resources.HpDelta) + " HP", HealthTone(resources.HpDelta)));
        }

        if (resources.MaxHpDelta != 0)
        {
            tokens.Add(new ShrineTokenModel(Signed(resources.MaxHpDelta) + " MAX HP", HealthTone(resources.MaxHpDelta)));
        }

        if (resources.SalvageDelta != 0)
        {
            ShrineTone tone = resources.SalvageDelta < 0 && !affordable ? ShrineTone.HpRed : ShrineTone.AccentBrass;
            tokens.Add(new ShrineTokenModel(SalvageAmountText.Delta(resources.SalvageDelta) + " SALVAGE", tone));
        }
    }

    private static void AddGrantTokens(List<ShrineTokenModel> tokens, AnomalyLoadoutChange loadout, AnomalyDeckChange deck)
    {
        if (loadout.GrantRandomRelic)
        {
            tokens.Add(new ShrineTokenModel("RANDOM RELIC", ShrineTone.AccentBrass));
        }

        if (loadout.GrantRandomItem)
        {
            tokens.Add(new ShrineTokenModel("CYBERNETIC GEAR", ShrineTone.FluxViolet));
        }

        if (deck.GrantRandomCard)
        {
            tokens.Add(new ShrineTokenModel("RANDOM CARD", ShrineTone.PlayerAccent));
        }

        if (deck.UpgradeRandomCard)
        {
            tokens.Add(new ShrineTokenModel("UPGRADE CARD", ShrineTone.ShieldCyan));
        }

        if (deck.RemoveRandomCard)
        {
            tokens.Add(new ShrineTokenModel("PURGE RANDOM CARD", ShrineTone.EnemyAccent));
        }
    }

    // A change with its sign, e.g. "+8" or "-5". The invariant culture keeps the minus an ASCII hyphen: some cultures
    // write U+2212, which would sit beside the hyphens the rest of the screen's text uses.
    private static string Signed(int delta) =>
        string.Create(CultureInfo.InvariantCulture, $"{(delta > 0 ? "+" : string.Empty)}{delta}");

    private static ShrineTone HealthTone(int delta) => delta > 0 ? ShrineTone.HpGreen : ShrineTone.HpRed;
}
