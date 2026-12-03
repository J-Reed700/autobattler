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

    private static RunChange AtForge(RunState state, Func<RunChange> action) =>
        state.Position.Phase == RunPhase.ForgeCamp ? action() : RunChange.Refused(RunOperationError.WrongPhase);
}
