using AstralBreach.Application.Ports;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Leaderboard;

/// <summary>Deterministic empty and populated meta snapshots for the Leaderboard golden scene built through Domain/Application.</summary>
internal static class LeaderboardSnapshots
{
    private static readonly DateTimeOffset BaseTime = new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid VaelisStamp = new("a1000000-0000-4000-8000-000000000005");
    private static readonly Guid SeleneStamp = new("a1000000-0000-4000-8000-000000000003");
    private static readonly Guid KaelenStamp = new("a1000000-0000-4000-8000-000000000002");
    private static readonly Guid VexiaStamp = new("a1000000-0000-4000-8000-000000000001");

    public static MetaSnapshot Empty(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return MetaProgression.Unsaved(catalog).GetSnapshot();
    }

    public static MetaSnapshot Populated(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        // Recorded oldest to newest so MetaProfile.RecentRuns ends up newest first (vaelis, selene, kaelen, vexia).
        RecordedRunInput[] runs =
        [
            RunInput(catalog, new("vexia", VexiaStamp, 1001UL, BattleModeKind.TacticalClash, 1, Victory: false), BaseTime.AddHours(-12), new(1, 0, 65, 1, 0)),
            RunInput(catalog, new("kaelen", KaelenStamp, 2002UL, BattleModeKind.RealtimeBlitz, 2, Victory: true), BaseTime.AddHours(-8), new(2, 20, 120, 2, 1)),
            RunInput(catalog, new("selene", SeleneStamp, 3003UL, BattleModeKind.TacticalClash, 3, Victory: true), BaseTime.AddHours(-4), new(3, 12, 185, 4, 1)),
            RunInput(catalog, new("vaelis", VaelisStamp, 5005UL, BattleModeKind.RealtimeBlitz, 5, Victory: true), BaseTime.AddHours(-1), new(5, 0, 310, 5, 2))
        ];

        return MetaProgression.UnsavedFromRuns(catalog, runs).GetSnapshot();
    }

    public static RunId SeleneRunId(MetaSnapshot populated)
    {
        ArgumentNullException.ThrowIfNull(populated);
        return populated.Leaderboard.Single(static entry => entry.Run.CommanderId.Value == "selene").Run.Settings.RunId;
    }

    private static RecordedRunInput RunInput(
        IContentCatalog catalog,
        RunSpec spec,
        DateTimeOffset completedAt,
        RunTuning tuning)
    {
        CommanderDefinition cmd = catalog.GetCommander(new CommanderDefId(spec.CommanderKey));
        int maxHp = catalog.GetUnit(cmd.UnitDefId).BaseStats.MaxHp;
        var outcome = spec.Victory
            ? new RunOutcomeSnapshot(true, RuleFigures.Current.Run.LastAct, 12 + spec.Depth, 2 + (spec.Depth / 2), 18 + (spec.Depth / 2))
            : new RunOutcomeSnapshot(false, 2, 6, 1, 10);
        RelicDefId[] relics =
        [
            cmd.StartingKit.RelicId,
            .. catalog.Relics.Values
                .Where(r => r.Id != cmd.StartingKit.RelicId)
                .OrderBy(static r => r.Id.Value, StringComparer.Ordinal)
                .Take(tuning.ExtraRelics)
                .Select(static r => r.Id)
        ];
        var perf = new RunPerformanceInput(
            RemainingHp: spec.Victory ? maxHp - tuning.HullLost : 0,
            MaxHp: maxHp,
            FinalSalvage: tuning.Salvage,
            DeckSize: cmd.StartingKit.DeckCardIds.Count,
            UpgradedCards: tuning.Upgrades,
            EnchantedCards: tuning.Enchants,
            EquippedGearCount: tuning.Upgrades);

        return new RecordedRunInput(
            spec.Seed,
            spec.Stamp,
            cmd.Id,
            spec.Mode,
            spec.Depth,
            new RecordedRunDetailsInput(outcome, perf, new RunBuildSnapshot(relics, cmd.StartingKit.DeckCardIds), completedAt));
    }

    private sealed record RunSpec(
        string CommanderKey,
        Guid Stamp,
        ulong Seed,
        BattleModeKind Mode,
        int Depth,
        bool Victory);

    private sealed record RunTuning(
        int ExtraRelics,
        int HullLost,
        int Salvage,
        int Upgrades,
        int Enchants);
}
