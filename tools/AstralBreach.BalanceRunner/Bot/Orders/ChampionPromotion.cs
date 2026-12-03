using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that promotes an ally: the bot promotes a Tier 1 Champion first, then a Tier 2 Champion, then any Tier 1
/// unit, the one whose card costs most and then the strongest first. Banners and the commander are never promoted.
/// </summary>
internal sealed class ChampionPromotion(UnitBaseStats baseStats) : IOrderTactic
{
    /// <summary>The points of health one point of attack counts as when weighing allies of the same rank and card cost.</summary>
    public const int AttackWeight = 4;

    public bool Takes(CardDefinition order) => CardEffects.Has<PromoteAction>(order);

    public TargetChoice Choose(OrderPlay play) =>
        play.View.Allies
            .Where(u => u.Profile.UnitClass != UnitClass.Commander && u.Profile.UnitClass != UnitClass.Banner)
            .OrderByDescending(Rank)
            .ThenByDescending(u => baseStats.CardEnergyCost(u.Profile.DefId))
            .ThenByDescending(u => u.Stats.MaxHp + (u.Stats.Attack * AttackWeight))
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault() is { } target
            ? TargetChoice.At(target.Position)
            : TargetChoice.Skip;

    private static int Rank(UnitSnapshot unit) => (unit.Loadout.Stage, unit.Profile.UnitClass == UnitClass.Champion) switch
    {
        (PromotionStage.Base, true) => 3,
        (PromotionStage.Veteran, true) => 2,
        (PromotionStage.Base, false) => 1,
        (PromotionStage.Veteran or PromotionStage.Apex or PromotionStage.PastApex, _) => 0,
        var (stage, _) => throw new ArgumentOutOfRangeException(nameof(unit), stage, "The unit stands at an unknown promotion stage.")
    };
}
