using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// A card the player chooses into the deck, from a battle reward, the armory or the shop, joins at the level it was
/// offered at, or upgraded when an owned relic upgrades drafted units.
/// </summary>
internal static class DraftedCards
{
    public static RunState Joining(RunState state, RunContent content, CardDefId cardId, int offeredLevel) =>
        JoiningAtTier(state, content, cardId, offeredLevel, PromotionTiers.Base);

    public static RunState JoiningAtTier(RunState state, RunContent content, CardDefId cardId, int offeredLevel, int startingTier)
    {
        bool relicUpgrades = DraftedCardUpgrade.Applies(content.Cards[cardId].Play.CardType, content.OwnedRelics(state.Loadout));
        int level = Math.Max(offeredLevel, relicUpgrades ? CardUpgradeLevel.Upgraded : 0);
        return state with { Deck = state.Deck.JoiningAtTier(cardId, level, startingTier) };
    }
}
