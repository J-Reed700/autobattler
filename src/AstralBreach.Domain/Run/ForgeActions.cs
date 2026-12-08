using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The one thing the run does at a forge camp: rest to repair the hull, upgrade a card, enchant a fielded card, or
/// permanently ascend a unit card. Each one done returns the run to the map.
/// </summary>
internal static class ForgeActions
{
    public static RunChange Rest(RunState state) => AtForge(state, () =>
    {
        RunResources resources = state.Resources;
        return RunChange.To((state with { Resources = resources with { CurrentHp = ForgeRest.HpAfter(resources.CurrentHp, resources.MaxHp) } })
            .BackOnMap());
    });

    public static RunChange Upgrade(RunState state, RunCardId runCardId) => AtForge(state, () => state.Deck.Find(runCardId) switch
    {
        null => RunChange.Refused(RunOperationError.RunCardNotFound),
        { CanBeUpgraded: false } => RunChange.Refused(RunOperationError.CardAlreadyUpgraded),
        var card => RunChange.To((state with { Deck = state.Deck.Replacing(card with { UpgradeLevel = CardUpgradeLevel.Upgraded }) })
            .BackOnMap())
    });

    /// <summary>An enchantment the content doesn't define is refused before anything else, wherever the run is.</summary>
    public static RunChange Enchant(RunState state, RunContent content, RunCardId runCardId, EnchantmentDefId enchantmentId) =>
        !content.Enchantments.ContainsKey(enchantmentId) ? RunChange.Refused(RunOperationError.UnknownEnchantment) : AtForge(state, () =>
            state.Deck.Find(runCardId) switch
            {
                null => RunChange.Refused(RunOperationError.RunCardNotFound),
                var card when !RunCardKinds.CanTakeEnchantment(content.Cards[card.CardDefId]) =>
                    RunChange.Refused(RunOperationError.CardCannotBeEnchanted),
                var card => RunChange.To((state with { Deck = state.Deck.Replacing(card with { EnchantmentId = enchantmentId }) }).BackOnMap())
            });

    /// <summary>Permanently raises a Unit card's starting deployment tier after paying one of this Forge Camp's offered tributes.</summary>
    public static RunChange Ascend(RunState state, RunContent content, RunCardId targetCardId, ForgeAscensionPayment payment)
    {
        ArgumentNullException.ThrowIfNull(payment);
        if (state.Position.Room is not ForgeRoom forgeRoom)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        if (state.Deck.Find(targetCardId) is not { } target)
        {
            return RunChange.Refused(RunOperationError.RunCardNotFound);
        }

        if (!content.Cards[target.CardDefId].CanAscend)
        {
            return RunChange.Refused(RunOperationError.CardCannotAscend);
        }

        if (!PromotionTiers.CanAscendFrom(target.StartingTier))
        {
            return RunChange.Refused(RunOperationError.CardAtMaxTier);
        }

        if (!forgeRoom.Forge.AscensionTributes.Contains(payment.Tribute))
        {
            return RunChange.Refused(RunOperationError.TributeNotOffered);
        }

        return PayAndAscend(state, content, target, payment);
    }

    private static RunChange PayAndAscend(RunState state, RunContent content, RunCardEntry target, ForgeAscensionPayment payment)
    {
        int targetTier = target.AscendedTier;
        ForgeAscensionCost cost = ForgeAscensionRules.CostOf(payment.Tribute, targetTier);
        RunOperationError shortfall = cost.Shortfall(state.Resources);
        if (shortfall != RunOperationError.None)
        {
            return RunChange.Refused(shortfall);
        }

        RunChange sacrificed = ForgeAscensionSacrifice.Apply(state, content, target, payment);
        if (sacrificed.Next is not { } afterSacrifice)
        {
            return sacrificed;
        }

        RunCardEntry currentTarget = afterSacrifice.Deck.Find(target.RunCardId)
            ?? throw new InvalidOperationException($"Target card {target.RunCardId} vanished during Forge Ascension sacrifice.");
        RunDeck nextDeck = afterSacrifice.Deck.Replacing(currentTarget with { StartingTier = targetTier });
        return RunChange.To((afterSacrifice with { Resources = cost.Paid(afterSacrifice.Resources), Deck = nextDeck }).BackOnMap());
    }

    private static RunChange AtForge(RunState state, Func<RunChange> action) =>
        state.Position.Phase == RunPhase.ForgeCamp ? action() : RunChange.Refused(RunOperationError.WrongPhase);
}
