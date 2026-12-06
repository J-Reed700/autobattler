using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>Builds lifetime <see cref="LeaderboardAnalyticsSnapshot"/> data directly from Domain records.</summary>
internal static class MetaAnalyticsSnapshotBuilder
{
    private static readonly ImmutableArray<BattleModeKind> Modes =
        [BattleModeKind.TacticalClash, BattleModeKind.RealtimeBlitz];

    public static LeaderboardAnalyticsSnapshot Build(MetaProfile profile, IContentCatalog catalog)
    {
        CareerRecordsSnapshot milestones = MapCareerRecords(profile, profile.CareerRecords, catalog);
        ModeStandingSnapshot[] modes = [.. Modes.Select(mode => MapMode(mode, profile))];
        return new LeaderboardAnalyticsSnapshot(milestones, modes, profile.LeaderboardGradeCounts());
    }

    private static CareerRecordsSnapshot MapCareerRecords(
        MetaProfile profile,
        CareerRecords records,
        IContentCatalog catalog) => new(
        MapMilestone(profile, records.HighestScore, catalog),
        MapMilestone(profile, records.DeepestVictory, catalog),
        MapMilestone(profile, records.MostElites, catalog),
        MapMilestone(profile, records.CleanestVictory, catalog),
        MapMilestone(profile, records.LeanestVictory, catalog),
        MapMilestone(profile, records.BiggestRelicHoard, catalog),
        MapMilestone(profile, records.HighestSalvage, catalog));

    private static MilestoneRecordSnapshot? MapMilestone(
        MetaProfile profile,
        CareerMilestone? milestone,
        IContentCatalog catalog)
    {
        if (milestone is null)
        {
            return null;
        }

        string commanderName = catalog.GetCommander(milestone.CommanderId).Name;
        RunId? inspectable = profile.HasRecordedRun(milestone.RunId) ? milestone.RunId : null;
        return new MilestoneRecordSnapshot(
            milestone.Value,
            milestone.CommanderId,
            commanderName,
            milestone.BreachDepth,
            inspectable);
    }

    private static ModeStandingSnapshot MapMode(BattleModeKind mode, MetaProfile profile) =>
        profile.ModeRecords.TryGetValue(mode, out ModeRecord? record)
            ? new ModeStandingSnapshot(mode, record.Runs, record.Victories, record.BestScore, record.HighestDepthCleared)
            : new ModeStandingSnapshot(mode, Runs: 0, Victories: 0, BestScore: null, HighestDepthCleared: null);
}
