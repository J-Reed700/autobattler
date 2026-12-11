using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>The choice upgrades a random card that can still take its upgrade.</summary>
internal sealed class ShrineUpgradeOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Deck.UpgradeRandomCard;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng) =>
        choice.Deck.UpgradeRandomCard ? state with { Deck = state.Deck.UpgradingRandomCard(rng) } : state;
}
