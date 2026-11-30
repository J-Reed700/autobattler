using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>Switching the battle mode the run's battles are played in, which the player may do at any time.</summary>
internal static class BattleModeChoice
{
    public static RunChange Choose(RunState state, BattleModeKind mode) => Enum.IsDefined(mode)
        ? RunChange.To(state with { Setup = state.Setup with { Mode = mode } })
        : RunChange.Refused(RunOperationError.UnknownBattleMode);
}
