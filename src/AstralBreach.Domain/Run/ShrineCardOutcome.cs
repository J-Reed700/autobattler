using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The choice grants a card drawn as a skirmish's reward card is, unupgraded. It counts as offered, but doesn't move
/// the rare pity.
/// </summary>
internal sealed class ShrineCardOutcome : IShrineOutcome
{
    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng)
    {
        if (!choice.Deck.GrantRandomCard)
        {
            return state;
        }

        CardPicks picks = RewardCardPicks.Pick(
            RunPickers.CardOffers(state, rng),
            content.CardPool,
            new RewardCardDraw(Count: 1, EliteOdds: false, HeroicFirst: false, TracksPity: false));
        RunState offered = state with { Offers = picks.History };
        return picks.Cards.IsEmpty ? offered : offered with { Deck = offered.Deck.Joining(picks.Cards[0].Id, upgradeLevel: 0) };
    }
}
