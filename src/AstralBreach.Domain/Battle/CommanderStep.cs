using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// The commander's one step per Command Phase, while the battle is on: onto an open hex next to it.
/// The battle refreshes it when a Command Phase begins, and hands it the battle state each question needs.
/// </summary>
internal sealed class CommanderStep
{
    private bool _takenThisPhase;

    /// <summary>Whether the commander may still step: the battle is on, in its Command Phase, and the step is unspent.</summary>
    public bool IsAvailable(BattleOutcome outcome, BattlePhase phase) =>
        outcome == BattleOutcome.InProgress && phase == BattlePhase.Command && !_takenThisPhase;

    /// <summary>
    /// Whether the step is available and <paramref name="destination"/> is an open hex of <paramref name="grid"/> next to
    /// <paramref name="commander"/>.
    /// </summary>
    public bool CanStepTo(BattleOutcome outcome, BattlePhase phase, IHexGridReadOnly grid, UnitId commander, HexCoord destination)
    {
        if (!IsAvailable(outcome, phase))
        {
            return false;
        }

        HexCoord? origin = grid.GetUnitPosition(commander);
        return origin.HasValue &&
            origin.Value.DistanceTo(destination) == 1 &&
            grid.IsInBounds(destination) &&
            !grid.IsOccupied(destination);
    }

    /// <summary>
    /// Moves <paramref name="commander"/> onto <paramref name="destination"/> exactly when <see cref="CanStepTo"/> allows
    /// it, spends the step, and reports the hex the commander stepped from in <paramref name="origin"/>.
    /// </summary>
    public bool TryTake(BattleOutcome outcome, BattlePhase phase, BattlefieldGrid grid, UnitId commander, HexCoord destination, out HexCoord origin)
    {
        if (!CanStepTo(outcome, phase, grid, commander, destination))
        {
            origin = default;
            return false;
        }

        origin = grid.GetUnitPosition(commander)!.Value;
        if (!grid.TryMove(commander, destination))
        {
            throw new InvalidOperationException($"The commander could not move onto {destination}, which its step allowed.");
        }

        _takenThisPhase = true;
        return true;
    }

    /// <summary>Gives the commander its step again, at the start of a Command Phase.</summary>
    public void Refresh() => _takenThisPhase = false;
}
