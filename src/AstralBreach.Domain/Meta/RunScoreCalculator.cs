using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>Computes itemized expedition scores, tactical feats, Breach Depth multipliers, and rank grades.</summary>
public static class RunScoreCalculator
{
    private const int PercentBase = 100;

    /// <summary>Number of act bosses vanquished during the run.</summary>
    public static int BossesDefeated(RunOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        return outcome.Victory ? RunActs.Total : outcome.ActReached - 1;
    }

    /// <summary>Commander's remaining hull percentage rounded to the nearest whole percent.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="performance"/> has non-positive max HP.</exception>
    public static int HullIntegrityPercent(RunPerformance performance)
    {
        ArgumentNullException.ThrowIfNull(performance);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(performance.MaxHp, 0);
        return (int)Math.Round(performance.RemainingHp * (double)PercentBase / performance.MaxHp);
    }

    /// <summary>Total score multiplier in percent for <paramref name="breachDepth"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="breachDepth"/> is outside playable depths.</exception>
    public static int DepthMultiplierPercent(int breachDepth) =>
        BreachDepthModifiers.IsBreachDepth(breachDepth)
            ? RunScoreTuning.DepthMultiplierPercents[breachDepth]
            : throw new ArgumentOutOfRangeException(nameof(breachDepth), breachDepth, $"{breachDepth} is not a breach depth; {BreachDepthModifiers.PlayedRange}.");

    /// <summary>Grade band awarded for <paramref name="totalScore"/>.</summary>
    public static RunGrade GradeFor(int totalScore) => totalScore switch
    {
        >= RunScoreTuning.GradeSPlusMin => RunGrade.SPlus,
        >= RunScoreTuning.GradeSMin => RunGrade.S,
        >= RunScoreTuning.GradeAMin => RunGrade.A,
        >= RunScoreTuning.GradeBMin => RunGrade.B,
        >= RunScoreTuning.GradeCMin => RunGrade.C,
        _ => RunGrade.D
    };

    /// <summary>Evaluates a history entry into its full score breakdown.</summary>
    public static RunScoreBreakdown Evaluate(RunHistoryEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return Evaluate(entry.Identity, entry.Outcome, entry.Performance, entry.Build);
    }

    /// <summary>Evaluates run identity, outcome, performance, and build into its full score breakdown.</summary>
    public static RunScoreBreakdown Evaluate(
        RunIdentity identity,
        RunOutcome outcome,
        RunPerformance performance,
        RunBuildSummary build)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(outcome);
        ArgumentNullException.ThrowIfNull(performance);
        ArgumentNullException.ThrowIfNull(build);

        List<RunScoreLine> lines = BuildLines(outcome, performance, build);
        List<RunScoreFeat> feats = BuildFeats(identity, outcome, performance, build);
        int baseAndMastery = lines.Sum(static line => line.Points);
        int featPoints = feats.Sum(static feat => feat.Points);
        int multiplierPercent = DepthMultiplierPercent(identity.BreachDepth);
        int totalScore = ((baseAndMastery + featPoints) * multiplierPercent) / PercentBase;

