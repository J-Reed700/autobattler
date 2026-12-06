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

    public static bool IsDefined(RunGrade grade) => AllDescending.Contains(grade);

    /// <summary>Returns the higher rank band of <paramref name="left"/> and <paramref name="right"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Either grade is outside the defined rank bands.</exception>
    public static RunGrade Higher(RunGrade left, RunGrade right) =>
        RankIndex(left) <= RankIndex(right) ? left : right;

    /// <summary>Whether <paramref name="grade"/> meets or exceeds <paramref name="minimum"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Either grade is outside the defined rank bands.</exception>
    public static bool IsAtLeast(RunGrade grade, RunGrade minimum) =>
        RankIndex(grade) <= RankIndex(minimum);

    private static int RankIndex(RunGrade grade)
    {
        int index = AllDescending.IndexOf(grade);
        return index >= 0
            ? index
            : throw new ArgumentOutOfRangeException(nameof(grade), grade, "Not a run grade.");
    }
}
