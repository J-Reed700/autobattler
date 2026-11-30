using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// Any other order aimed at an ally: the bot gives it to a fighting ally, one short of mana first if the order fills
/// mana, then a Champion, then a Swarm unit, the toughest and then the hardest-hitting by its content first.
/// </summary>
internal sealed class AllyBuff(UnitBaseStats baseStats) : IOrderTactic
{
    public bool Takes(CardDefinition order) => true;

    public TargetChoice Choose(OrderPlay play)
    {
        bool fillsMana = CardEffects.Has<FillManaAction>(play.Order);
        UnitSnapshot target = play.View.NonBannerAllies
            .OrderByDescending(u => fillsMana && u.Stats.MaxMana > 0 && u.Condition.Mana < u.Stats.MaxMana ? 1 : 0)
            .ThenByDescending(u => u.Profile.UnitClass == UnitClass.Champion ? 2 : u.Profile.UnitClass == UnitClass.Swarm ? 1 : 0)
            .ThenByDescending(u => u.Stats.MaxHp)
            .ThenByDescending(u => baseStats.Attack(u.Profile.DefId))
            .ThenBy(u => u.Id.Value)
            .First();

        return TargetChoice.At(target.Position);
    }
}
