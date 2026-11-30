using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// The commander's one step per Command Phase, while the battle is on: onto an open hex next to it.
/// The battle refreshes it when a Command Phase begins.
/// </summary>
internal sealed class CommanderStep
{
    private bool _takenThisPhase;

    /// <summary>Whether <paramref name="battle"/>'s commander may still step: the battle is on, in its Command Phase, and the step is unspent.</summary>
    public bool IsAvailable(BattleAggregate battle) =>
        battle.Outcome == BattleOutcome.InProgress && battle.Phase == BattlePhase.Command && !_takenThisPhase;

    /// <summary>Whether the step is available and <paramref name="destination"/> is an open board hex next to the commander.</summary>
    public bool CanStepTo(BattleAggregate battle, HexCoord destination)
    {
        if (!IsAvailable(battle))
        {
            return false;
        }

        HexCoord? origin = battle.GridMutable.GetUnitPosition(battle.PlayerCommanderId);
        return origin.HasValue &&
            origin.Value.DistanceTo(destination) == 1 &&
            battle.GridMutable.IsInBounds(destination) &&
            !battle.GridMutable.IsOccupied(destination);
    }

    /// <summary>
    /// Moves the commander onto <paramref name="destination"/> exactly when <see cref="CanStepTo"/> allows it, and spends
    /// the step. <paramref name="origin"/> is the hex it stepped from.
    /// </summary>
    public bool TryTake(BattleAggregate battle, HexCoord destination, out HexCoord origin)
    {
        origin = battle.GridMutable.GetUnitPosition(battle.PlayerCommanderId).GetValueOrDefault();
        if (!CanStepTo(battle, destination) || !battle.GridMutable.TryMove(battle.PlayerCommanderId, destination))
        {
            return false;
        }

        _takenThisPhase = true;
        return true;
    }

    /// <summary>Gives the commander its step again, at the start of a Command Phase.</summary>
    public void Refresh() => _takenThisPhase = false;
}
