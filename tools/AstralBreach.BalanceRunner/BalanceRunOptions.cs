using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner;

internal sealed record BalanceRunOptions(
    BalanceSuiteKind Suite,
    int Trials,
    IReadOnlyList<BattleModeKind> Modes,
    int? ActFilter,
    int Depth);
