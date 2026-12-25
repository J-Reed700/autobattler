using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// Fights a battle with the scripted bot and collects its telemetry: in Tactical Clash the bot plays each command phase
/// and starts the clash, pulse after pulse; in Realtime Blitz it plays the opening hand, then plays whenever it has
/// energy as the clock runs.
/// </summary>
internal static class BotBattleRunner
{
    /// <summary>The most pulses a Tactical Clash battle runs before the bot stops.</summary>
    public const int MaxTacticalPulses = 12;

    /// <summary>The tick at which the bot stops a Realtime Blitz battle.</summary>
    public const int MaxBlitzTicks = 1680;

    /// <summary>The ticks the bot lets pass between its looks at a Realtime Blitz battle.</summary>
    public const int BlitzStepTicks = 20;

    /// <summary>The whole energy from which the bot plays during a Realtime Blitz battle.</summary>
    public const int MinBlitzEnergyToPlay = 1;

    // The share of health left is a percentage of the maximum health, which it divides by, so that is at least one.
    private const double Percent = 100.0;
    private const int MinReportedMaxHp = 1;

    private const int MinReportedPulses = 1;

    /// <exception cref="InvalidOperationException">A Realtime Blitz battle stops advancing its clock while still in progress.</exception>
    public static BattleTrialOutcome Run(IContentCatalog catalog, BattleRunRequest request)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(request);
        BattleSession session = new BattleFactory(catalog).CreateBattle(request.ToBattleSetup());

        // The collector starts from the opening board, so the setup's own events are not its to count.
        _ = session.DrainVisualEvents();
        var collector = new BattleTelemetryCollector(session.GetSnapshot());
        CommandPhasePlayer player = PlayerFor(catalog, session);

        switch (request.Mode)
        {
            case BattleModeKind.TacticalClash:
                PlayTacticalClash(session, player, collector);
                break;
            case BattleModeKind.RealtimeBlitz:
                PlayRealtimeBlitz(session, player, collector);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(request), request.Mode, "Unhandled battle mode.");
        }

        collector.Observe(session.DrainVisualEvents());
        return OutcomeOf(session.GetSnapshot(), collector);
    }

    private static CommandPhasePlayer PlayerFor(IContentCatalog catalog, BattleSession session)
    {
        var baseStats = new UnitBaseStats(catalog);
        var zone = new SessionDeployZone(session);
        var deployHexes = new DeployHexChoice(zone, session.Board);
        var targets = new CardTargetChooser(
            new UnitPlacement(catalog, deployHexes),
            new BannerPlacement(zone, deployHexes),
            new AugmentTargeting(catalog, baseStats),
            new OrderTargeting(catalog, baseStats, deployHexes));
        return new CommandPhasePlayer(new PlayPriority(catalog), targets);
    }

    private static void PlayTacticalClash(BattleSession session, CommandPhasePlayer player, BattleTelemetryCollector collector)
    {
        for (int pulse = 0; pulse < MaxTacticalPulses; pulse++)
        {
            BattleSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress)
            {
                break;
            }

            if (snapshot.Flow.Phase == BattlePhase.Command)
            {
                player.Play(session, collector);
                session.Execute(new StartClashPulseCommand());
            }

            session.Execute(new AdvanceTicksCommand(BattlePacing.StandardPulseDurationTicks));
        }
    }

    private static void PlayRealtimeBlitz(BattleSession session, CommandPhasePlayer player, BattleTelemetryCollector collector)
    {
        player.Play(session, collector);

        for (BattleFlowSnapshot flow = session.GetSnapshot().Flow;
             flow.Outcome == BattleOutcome.InProgress && flow.CurrentTick < MaxBlitzTicks;
             flow = session.GetSnapshot().Flow)
        {
            session.Execute(new AdvanceTicksCommand(BlitzStepTicks));
            BattleSnapshot advanced = session.GetSnapshot();
            if (advanced.Flow.Outcome == BattleOutcome.InProgress && advanced.Flow.CurrentTick <= flow.CurrentTick)
            {
                throw new InvalidOperationException(
                    $"The battle is still in progress but did not advance past tick {flow.CurrentTick}, so the Realtime Blitz clock would never run out.");
            }

            if (advanced is { Flow.Outcome: BattleOutcome.InProgress, Resources.WholeEnergy: >= MinBlitzEnergyToPlay })
            {
                player.Play(session, collector);
            }
        }
    }

    // A lost battle reports no health left.
    private static BattleTrialOutcome OutcomeOf(BattleSnapshot final, BattleTelemetryCollector collector)
    {
        bool won = final.Flow.Outcome == BattleOutcome.Victory;
        int hpLeft = won ? final.Commander.CurrentHp : 0;
        int maxHp = Math.Max(MinReportedMaxHp, final.Commander.MaxHp);
        double hpLeftPct = won ? (hpLeft * Percent) / maxHp : 0.0;
        int pulses = Math.Max(MinReportedPulses, final.Flow.Pulse.Number);

        return new BattleTrialOutcome(won, hpLeft, maxHp, hpLeftPct, pulses, collector);
    }
}
