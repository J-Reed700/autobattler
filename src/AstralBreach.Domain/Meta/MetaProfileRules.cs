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
        int recentVictories = profile.RecentRuns.Count(static entry => entry.Victory);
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
            profile.RecentRuns.Select(static entry => entry.RunId).Distinct(StringComparer.Ordinal).Count() == profile.RecentRuns.Count,
            "Saved profile records a run twice.");
    }

    /// <summary>
    /// A history entry is copied from a finished run: its ID names its seed and commander, it reached an act of the run,
    /// a victory beat the last act's boss, and its elites are among its battles won.
    /// </summary>
    private static void CheckEntry(RunHistoryEntry entry)
    {
        UnreachableStateException.ThrowUnless(
            entry.RunId == RunIds.For(entry.Seed, entry.CommanderId),
            $"Saved run history entry '{entry.RunId}' is not named for its seed and commander.");
        RequireBreachDepth(entry.BreachDepth, $"run '{entry.RunId}' was played at breach depth");
        UnreachableStateException.ThrowUnless(
            RunActs.IsAct(entry.ActReached),
            entry.ActReached < RunActs.First
                ? $"Saved run '{entry.RunId}' reached Act {entry.ActReached}; it is never below {RunActs.First}."
                : $"Saved run '{entry.RunId}' reached Act {entry.ActReached}; it is never above {RunActs.Total}.");
        UnreachableStateException.ThrowUnless(
            !entry.Victory || RunActs.IsLast(entry.ActReached),
            $"Saved run '{entry.RunId}' was won in Act {entry.ActReached}; a run is won by beating Act {RunActs.Total}.");
        RequireAtLeast(entry.BattlesWon, 0, $"run '{entry.RunId}' has battles won");
        RequireAtLeast(entry.ElitesDefeated, 0, $"run '{entry.RunId}' has elites defeated");
        UnreachableStateException.ThrowUnless(
            entry.ElitesDefeated <= entry.BattlesWon,
            $"Saved run '{entry.RunId}' defeated {entry.ElitesDefeated} elites in {entry.BattlesWon} battles won; every elite defeated is a battle won.");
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
        foreach (RunHistoryEntry victory in profile.RecentRuns.Where(static entry => entry.Victory))
        {
            UnreachableStateException.ThrowUnless(
                profile.HighestDepthByCommander.TryGetValue(victory.CommanderId, out int highest),
                $"Saved run '{victory.RunId}' was won, but {victory.CommanderId} has no depth cleared.");
            UnreachableStateException.ThrowUnless(
                highest >= victory.BreachDepth,
                $"Saved run '{victory.RunId}' was won at breach depth {victory.BreachDepth}, deeper than {victory.CommanderId} has cleared, {highest}.");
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
            $"Saved {what} {depth}; a run is played at breach depth {BreachDepthModifiers.MinBreachDepth} to {BreachDepthModifiers.MaxBreachDepth}.");

    private static void RequireAtLeast(int value, int least, string what) =>
        UnreachableStateException.ThrowUnless(value >= least, $"Saved {what} {value}; it is never below {least}.");
}
