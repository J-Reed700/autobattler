using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that builds Conduit and grants mana to its target's neighbours (Conduit Surge): the bot aims it at the ally
/// with the most mana users beside it, a mana user and then the toughest first.
/// </summary>
internal sealed class ConduitSurge : IOrderTactic
{
    public bool Takes(CardDefinition order) =>
        CardEffects.Has<GainConduitStep>(order) && CardEffects.Aims<AdjacentSelector, GrantManaAction>(order);

    public TargetChoice Choose(OrderPlay play)
    {
        BoardView view = play.View;
        UnitSnapshot target = view.Allies
            .OrderByDescending(u => view.Allies.Count(other =>
                other.Id != u.Id && other.Stats.MaxMana > 0 && u.Position.DistanceTo(other.Position) <= HexRange.Adjacent))
            .ThenByDescending(u => u.Stats.MaxMana > 0 ? 1 : 0)
            .ThenByDescending(u => u.Stats.MaxHp)
            .ThenBy(u => u.Id.Value)
            .First();

        return TargetChoice.At(target.Position);
    }
}
