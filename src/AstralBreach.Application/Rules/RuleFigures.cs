using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Rules;

/// <summary>
/// The numbers of the rules the glossary explains, read from the Domain's own constants and tables: the glossary's
/// words are the Client's, its figures are these.
/// </summary>
/// <param name="Statuses">What each combat status does.</param>
/// <param name="Promotion">What a promotion gives a unit.</param>
/// <param name="TauntRadius">How many hexes away a taunting unit compels enemies to attack it.</param>
/// <param name="PlayerTraits">The trait synergy bonuses the player's squad earns.</param>
/// <param name="Tier1Threshold">The unique allied units that bring a trait to its first tier.</param>
/// <param name="Tier2Threshold">The unique allied units that bring a trait to its second tier.</param>
public sealed record RuleFigures(
    StatusFigures Statuses,
    PromotionFigures Promotion,
    int TauntRadius,
    TraitBonusTable PlayerTraits,
    int Tier1Threshold,
    int Tier2Threshold)
{
    /// <summary>The figures of the rules as they stand.</summary>
    public static RuleFigures Current { get; } = new(
        new StatusFigures(
            PlasmaBurn: new PlasmaBurnFigures(PlasmaBurnHandler.DamagePerStack, Seconds(PlasmaBurnHandler.TickInterval), PlasmaBurnHandler.StacksShedPerTick),
            RiftBleedDamagePerStack: RiftBleedHandler.DamagePerStack,
            Stasis: new StasisFigures(
                Unit.StasisSlowPerStack,
                1.0 - Unit.StasisSlowFloor,
                StatusContainer.StasisFreezeThreshold,
                Seconds(StatusContainer.StasisFreezeDurationTicks)),
            Overload: new OverloadFigures(Unit.OverloadDamageMultiplier, OverloadHandler.ArcDamagePerStack, OverloadHandler.MaxArcTargets),
            Blight: new BlightFigures(
                Unit.BlightHealingMultiplier,
                BlightHandler.DetonationDamagePerStack,
                BlightBonuses.BurnIntervalSeconds,
                BlightBonuses.StacksShedPerBurn)),
        new PromotionFigures(
            UnitStats.PromotionMaxHpMultiplier,
            UnitStats.PromotionOffenseMultiplier,
            UnitStats.PromotionHasteMultiplier,
            UnitStats.PromotionArmor),
        TargetingPolicyResolver.BulwarkTauntRadius,
        TraitBonusTable.For(Faction.Player),
        TraitSynergyService.Tier1Threshold,
        TraitSynergyService.Tier2Threshold);

    private static double Seconds(int ticks) => (double)ticks / BattleAggregate.TicksPerSecond;
}
