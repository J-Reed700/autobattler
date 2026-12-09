namespace AstralBreach.Domain.Primitives;

/// <summary>
/// How a <c>relocate</c> action chooses its destination anchor hex on the battlefield.
/// </summary>
public enum RelocateStrategy
{
    /// <summary>Chooses the valid anchor on the unit's side of the board covering the most living enemy rows.</summary>
    DensestEnemyRow = 0,

    /// <summary>Chooses the valid anchor on the unit's side of the board farthest from its nearest living enemy.</summary>
    FurthestFromEnemies = 1
}
