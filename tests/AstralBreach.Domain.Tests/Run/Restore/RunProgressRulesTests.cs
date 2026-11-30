using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>One case per clause in RunProgressRules: a run's identity, act, health and counters.</summary>
public sealed class RunProgressRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("run ID not named for its seed and commander", "Saved run ID 'run-renamed' is not the ID of a run with its seed and commander",
            static () => RestoreFixture.Started() with { RunId = "run-renamed" }),
        RestoreCase.OnMap("act before the first", "Saved run has act number 0; it is never below 1.",
            static () => RestoreFixture.Started() with { ActNumber = 0 }),
        RestoreCase.OnMap("act after the last", $"Saved run has act number {RunAggregate.TotalActs + 1}; it is never above {RunAggregate.TotalActs}.",
            static () => RestoreFixture.Started() with { ActNumber = RunAggregate.TotalActs + 1 }),
        RestoreCase.OnMap("map of another act", "Saved map is for Act 1 but the run is in Act 2.",
            static () => RestoreFixture.Started() with { ActNumber = 2 }),
        RestoreCase.OnMap("max HP below the minimum", $"Saved run has max HP {RunAggregate.MinimumMaxHp - 1}; it is never below {RunAggregate.MinimumMaxHp}.",
            static () => RestoreFixture.Started() with { MaxHp = RunAggregate.MinimumMaxHp - 1, CurrentHp = 1 }),
        RestoreCase.OnMap("no HP left", "Saved run has HP 0; it is never below 1.",
            static () => RestoreFixture.Started() with { CurrentHp = 0 }),
        RestoreCase.OnMap("HP above max HP", "Saved run has 101 HP of 100; HP never rises above max HP.",
            static () => RestoreFixture.Started() with { CurrentHp = RestoreFixture.Started().MaxHp + 1 }),
        RestoreCase.OnMap("negative Salvage", "Saved run has Salvage -1; it is never below 0.",
            static () => RestoreFixture.Started() with { Salvage = -1 }),
        RestoreCase.OnMap("negative step counter", "Saved run has step counter -1; it is never below 0.",
            static () => RestoreFixture.Started() with { StepCounter = -1 }),
        RestoreCase.OnMap("negative battles won", "Saved run has battles won -1; it is never below 0.",
            static () => RestoreFixture.Started() with { BattlesWon = -1, ElitesDefeated = -1 }),
        RestoreCase.OnMap("negative elites defeated", "Saved run has elites defeated -1; it is never below 0.",
            static () => RestoreFixture.Started() with { ElitesDefeated = -1 }),
        RestoreCase.OnMap("more elites than battles", "Saved run has defeated 1 elites in 0 battles won; every elite defeated is a battle won.",
            static () => RestoreFixture.Started() with { ElitesDefeated = 1 }),
        RestoreCase.OnMap("breach depth below the lowest", $"Saved run has breach depth {BreachDepthModifiers.MinBreachDepth - 1}; it is never below {BreachDepthModifiers.MinBreachDepth}.",
            static () => RestoreFixture.Started() with { BreachDepth = BreachDepthModifiers.MinBreachDepth - 1 }),
        RestoreCase.OnMap("breach depth above the highest", $"Saved run has breach depth {BreachDepthModifiers.MaxBreachDepth + 1}; it is never above {BreachDepthModifiers.MaxBreachDepth}.",
            static () => RestoreFixture.Started() with { BreachDepth = BreachDepthModifiers.MaxBreachDepth + 1 }),
        RestoreCase.OnMap("rare pity offset below its reset value", $"Saved run has rare pity offset {RunAggregate.InitialRarePityOffset - 1}; it is never below {RunAggregate.InitialRarePityOffset}.",
            static () => RestoreFixture.Started() with { RarePityOffset = RunAggregate.InitialRarePityOffset - 1 }),
        RestoreCase.OnMap("rare pity offset above its cap", $"Saved run has rare pity offset {RunAggregate.MaxRarePityOffset + 1}; it is never above {RunAggregate.MaxRarePityOffset}.",
            static () => RestoreFixture.Started() with { RarePityOffset = RunAggregate.MaxRarePityOffset + 1 })
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();
}
