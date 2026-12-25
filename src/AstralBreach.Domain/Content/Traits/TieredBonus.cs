namespace AstralBreach.Domain.Content.Traits;

/// <summary>Builds the tiered bonuses that do not grow at every tier.</summary>
public static class TieredBonus
{
    /// <summary>A bonus only the second tier grants.</summary>
    public static TieredBonus<T> FromTier2<T>(T inactive, T value) => new(inactive, inactive, value);
}
