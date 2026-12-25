using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Lifetime expedition totals and personal bests for one combat mode.</summary>
public sealed record ModeStandingSnapshot(
    BattleModeKind Mode,
    int Runs,
    int Victories,
    int? BestScore,
    int? HighestDepthCleared)
{
    public int WinRatePercent => WinRate.Percent(Victories, Runs);
}
