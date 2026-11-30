using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>Where the bot plays a card, decided by the rules for its card type.</summary>
internal sealed class CardTargetChooser(
    UnitPlacement units,
    BannerPlacement banners,
    AugmentTargeting augments,
    OrderTargeting orders)
{
    /// <exception cref="InvalidOperationException">The card's type is none of the four the bot plays.</exception>
    public TargetChoice Choose(CardSnapshot card, BoardView view) =>
        card.Profile.CardType switch
        {
            CardType.Unit => units.Choose(card, view),
            CardType.Banner => banners.Choose(view),
            CardType.Augment => augments.Choose(card, view),
            CardType.Order => orders.Choose(card, view),
            _ => throw new InvalidOperationException($"Card {card.DefId} has card type {card.Profile.CardType}, which the bot cannot play."),
        };
}
