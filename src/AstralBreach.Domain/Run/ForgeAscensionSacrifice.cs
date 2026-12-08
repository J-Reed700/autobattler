using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Validates and applies the asset sacrifice a Forge Ascension payment destroys (a card, a Cybernetic Gear item, or a
/// non-starting relic), leaving the state ready for the target unit's promotion.
/// </summary>
internal static class ForgeAscensionSacrifice
{
    public static RunChange Apply(RunState state, RunContent content, RunCardEntry target, ForgeAscensionPayment payment) =>
        payment.Sacrifice switch
        {
            ForgeSacrifice.CardSacrifice card => ApplyCardSacrifice(state, content, payment.Tribute, target, card.CardId),
            ForgeSacrifice.GearSacrifice gear => ApplyGearSacrifice(state, gear.Gear),
            ForgeSacrifice.RelicSacrifice relic => ApplyRelicSacrifice(state, relic.RelicId),
            ForgeSacrifice.NoSacrifice => RunChange.To(state),
            _ => throw new ArgumentOutOfRangeException(nameof(payment), payment.Sacrifice, "Unknown Forge Ascension sacrifice.")
        };

    private static RunChange ApplyCardSacrifice(
        RunState state,
        RunContent content,
        ForgeAscensionTributeKind tribute,
        RunCardEntry target,
        RunCardId cardId)
    {
        if (!state.Deck.CanLoseCard)
        {
            return RunChange.Refused(RunOperationError.DeckAtMinimumSize);
        }

        if (state.Deck.Find(cardId) is not { } sacrifice
            || !ForgeSacrificeRules.IsEligibleCard(tribute, target, sacrifice, content.Cards[sacrifice.CardDefId]))
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeCard);
        }

        return RunChange.To(state with
        {
            Loadout = state.Loadout.StashingAll(sacrifice.EquippedItemIds),
            Deck = state.Deck.Removing(sacrifice)
        });
    }

    private static RunChange ApplyGearSacrifice(RunState state, GearSacrificeTarget target)
    {
        if (!ForgeSacrificeRules.EligibleGear(state).Contains(target))
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeGear);
        }

        return target.Source switch
        {
            GearSacrificeSource.Stash => RunChange.To(state with { Loadout = state.Loadout.Unstashing(target.ItemId) }),
            GearSacrificeSource.Commander => RunChange.To(state with { Loadout = state.Loadout.LosingCommanderItem(target.ItemId) }),
            GearSacrificeSource.DeckCard => SmeltCardGear(state, target),
            _ => throw new ArgumentOutOfRangeException(nameof(target), target.Source, "Unknown gear sacrifice source.")
        };
    }

    private static RunChange SmeltCardGear(RunState state, GearSacrificeTarget target)
    {
        RunCardEntry card = state.Deck.Find(target.CardId ?? throw new ArgumentException("A deck card's gear names its card.", nameof(target)))
            ?? throw new InvalidOperationException($"Eligible gear sits on card {target.CardId}, which the deck doesn't hold.");
        List<ItemDefId> remaining = [.. card.EquippedItemIds];
        remaining.Remove(target.ItemId);
        return RunChange.To(state with { Deck = state.Deck.Replacing(card with { EquippedItemIds = remaining }) });
    }

    private static RunChange ApplyRelicSacrifice(RunState state, RelicDefId relicId)
    {
        RunOperationError refusal = ForgeSacrificeRules.RelicRefusal(state, relicId);
        return refusal == RunOperationError.None
            ? RunChange.To(state with { Loadout = state.Loadout.LosingRelic(relicId) })
            : RunChange.Refused(refusal);
    }
}
