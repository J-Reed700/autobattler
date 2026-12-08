using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A cosmetic earned by a run graded <see cref="Grade"/> or better, won or lost; no battle drops it.</summary>
public sealed record RunGradeUnlock : CosmeticUnlockRule
{
    public RunGradeUnlock(RunGrade grade)
    {
        if (!RunGrades.IsDefined(grade))
        {
            throw new ArgumentOutOfRangeException(nameof(grade), grade, "A grade unlock needs a defined run grade.");
        }

        Grade = grade;
    }

    public RunGrade Grade { get; }

    private protected override bool DropsFrom(CosmeticDropSource source) => false;

    private protected override bool EarnedBy(bool victory, int breachDepth, RunGrade grade) => RunGrades.IsAtLeast(grade, Grade);
}
