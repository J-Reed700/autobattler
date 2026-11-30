using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// The tactics for one target rule, in the order the bot tries them: the first that takes an order chooses its target.
/// Each chain ends with a tactic that takes every order.
/// </summary>
internal sealed class TacticChain(ImmutableArray<IOrderTactic> tactics)
{
    /// <exception cref="InvalidOperationException">No tactic of the chain takes the order.</exception>
    public TargetChoice Choose(OrderPlay play) =>
        (tactics.FirstOrDefault(tactic => tactic.Takes(play.Order))
            ?? throw new InvalidOperationException($"No tactic takes order {play.Order.Id}."))
        .Choose(play);
}
