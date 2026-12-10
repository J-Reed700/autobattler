using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Rules;

/// <summary>
/// The numbers of the rules the glossary explains, read from the Domain's own constants and tables: the glossary's
/// words are the Client's, its figures are these.
/// </summary>
/// <param name="Statuses">What each combat status does.</param>
/// <param name="Promotion">What a promotion gives a unit.</param>
/// <param name="Traits">The trait synergy figures.</param>
/// <param name="Combat">Figures of the combat rules.</param>
/// <param name="Run">Figures of a run's shape and its Breach Depths.</param>
/// <param name="Score">Figures of expedition scoring, feats, depth multipliers, and grades.</param>
public sealed record RuleFigures(
    StatusFigures Statuses,
    PromotionFigures Promotion,
    TraitFigures Traits,
    CombatFigures Combat,
    RunFigures Run,
    ScoreFigures Score)
{
    /// <summary>The figures of the rules as they stand.</summary>
    public static RuleFigures Current { get; } = new(
        new StatusFigures(
            PlasmaBurn: new PlasmaBurnFigures(PlasmaBurnHandler.DamagePerStack, Seconds(PlasmaBurnHandler.TickInterval), PlasmaBurnHandler.StacksShedPerTick),
            RiftBleedDamagePerStack: RiftBleedHandler.DamagePerStack,
            RiftBleedStacksShedPerTrigger: RiftBleedHandler.StacksShedPerTrigger,
            Stasis: new StasisFigures(
                StatusContainer.StasisSlowPerStack,
                StatusContainer.StasisDeepestSlow,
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
        new TraitFigures(TraitBonusTable.For(Faction.Player), TraitSynergyService.Tier1Threshold, TraitSynergyService.Tier2Threshold),
        new CombatFigures(
            ThreatTuning.BulwarkTauntRadius,
            ExecuteRule.BossThresholdShare,
            SkirmisherMovementPolicy.DashHexes,
            Seconds(PhaseStalkerMovementPolicy.BlinkRecoveryTicks),
            new ThreatFigures(
                ThreatTuning.BulwarkGuardRadius,
                ThreatTuning.BulwarkThreatMultiplier,
                ThreatTuning.MeleePullMultiplier,
                ThreatTuning.RangedPullMultiplier),
            ForgeConstructTuning.TempersPerPromotion),
        new RunFigures(RunActs.First, RunActs.Total, BreachFiguresNow()),
        ScoreFiguresNow());

    private static ScoreFigures ScoreFiguresNow() => new(
        new ScoreBaseFigures(
            RunScoreTuning.PointsPerFloorCleared,
            RunScoreTuning.PointsPerBattleWon,
            RunScoreTuning.PointsPerEliteDefeated,
            RunScoreTuning.PointsPerBossDefeated,
            RunScoreTuning.VictoryBonus,
            RunScoreTuning.MaxHullIntegrityBonus),
        new ScoreMasteryFigures(
            RunScoreTuning.PointsPerRelic,
            RunScoreTuning.PointsPerUpgradedCard,
            RunScoreTuning.PointsPerEnchantedCard,
            RunScoreTuning.PointsPerEquippedGear,
            RunScoreTuning.SalvagePerPoint),
        new ScoreFeatFigures(
            RunScoreTuning.ApexDepthClearBonus,
            RunScoreTuning.UnbrokenHullBonus,
            RunScoreTuning.EliteHunterThreshold,
            RunScoreTuning.EliteHunterBonus,
            RunScoreTuning.LeanDoctrineMaxDeckSize,
            RunScoreTuning.LeanDoctrineBonus),
        new ScoreBonusFeatFigures(
            RunScoreTuning.RelicSovereignThreshold,
            RunScoreTuning.RelicSovereignBonus,
            RunScoreTuning.MasterForgedThreshold,
            RunScoreTuning.MasterForgedBonus,
            RunScoreTuning.BlitzCommanderBonus,
            RunScoreTuning.VaultTycoonThreshold,
            RunScoreTuning.VaultTycoonBonus),
        [.. RunScoreTuning.GradeThresholds.Select(static band => new ScoreGradeBandFigure(band.Grade, band.MinScore))],
        [.. BreachDepthModifiers.All.Select(static depth => new DepthScoreMultiplierFigure(depth.Depth, depth.ScoreMultiplierPercent))]);

    private static BreachFigures BreachFiguresNow()
    {
        BreachDepthModifiers deepest = BreachDepthModifiers.ForDepth(BreachDepthModifiers.MaxBreachDepth);
        const int shallowest = BreachDepthModifiers.MinBreachDepth;
        int eliteBossDepth = Enumerable.Range(shallowest, BreachDepthModifiers.MaxBreachDepth - shallowest + 1)
            .First(depth => BreachDepthModifiers.ForDepth(depth).ActiveRules.Contains(BreachDepthRuleKind.AstralSingularity));
        BreachEnemyModifiers eliteBoss = BreachDepthModifiers.ForDepth(eliteBossDepth).Enemies;
        return new BreachFigures(
            BreachDepthModifiers.MinBreachDepth,
            BreachDepthModifiers.MaxBreachDepth,
            deepest.Enemies.WavePulseReduction,
            deepest.ShopPriceMultiplier,
            eliteBossDepth,
            eliteBoss.EliteBossHpBonusMultiplier,
            eliteBoss.EliteBossCooldownMultiplier);
    }

    private static double Seconds(int ticks) => (double)ticks / BattleTempo.TicksPerSecond;
}
