using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The one thing the run does at a forge camp: rest to repair the hull, upgrade a card, or enchant a fielded card.
/// Any of them returns the run to the map.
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

    /// <summary>Permanently raises a Unit card's starting deployment tier after paying this Forge Camp's rolled tribute.</summary>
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

        if (!RunCardKinds.CanAscend(content.Cards[target.CardDefId]))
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

        return PayAndAscend(state, content, payment.Tribute, target, payment);
    }

    private static RunChange PayAndAscend(
        RunState state,
        RunContent content,
        ForgeAscensionTributeKind tribute,
        RunCardEntry target,
        ForgeAscensionPayment payment)
    {
        int targetTier = target.StartingTier + 1;
        int salvageCost = ForgeAscensionRules.SalvageCost(tribute, targetTier);
        if (!state.Resources.CanAfford(salvageCost))
        {
            return RunChange.Refused(RunOperationError.InsufficientSalvage);
        }

        int hullCost = ForgeAscensionRules.HullHpCost(tribute, targetTier);
        int maxHpCost = ForgeAscensionRules.MaxHpCost(tribute, targetTier);
        if (!ForgeAscensionRules.CanPayHealth(state.Resources, hullCost, maxHpCost))
        {
            return RunChange.Refused(RunOperationError.InsufficientHullHp);
        }

        RunChange sacrificed = ForgeAscensionSacrifice.Apply(state, content, tribute, target, payment);
        if (sacrificed.Next is not { } afterSacrifice)
        {
            return sacrificed;
        }

        RunResources nextResources = ApplyResourceCosts(afterSacrifice.Resources, salvageCost, hullCost, maxHpCost);
        RunCardEntry currentTarget = afterSacrifice.Deck.Find(target.RunCardId)
            ?? throw new InvalidOperationException($"Target card {target.RunCardId} vanished during Forge Ascension sacrifice.");
        RunDeck nextDeck = afterSacrifice.Deck.Replacing(currentTarget with { StartingTier = targetTier });
        return RunChange.To((afterSacrifice with { Resources = nextResources, Deck = nextDeck }).BackOnMap());
    }

    private static RunResources ApplyResourceCosts(RunResources resources, int salvageCost, int hullCost, int maxHpCost)
    {
        int nextMaxHp = resources.MaxHp - maxHpCost;
        int nextCurrentHp = Math.Min(nextMaxHp, resources.CurrentHp - hullCost);
        return new RunResources(nextCurrentHp, nextMaxHp, resources.Salvage - salvageCost);
    }

    private static RunChange AtForge(RunState state, Func<RunChange> action) =>
        state.Position.Phase == RunPhase.ForgeCamp ? action() : RunChange.Refused(RunOperationError.WrongPhase);
}
