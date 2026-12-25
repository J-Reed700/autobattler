using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// The order in which the bot tries the cards it can afford: by <see cref="PlayTier"/>, then legendary heroes and
/// rarer units and banners first, then fixed costs before X costs, cheaper first, and the lower instance id on a tie.
/// </summary>
internal sealed class PlayPriority(IContentCatalog catalog)
{
    public ImmutableArray<CardSnapshot> Order(IEnumerable<CardSnapshot> candidates, BoardView view) =>
    [
        .. candidates
            .OrderBy(c => TierOf(c, view))
            .ThenByDescending(c => IsDeployCard(c) && c.Payload.IsLegendaryHero ? 1 : 0)
            .ThenByDescending(c => IsDeployCard(c) ? RarityRank(c.Profile.Rarity) : 0)
            .ThenBy(c => c.Cost.Energy.IsXCost ? 1 : 0)
            .ThenBy(c => c.Cost.Energy.EffectiveCost)
            .ThenBy(c => c.InstanceId.Value),
    ];

    /// <summary>The tier <paramref name="card"/> is played in on the board <paramref name="view"/> shows.</summary>
    public PlayTier TierOf(CardSnapshot card, BoardView view) =>
        card.Profile.CardType switch
        {
            CardType.Unit or CardType.Banner => PlayTier.Deploy,
            CardType.Augment => PlayTier.Setup,
            CardType.Order => OrderTier(card, catalog.GetCard(card.DefId), view),
            _ => throw new InvalidOperationException($"Card {card.DefId} has card type {card.Profile.CardType}, which has no play tier."),
        };

    private static bool IsDeployCard(CardSnapshot card) => card.Profile.CardType is CardType.Unit or CardType.Banner;

    private static int RarityRank(CardRarity rarity) => rarity switch
    {
        CardRarity.Starter => 0,
        CardRarity.Common => 1,
        CardRarity.Rare => 2,
        CardRarity.Heroic => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Unhandled card rarity.")
    };

    private static PlayTier OrderTier(CardSnapshot card, CardDefinition order, BoardView view)
    {
        // Flip first when the battle is not in the bot's polarity, so the Eclipse cards after it fire as the bot wants;
        // a free flip that also draws waits like any other flip.
        if (IsPolarityFlip(order))
        {
            return view.Snapshot.Flow.Polarity != DesiredPolarity.For(view) ? PlayTier.Immediate : PlayTier.Deferred;
        }

        if (IsFreeEconomy(card, order))
        {
            return PlayTier.Immediate;
        }

        if (order.Play.ForgedConstructs().Cast<UnitDefId?>().FirstOrDefault() is { } construct)
        {
            bool hasConstruct = view.Allies.Any(u => u.Profile.DefId == construct);
            return !hasConstruct && card.Cost.EmberCost == 0 ? PlayTier.Immediate : PlayTier.Setup;
        }

        // Conduit before the Eclipse payoffs that spend it; promotions after the units they promote.
        return CardEffects.Has<GainConduitStep>(order) || CardEffects.Has<PromoteAction>(order)
            ? PlayTier.Setup
            : PlayTier.Standard;
    }

    // An order that flips the polarity and is played for that: one that also promotes an ally or strikes every enemy is
    // played for those.
    private static bool IsPolarityFlip(CardDefinition order) =>
        CardEffects.Has<ShiftPolarityStep>(order) && !CardEffects.Has<PromoteAction>(order) && !CardEffects.StrikesEveryEnemy(order);

    // An order that costs nothing and pays back stars, energy or cards. The commander's escape is never one, whatever it grants.
    private static bool IsFreeEconomy(CardSnapshot card, CardDefinition order) =>
        !card.Cost.Energy.IsXCost &&
        card.Cost.Energy.EffectiveCost == 0 &&
        card.Profile.TargetRule != CardTargetRule.OpenHexForCommander &&
        (card.Payload.EmbersGranted > 0 || CardEffects.GrantsResources(order));
}
