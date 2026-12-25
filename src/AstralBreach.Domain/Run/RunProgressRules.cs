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
        CheckIdentity(memento.Identity, memento.Position.ActNumber, map);
        CheckHealth(memento.Resources);
        CheckCounters(memento);
    }

    /// <summary>
    /// <see cref="RunAggregate.StartNew"/> names the run after its seed, commander and stamp and starts it in Act 1; each boss
    /// takes it one act on, to <see cref="RunActs.Total"/>, and the map is replaced with each act.
    /// </summary>
    private static void CheckIdentity(RunIdentity identity, int actNumber, ActMap map)
    {
        UnreachableStateException.ThrowUnless(
            identity.IsNamedForSeedAndCommander,
            $"Saved run ID '{identity.RunId}' is not the ID of a run with its seed and commander.");
        UnreachableStateException.ThrowUnless(
            Enum.IsDefined(identity.Mode),
            $"Saved run has undefined battle mode '{identity.Mode}'.");
        UnreachableStateException.ThrowUnless(
            RunActs.IsAct(actNumber),
            $"Saved run is in Act {actNumber}; {RunActs.PlayedRange}.");
        UnreachableStateException.ThrowUnless(
            map.ActNumber == actNumber,
            $"Saved map is for Act {map.ActNumber} but the run is in Act {actNumber}.");
    }

    /// <summary>
    /// Max HP never drops below <see cref="RunResources.MinimumMaxHp"/>, HP never rises above max HP, and a run whose HP
    /// reaches zero is lost, and a lost run has no save.
    /// </summary>
    private static void CheckHealth(RunResources resources)
    {
        RequireAtLeast(resources.MaxHp, RunResources.MinimumMaxHp, "max HP");
        RequireAtLeast(resources.CurrentHp, 1, "HP");
        UnreachableStateException.ThrowUnless(
            resources.CurrentHp <= resources.MaxHp,
            $"Saved run has {resources.CurrentHp} HP of {resources.MaxHp}; HP never rises above max HP.");
    }

    /// <summary>
    /// Salvage is never spent past zero and the counters only count up; elites are battles too. A run is started only at
    /// a breach depth it can be played at, and the rare-card pity offset moves between its reset value and its cap.
    /// </summary>
    private static void CheckCounters(RunMemento memento)
    {
        RunProgress progress = memento.Progress;
        RequireAtLeast(memento.Resources.Salvage, 0, "Salvage");
        RequireAtLeast(progress.StepCounter, 0, "step counter");
        RequireAtLeast(progress.BattlesWon, 0, "battles won");
        RequireAtLeast(progress.ElitesDefeated, 0, "elites defeated");
        UnreachableStateException.ThrowUnless(
            progress.ElitesDefeated <= progress.BattlesWon,
            $"Saved run has defeated {progress.ElitesDefeated} elites in {progress.BattlesWon} battles won; every elite defeated is a battle won.");
        UnreachableStateException.ThrowUnless(
            BreachDepthModifiers.IsBreachDepth(memento.Identity.BreachDepth),
            $"Saved run has breach depth {memento.Identity.BreachDepth}; {BreachDepthModifiers.PlayedRange}.");
        RequireWithin(memento.Offers.RarePityOffset, CardOfferHistory.InitialRarePityOffset, CardOfferHistory.MaxRarePityOffset, "rare pity offset");
    }

    private static void RequireWithin(int value, int least, int most, string name)
    {
        RequireAtLeast(value, least, name);
        UnreachableStateException.ThrowUnless(value <= most, $"Saved run has {name} {value}; it is never above {most}.");
    }

    private static void RequireAtLeast(int value, int least, string name) =>
        UnreachableStateException.ThrowUnless(value >= least, $"Saved run has {name} {value}; it is never below {least}.");
}
