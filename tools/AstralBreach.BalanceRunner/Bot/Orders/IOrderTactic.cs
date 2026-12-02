using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>How the bot plays one kind of order: which orders it takes, and where it aims one it takes.</summary>
internal interface IOrderTactic
{
    /// <summary>Whether this tactic decides how <paramref name="order"/> is played.</summary>
    bool Takes(CardDefinition order);

    /// <summary>Where to play an order this tactic takes, or to skip it.</summary>
    TargetChoice Choose(OrderPlay play);
}
