using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// What a restored <see cref="MetaProfile"/> is checked against: every rule is one that recording runs
/// (<see cref="MetaProfile.RecordRun"/>) and dressing commanders keep, so a damaged or hand-edited profile is refused
/// instead of showing records no player could have, without re-evaluating stored run scores against new tuning.
/// </summary>
internal static class MetaProfileRules
{
    /// <exception cref="UnreachableStateException">The profile breaks one of the rules.</exception>
    public static void Check(
        CareerProgress career,
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        ImmutableDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        CheckRecordedRuns(recordedRuns);
        MetaProfileCareerRules.CheckCareer(career, recordedRuns);
        CheckCosmetics(unlockedCosmeticIds, equippedCosmeticsByCommander, content);
    }

    private static void CheckRecordedRuns(ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        int maxRetained = MetaProfile.MaxRecentRuns + MetaProfile.MaxLeaderboardRuns;
        UnreachableStateException.ThrowUnless(
            recordedRuns.Length <= maxRetained,
            $"Saved profile has {recordedRuns.Length} recorded runs; at most {maxRetained} are kept.");
        UnreachableStateException.ThrowUnless(
            recordedRuns.Select(static entry => entry.Identity.RunId).Distinct().Count() == recordedRuns.Length,
            "Saved profile records a run twice.");

        foreach (RunHistoryEntry entry in recordedRuns)
        {
            CheckEntry(entry);
            CheckPerformance(entry);
            CheckStoredScore(entry.Identity.RunId, entry.Score);
        }

        CheckRetentionWindow(recordedRuns);
    }

    private static void CheckRetentionWindow(ImmutableArray<RunHistoryEntry> recordedRuns)
    {
        HashSet<RunId> topIds = recordedRuns
            .Order(LeaderboardRanker.Instance)
            .Take(MetaProfile.MaxLeaderboardRuns)
            .Select(static entry => entry.Identity.RunId)
            .ToHashSet();

        for (int i = MetaProfile.MaxRecentRuns; i < recordedRuns.Length; i++)
        {
            RunId id = recordedRuns[i].Identity.RunId;
            UnreachableStateException.ThrowUnless(
                topIds.Contains(id),
                $"Saved run '{id}' is neither among the latest {MetaProfile.MaxRecentRuns} nor the top {MetaProfile.MaxLeaderboardRuns}.");
        }
    }

    private static void CheckEntry(RunHistoryEntry entry)
    {
        RunIdentity run = entry.Identity;
        RunOutcome outcome = entry.Outcome;
        UnreachableStateException.ThrowUnless(
            run.IsNamedForSeedAndCommander,
            $"Saved run history entry '{run.RunId}' is not named for its seed and commander.");
        RequireBreachDepth(run.BreachDepth, $"run '{run.RunId}' was played at breach depth");
        UnreachableStateException.ThrowUnless(
            RunActs.IsAct(outcome.ActReached),
            $"Saved run '{run.RunId}' reached Act {outcome.ActReached}; {RunActs.PlayedRange}.");
        UnreachableStateException.ThrowUnless(
            !outcome.Victory || RunActs.CanWinIn(outcome.ActReached),
            $"Saved run '{run.RunId}' was won in Act {outcome.ActReached}; a run is won by beating Act {RunActs.StandardFinal}, Act {RunActs.MythicFinal}, or Act {RunActs.Total}.");
        RequireAtLeast(outcome.BattlesWon, 0, $"run '{run.RunId}' has battles won");
        RequireAtLeast(outcome.ElitesDefeated, 0, $"run '{run.RunId}' has elites defeated");
        UnreachableStateException.ThrowUnless(
            outcome.ElitesDefeated <= outcome.BattlesWon,
            $"Saved run '{run.RunId}' defeated {outcome.ElitesDefeated} elites in {outcome.BattlesWon} battles won; every elite defeated is a battle won.");
        UnreachableStateException.ThrowUnless(
            outcome.FloorsCleared >= outcome.BattlesWon,
            $"Saved run '{run.RunId}' cleared {outcome.FloorsCleared} floors with {outcome.BattlesWon} battles won.");
    }

    private static void CheckPerformance(RunHistoryEntry entry)
    {
        RunId id = entry.Identity.RunId;
        RunPerformance perf = entry.Performance;
        UnreachableStateException.ThrowUnless(perf.MaxHp > 0, $"Saved run '{id}' has non-positive max HP {perf.MaxHp}.");
        if (entry.Outcome.Victory)
        {
            UnreachableStateException.ThrowUnless(
                perf.RemainingHp >= 1 && perf.RemainingHp <= perf.MaxHp,
                $"Saved victory '{id}' has remaining HP {perf.RemainingHp} of {perf.MaxHp}.");
        }
        else
        {
            UnreachableStateException.ThrowUnless(
                perf.RemainingHp == 0,
                $"Saved defeat '{id}' has remaining HP {perf.RemainingHp}; a lost run ends at 0 HP.");
        }

        RequireAtLeast(perf.FinalSalvage, 0, $"run '{id}' has salvage");
        RequireAtLeast(perf.DeckSize, 1, $"run '{id}' has deck size");
        UnreachableStateException.ThrowUnless(
            perf.DeckSize == entry.Build.DeckCardIds.Count,
            $"Saved run '{id}' reports deck size {perf.DeckSize} but lists {entry.Build.DeckCardIds.Count} deck cards.");
        UnreachableStateException.ThrowUnless(
            perf.UpgradedCards >= 0 && perf.UpgradedCards <= perf.DeckSize,
            $"Saved run '{id}' has {perf.UpgradedCards} upgraded cards in a deck of {perf.DeckSize}.");
        UnreachableStateException.ThrowUnless(
            perf.EnchantedCards >= 0 && perf.EnchantedCards <= perf.DeckSize,
            $"Saved run '{id}' has {perf.EnchantedCards} enchanted cards in a deck of {perf.DeckSize}.");
        RequireAtLeast(perf.EquippedGearCount, 0, $"run '{id}' has equipped gear count");
    }

