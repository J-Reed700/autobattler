namespace AstralBreach.Domain.Primitives;

/// <summary>How a hero cosmetic is earned: battle trophy drop tiers or deterministic prestige mastery.</summary>
public enum CosmeticUnlockKind
{
    EliteAndBossDrop = 0,
    ApexOrBossDrop = 1,
    ActBossDrop = 2,
    BreachDepthVictory = 3,
    RunGradeAchieved = 4
}
