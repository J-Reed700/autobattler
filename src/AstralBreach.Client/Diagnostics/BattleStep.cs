using System.Diagnostics.CodeAnalysis;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Fights the battle on the battle screen to its end in either mode, then completes the reward modal.
/// Ticks are advanced by the battle screen itself; the driver only plays cards and presses START CLASH.
/// </summary>
public sealed class BattleStep
{
    // At the driver's time scale an act-one fight resolves in seconds; a minute of wall time means it is stuck.
    private const double BattleTimeoutSeconds = 60.0;

    // Far more command phases than any encounter needs; reaching it means START CLASH stopped ending phases.
    private const int MaxCommandPhases = 60;

    // Realtime energy trickles in every tick, so retrying every few frames keeps the hand flowing cheaply.
    private const int BlitzFramesBetweenPlays = 6;

    private readonly SmokeContext _ctx;
    private readonly BattleCardPlayer _cards;

    public BattleStep(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
        _cards = new BattleCardPlayer(ctx.Screens.Battle, ctx.Probe);
    }

    public async Task RunAsync()
    {
        await _ctx.WaitUntilAsync(() => _ctx.Probe.Battle is not null, "the battle to start");
        BattleSnapshot opening = _ctx.Probe.Battle
            ?? throw new SmokeTestFailure("the battle ended before the driver saw it start");
        int enemies = opening.Battlefield.Units.Count(u => u.Faction == Faction.Enemy);
        _ctx.Step($"battle started: {opening.Flow.Mode}, {enemies} enemies, {opening.Deck.Hand.Count} cards in hand");
        bool isTactical = opening.Flow.Mode switch
        {
            BattleModeKind.TacticalClash => true,
            BattleModeKind.RealtimeBlitz => false,
            _ => throw new ArgumentOutOfRangeException(nameof(opening), opening.Flow.Mode, "Unsupported battle mode.")
        };
        await _ctx.ReachAsync(
            isTactical ? SmokeCheckpoint.TacticalBattle : SmokeCheckpoint.BlitzBattle,
            isTactical ? "battle-tactical" : "battle-blitz");

        int cardsPlayed = isTactical ? await FightTacticalAsync() : await FightBlitzAsync();
        await _ctx.WaitUntilAsync(
            () => _ctx.Screens.Battle.SmokeRewardModalOpen || _ctx.Screens.Current != PrimaryScreen.Battle,
            "the finished battle to show its reward or hand over to the next screen");
        RunSnapshot run = _ctx.Probe.Run;
        _ctx.Step($"battle over after {cardsPlayed} cards played: run phase {run.Phase}, commander HP {run.Commander.CurrentHp}/{run.Commander.MaxHp}");
        await CompleteRewardAsync();
    }

    private async Task<int> FightTacticalAsync()
    {
        SmokeDeadline deadline = SmokeDeadline.After(BattleTimeoutSeconds);
        int cardsPlayed = 0;
        int commandPhases = 0;
        while (TryGetBattleInProgress(out BattleSnapshot? battle))
        {
            if (battle.Flow.Phase == BattlePhase.Command)
            {
                SmokeContext.Require(++commandPhases <= MaxCommandPhases, $"battle still running after {MaxCommandPhases} command phases");
                cardsPlayed += _cards.PlayWhatIsAffordable();
                _ctx.Screens.Battle.SmokeStartClash();
                SmokeContext.Require(
                    !TryGetBattleInProgress(out BattleSnapshot? after) || after.Flow.Phase != BattlePhase.Command,
                    "START CLASH did not start a clash pulse");
            }

            deadline.ThrowIfPassed("the tactical battle to end");
            await _ctx.NextFrameAsync();
        }

        return cardsPlayed;
    }

    private async Task<int> FightBlitzAsync()
    {
        SmokeDeadline deadline = SmokeDeadline.After(BattleTimeoutSeconds);
        int cardsPlayed = 0;
        for (int frame = 0; TryGetBattleInProgress(out _); frame++)
        {
            if (frame % BlitzFramesBetweenPlays == 0)
            {
                cardsPlayed += _cards.PlayWhatIsAffordable();
            }

            deadline.ThrowIfPassed("the realtime battle to end");
            await _ctx.NextFrameAsync();
        }

        return cardsPlayed;
    }

    private async Task CompleteRewardAsync()
    {
        if (!_ctx.Screens.Battle.SmokeRewardModalOpen)
        {
            return;
        }

        await _ctx.ReachAsync(SmokeCheckpoint.BattleReward, "battle-reward");
        _ctx.Step("reward modal: skip the card draft and continue to the star chart");
        _ctx.Screens.Battle.SmokeFinishReward();
        await _ctx.WaitUntilAsync(
            () => _ctx.Screens.Current != PrimaryScreen.Battle,
            "the reward modal to return to the act map");
    }

    private bool TryGetBattleInProgress([NotNullWhen(true)] out BattleSnapshot? battle)
    {
        battle = _ctx.Probe.Battle;
        return battle is not null && battle.Flow.Outcome == BattleOutcome.InProgress;
    }
}
