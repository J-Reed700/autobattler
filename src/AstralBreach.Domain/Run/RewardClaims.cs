using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Claiming a won battle's spoils, each at most once, before leaving for the map. The relic and the item are the major
/// spoils: only one of them can be claimed, unless the battle was an apex battle.
/// </summary>
internal static class RewardClaims
{
    public static RunChange ClaimCard(RunState state, RunContent content, CardDefId cardId) => WithReward(state, reward =>
    {
        if (reward.CardClaimed)
        {
            return RunChange.Refused(RunOperationError.CardAlreadyClaimed);
        }

        int choiceIndex = reward.CardChoices.ToList().IndexOf(cardId);
        if (choiceIndex < 0)
        {
            return RunChange.Refused(RunOperationError.CardNotOffered);
        }

        RunState drafted = DraftedCards.Joining(state, content, cardId, reward.CardUpgradeLevel(choiceIndex));
        return RunChange.To(drafted.In(new RewardRoom(reward with { CardClaimed = true })));
    });

    public static RunChange ClaimRelic(RunState state) => WithReward(state, reward =>
    {
        RunOperationError refusal = reward.RelicReward is null ? RunOperationError.RelicRewardUnavailable
            : reward.RelicClaimed ? RunOperationError.RelicAlreadyClaimed
            : reward.ItemClaimed && !reward.AllowBothMajorSpoils ? RunOperationError.MajorSpoilAlreadyChosen
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state with { Loadout = state.Loadout.Gaining(reward.RelicReward!.Value) })
                .In(new RewardRoom(reward with { RelicClaimed = true })));
    });

    public static RunChange ClaimItem(RunState state) => WithReward(state, reward =>
    {
        RunOperationError refusal = reward.ItemReward is null ? RunOperationError.ItemRewardUnavailable
            : reward.ItemClaimed ? RunOperationError.ItemAlreadyClaimed
            : reward.RelicClaimed && !reward.AllowBothMajorSpoils ? RunOperationError.MajorSpoilAlreadyChosen
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state with { Loadout = state.Loadout.Stashing(reward.ItemReward!.Value) })
                .In(new RewardRoom(reward with { ItemClaimed = true })));
    });

    public static RunChange ClaimCosmetic(RunState state) => WithReward(state, reward =>
    {
        RunOperationError refusal = reward.CosmeticReward is null ? RunOperationError.CosmeticRewardUnavailable
            : reward.CosmeticClaimed ? RunOperationError.CosmeticAlreadyClaimed
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To(state.In(new RewardRoom(reward with { CosmeticClaimed = true })));
    });

    /// <summary>Spoils left unclaimed are given up.</summary>
    public static RunChange Finish(RunState state) => state.Position.Phase == RunPhase.BattleReward
        ? RunChange.To(state.BackOnMap())
        : RunChange.Refused(RunOperationError.WrongPhase);

    private static RunChange WithReward(RunState state, Func<BattleRewardState, RunChange> claim) =>
        state.Position.Room is RewardRoom room ? claim(room.Reward) : RunChange.Refused(RunOperationError.NoPendingReward);
}
