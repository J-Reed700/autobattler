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

    private const int MinSplashRadius = 1;

    private const int MinDamagePerStack = 1;

    public bool Takes(CardDefinition order) => CardEffects.Has<DetonatePlasmaBurnAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        DetonatePlasmaBurnAction detonation = CardEffects.First<DetonatePlasmaBurnAction>(play.Order);
        int radius = Math.Max(MinSplashRadius, detonation.SplashRadius);
        int perStack = Math.Max(MinDamagePerStack, detonation.DamagePerStack + (view.Snapshot.Resources.Conduit / detonation.ConduitPerBonusDamage));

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
