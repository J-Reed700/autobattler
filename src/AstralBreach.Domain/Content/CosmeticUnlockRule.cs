using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// How a cosmetic is earned: a battle trophy drop (<see cref="BattleTrophyUnlock"/>) or deterministic prestige mastery
/// (<see cref="BreachDepthVictoryUnlock"/>, <see cref="RunGradeUnlock"/>). Each kind holds only what it needs.
/// </summary>
public abstract record CosmeticUnlockRule
{
    private protected CosmeticUnlockRule()
    {
    }

    /// <summary>Whether a trophy dropped by <paramref name="source"/> can be this cosmetic.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is not a defined drop source.</exception>
    public bool IsEligibleForDrop(CosmeticDropSource source)
    {
        if (!Enum.IsDefined(source))
        {
            throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown cosmetic drop source.");
        }

        return DropsFrom(source);
    }

    /// <summary>Whether a finished run with these results earns this prestige mastery cosmetic.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="breachDepth"/> is not a breach depth, or <paramref name="grade"/> not a run grade.</exception>
    public bool IsEarnedByRun(bool victory, int breachDepth, RunGrade grade)
    {
        if (!BreachDepthModifiers.IsBreachDepth(breachDepth))
        {
            throw new ArgumentOutOfRangeException(nameof(breachDepth), breachDepth, $"{breachDepth} is not a breach depth; {BreachDepthModifiers.PlayedRange}.");
        }

        if (!RunGrades.IsDefined(grade))
        {
            throw new ArgumentOutOfRangeException(nameof(grade), grade, "Not a defined run grade.");
        }

        return EarnedBy(victory, breachDepth, grade);
    }

    private protected abstract bool DropsFrom(CosmeticDropSource source);

    private protected abstract bool EarnedBy(bool victory, int breachDepth, RunGrade grade);
}
