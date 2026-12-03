namespace AstralBreach.Domain.Content.Promotions;

/// <summary>The tier bonuses a unit has unlocked by being promoted.</summary>
/// <param name="Veteran">The Veteran bonus, from tier 2; null below it.</param>
/// <param name="Apex">The Apex bonus, from tier 3; null below it.</param>
public readonly record struct UnlockedTierBonuses(VeteranBonus? Veteran, ApexBonus? Apex)
{
    /// <summary>The bonuses of a unit that has not been promoted.</summary>
    public static UnlockedTierBonuses None { get; } = new(null, null);
}
