using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Leaderboard;

public sealed class LeaderboardDossierMapperTests
{
    [Fact]
    public void MapsHeaderMetaTelemetryScoreLinesFeatsRelicsAndGroupedDeck()
    {
        LeaderboardEntrySnapshot entry = LeaderboardFilterEngineTests.SampleEntries()[0];

        LeaderboardDossierModel dossier = LeaderboardDossierMapper.Map(entry, ShippedContent.Catalog);

        Assert.Equal(1, dossier.Header.Rank);
        Assert.Equal("VICTORY", dossier.Meta.OutcomeBadge);
        Assert.Equal("REAL-TIME BLITZ", dossier.Meta.ModeBadge);
        Assert.Contains("100%", dossier.Telemetry.Hull, StringComparison.Ordinal);
        Assert.NotEmpty(dossier.Lines);
        Assert.Contains(dossier.Feats, static f => f.Name == "APEX SOVEREIGNTY");
        Assert.Contains(dossier.Feats, static f => f.Name == "UNBROKEN HULL");
        Assert.Single(dossier.Build.Relics);
        Assert.Equal(entry.Run.Telemetry.Build.DeckCardIds.Count, dossier.Build.DeckGroups.Sum(static g => g.Count));
        Assert.Equal(CardType.Unit, dossier.Build.DeckGroups[0].Type);
        Assert.Contains("UNITS", dossier.DeckSummary, StringComparison.Ordinal);
    }

    [Fact]
    public void MapsRecentUnrankedRunWithExplicitNullRank()
    {
        RunHistorySnapshot run = LeaderboardFilterEngineTests.SampleMeta().RecentRuns[0];

        LeaderboardDossierModel dossier = LeaderboardDossierMapper.Map(run, overallRank: null, ShippedContent.Catalog);

        Assert.Null(dossier.Header.Rank);
    }
}
