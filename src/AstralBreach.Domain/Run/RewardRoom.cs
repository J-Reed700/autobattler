using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Claiming the spoils of a won battle.</summary>
internal sealed record RewardRoom(BattleRewardState Reward) : RunRoom
{
    public override RunPhase Phase => RunPhase.BattleReward;
}
