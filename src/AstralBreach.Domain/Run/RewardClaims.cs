using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Claiming a won battle's spoils, each at most once, before leaving for the map. The relic and the item are the major
/// spoils: only one of them can be claimed, unless the battle was an apex battle (<see cref="MajorSpoils"/>).
/// </summary>
internal static class RewardClaims
{
    public static RunChange ClaimCard(RunState state, RunContent content, CardDefId cardId) => WithReward(state, reward =>
    {
        CardDraft draft = reward.CardDraft;
        RunOperationError refusal = draft.ClaimRefusal(cardId);
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To(DraftedCards.JoiningAtTier(state, content, cardId, draft.UpgradeLevelOf(cardId), draft.StartingTierOf(cardId))
                .In(new RewardRoom(reward with { CardDraft = draft with { Claimed = true } })));
    });

    public static RunChange ClaimRelic(RunState state) => WithReward(state, reward =>
    {
        MajorSpoils spoils = reward.MajorSpoils;
        RunOperationError refusal = spoils.RelicRefusal;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state with { Loadout = state.Loadout.Gaining(spoils.Relic!.Value) })
                .In(new RewardRoom(reward with { MajorSpoils = spoils with { RelicClaimed = true } })));
    });

    public static RunChange ClaimItem(RunState state) => WithReward(state, reward =>
    {
        MajorSpoils spoils = reward.MajorSpoils;
        RunOperationError refusal = spoils.ItemRefusal;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state with { Loadout = state.Loadout.Stashing(spoils.Item!.Value) })
                .In(new RewardRoom(reward with { MajorSpoils = spoils with { ItemClaimed = true } })));
    });

    /// <summary>Spoils left unclaimed are given up.</summary>
    public static RunChange Finish(RunState state) => state.Position.Phase == RunPhase.BattleReward
        ? RunChange.To(state.BackOnMap())
        : RunChange.Refused(RunOperationError.WrongPhase);

    private static RunChange WithReward(RunState state, Func<BattleRewardState, RunChange> claim) =>
        state.Position.Room is RewardRoom room ? claim(room.Reward) : RunChange.Refused(RunOperationError.NoPendingReward);
}
