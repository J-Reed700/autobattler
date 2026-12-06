namespace AstralBreach.Domain.Primitives;

/// <summary>
/// How a <c>relocate</c> action chooses its destination anchor hex on the battlefield.
/// </summary>
public enum RelocateStrategy
{
    /// <summary>Chooses the valid anchor on the unit's side of the board covering the most living enemy rows.</summary>
    DensestEnemyRow = 0,

    /// <summary>Relocates to the hex resolved from the action's explicit destination hex point.</summary>
    TargetHex = 1,

    /// <summary>Chooses the valid anchor on the unit's side of the board maximizing distance from living enemies.</summary>
    FurthestFromEnemies = 2
}
