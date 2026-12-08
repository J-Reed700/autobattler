using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Single owner of which of the run's assets can pay a Forge Ascension tribute's sacrifice: the cards, gear and relics a
/// tribute may destroy, whether a tribute can be paid at all, and so whether a forge camp may offer it.
/// </summary>
internal static class ForgeSacrificeRules
{
    /// <summary>
    /// Whether the run can pay <paramref name="kind"/> to ascend some unit: a tribute that destroys nothing always can, and
    /// any other needs an asset to destroy for a unit that can still ascend.
    /// </summary>
    public static bool CanBePaid(ForgeAscensionTributeKind kind, RunState state, RunContent content) =>
        ForgeAscensionTributeKinds.DestroysNothing(kind)
        || state.Deck.Cards.Any(card => card.CanAscend(content.Cards[card.CardDefId]) && HasSacrifice(kind, card, state, content));

    /// <summary>Whether the run holds an asset <paramref name="kind"/> can destroy to ascend <paramref name="target"/>.</summary>
    public static bool HasSacrifice(ForgeAscensionTributeKind kind, RunCardEntry target, RunState state, RunContent content) =>
        ForgeAscensionTributeKinds.SacrificeOf(kind) switch
        {
            ForgeSacrificeKind.None => true,
            ForgeSacrificeKind.Card => EligibleCards(kind, target, state.Deck, content).Count > 0,
            ForgeSacrificeKind.Gear => EligibleGear(state).Count > 0,
            ForgeSacrificeKind.Relic => EligibleRelics(state).Count > 0,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown Forge Ascension tribute kind.")
        };

    /// <summary>The cards <paramref name="kind"/> can destroy to ascend <paramref name="target"/>: none while the deck can't lose one.</summary>
    public static IReadOnlyList<RunCardId> EligibleCards(ForgeAscensionTributeKind kind, RunCardEntry target, RunDeck deck, RunContent content) =>
        deck.CanLoseCard
            ? [.. deck.Cards.Where(card => IsEligibleCard(kind, target, card, content.Cards[card.CardDefId])).Select(static card => card.RunCardId)]
            : [];

    /// <summary>Whether <paramref name="candidate"/> can be destroyed to pay <paramref name="kind"/> when ascending <paramref name="target"/>.</summary>
    public static bool IsEligibleCard(
        ForgeAscensionTributeKind kind,
        RunCardEntry target,
        RunCardEntry candidate,
        CardDefinition candidateDefinition)
    {
        if (candidate.RunCardId == target.RunCardId)
        {
            return false;
        }

        return kind switch
        {
            ForgeAscensionTributeKind.UnitCannibalize => candidateDefinition.Play.CardType == CardType.Unit,
            ForgeAscensionTributeKind.OverclockedPurge => candidate.IsUpgraded,
            ForgeAscensionTributeKind.TacticalLiquidation => candidateDefinition.Play.CardType != CardType.Unit,
            ForgeAscensionTributeKind.BloodTithe
                or ForgeAscensionTributeKind.AstralBullion
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering => throw new ArgumentOutOfRangeException(
                    nameof(kind), kind, "This tribute destroys no card."),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown Forge Ascension tribute kind.")
        };
    }

    /// <summary>Every distinct gear item the run owns across its stash, the commander and its deck cards, each as a smelting target.</summary>
    public static IReadOnlyList<GearSacrificeTarget> EligibleGear(RunState state)
    {
        var targets = new List<GearSacrificeTarget>();
        targets.AddRange(state.Loadout.ItemStash.Distinct().Select(GearSacrificeTarget.FromStash));
        targets.AddRange(state.Loadout.CommanderItems.Distinct().Select(GearSacrificeTarget.FromCommander));
        foreach (RunCardEntry card in state.Deck.Cards)
        {
            targets.AddRange(card.EquippedItemIds.Distinct().Select(itemId => GearSacrificeTarget.FromCard(card.RunCardId, itemId)));
        }

        return targets;
    }

    /// <summary>Every relic the run can dismantle: all it owns but the one it began with.</summary>
    public static IReadOnlyList<RelicDefId> EligibleRelics(RunState state) => state.Loadout.RelicsGained;

    /// <summary>Why <paramref name="relicId"/> can't be dismantled, or <see cref="RunOperationError.None"/> when it can.</summary>
    public static RunOperationError RelicRefusal(RunState state, RelicDefId relicId)
    {
        if (EligibleRelics(state).Contains(relicId))
        {
            return RunOperationError.None;
        }

        return state.Loadout.StartingRelic == relicId ? RunOperationError.StarterRelicProtected : RunOperationError.InvalidSacrificeRelic;
    }
}
