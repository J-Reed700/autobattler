using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// Settles the rooms the campaign golden does not show, through the Application API that GameApp's screens call, as
/// the probe that planned the route settled them. A battle is played by the greedy hand with no screen bound, its
/// spoils taken as the item, then the X-cost card, else a heroic unit, else the first card offered; a market is left,
/// a camp rested at, a vault's cache claimed. A battle plays one command phase, or a few dozen ticks, a frame, inside
/// the golden's allocation budget for a frame.
/// </summary>
internal sealed class RunAutopilot
{
    private const int TicksPerFrame = 40;
    private const int MostPlays = 12;

    private readonly BattleStage _stage;

    public RunAutopilot(BattleStage stage)
    {
        _stage = stage;
    }

    private RunSession Run => _stage.Run;

    /// <summary>Each node entered in turn and its room settled off screen; then a checkpoint.</summary>
    public IEnumerable<GoldenCue> Through(string label, params int[] nodes)
    {
        foreach (int node in nodes)
        {
            _stage.Select(node);
            foreach (GoldenCue cue in Settle())
            {
                yield return cue;
            }

            if (Run.GetSnapshot().Phase != RunPhase.MapNavigation)
            {
                throw new InvalidOperationException($"Map node {node} left the run in {Run.GetSnapshot().Phase}.");
            }
        }

        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>The node entered and its battle played off screen, its spoils left for the screen; then a checkpoint.</summary>
    public IEnumerable<GoldenCue> BattleAt(int node, string label)
    {
        _stage.Select(node);
        return RoomSteps.InOrder(PlayBattle, () => [GoldenCue.Checkpoint(label)]);
    }

    private IEnumerable<GoldenCue> Settle() => Run.GetSnapshot().Phase switch
    {
        RunPhase.InBattle => RoomSteps.InOrder(PlayBattle, TakeSpoils),
        RunPhase.VoidMarket => Settled(Run.LeaveShop(), "leaving the market"),
        RunPhase.ForgeCamp => Settled(Run.UseForgeRest(), "resting at the camp"),
        RunPhase.TreasureVault => Settled(Run.ClaimVaultSalvageCache(), "claiming the vault's cache"),
        RunPhase phase => throw new InvalidOperationException($"The route enters a {phase} room the autopilot can't settle."),
    };

    private static IEnumerable<GoldenCue> Settled(RunOperationResult result, string operation)
    {
        RoomRequire.Succeeded(result, operation);
        yield return GoldenCue.Wait(1);
    }

    private IEnumerable<GoldenCue> PlayBattle()
    {
        BattleSession battle = _stage.Battle;
        _ = battle.DrainVisualEvents();
        while (battle.GetSnapshot() is { Flow.Outcome: BattleOutcome.InProgress } snapshot)
        {
            if (snapshot.Flow.Phase == BattlePhase.Command)
            {
                PlayHand(battle);
                StartClash(battle);
                _ = battle.DrainVisualEvents();
            }
            else
            {
                PlayTicks(battle);
            }

            yield return GoldenCue.Wait(1);
        }

        RoomRequire.Succeeded(_stage.CompleteBattle(), "completing the battle");
    }

    // A card played in the command phase may have decided the battle, which then has no clash to start.
    private static void StartClash(BattleSession battle)
    {
        CommandResult started = battle.Execute(new StartClashPulseCommand());
        if (!started.Succeeded && battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress)
        {
            throw new InvalidOperationException($"The battle refused to start the clash: {started.Error}.");
        }
    }

    private static void PlayTicks(BattleSession battle)
    {
        for (int tick = 0; tick < TicksPerFrame &&
            battle.GetSnapshot() is { Flow: { Outcome: BattleOutcome.InProgress, Phase: not BattlePhase.Command } }; tick++)
        {
            Must(battle.Execute(new AdvanceTicksCommand(1)), "advance a tick");
            _ = battle.DrainVisualEvents();
        }
    }

    // The probe's greedy rule, which the screen-driven GreedyHand follows too.
    private static void PlayHand(BattleSession battle)
    {
        for (int plays = 0; plays < MostPlays && PlayDearest(battle); plays++)
        {
        }
    }

    private static bool PlayDearest(BattleSession battle)
    {
        BattleSnapshot snapshot = battle.GetSnapshot();
        foreach (CardSnapshot card in snapshot.Deck.Hand.OrderByDescending(card => card.Cost.Energy.EffectiveCost))
        {
            if (!card.Cost.IsAffordable)
            {
                continue;
            }

            bool targetless = card.Profile.TargetRule == CardTargetRule.None;
            HexCoord? target = targetless ? null : BoardTargets.For(battle, snapshot, card);
            if ((targetless || target is not null) && battle.Execute(new PlayCardCommand(card.InstanceId, target)).Succeeded)
            {
                return true;
            }
        }

        return false;
    }

    // The relic first, then the gear unless taking the relic forfeited it.
    private IEnumerable<GoldenCue> TakeSpoils()
    {
        BattleRewardSnapshot reward = PendingSpoils();
        if (reward.MajorSpoils.Relic is { Claimed: false, Forfeited: false })
        {
            RoomRequire.Succeeded(Run.ClaimRewardRelic(), "claiming the relic");
        }

        if (PendingSpoils().MajorSpoils.Item is { Claimed: false, Forfeited: false })
        {
            RoomRequire.Succeeded(Run.ClaimRewardItem(), "claiming the gear");
        }

        RoomRequire.Succeeded(Run.ClaimRewardCard(DraftPick(reward).CardDefId), "drafting a card");
        if (Run.GetSnapshot().Phase == RunPhase.BattleReward)
        {
            RoomRequire.Succeeded(Run.FinishReward(), "finishing the spoils");
        }

        yield return GoldenCue.Wait(1);
    }

    private BattleRewardSnapshot PendingSpoils() =>
        Run.GetSnapshot().PhaseState.PendingReward ?? throw new InvalidOperationException("The battle left no spoils.");

    private OfferedCardSnapshot DraftPick(BattleRewardSnapshot reward) =>
        reward.CardChoices.FirstOrDefault(choice => choice.Cost.IsXCost)
        ?? reward.CardChoices.FirstOrDefault(choice => IsHeroicUnit(_stage.Catalog.GetCard(choice.CardDefId)))
        ?? reward.CardChoices[0];

    private static bool IsHeroicUnit(CardDefinition card) => card.Rarity == CardRarity.Heroic && card.Play.CardType == CardType.Unit;

    private static void Must(CommandResult result, string what)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"The battle refused to {what}: {result.Error}.");
        }
    }
}