    private static void CheckStoredScore(RunId id, RunScoreBreakdown score)
    {
        RequireAtLeast(score.BaseAndMasteryPoints, 0, $"run '{id}' has base and mastery points");
        RequireAtLeast(score.FeatPoints, 0, $"run '{id}' has feat points");
        RequireAtLeast(score.DepthMultiplierPercent, 1, $"run '{id}' has depth multiplier");
        UnreachableStateException.ThrowUnless(
            RunGrades.IsDefined(score.Grade),
            $"Saved run '{id}' has unknown grade '{score.Grade}'.");

        CheckScoreLines(id, score);
        CheckScoreFeats(id, score);

        int expectedTotal = ((score.BaseAndMasteryPoints + score.FeatPoints) * score.DepthMultiplierPercent) / RunScoreCalculator.PercentBase;
        UnreachableStateException.ThrowUnless(
            score.TotalScore == expectedTotal,
            $"Saved run '{id}' has total score {score.TotalScore}, expected {expectedTotal} from its stored breakdown.");
    }

    private static void CheckScoreLines(RunId id, RunScoreBreakdown score)
    {
        var seen = new HashSet<RunScoreLineKind>();
        int sum = 0;
        foreach (RunScoreLine line in score.Lines)
        {
            UnreachableStateException.ThrowUnless(
                Enum.IsDefined(line.Kind) && seen.Add(line.Kind),
                $"Saved run '{id}' has invalid or duplicate score line '{line.Kind}'.");
            RequireAtLeast(line.Count, 0, $"run '{id}' score line '{line.Kind}' has count");
            RequireAtLeast(line.Points, 1, $"run '{id}' score line '{line.Kind}' has points");
            sum += line.Points;
        }

        UnreachableStateException.ThrowUnless(
            sum == score.BaseAndMasteryPoints,
            $"Saved run '{id}' base and mastery points {score.BaseAndMasteryPoints} do not equal line sum {sum}.");
    }

    private static void CheckScoreFeats(RunId id, RunScoreBreakdown score)
    {
        var seen = new HashSet<RunScoreFeatKind>();
        int sum = 0;
        foreach (RunScoreFeat feat in score.Feats)
        {
            UnreachableStateException.ThrowUnless(
                Enum.IsDefined(feat.Kind) && seen.Add(feat.Kind),
                $"Saved run '{id}' has invalid or duplicate feat '{feat.Kind}'.");
            RequireAtLeast(feat.Points, 1, $"run '{id}' feat '{feat.Kind}' has points");
            sum += feat.Points;
        }

        UnreachableStateException.ThrowUnless(
            sum == score.FeatPoints,
            $"Saved run '{id}' feat points {score.FeatPoints} do not equal feat sum {sum}.");
    }

    private static void CheckCosmetics(
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        UnreachableStateException.ThrowUnless(
            unlockedCosmeticIds.Distinct().Count() == unlockedCosmeticIds.Length,
            "Saved profile unlocks a cosmetic twice.");
        foreach ((CommanderDefId commanderId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> slots) in equippedCosmeticsByCommander)
        {
            UnreachableStateException.ThrowUnless(slots.Count > 0, $"Saved profile has {commanderId} wearing nothing, yet listed.");
            foreach ((CosmeticSlot slot, CosmeticDefId cosmeticId) in slots)
            {
                UnreachableStateException.ThrowUnless(
                    unlockedCosmeticIds.Contains(cosmeticId),
                    $"Saved profile has {commanderId} wearing {cosmeticId}, which it hasn't unlocked.");
                UnreachableStateException.ThrowUnless(
                    !content.Cosmetics.TryGetValue(cosmeticId, out HeroCosmeticDefinition? cosmetic) || cosmetic.Slot == slot,
                    $"Saved profile has {commanderId} wearing {cosmeticId} in its {slot} slot, but it is made for the {cosmetic?.Slot} slot.");
            }
        }
    }

    internal static void RequireBreachDepth(int depth, string what) =>
        UnreachableStateException.ThrowUnless(
            BreachDepthModifiers.IsBreachDepth(depth),
            $"Saved {what} {depth}; {BreachDepthModifiers.PlayedRange}.");

    internal static void RequireAtLeast(int value, int least, string what) =>
        UnreachableStateException.ThrowUnless(value >= least, $"Saved {what} {value}; it is never below {least}.");
}
