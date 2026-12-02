using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Settling a finished battle into the run: the commander keeps the HP it ended on, a lost battle or a destroyed hull
/// loses the run, and a won battle pays its spoils, or the act's end after the boss.
/// </summary>
internal static class BattleCompletion
{
    /// <summary>Settles the battle; the spoils never drop a cosmetic in <paramref name="ownedCosmeticIds"/>.</summary>
    public static RunChange Complete(
        RunState state, RunContent content, BattleOutcome outcome, int remainingCommanderHp, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        if (state.Position.Phase != RunPhase.InBattle)
        {
            return RunChange.Refused(RunOperationError.WrongPhase);
        }

        if (outcome == BattleOutcome.InProgress)
        {
            return RunChange.Refused(RunOperationError.BattleStillInProgress);
        }

        int hp = Math.Clamp(remainingCommanderHp, 0, state.Resources.MaxHp);
        if (outcome == BattleOutcome.Defeat || hp <= 0)
        {
            return RunChange.To(state.Lost(lastEventSummary: null));
        }

        MapNode node = state.Position.CurrentNode;
        RunState won = state with
        {
            Resources = state.Resources with { CurrentHp = hp },
            Progress = state.Progress.AfterWin(elite: node.NodeType == MapNodeType.Elite)
        };
        return RunChange.To(MapNodePhases.AfterBattleWon(node.NodeType) == RunPhase.BattleReward
            ? BattleSpoils.Award(won, content, node, ownedCosmeticIds)
            : BossVictory.Settle(won, content, ownedCosmeticIds));
    }
}
