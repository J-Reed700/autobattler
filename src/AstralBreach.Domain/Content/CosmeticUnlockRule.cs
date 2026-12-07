using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>Defines how a cosmetic is earned, enforcing invariants per <see cref="CosmeticUnlockKind"/>.</summary>
public sealed record CosmeticUnlockRule
{
    public CosmeticUnlockRule(CosmeticUnlockKind kind, int? requiredBreachDepth, RunGrade? requiredGrade)
    {
        Validate(kind, requiredBreachDepth, requiredGrade);
        Kind = kind;
        RequiredBreachDepth = requiredBreachDepth;
        RequiredGrade = requiredGrade;
    }

    public CosmeticUnlockKind Kind { get; }
    public int? RequiredBreachDepth { get; }
    public RunGrade? RequiredGrade { get; }

    public static CosmeticUnlockRule EliteAndBoss { get; } = new(CosmeticUnlockKind.EliteAndBossDrop, null, null);
    public static CosmeticUnlockRule ApexOrBoss { get; } = new(CosmeticUnlockKind.ApexOrBossDrop, null, null);
    public static CosmeticUnlockRule ActBoss { get; } = new(CosmeticUnlockKind.ActBossDrop, null, null);

    public static CosmeticUnlockRule ForBreachDepthVictory(int breachDepth) =>
        new(CosmeticUnlockKind.BreachDepthVictory, breachDepth, null);

    public static CosmeticUnlockRule ForRunGrade(RunGrade grade) =>
        new(CosmeticUnlockKind.RunGradeAchieved, null, grade);

    /// <summary>Whether this cosmetic comes from a battle trophy drop rather than prestige mastery.</summary>
    public bool IsBattleDrop => Kind switch
    {
        CosmeticUnlockKind.EliteAndBossDrop or
        CosmeticUnlockKind.ApexOrBossDrop or
        CosmeticUnlockKind.ActBossDrop => true,
        CosmeticUnlockKind.BreachDepthVictory or
        CosmeticUnlockKind.RunGradeAchieved => false,
        _ => throw new InvalidOperationException($"Unknown cosmetic unlock kind '{Kind}'.")
    };

    /// <summary>Whether a battle of <paramref name="isBoss"/> / <paramref name="isApex"/> can drop this cosmetic.</summary>
    public bool IsEligibleForDrop(bool isBoss, bool isApex) => Kind switch
    {
        CosmeticUnlockKind.EliteAndBossDrop => true,
        CosmeticUnlockKind.ApexOrBossDrop => isBoss || isApex,
        CosmeticUnlockKind.ActBossDrop => isBoss,
        CosmeticUnlockKind.BreachDepthVictory or
        CosmeticUnlockKind.RunGradeAchieved => false,
        _ => throw new InvalidOperationException($"Unknown cosmetic unlock kind '{Kind}'.")
    };

    /// <summary>Whether a finished run with these results earns this prestige mastery cosmetic.</summary>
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

        return Kind switch
        {
            CosmeticUnlockKind.BreachDepthVictory => victory && breachDepth >= RequiredBreachDepth!.Value,
            CosmeticUnlockKind.RunGradeAchieved => RunGrades.IsAtLeast(grade, RequiredGrade!.Value),
            CosmeticUnlockKind.EliteAndBossDrop or
            CosmeticUnlockKind.ApexOrBossDrop or
            CosmeticUnlockKind.ActBossDrop => false,
            _ => throw new InvalidOperationException($"Unknown cosmetic unlock kind '{Kind}'.")
        };
    }

    private static void Validate(CosmeticUnlockKind kind, int? requiredBreachDepth, RunGrade? requiredGrade)
    {
        switch (kind)
        {
            case CosmeticUnlockKind.EliteAndBossDrop:
            case CosmeticUnlockKind.ApexOrBossDrop:
            case CosmeticUnlockKind.ActBossDrop:
                ValidateBattleDrop(kind, requiredBreachDepth, requiredGrade);
                break;
            case CosmeticUnlockKind.BreachDepthVictory:
                ValidateBreachDepthVictory(requiredBreachDepth, requiredGrade);
                break;
            case CosmeticUnlockKind.RunGradeAchieved:
                ValidateRunGradeAchieved(requiredBreachDepth, requiredGrade);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown cosmetic unlock kind.");
        }
    }

    private static void ValidateBattleDrop(CosmeticUnlockKind kind, int? requiredBreachDepth, RunGrade? requiredGrade)
    {
        if (requiredBreachDepth is not null || requiredGrade is not null)
        {
            throw new ArgumentException($"Battle drop unlock '{kind}' cannot specify Breach Depth or Run Grade requirements.");
        }
    }

    private static void ValidateBreachDepthVictory(int? requiredBreachDepth, RunGrade? requiredGrade)
    {
        if (requiredBreachDepth is not int depth || !BreachDepthModifiers.IsBreachDepth(depth))
        {
            throw new ArgumentOutOfRangeException(
                nameof(requiredBreachDepth),
                requiredBreachDepth,
                $"BreachDepthVictory requires a depth where {BreachDepthModifiers.PlayedRange}.");
        }

        if (requiredGrade is not null)
        {
            throw new ArgumentException("BreachDepthVictory cannot specify a Run Grade requirement.", nameof(requiredGrade));
        }
    }

    private static void ValidateRunGradeAchieved(int? requiredBreachDepth, RunGrade? requiredGrade)
    {
        if (requiredBreachDepth is not null)
        {
            throw new ArgumentException("RunGradeAchieved cannot specify a Breach Depth requirement.", nameof(requiredBreachDepth));
        }

        if (requiredGrade is not RunGrade grade || !RunGrades.IsDefined(grade))
        {
            throw new ArgumentOutOfRangeException(nameof(requiredGrade), requiredGrade, "RunGradeAchieved requires a defined RunGrade.");
        }
    }
}
