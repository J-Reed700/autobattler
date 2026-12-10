using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that pulls its target (Gravity Hook): the bot pulls the rearmost enemy forward, the longest-ranged by its
/// content and then the weakest first.
/// </summary>
internal sealed class GravityPull(UnitBaseStats baseStats) : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.Aims<PrimaryTargetSelector, PullAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        UnitSnapshot target = play.View.Enemies
            .OrderBy(e => Faction.Enemy.ForwardColumn(e.Position))
            .ThenByDescending(e => baseStats.Range(e.Profile.DefId))
            .ThenBy(e => e.Condition.CurrentHp + e.Condition.Shield)
            .ThenBy(e => e.Id.Value)
            .First();

        return TargetChoice.At(target.Position);
    }
}
