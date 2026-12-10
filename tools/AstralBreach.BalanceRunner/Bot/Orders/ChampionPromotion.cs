using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot.Orders;

/// <summary>
/// An order that promotes an ally: the bot promotes a Tier 1 Champion first, then a Tier 1 Commander, then a Tier 2
/// Champion or Commander, then any Tier 1 unit, the one whose card costs most and then the strongest first. Banners are
/// never promoted.
/// </summary>
internal sealed class ChampionPromotion(UnitBaseStats baseStats) : IOrderTactic
{
    /// <summary>The points of health one point of attack counts as when weighing allies of the same rank and card cost.</summary>
    public const int AttackWeight = 4;

    public bool Takes(CardDefinition order) => CardEffects.Has<PromoteAction>(order);

    public TargetChoice Choose(OrderPlay play) =>
        play.View.Allies
            .Where(u => u.Profile.UnitClass != UnitClass.Banner)
            .OrderByDescending(Rank)
            .ThenByDescending(u => u.Profile.UnitClass == UnitClass.Commander ? 0 : baseStats.PromotionEnergyCost(u.Profile.DefId))
            .ThenByDescending(u => u.Stats.MaxHp + (u.Stats.Attack * AttackWeight))
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault() is { } target
            ? TargetChoice.At(target.Position)
            : TargetChoice.Skip;

    private static int Rank(UnitSnapshot unit) => (unit.Loadout.Stage, unit.Profile.UnitClass) switch
    {
        (PromotionStage.Base, UnitClass.Champion) => 4,
        (PromotionStage.Base, UnitClass.Commander) => 3,
        (PromotionStage.Veteran, UnitClass.Champion) => 2,
        (PromotionStage.Veteran, UnitClass.Commander) => 2,
        (PromotionStage.Base, _) => 1,
        (PromotionStage.Veteran or PromotionStage.Apex or PromotionStage.PastApex, _) => 0,
        var (stage, _) => throw new ArgumentOutOfRangeException(nameof(unit), stage, "The unit stands at an unknown promotion stage.")
    };
}
