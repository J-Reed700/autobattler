using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The choice grants a card drawn as a skirmish's reward card is, rolling the act's upgrade and starting-tier odds and
/// honouring drafted-card upgrade relics. It counts as offered, but doesn't move the rare pity.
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
        CardDefinition card = picks.Cards[0];
        int actNumber = state.ActNumber;
        double upgradeChance = CardUpgradeOdds.ForReward(actNumber);
        int offeredLevel = upgradeChance > 0.0 && rng.NextDouble() < upgradeChance ? CardUpgradeLevel.Upgraded : 0;
        int startingTier = CardStartingTierOdds.RollForReward(card, actNumber, rng);
        RunState offered = state with { Offers = picks.History };
        return DraftedCards.JoiningAtTier(offered, content, card.Id, offeredLevel, startingTier);
    }
}
