using System.Diagnostics;
using System.Globalization;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Infrastructure.Catalogs;
using Xunit.Abstractions;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>
/// A restore rule that refuses a state real play reaches makes a player's save Corrupt. This plays seeded runs for every
/// commander, in both modes, at every Breach Depth (<see cref="SweepPlan"/>), plus one run on <see cref="PushoverContent"/>
/// that wins, so a won run's saves are reached whatever the shipped fights' difficulty is, and restores every save they
/// write, run and meta. It asserts its own reach, so a change that stops it reaching a state fails it too. It is sized to run with
/// every test pass: its 78 runs write about 2,700 run saves and 160 meta saves, restored in 6 to 10 s on a loaded
/// 14-core machine, and it prints its counts and time so a slower sweep shows.
/// </summary>
public sealed class SaveSweepTests(ITestOutputHelper output)
{
    [Fact]
    public void EverySavePlayWritesRestoresToTheStateThatWroteIt()
    {
        var clock = Stopwatch.StartNew();
        JsonContentCatalog catalog = GeneratedSaveSet.Catalog;
        (IReadOnlyList<SweepRun> Runs, JsonContentCatalog Content)[] players =
        [
            .. SweepPlan.ByPlayer(catalog).Select(runs => (runs, catalog)),
            (SweepPlan.WonRun(), PushoverContent.Load()),
        ];
        var reach = new SweepReach();
        using (var scratch = new TempSaveDirectory())
        {
            Parallel.For(0, players.Length, player =>
            {
                string directory = Directory.CreateDirectory(scratch.PathFor($"player_{player}")).FullName;
                new SweepPlayer(players[player].Runs, players[player].Content, reach).Play(directory);
            });
        }

        output.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"{players.Sum(static player => player.Runs.Count)} runs, {reach.RunSaves} run saves and {reach.MetaSaves} meta saves restored in {clock.Elapsed.TotalSeconds:F1} s"));
        output.WriteLine(reach.Describe());
        Assert.Equal(SweepReach.LegalPhasesOnNodes.Order(StringComparer.Ordinal), reach.PhasesOnNodes);
        Assert.Empty(reach.MissingMilestones);
    }
}
