using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The living units on the board, ordered by id, their live combat readouts, and the trait synergies each side's units
/// activate: the player's in <see cref="ActiveTraits"/>, the enemy's in <see cref="EnemyActiveTraits"/>.
/// </summary>
public sealed record BattlefieldSnapshot(
    IReadOnlyList<UnitSnapshot> Units,
    IReadOnlyList<TraitSynergySnapshot> ActiveTraits,
    IReadOnlyList<TraitSynergySnapshot> EnemyActiveTraits,
    IReadOnlyDictionary<UnitId, UnitCombatSnapshot> CombatReadouts)
{
    /// <summary>
    /// The unit standing on <paramref name="hex"/>, or null when the hex is open. Only living units stand on
    /// the board: a unit leaves its hex the moment it dies.
    /// </summary>
    public UnitSnapshot? UnitAt(HexCoord hex) => Units.FirstOrDefault(u => u.OccupiedHexes.Contains(hex));

    /// <summary>The live combat readout for <paramref name="unitId"/>, or null when the snapshot carries none.</summary>
    public UnitCombatSnapshot? CombatOf(UnitId unitId) =>
        CombatReadouts.TryGetValue(unitId, out UnitCombatSnapshot? readout) ? readout : null;
}
