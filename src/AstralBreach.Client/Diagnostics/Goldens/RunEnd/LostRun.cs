using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.RunEnd;

/// <summary>
/// The finished run a run-end golden shows: the seeded run walked past the first act's boss, its first boss relic
/// claimed, and on into the second act, where its commander sits out the first battle on the way, playing no card,
/// until the battle is lost; then completed as GameApp completes it. The lost battle is logged as the battle screen
/// logs it, so the golden hands the run-end screen the killing blow and the latest blows to the commander GameApp hands
/// it. Nothing changes a finished run, so every entry gives the same session.
/// </summary>
internal sealed class LostRun : IRoomEntrance
{
    // A pulse sat out ends in a few hundred ticks; this many steps means the battle stopped ending.
    private const int MaxSteps = 5000;
    private const int TicksPerStep = 10;

    private readonly RunSession _run;

    private LostRun(RunSession run, MetaProgression meta, CombatLogBook log)
    {
        _run = run;
        Meta = meta;
        KillingBlowSummary = log.KillingBlowSummary;
        CommanderBlows = [.. log.RecentCommanderEvents];
    }

    /// <summary>The player's progression, which collected the trophy the first act's boss dropped.</summary>
    public MetaProgression Meta { get; }

    /// <summary>The blow that killed the commander, as the battle screen's log words it.</summary>
    public string? KillingBlowSummary { get; }

    /// <summary>The latest blows to the commander, oldest first, as the battle screen's log words them.</summary>
    public IReadOnlyList<string> CommanderBlows { get; }

    /// <summary>Plays the seeded run to its loss in the second act.</summary>
    /// <exception cref="InvalidOperationException">The walk failed, or the battle sat out wasn't lost.</exception>
    public static LostRun Play(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        RoomEntrance transition = RoomEntrance.Walk(catalog, MapNodeType.Boss).AfterWinning();
        RunSession run = transition.Enter();
        RelicDefId firstRelic = run.GetSnapshot().PhaseState.PendingActTransition?.RelicChoices[0]
            ?? throw new InvalidOperationException("The boss's win led to no act transition.");
        RoomRequire.Succeeded(run.ClaimActTransitionRelic(firstRelic), "claiming the first boss relic");
        RoomRequire.Succeeded(run.ProceedToNextAct(), "advancing to the second act");
        BattleSession battle = RoomPassage.ToNextBattle(run, transition.Meta);
        var log = new CombatLogBook();
        SitOut(battle, catalog, log);
        RoomRequire.Succeeded(BattleCompleter.CompleteActiveBattle(run, transition.Meta), "completing the lost battle");
        return new LostRun(run, transition.Meta, log);
    }

    /// <summary>The finished run, as it stands on the run-end screen.</summary>
    public RunSession Enter() => _run;

    // The battle as the battle screen plays it with no card played: opened, its log reset, then pulse after pulse run
    // to their ends, every event logged with the battle as it left it.
    private static void SitOut(BattleSession battle, IContentCatalog catalog, CombatLogBook log)
    {
        _ = battle.DrainVisualEvents();
        log.Reset(catalog, battle.GetSnapshot());
        for (int step = 0; battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress; step++)
        {
            if (step > MaxSteps)
            {
                throw new InvalidOperationException($"The battle sat out ran more than {MaxSteps} steps.");
            }

            CommandResult result = battle.GetSnapshot().Flow.Phase == BattlePhase.ClashPulse
                ? battle.Execute(new AdvanceTicksCommand(TicksPerStep))
                : battle.Execute(new StartClashPulseCommand());
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"The battle sat out refused a step: {result.Error}.");
            }

            log.Record(battle.GetSnapshot(), battle.DrainVisualEvents());
        }

        BattleOutcome outcome = battle.GetSnapshot().Flow.Outcome;
        if (outcome != BattleOutcome.Defeat)
        {
            throw new InvalidOperationException($"The battle sat out ended in {outcome}, not a defeat.");
        }
    }
}
