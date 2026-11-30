using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The state a new run starts in: the commander's hull at full HP and starter deck, its starting relic, one rolled
/// stash item, and Salvage to spend, the hull and the Salvage both changed by the breach depth.
/// </summary>
internal static class RunStart
{
    /// <summary>The Salvage a run starts with before its breach depth changes it.</summary>
    public const int StartingSalvage = 80;

    public static RunState State(RunSetup setup, UnitDefinition commanderUnit, ActMap map, RunContent content)
    {
        BreachDepthModifiers depth = setup.DepthModifiers;
        int maxHp = Math.Max(RunResources.MinimumMaxHp, commanderUnit.BaseStats.MaxHp + depth.StartingCommanderMaxHpDelta);
        int salvage = Math.Max(0, StartingSalvage + depth.StartingSalvageDelta);
        return new RunState(
            setup,
            new RunResources(CurrentHp: maxHp, MaxHp: maxHp, Salvage: salvage),
            RunProgress.Fresh,
            RunDeck.Starting(setup.Commander.StarterDeckCardIds),
            RunLoadout.Starting(setup.Commander.StartingRelicId, StartingStash.Roll(setup.Seed, content)),
            CardOfferHistory.Fresh,
            RunPosition.StartOf(map));
    }
}