        return new RunScoreBreakdown(
            baseAndMastery,
            featPoints,
            multiplierPercent,
            totalScore,
            GradeFor(totalScore),
            lines,
            feats);
    }

    private static List<RunScoreLine> BuildLines(
        RunOutcome outcome,
        RunPerformance performance,
        RunBuildSummary build)
    {
        var lines = new List<RunScoreLine>();
        AddIfPositive(lines, RunScoreLineKind.FloorsCleared, outcome.FloorsCleared, outcome.FloorsCleared * RunScoreTuning.PointsPerFloorCleared);
        AddIfPositive(lines, RunScoreLineKind.BattlesWon, outcome.BattlesWon, outcome.BattlesWon * RunScoreTuning.PointsPerBattleWon);
        AddIfPositive(lines, RunScoreLineKind.ElitesDefeated, outcome.ElitesDefeated, outcome.ElitesDefeated * RunScoreTuning.PointsPerEliteDefeated);
        int bosses = BossesDefeated(outcome);
        AddIfPositive(lines, RunScoreLineKind.BossesDefeated, bosses, bosses * RunScoreTuning.PointsPerBossDefeated);
        AddVictoryLines(lines, outcome, performance);
        AddMasteryLines(lines, performance, build);
        return lines;
    }

    private static void AddVictoryLines(List<RunScoreLine> lines, RunOutcome outcome, RunPerformance performance)
    {
        int hullPercent = HullIntegrityPercent(performance);
        if (!outcome.Victory)
        {
            return;
        }

        lines.Add(new RunScoreLine(RunScoreLineKind.VictoryClear, 1, RunScoreTuning.VictoryBonus));
        int hullPoints = (int)Math.Round(hullPercent * (double)RunScoreTuning.MaxHullIntegrityBonus / PercentBase);
        AddIfPositive(lines, RunScoreLineKind.HullIntegrity, hullPercent, hullPoints);
    }

    private static void AddMasteryLines(List<RunScoreLine> lines, RunPerformance performance, RunBuildSummary build)
    {
        AddIfPositive(lines, RunScoreLineKind.RelicHoard, build.RelicIds.Count, build.RelicIds.Count * RunScoreTuning.PointsPerRelic);
        AddIfPositive(lines, RunScoreLineKind.CardUpgrades, performance.UpgradedCards, performance.UpgradedCards * RunScoreTuning.PointsPerUpgradedCard);
        AddIfPositive(lines, RunScoreLineKind.CardEnchantments, performance.EnchantedCards, performance.EnchantedCards * RunScoreTuning.PointsPerEnchantedCard);
        AddIfPositive(lines, RunScoreLineKind.EquippedGear, performance.EquippedGearCount, performance.EquippedGearCount * RunScoreTuning.PointsPerEquippedGear);
        AddIfPositive(lines, RunScoreLineKind.SalvageReserve, performance.FinalSalvage, performance.FinalSalvage / RunScoreTuning.SalvagePerPoint);
    }

    private static List<RunScoreFeat> BuildFeats(
        RunIdentity identity,
        RunOutcome outcome,
        RunPerformance performance,
        RunBuildSummary build)
    {
        var feats = new List<RunScoreFeat>();
        AddFeatIf(feats, outcome.Victory && identity.BreachDepth == BreachDepthModifiers.MaxBreachDepth, RunScoreFeatKind.ApexDepthClear, RunScoreTuning.ApexDepthClearBonus);
        AddFeatIf(feats, outcome.Victory && performance.RemainingHp == performance.MaxHp, RunScoreFeatKind.UnbrokenHull, RunScoreTuning.UnbrokenHullBonus);
        AddFeatIf(feats, outcome.ElitesDefeated >= RunScoreTuning.EliteHunterThreshold, RunScoreFeatKind.EliteHunter, RunScoreTuning.EliteHunterBonus);
        AddFeatIf(feats, outcome.Victory && performance.DeckSize <= RunScoreTuning.LeanDoctrineMaxDeckSize, RunScoreFeatKind.LeanDoctrine, RunScoreTuning.LeanDoctrineBonus);
        AddFeatIf(feats, build.RelicIds.Count >= RunScoreTuning.RelicSovereignThreshold, RunScoreFeatKind.RelicSovereign, RunScoreTuning.RelicSovereignBonus);
        AddFeatIf(feats, (performance.UpgradedCards + performance.EnchantedCards) >= RunScoreTuning.MasterForgedThreshold, RunScoreFeatKind.MasterForged, RunScoreTuning.MasterForgedBonus);
        AddFeatIf(feats, outcome.Victory && identity.Mode == BattleModeKind.RealtimeBlitz, RunScoreFeatKind.BlitzCommander, RunScoreTuning.BlitzCommanderBonus);
        AddFeatIf(feats, performance.FinalSalvage >= RunScoreTuning.VaultTycoonThreshold, RunScoreFeatKind.VaultTycoon, RunScoreTuning.VaultTycoonBonus);
        return feats;
    }

    private static void AddIfPositive(List<RunScoreLine> lines, RunScoreLineKind kind, int count, int points)
    {
        if (points > 0)
        {
            lines.Add(new RunScoreLine(kind, count, points));
        }
    }

    private static void AddFeatIf(List<RunScoreFeat> feats, bool earned, RunScoreFeatKind kind, int points)
    {
        if (earned)
        {
            feats.Add(new RunScoreFeat(kind, points));
        }
    }
}
