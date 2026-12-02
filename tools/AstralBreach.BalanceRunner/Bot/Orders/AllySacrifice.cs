using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that sacrifices an ally: the bot gives up a Swarm unit before anything else, the weakest first, and never
/// the commander.
/// </summary>
internal sealed class AllySacrifice : IOrderTactic
{
    public bool Takes(CardDefinition order) => CardEffects.Has<SacrificeAction>(order);

    public TargetChoice Choose(OrderPlay play) =>
        play.View.Allies
            .Where(u => u.Profile.UnitClass != UnitClass.Commander)
            .OrderBy(u => u.Profile.UnitClass == UnitClass.Swarm ? 0 : 1)
            .ThenBy(u => u.Condition.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault() is { } sacrifice
            ? TargetChoice.At(sacrifice.Position)
            : TargetChoice.Skip;
}
