using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Validates and applies the asset sacrifice required by a Forge Ascension tribute (a card, a Cybernetic Gear item,
/// or a non-starter Relic), leaving the state ready for the target unit's promotion.
/// </summary>
internal static class ForgeAscensionSacrifice
{
    public static RunChange Apply(
        RunState state,
        RunContent content,
        ForgeAscensionTributeKind tribute,
        RunCardEntry target,
        ForgeAscensionPayment payment) => tribute switch
    {
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => ApplyCardSacrifice(state, content, tribute, target, payment.SacrificeCardId),
        ForgeAscensionTributeKind.GearSmelt => ApplyGearSacrifice(state, payment.SacrificeGear),
        ForgeAscensionTributeKind.RelicOffering => ApplyRelicSacrifice(state, payment.SacrificeRelicId),
        ForgeAscensionTributeKind.AstralBullion
            or ForgeAscensionTributeKind.BloodTithe => RunChange.To(state),
        _ => throw new ArgumentOutOfRangeException(nameof(tribute), tribute, "Unknown Forge Ascension tribute kind.")
    };

    private static RunChange ApplyCardSacrifice(
        RunState state,
        RunContent content,
        ForgeAscensionTributeKind tribute,
        RunCardEntry target,
        RunCardId? sacrificeCardId)
    {
        if (!state.Deck.CanLoseCard)
        {
            return RunChange.Refused(RunOperationError.DeckAtMinimumSize);
        }

        if (sacrificeCardId is not { } cardId || state.Deck.Find(cardId) is not { } sacrifice)
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeCard);
        }

        if (!ForgeAscensionRules.IsEligibleCardSacrifice(tribute, target, sacrifice, content.Cards[sacrifice.CardDefId]))
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeCard);
        }

        return RunChange.To(state with
        {
            Loadout = state.Loadout.StashingAll(sacrifice.EquippedItemIds),
            Deck = state.Deck.Removing(sacrifice)
        });
    }

    private static RunChange ApplyGearSacrifice(RunState state, GearSacrificeTarget? target)
    {
        if (target is null)
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeGear);
        }

        return target.Source switch
        {
            GearSacrificeSource.Stash => state.Loadout.ItemStash.Contains(target.ItemId)
                ? RunChange.To(state with { Loadout = state.Loadout.Unstashing(target.ItemId) })
                : RunChange.Refused(RunOperationError.InvalidSacrificeGear),
            GearSacrificeSource.Commander => state.Loadout.CommanderItems.Contains(target.ItemId)
                ? RunChange.To(state with { Loadout = state.Loadout.LosingCommanderItem(target.ItemId) })
                : RunChange.Refused(RunOperationError.InvalidSacrificeGear),
            GearSacrificeSource.DeckCard => SmeltCardGear(state, target),
            _ => throw new ArgumentOutOfRangeException(nameof(target), target.Source, "Unknown gear sacrifice source.")
        };
    }

    private static RunChange SmeltCardGear(RunState state, GearSacrificeTarget target)
    {
        if (target.CardId is not { } cardId || state.Deck.Find(cardId) is not { } card)
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeGear);
        }

        int index = IndexOf(card.EquippedItemIds, target.ItemId);
        if (index < 0)
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeGear);
        }

        var remaining = card.EquippedItemIds.ToList();
        remaining.RemoveAt(index);
        return RunChange.To(state with { Deck = state.Deck.Replacing(card with { EquippedItemIds = remaining }) });
    }

    private static RunChange ApplyRelicSacrifice(RunState state, RelicDefId? relicId)
    {
        if (relicId is not { } id || !state.Loadout.Relics.Contains(id))
        {
            return RunChange.Refused(RunOperationError.InvalidSacrificeRelic);
        }

        if (state.Loadout.Relics.Length > 0 && state.Loadout.Relics[0] == id)
        {
            return RunChange.Refused(RunOperationError.StarterRelicProtected);
        }

        return RunChange.To(state with { Loadout = state.Loadout.LosingRelic(id) });
    }

    private static int IndexOf(IReadOnlyList<ItemDefId> items, ItemDefId itemId)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == itemId)
            {
                return i;
            }
        }

        return -1;
    }
}
