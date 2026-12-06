using AstralBreach.Application.Ports;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// Progress no quick run reaches, made from the player's real progress through Domain/Application:
/// a won expedition takes a whole run of three acts.
/// </summary>
internal static class TitleSnapshots
{
    private static readonly CommanderDefId Selene = new("selene");
    private static readonly CommanderDefId Solarius = new("solarius");
    private static readonly Guid LatestStamp = new("b2000000-0000-4000-8000-000000000001");
    private static readonly Guid SeleneStamp = new("b2000000-0000-4000-8000-000000000002");
    private static readonly Guid SolariusStamp = new("b2000000-0000-4000-8000-000000000003");

    /// <summary>
    /// Two expeditions won before the latest of <paramref name="meta"/>'s: Selene's in Real-Time Blitz at breach depth 3
    /// and Solarius's in Tactical Clash at depth 1.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="meta"/> holds no expedition.</exception>
    public static MetaSnapshot TwoVictories(MetaSnapshot meta, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(catalog);
        RunHistorySnapshot latest = meta.RecentRuns.Count > 0
            ? meta.RecentRuns[0]
            : throw new ArgumentException("The progress holds no expedition to keep.", nameof(meta));

        int lastAct = RuleFigures.Current.Run.LastAct;
        RecordedRunInput solariusWin = WonInput(
            catalog,
            new WonRunSpec(Solarius, SolariusStamp, BattleModeKind.TacticalClash, BreachDepth: 1, Seed: 31337UL),
            new RunOutcomeInput(Victory: true, lastAct, BattlesWon: 13, ElitesDefeated: 3, FloorsCleared: 19),
            new DateTimeOffset(2026, 10, 20, 9, 0, 0, TimeSpan.Zero));
        RecordedRunInput seleneWin = WonInput(
            catalog,
            new WonRunSpec(Selene, SeleneStamp, BattleModeKind.RealtimeBlitz, BreachDepth: 3, Seed: 777UL),
            new RunOutcomeInput(Victory: true, lastAct, BattlesWon: 15, ElitesDefeated: 4, FloorsCleared: 21),
            new DateTimeOffset(2026, 10, 27, 9, 0, 0, TimeSpan.Zero));

        MetaProgression progression = MetaProgression.UnsavedFromRuns(
            catalog,
            [solariusWin, seleneWin, ToInput(latest, LatestStamp)]);
        return progression.GetSnapshot() with { Cosmetics = meta.Cosmetics };
    }

    private static RecordedRunInput WonInput(
        IContentCatalog catalog,
        WonRunSpec spec,
        RunOutcomeInput outcome,
        DateTimeOffset completedAt)
    {
        CommanderDefinition commander = catalog.GetCommander(spec.CommanderId);
        int maxHp = catalog.GetUnit(commander.UnitDefId).BaseStats.MaxHp;
        var perf = new RunPerformanceInput(
            RemainingHp: maxHp - 10,
            MaxHp: maxHp,
            FinalSalvage: 140,
            DeckSize: commander.StartingKit.DeckCardIds.Count,
            UpgradedCards: 3,
            EnchantedCards: 1,
            EquippedGearCount: 2);
        return new RecordedRunInput(
            spec.Seed,
            spec.Stamp,
            commander.Id,
            spec.Mode,
            spec.BreachDepth,
            new RecordedRunDetailsInput(
                outcome,
                perf,
                new RunBuildSnapshot([commander.StartingKit.RelicId], commander.StartingKit.DeckCardIds),
                completedAt));
    }

    private static RecordedRunInput ToInput(RunHistorySnapshot run, Guid stamp)
    {
        RunPerformanceSnapshot perf = run.Telemetry.Performance;
        return new RecordedRunInput(
            run.Settings.Seed,
            stamp,
            run.CommanderId,
            run.Settings.Mode,
            run.Settings.BreachDepth,
            new RecordedRunDetailsInput(
                new RunOutcomeInput(
                    run.Outcome.Victory,
                    run.Outcome.ActReached,
                    run.Outcome.BattlesWon,
                    run.Outcome.ElitesDefeated,
                    run.Outcome.FloorsCleared),
                new RunPerformanceInput(
                    perf.Hull.RemainingHp,
                    perf.Hull.MaxHp,
                    perf.FinalSalvage,
                    perf.DeckSize,
                    perf.UpgradedCards,
                    perf.EnchantedCards,
                    perf.EquippedGearCount),
                run.Telemetry.Build,
                run.CompletedAtUtc));
    }

    private sealed record WonRunSpec(
        CommanderDefId CommanderId,
        Guid Stamp,
        BattleModeKind Mode,
        int BreachDepth,
        ulong Seed);
}
