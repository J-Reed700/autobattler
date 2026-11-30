using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>Any other untargeted order: the bot plays it as soon as it can.</summary>
internal sealed class PlayUntargeted : IOrderTactic
{
    public bool Takes(CardDefinition order) => true;

    public TargetChoice Choose(OrderPlay play) => TargetChoice.Untargeted;
}
