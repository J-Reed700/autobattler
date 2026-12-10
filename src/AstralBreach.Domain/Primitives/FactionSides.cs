namespace AstralBreach.Domain.Primitives;

/// <summary>The two sides of a battle: each the other's foe, facing across the battlefield columns.</summary>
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

    /// <summary>
    /// How far forward <paramref name="hex"/> lies for <paramref name="faction"/>: larger values are closer to the
    /// opposing side (higher column for the player, lower column for the enemy).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="faction"/> is neither the player nor the enemy.</exception>
    public static int ForwardColumn(this Faction faction, HexCoord hex) => faction switch
    {
        Faction.Player => hex.ToOffset().Col,
        Faction.Enemy => -hex.ToOffset().Col,
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "A unit fights for the player or the enemy."),
    };
}
