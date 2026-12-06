using System.Collections.Immutable;

namespace AstralBreach.Domain.Primitives;

/// <summary>Ordered rank bands for finished runs so callers iterate grades without casting or comparing enum ordinals.</summary>
public static class RunGrades
{
    public static ImmutableArray<RunGrade> AllDescending { get; } =
    [
        RunGrade.SPlus,
        RunGrade.S,
        RunGrade.A,
        RunGrade.B,
        RunGrade.C,
        RunGrade.D
    ];
}
