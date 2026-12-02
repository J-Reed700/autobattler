using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Between acts: claiming one of the beaten boss's relics, then moving on to the next act's map.</summary>
internal static class ActTransitions
{
    public static RunChange ClaimRelic(RunState state, RelicDefId relicId)
    {
        if (state.Position.Room is not ActTransitionRoom { Transition: var transition })
        {
            return RunChange.Refused(RunOperationError.NoActTransition);
        }

        RunOperationError refusal = transition.ClaimedRelicId.HasValue ? RunOperationError.RelicAlreadyClaimed
            : !transition.RelicChoices.Contains(relicId) ? RunOperationError.RelicNotOffered
            : RunOperationError.None;
        return refusal != RunOperationError.None
            ? RunChange.Refused(refusal)
            : RunChange.To((state with { Loadout = state.Loadout.Gaining(relicId) })
                .In(new ActTransitionRoom(transition with { ClaimedRelicId = relicId })));
    }

    /// <summary>The next act starts on <paramref name="nextActMap"/>, on no node yet; an unclaimed relic is given up.</summary>
    public static RunChange Advance(RunState state, ActMap nextActMap)
    {
        if (state.Position.Phase != RunPhase.ActTransition)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        return RunActs.HasNext(state.ActNumber) && nextActMap.ActNumber == state.ActNumber + 1
            ? RunChange.To(state with { Position = RunPosition.StartOf(nextActMap) })
            : RunChange.Refused(RunOperationError.InvalidNextAct);
    }
}
