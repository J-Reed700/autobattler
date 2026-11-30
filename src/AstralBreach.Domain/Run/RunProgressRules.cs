using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>The rules a run's identity, act, health and counters keep; see <see cref="RunRestoreRules"/>.</summary>
internal static class RunProgressRules
{
    /// <exception cref="UnreachableStateException">The memento breaks one of the rules.</exception>
    public static void Check(RunMemento memento, ActMap map)
    {
        CheckIdentity(memento, map);
        CheckHealth(memento);
        CheckCounters(memento);
    }

    /// <summary>
    /// <see cref="RunAggregate.StartNew"/> names the run after its seed and commander and starts it in Act 1; each boss
    /// takes it one act on, to <see cref="RunActs.Total"/>, and the map is replaced with each act.
    /// </summary>
    private static void CheckIdentity(RunMemento memento, ActMap map)
    {
        string expectedRunId = RunIds.For(memento.Seed, memento.CommanderId);
        UnreachableStateException.ThrowUnless(
            memento.RunId == expectedRunId,
            $"Saved run ID '{memento.RunId}' is not the ID of a run with its seed and commander, '{expectedRunId}'.");
        RequireWithin(RunActs.IsAct(memento.ActNumber), memento.ActNumber, RunActs.First, RunActs.Total, "act number");
        UnreachableStateException.ThrowUnless(
            map.ActNumber == memento.ActNumber,
            $"Saved map is for Act {map.ActNumber} but the run is in Act {memento.ActNumber}.");
    }

    /// <summary>
    /// Max HP never drops below <see cref="RunResources.MinimumMaxHp"/>, HP never rises above max HP, and a run whose HP
    /// reaches zero is lost, and a lost run has no save.
    /// </summary>
    private static void CheckHealth(RunMemento memento)
    {
        RequireAtLeast(memento.MaxHp, RunResources.MinimumMaxHp, "max HP");
        RequireAtLeast(memento.CurrentHp, 1, "HP");
        UnreachableStateException.ThrowUnless(
            memento.CurrentHp <= memento.MaxHp,
            $"Saved run has {memento.CurrentHp} HP of {memento.MaxHp}; HP never rises above max HP.");
    }

    /// <summary>
    /// Salvage is never spent past zero and the counters only count up; elites are battles too. A run is started only at
    /// a breach depth it can be played at, and the rare-card pity offset moves between its reset value and its cap.
    /// </summary>
    private static void CheckCounters(RunMemento memento)
    {
        RequireAtLeast(memento.Salvage, 0, "Salvage");
        RequireAtLeast(memento.StepCounter, 0, "step counter");
        RequireAtLeast(memento.BattlesWon, 0, "battles won");
        RequireAtLeast(memento.ElitesDefeated, 0, "elites defeated");
        UnreachableStateException.ThrowUnless(
            memento.ElitesDefeated <= memento.BattlesWon,
            $"Saved run has defeated {memento.ElitesDefeated} elites in {memento.BattlesWon} battles won; every elite defeated is a battle won.");
        UnreachableStateException.ThrowUnless(
            BreachDepthModifiers.IsBreachDepth(memento.BreachDepth),
            $"Saved run has breach depth {memento.BreachDepth}; a run is played at breach depth " +
            $"{BreachDepthModifiers.MinBreachDepth} to {BreachDepthModifiers.MaxBreachDepth}.");
        RequireWithin(memento.RarePityOffset, CardOfferHistory.InitialRarePityOffset, CardOfferHistory.MaxRarePityOffset, "rare pity offset");
    }

    private static void RequireWithin(int value, int least, int most, string name) =>
        RequireWithin(value >= least && value <= most, value, least, most, name);

    /// <summary>Refuses <paramref name="value"/> unless <paramref name="within"/>, the rule's test of the range <paramref name="least"/> to <paramref name="most"/>.</summary>
    private static void RequireWithin(bool within, int value, int least, int most, string name) =>
        UnreachableStateException.ThrowUnless(
            within,
            value < least ? $"Saved run has {name} {value}; it is never below {least}." : $"Saved run has {name} {value}; it is never above {most}.");

    private static void RequireAtLeast(int value, int least, string name) =>
        UnreachableStateException.ThrowUnless(value >= least, $"Saved run has {name} {value}; it is never below {least}.");
}
