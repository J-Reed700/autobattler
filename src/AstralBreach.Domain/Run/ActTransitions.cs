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

    /// <summary>The act a run at its act transition moves on to, or why it can't move on; <paramref name="actNumber"/> is meaningful only when nothing refuses.</summary>
    public static RunOperationError NextAct(RunState state, out int actNumber)
    {
        actNumber = state.ActNumber + 1;
        if (state.Position.Phase != RunPhase.ActTransition)
        {
            return RunOperationError.WrongPhase;
        }

        return RunActs.HasNext(state.ActNumber) ? RunOperationError.None : RunOperationError.InvalidNextAct;
    }

    /// <summary>The next act starts on <paramref name="nextActMap"/>, on no node yet; an unclaimed relic is given up.</summary>
    public static RunChange Advance(RunState state, ActMap nextActMap)
    {
        RunOperationError refusal = NextAct(state, out int nextActNumber);
        if (refusal != RunOperationError.None)
        {
            return RunChange.Refused(refusal);
        }

        return nextActMap.ActNumber == nextActNumber
            ? RunChange.To(state with { Position = RunPosition.StartOf(nextActMap) })
            : RunChange.Refused(RunOperationError.InvalidNextAct);
    }

    /// <summary>
    /// Extracts at an extraction threshold (after completing <see cref="RunActs.StandardFinal"/> or
    /// <see cref="RunActs.MythicFinal"/>) to claim the corresponding victory tier, preserving the boss's cosmetic drop.
    /// Refuses outside an act transition or on acts that don't allow extraction.
    /// </summary>
    public static RunChange Extract(RunState state)
    {
        if (state.Position.Room is not ActTransitionRoom { Transition: var transition })
        {
            return RunChange.Refused(RunOperationError.NoActTransition);
        }

        return transition.CanExtract
            ? RunChange.To(state.In(new VictoryRoom(transition.CosmeticReward, RunActs.VictoryTierFor(transition.CompletedActNumber))))
            : RunChange.Refused(RunOperationError.ExtractionNotAllowed);
    }
}
