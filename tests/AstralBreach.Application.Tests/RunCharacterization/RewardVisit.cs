using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Takes a battle's spoils. Visits rotate between claiming everything relic-first, claiming everything item-first
/// and skipping everything, so each spoil is both claimed and passed over; around each claim the visit issues the
/// refusals that spoil has: not offered, unavailable, already claimed, and the other major spoil already chosen.
/// </summary>
internal sealed class RewardVisit(ExplorationContext context)
{
    private const int Plans = 3;
    private const int SkipEverything = 2;
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        BattleRewardSnapshot reward = RunPhaseState.Require(snapshot.PhaseState.PendingReward, snapshot.Phase);
        int plan = _visits++ % Plans;
        ProbeUnavailable(reward);
        if (plan != SkipEverything)
        {
            ClaimCard(reward);
            ClaimMajorSpoils(reward, relicFirst: plan == 0);
            ClaimCosmetic(reward);
        }

        context.Recorder.Do($"finish reward", s => s.FinishReward());
    }

    private void ProbeUnavailable(BattleRewardSnapshot reward)
    {
        RunRecorder recorder = context.Recorder;
        CardDefId notOffered = context.Picks.CardNotIn(reward.CardChoices.Select(static c => c.CardDefId));
        recorder.Refused($"claim card {notOffered} (not offered)", RunOperationError.CardNotOffered, s => s.ClaimRewardCard(notOffered));
        if (reward.Relic is null)
        {
            recorder.Refused($"claim relic (none)", RunOperationError.RelicRewardUnavailable, s => s.ClaimRewardRelic());
        }

        if (reward.Item is null)
        {
            recorder.Refused($"claim item (none)", RunOperationError.ItemRewardUnavailable, s => s.ClaimRewardItem());
        }

        if (reward.Cosmetic is null)
        {
            recorder.Refused($"claim cosmetic (none)", RunOperationError.CosmeticRewardUnavailable, s => s.ClaimRewardCosmetic());
        }
    }

    private void ClaimCard(BattleRewardSnapshot reward)
    {
        if (reward.CardChoices.Count == 0)
        {
            return;
        }

        CardDefId card = reward.CardChoices[_visits % reward.CardChoices.Count].CardDefId;
        context.Recorder.Do($"claim card {card}", s => s.ClaimRewardCard(card));
        context.Recorder.Refused($"claim card {card} again", RunOperationError.CardAlreadyClaimed, s => s.ClaimRewardCard(card));
    }

    private void ClaimMajorSpoils(BattleRewardSnapshot reward, bool relicFirst)
    {
        // The second claim is refused unless the spoils allow both; either way it is recorded.
        if (relicFirst)
        {
            ClaimRelic(reward);
            ClaimItem(reward);
        }
        else
        {
            ClaimItem(reward);
            ClaimRelic(reward);
        }
    }

    private void ClaimRelic(BattleRewardSnapshot reward)
    {
        if (reward.Relic is not null && context.Recorder.Do($"claim relic {reward.Relic.Id}", s => s.ClaimRewardRelic()).Succeeded)
        {
            context.Recorder.Refused($"claim relic again", RunOperationError.RelicAlreadyClaimed, s => s.ClaimRewardRelic());
        }
    }

    private void ClaimItem(BattleRewardSnapshot reward)
    {
        if (reward.Item is not null && context.Recorder.Do($"claim item {reward.Item.Id}", s => s.ClaimRewardItem()).Succeeded)
        {
            context.Recorder.Refused($"claim item again", RunOperationError.ItemAlreadyClaimed, s => s.ClaimRewardItem());
        }
    }

    private void ClaimCosmetic(BattleRewardSnapshot reward)
    {
        if (reward.Cosmetic is not null)
        {
            context.Recorder.Do($"claim cosmetic {reward.Cosmetic.Id}", s => s.ClaimRewardCosmetic());
            context.Recorder.Refused($"claim cosmetic again", RunOperationError.CosmeticAlreadyClaimed, s => s.ClaimRewardCosmetic());
        }
    }
}
