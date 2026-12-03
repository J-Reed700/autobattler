using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Golden master for whole runs: every commander, autopiloted from the first map node to victory or defeat,
/// once per mode. Regenerate with ASTRAL_UPDATE_GOLDEN=1 only when a behavior change is intended.
/// </summary>
public sealed class RunGoldenMasterTests
{
    private static readonly ImmutableArray<(ulong Seed, BattleModeKind Mode)> Runs =
    [
        (0x5EED1001UL, BattleModeKind.TacticalClash),
        (0x5EED2002UL, BattleModeKind.RealtimeBlitz)
    ];

    [Fact]
    public void EveryCommanderRunPlaysOutAsRecorded()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var lines = new List<string>();
        int runIndex = 0;

        foreach (CommanderDefinition commander in catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal))
        {
            foreach ((ulong seed, BattleModeKind mode) in Runs)
            {
                var request = new NewRunRequest(commander.Id, mode, Seed: seed, BreachDepth: 0);
                RunSession session = TestHelpers.StartRun(request, catalog, new BattleFactory(catalog), new InMemoryRunRepository());
                lines.Add(string.Create(CultureInfo.InvariantCulture, $"=== run {commander.Id} {mode} seed={seed:X16}"));
                lines.AddRange(RunAutopilot.Play(session, rotationOffset: runIndex++));
            }
        }

        GoldenFile.AssertMatches("AstralBreach.Application.Tests", "runs", lines);
    }
}
