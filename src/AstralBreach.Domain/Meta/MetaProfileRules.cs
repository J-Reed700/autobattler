using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// What a restored <see cref="MetaProfile"/> is checked against: every rule is one that recording runs
/// (<see cref="MetaProfile.RecordRun"/>) and dressing commanders keep, so a damaged or hand-edited profile is refused
/// instead of showing records no player could have.
/// </summary>
internal static class MetaProfileRules
{
    /// <exception cref="UnreachableStateException">The profile breaks one of the rules.</exception>
    public static void Check(MetaProfile profile, IContentDefinitions content)
    {
        CheckTotals(profile);
        foreach (RunHistoryEntry entry in profile.RecentRuns)
        {
            CheckEntry(entry);
        }

        CheckDepths(profile);
        CheckCosmetics(profile, content);
    }

    /// <summary>
    /// Each recorded run counts once in the totals, a victory in both; the history keeps the latest
    /// <see cref="MetaProfile.MaxRecentRuns"/> and never records a run twice.
    /// </summary>
    private static void CheckTotals(MetaProfile profile)
    {
        int recentVictories = profile.RecentRuns.Count(static entry => entry.Outcome.Victory);
        int recentDefeats = profile.RecentRuns.Count - recentVictories;
        UnreachableStateException.ThrowUnless(
            profile.RecentRuns.Count <= MetaProfile.MaxRecentRuns,
            $"Saved profile has {profile.RecentRuns.Count} recent runs; it keeps the latest {MetaProfile.MaxRecentRuns}.");
        UnreachableStateException.ThrowUnless(
            profile.TotalVictories >= recentVictories,
            $"Saved profile counts {profile.TotalVictories} victories but recent runs hold {recentVictories}.");
        UnreachableStateException.ThrowUnless(
            profile.TotalRuns - profile.TotalVictories >= recentDefeats,
            $"Saved profile counts {profile.TotalRuns} runs and {profile.TotalVictories} victories but recent runs hold {recentDefeats} defeats.");
        UnreachableStateException.ThrowUnless(
            profile.RecentRuns.Select(static entry => entry.Identity.RunId).Distinct(StringComparer.Ordinal).Count() == profile.RecentRuns.Count,
            "Saved profile records a run twice.");
    }

    /// <summary>
    /// A history entry is copied from a finished run: its ID names its seed and commander, it reached an act of the run,
    /// a victory beat the last act's boss, and its elites are among its battles won.
    /// </summary>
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
            !outcome.Victory || RunActs.IsLast(outcome.ActReached),
            $"Saved run '{run.RunId}' was won in Act {outcome.ActReached}; a run is won by beating Act {RunActs.Total}.");
        RequireAtLeast(outcome.BattlesWon, 0, $"run '{run.RunId}' has battles won");
        RequireAtLeast(outcome.ElitesDefeated, 0, $"run '{run.RunId}' has elites defeated");
        UnreachableStateException.ThrowUnless(
            outcome.ElitesDefeated <= outcome.BattlesWon,
            $"Saved run '{run.RunId}' defeated {outcome.ElitesDefeated} elites in {outcome.BattlesWon} battles won; every elite defeated is a battle won.");
    }

    /// <summary>
    /// A commander's highest depth is set by its victories alone and never lowered, so every commander with a depth has
    /// won at least once, and no recent victory is deeper than its commander's highest.
    /// </summary>
    private static void CheckDepths(MetaProfile profile)
    {
        foreach ((CommanderDefId commanderId, int depth) in profile.HighestDepthByCommander)
        {
            RequireBreachDepth(depth, $"profile has {commanderId} cleared to breach depth");
        }

        UnreachableStateException.ThrowUnless(
            profile.HighestDepthByCommander.Count <= profile.TotalVictories,
            $"Saved profile has depths cleared for {profile.HighestDepthByCommander.Count} commanders in {profile.TotalVictories} victories.");
        foreach (RunIdentity won in profile.RecentRuns.Where(static entry => entry.Outcome.Victory).Select(static entry => entry.Identity))
        {
            UnreachableStateException.ThrowUnless(
                profile.HighestDepthByCommander.TryGetValue(won.CommanderId, out int highest),
                $"Saved run '{won.RunId}' was won, but {won.CommanderId} has no depth cleared.");
            UnreachableStateException.ThrowUnless(
                highest >= won.BreachDepth,
                $"Saved run '{won.RunId}' was won at breach depth {won.BreachDepth}, deeper than {won.CommanderId} has cleared, {highest}.");
        }
    }

    /// <summary>
    /// A cosmetic is unlocked once and must be unlocked before it is worn, in the slot it is made for; emptying a
    /// commander's last slot removes the commander's entry. A cosmetic the content no longer defines is left to
    /// <see cref="MetaProfileContentReferences"/>.
    /// </summary>
    private static void CheckCosmetics(MetaProfile profile, IContentDefinitions content)
    {
        UnreachableStateException.ThrowUnless(
            profile.UnlockedCosmeticIds.Distinct().Count() == profile.UnlockedCosmeticIds.Count,
            "Saved profile unlocks a cosmetic twice.");
        foreach ((CommanderDefId commanderId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> slots) in profile.EquippedCosmeticsByCommander)
        {
            UnreachableStateException.ThrowUnless(slots.Count > 0, $"Saved profile has {commanderId} wearing nothing, yet listed.");
            foreach ((CosmeticSlot slot, CosmeticDefId cosmeticId) in slots)
            {
                UnreachableStateException.ThrowUnless(
                    profile.IsCosmeticUnlocked(cosmeticId),
                    $"Saved profile has {commanderId} wearing {cosmeticId}, which it hasn't unlocked.");
                UnreachableStateException.ThrowUnless(
                    !content.Cosmetics.TryGetValue(cosmeticId, out HeroCosmeticDefinition? cosmetic) || cosmetic.Slot == slot,
                    $"Saved profile has {commanderId} wearing {cosmeticId} in its {slot} slot, but it is made for the {cosmetic?.Slot} slot.");
            }
        }
    }

    private static void RequireBreachDepth(int depth, string what) =>
        UnreachableStateException.ThrowUnless(
            BreachDepthModifiers.IsBreachDepth(depth),
            $"Saved {what} {depth}; {BreachDepthModifiers.PlayedRange}.");

    private static void RequireAtLeast(int value, int least, string what) =>
        UnreachableStateException.ThrowUnless(value >= least, $"Saved {what} {value}; it is never below {least}.");
}
