using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The choice removes a random deck card, unless the deck is at its minimum size; the card's items go back to the
/// stash.
/// </summary>
internal sealed class ShrineRemovalOutcome : IShrineOutcome
{
    public bool OffersBenefit(AnomalyChoiceDefinition choice) => choice.Deck.RemoveRandomCard;

    public RunState Apply(RunState state, AnomalyChoiceDefinition choice, RunContent content, DeterministicRng rng)
    {
        if (!choice.Deck.RemoveRandomCard || !state.Deck.CanLoseCard)
        {
            return state;
        }

        RunCardEntry card = state.Deck.Cards[rng.NextInt(state.Deck.Cards.Length)];
        return state with { Loadout = state.Loadout.StashingAll(card.EquippedItemIds), Deck = state.Deck.Removing(card) };
    }
}
