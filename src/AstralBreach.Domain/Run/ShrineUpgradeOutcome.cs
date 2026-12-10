using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The choice upgrades a random card that can still take its upgrade.</summary>
internal sealed class ShrineUpgradeOutcome : IShrineOutcome
{
    /// <summary>
    /// Whether <paramref name="choice"/> offers only an upgrade that <paramref name="deck"/> cannot take because every
    /// card is already upgraded. Choices that also grant a card, remove a card, grant gear/relics, or give resources
    /// stay selectable so players are never blocked from their other effects.
    /// </summary>
    public static bool IsPureUpgradeBlocked(RunDeck deck, AnomalyChoiceDefinition choice) =>
        choice.Deck.UpgradeRandomCard
        && !deck.HasUpgradableCard
        && !choice.Deck.GrantRandomCard
        && !choice.Deck.RemoveRandomCard
        && !choice.Loadout.GrantRandomRelic
        && !choice.Loadout.GrantRandomItem
        && choice.Resources.SalvageDelta <= 0
        && choice.Resources.HpDelta <= 0
        && choice.Resources.MaxHpDelta <= 0;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng) =>
        choice.Deck.UpgradeRandomCard ? state with { Deck = state.Deck.UpgradingRandomCard(rng) } : state;
}
