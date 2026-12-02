using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that heals or cleanses its target: the bot aims it at a hurt or, for a cleanse, afflicted ally, the
/// afflicted and then the most hurt first. With no patient, an order that also shields, buffs or refills is played as
/// <see cref="AllyBuff"/> plays it, and any other is held.
/// </summary>
internal sealed class HealOrCleanse(AllyBuff buff) : IOrderTactic
{
    public bool Takes(CardDefinition order) =>
        CardEffects.Aims<PrimaryTargetSelector, HealAction>(order) || CardEffects.Aims<PrimaryTargetSelector, CleanseAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        bool cleanses = CardEffects.Aims<PrimaryTargetSelector, CleanseAction>(play.Order);
        UnitSnapshot? patient = play.View.Allies
            .Where(u => u.Condition.CurrentHp < u.Stats.MaxHp || (cleanses && IsAfflicted(u)))
            .OrderByDescending(u => cleanses && IsAfflicted(u) ? 1 : 0)
            .ThenByDescending(u => u.Stats.MaxHp - u.Condition.CurrentHp)
            .ThenBy(u => u.Condition.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault();

        if (patient is not null)
        {
            return TargetChoice.At(patient.Position);
        }

        return CardEffects.SupportsTargetAlly(play.Order) ? buff.Choose(play) : TargetChoice.Skip;
    }

    private static bool IsAfflicted(UnitSnapshot unit) => unit.Condition.Statuses.Values.Any(stacks => stacks > 0);
}
