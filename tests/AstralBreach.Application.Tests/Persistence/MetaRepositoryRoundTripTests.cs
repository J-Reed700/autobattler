using AstralBreach.Application.Ports;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// A meta profile with two recorded runs, saved and loaded back, what loading reports for a missing or damaged file, and
/// that saving over a damaged file replaces it.
/// </summary>
public sealed class MetaRepositoryRoundTripTests : IClassFixture<RealContentFixture>, IDisposable
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CommanderDefId Kaelen = new("kaelen");

    private readonly RealContentFixture _content;
    private readonly TempSaveDirectory _directory = new();
    private readonly MetaProfile _profile;

    public MetaRepositoryRoundTripTests(RealContentFixture content)
    {
        _content = content;
        _profile = TwoRunProfile();
    }

    public void Dispose() => _directory.Dispose();

    private string MetaPath => _directory.PathFor("meta_profile.json");

    [Fact]
    public void AMissingMetaFileIsNotFound()
    {
        Assert.Equal(SaveLoadStatus.NotFound, new JsonMetaRepository(MetaPath).Load(_content.Catalog).Status);
    }

    [Fact]
    public void AnEmptyMetaFileIsCorrupt()
    {
        File.WriteAllText(MetaPath, string.Empty);

        Assert.Equal(SaveLoadStatus.Corrupt, new JsonMetaRepository(MetaPath).Load(_content.Catalog).Status);
    }

    [Fact]
    public void AMetaFileOfInvalidJsonIsCorrupt()
    {
        File.WriteAllText(MetaPath, "{ invalid json !!!");

        Assert.Equal(SaveLoadStatus.Corrupt, new JsonMetaRepository(MetaPath).Load(_content.Catalog).Status);
    }

    [Fact]
    public void SavingOverADamagedFileReplacesIt()
    {
        File.WriteAllText(MetaPath, "{ invalid json !!!");
        var repository = new JsonMetaRepository(MetaPath);

        repository.Save(_profile);

        SaveLoadResult<MetaProfile> reloaded = new JsonMetaRepository(MetaPath).Load(_content.Catalog);
        Assert.True(reloaded.IsLoaded);
        Assert.Equal(_profile.TotalRuns, reloaded.Value!.TotalRuns);
        Assert.Equal(_profile.TotalVictories, reloaded.Value.TotalVictories);
    }

    [Fact]
    public void TheHighestBreachDepthClearedRoundTrips()
    {
        MetaProfile reloaded = SaveAndLoad();

        Assert.Equal(_profile.HighestBreachDepthCleared, reloaded.HighestBreachDepthCleared);
    }

    [Fact]
    public void TheRunAndVictoryTotalsRoundTrip()
    {
        MetaProfile reloaded = SaveAndLoad();

        Assert.Equal(_profile.TotalRuns, reloaded.TotalRuns);
        Assert.Equal(_profile.TotalVictories, reloaded.TotalVictories);
    }

    [Fact]
    public void TheHighestDepthPerCommanderRoundTrips()
    {
        MetaProfile reloaded = SaveAndLoad();

        Assert.Equal(3, reloaded.HighestDepthByCommander[Vaelis]);
    }

    [Fact]
    public void TheRecentRunsRoundTripInOrder()
    {
        MetaProfile reloaded = SaveAndLoad();

        Assert.Equal(2, reloaded.RecentRuns.Count);
        Assert.Equal(_profile.RecentRuns[0], reloaded.RecentRuns[0]);
        Assert.Equal(_profile.RecentRuns[1], reloaded.RecentRuns[1]);
    }

    private MetaProfile SaveAndLoad()
    {
        new JsonMetaRepository(MetaPath).Save(_profile);
        return new JsonMetaRepository(MetaPath).Load(_content.Catalog).Value!;
    }

    private MetaProfile TwoRunProfile()
    {
        var completedAt = new DateTimeOffset(2026, 11, 29, 6, 30, 0, TimeSpan.Zero);
        var vaelisCmd = _content.Catalog.GetCommander(Vaelis);
        var kaelenCmd = _content.Catalog.GetCommander(Kaelen);
        return MetaProfile.Empty
            .RecordRun(RunHistoryEntry.Create(
                new RunIdentity(
                    RunId: RunIds.For(123456UL, Vaelis, TestHelpers.RunStamp),
                    Seed: 123456UL,
                    CommanderId: Vaelis,
                    Mode: BattleModeKind.TacticalClash,
                    BreachDepth: 3),
                new RunOutcome(Victory: true, ActReached: 3, BattlesWon: 11, ElitesDefeated: 2, FloorsCleared: 20),
                new RunPerformance(60, 75, 140, vaelisCmd.StartingKit.DeckCardIds.Count, 2, 1, 2),
                new RunBuildSummary([vabilisRelic(vabilis: vaelisCmd)], vaelisCmd.StartingKit.DeckCardIds),
                completedAtUtc: completedAt), _content.Catalog)
            .RecordRun(RunHistoryEntry.Create(
                new RunIdentity(
                    RunId: RunIds.For(789012UL, Kaelen, TestHelpers.RunStamp),
                    Seed: 789012UL,
                    CommanderId: Kaelen,
                    Mode: BattleModeKind.RealtimeBlitz,
                    BreachDepth: 5),
                new RunOutcome(Victory: false, ActReached: 2, BattlesWon: 5, ElitesDefeated: 1, FloorsCleared: 9),
                new RunPerformance(0, 80, 50, kaelenCmd.StartingKit.DeckCardIds.Count, 1, 0, 0),
                new RunBuildSummary([kaelenCmd.StartingKit.RelicId], kaelenCmd.StartingKit.DeckCardIds),
                completedAtUtc: completedAt.AddHours(1)), _content.Catalog);

        static RelicDefId vabilisRelic(AstralBreach.Domain.Content.CommanderDefinition vabilis) => vabilis.StartingKit.RelicId;
    }
}
