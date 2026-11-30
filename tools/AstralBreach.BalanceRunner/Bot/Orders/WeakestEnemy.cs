using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>Any other order aimed at an enemy: the bot aims it at the enemy with the least health.</summary>
internal sealed class WeakestEnemy : IOrderTactic
{
    public bool Takes(CardDefinition order) => true;

    public TargetChoice Choose(OrderPlay play)
    {
        UnitSnapshot target = play.View.Enemies
            .OrderBy(u => u.Condition.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .First();

        return TargetChoice.At(target.Position);
    }
}
