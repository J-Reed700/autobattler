using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Switching the battle mode the run's battles are played in while the run is active.</summary>
internal static class BattleModeChoice
{
    public static RunChange Choose(RunState state, BattleModeKind mode) =>
        state.Position.IsOver ? RunChange.Refused(RunOperationError.WrongPhase) :
        !Enum.IsDefined(mode) ? RunChange.Refused(RunOperationError.UnknownBattleMode) :
        mode == state.Setup.Mode ? RunChange.To(state) :
        RunChange.To(state with { Setup = state.Setup with { Mode = mode } });
}
