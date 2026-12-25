using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>One case per clause in RunProgressRules: a run's identity, act, health and counters.</summary>
public sealed class RunProgressRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("run ID not named for its seed and commander", "Saved run ID 'run-renamed' is not the ID of a run with its seed and commander",
            static () => RestoreFixture.Started().WithIdentity(static identity => identity with { RunId = new RunId("run-renamed") })),
        RestoreCase.OnMap("undefined battle mode", "Saved run has undefined battle mode '99'.",
            static () => RestoreFixture.Started().WithIdentity(static identity => identity with { Mode = (BattleModeKind)99 })),
        RestoreCase.OnMap("act before the first", $"Saved run is in Act {RunActs.First - 1}; {RunActs.PlayedRange}.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { ActNumber = RunActs.First - 1 })),
        RestoreCase.OnMap("act after the last", $"Saved run is in Act {RunActs.Total + 1}; {RunActs.PlayedRange}.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { ActNumber = RunActs.Total + 1 })),
        RestoreCase.OnMap("map of another act", "Saved map is for Act 1 but the run is in Act 2.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { ActNumber = 2 })),
        RestoreCase.OnMap("max HP below the minimum", $"Saved run has max HP {RunResources.MinimumMaxHp - 1}; it is never below {RunResources.MinimumMaxHp}.",
            static () => RestoreFixture.Started().WithResources(static resources => resources with { MaxHp = RunResources.MinimumMaxHp - 1, CurrentHp = 1 })),
        RestoreCase.OnMap("no HP left", "Saved run has HP 0; it is never below 1.",
            static () => RestoreFixture.Started().WithResources(static resources => resources with { CurrentHp = 0 })),
        RestoreCase.OnMap("HP above max HP", "Saved run has 101 HP of 100; HP never rises above max HP.",
            static () => RestoreFixture.Started().WithResources(static resources => resources with { CurrentHp = RestoreFixture.Started().Resources.MaxHp + 1 })),
        RestoreCase.OnMap("negative Salvage", "Saved run has Salvage -1; it is never below 0.",
            static () => RestoreFixture.Started().WithResources(static resources => resources with { Salvage = -1 })),
        RestoreCase.OnMap("negative step counter", "Saved run has step counter -1; it is never below 0.",
            static () => RestoreFixture.Started().WithProgress(static progress => progress with { StepCounter = -1 })),
        RestoreCase.OnMap("negative battles won", "Saved run has battles won -1; it is never below 0.",
            static () => RestoreFixture.Started().WithProgress(static progress => progress with { BattlesWon = -1, ElitesDefeated = -1 })),
        RestoreCase.OnMap("negative elites defeated", "Saved run has elites defeated -1; it is never below 0.",
            static () => RestoreFixture.Started().WithProgress(static progress => progress with { ElitesDefeated = -1 })),
        RestoreCase.OnMap("more elites than battles", "Saved run has defeated 1 elites in 0 battles won; every elite defeated is a battle won.",
            static () => RestoreFixture.Started().WithProgress(static progress => progress with { ElitesDefeated = 1 })),
        RestoreCase.OnMap("breach depth below the lowest", $"Saved run has breach depth {BreachDepthModifiers.MinBreachDepth - 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => RestoreFixture.Started().WithIdentity(static identity => identity with { BreachDepth = BreachDepthModifiers.MinBreachDepth - 1 })),
        RestoreCase.OnMap("breach depth above the highest", $"Saved run has breach depth {BreachDepthModifiers.MaxBreachDepth + 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => RestoreFixture.Started().WithIdentity(static identity => identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth + 1 })),
        RestoreCase.OnMap("rare pity offset below its reset value", $"Saved run has rare pity offset {CardOfferHistory.InitialRarePityOffset - 1}; it is never below {CardOfferHistory.InitialRarePityOffset}.",
            static () => RestoreFixture.Started().WithOffers(static offers => offers with { RarePityOffset = CardOfferHistory.InitialRarePityOffset - 1 })),
        RestoreCase.OnMap("rare pity offset above its cap", $"Saved run has rare pity offset {CardOfferHistory.MaxRarePityOffset + 1}; it is never above {CardOfferHistory.MaxRarePityOffset}.",
            static () => RestoreFixture.Started().WithOffers(static offers => offers with { RarePityOffset = CardOfferHistory.MaxRarePityOffset + 1 }))
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();
}
