namespace AstralBreach.Domain.Primitives;

/// <summary>The two sides of a battle, each the other's foe.</summary>
public static class FactionSides
{
    /// <summary>The side <paramref name="faction"/> fights against.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="faction"/> is neither the player nor the enemy.</exception>
    public static Faction Opposing(this Faction faction) => faction switch
    {
        Faction.Player => Faction.Enemy,
        Faction.Enemy => Faction.Player,
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "A unit fights for the player or the enemy."),
    };
}
