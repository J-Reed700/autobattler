using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The living units on the board, ordered by id, and the trait synergies each side's units activate: the player's in
/// <see cref="ActiveTraits"/>, the enemy's in <see cref="EnemyActiveTraits"/>.
/// </summary>
public sealed record BattlefieldSnapshot(
    IReadOnlyList<UnitSnapshot> Units,
    IReadOnlyList<TraitSynergySnapshot> ActiveTraits,
    IReadOnlyList<TraitSynergySnapshot> EnemyActiveTraits)
{
    /// <summary>
    /// The unit standing on <paramref name="hex"/>, or null when the hex is open. Only living units stand on
    /// the board: a unit leaves its hex the moment it dies.
    /// </summary>
    public UnitSnapshot? UnitAt(HexCoord hex) => Units.FirstOrDefault(u => u.OccupiedHexes.Contains(hex));
}
