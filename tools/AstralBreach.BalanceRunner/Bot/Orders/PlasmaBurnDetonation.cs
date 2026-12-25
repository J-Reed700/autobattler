using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that detonates Plasma Burn (Corona Detonation): the bot aims it at the enemy with the most Plasma Burn, the
/// one with the most enemies in the splash and then the weakest first, and fires once the stacks are high or the blast
/// would kill it.
/// </summary>
internal sealed class PlasmaBurnDetonation : IOrderTactic
{
    /// <summary>The Plasma Burn stacks from which the bot detonates whether or not it kills.</summary>
    public const int StacksWorthDetonating = 4;

    public bool Takes(CardDefinition order) => CardEffects.Has<DetonatePlasmaBurnAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        DetonatePlasmaBurnAction detonation = CardEffects.First<DetonatePlasmaBurnAction>(play.Order);
        int radius = detonation.SplashRadius >= 1
            ? detonation.SplashRadius
            : throw new InvalidOperationException($"Card {play.Order.Id} has non-positive Plasma Burn splash radius ({detonation.SplashRadius}).");
        int perStack = detonation.DamagePerStackFor(view.Snapshot.Resources.Conduit);
        if (perStack < 1)
        {
            throw new InvalidOperationException($"Card {play.Order.Id} deals non-positive Plasma Burn detonation damage ({perStack}).");
        }

        UnitSnapshot target = view.Enemies
            .OrderByDescending(Stacks)
            .ThenByDescending(u => view.Enemies.Count(other => other.Id != u.Id && u.Position.DistanceTo(other.Position) <= radius))
            .ThenBy(u => u.Condition.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .First();

        int stacks = Stacks(target);
        bool lethal = stacks > 0 && (stacks * perStack >= target.Condition.CurrentHp + target.Condition.Shield);
        return stacks < StacksWorthDetonating && !lethal ? TargetChoice.Skip : TargetChoice.At(target.Position);
    }

    private static int Stacks(UnitSnapshot unit) => unit.Condition.Statuses.GetValueOrDefault(StatusType.PlasmaBurn, 0);
}
