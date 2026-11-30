using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that detonates its target's Blight: the bot aims it at the enemy with the most Blight, the weakest of
/// those, and holds it until that enemy carries enough to be worth it.
/// </summary>
internal sealed class BlightDetonation : IOrderTactic
{
    /// <summary>The Blight stacks from which the bot detonates.</summary>
    public const int MinStacks = 2;

    public bool Takes(CardDefinition order) => CardEffects.Aims<PrimaryTargetSelector, DetonateBlightAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        UnitSnapshot target = play.View.Enemies
            .OrderByDescending(u => u.Condition.Statuses.GetValueOrDefault(StatusType.Blight, 0))
            .ThenBy(u => u.Condition.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .First();

        return target.Condition.Statuses.GetValueOrDefault(StatusType.Blight, 0) < MinStacks
            ? TargetChoice.Skip
            : TargetChoice.At(target.Position);
    }
}
