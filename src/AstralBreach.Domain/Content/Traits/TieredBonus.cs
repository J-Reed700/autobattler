namespace AstralBreach.Domain.Content.Traits;

/// <summary>Builds the tiered bonuses that do not grow at every tier.</summary>
public static class TieredBonus
{
    /// <summary>A bonus that starts at the first tier and does not grow at the second.</summary>
    public static TieredBonus<T> FromTier1<T>(T inactive, T value) => new(inactive, value, value);

    /// <summary>A bonus only the second tier grants.</summary>
    public static TieredBonus<T> FromTier2<T>(T inactive, T value) => new(inactive, inactive, value);
}
