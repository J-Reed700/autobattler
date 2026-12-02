using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>The setting a batch of trials is run in: the battle mode, the Breach Depth and how many seeds are tried.</summary>
internal sealed record TrialConditions
{
    public TrialConditions(BattleModeKind mode, int depth, int trials)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(trials);
        Mode = mode;
        Depth = depth;
        Trials = trials;
    }

    public BattleModeKind Mode { get; }

    public int Depth { get; }

    public int Trials { get; }
}
