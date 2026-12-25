using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Setup;

/// <summary>
/// Where in the run a battle is fought: the act, the floor and the Breach Depth scale it, and the sector's modifier
/// changes its rules.
/// </summary>
public sealed record BattleSector(int ActNumber, int FloorIndex, int BreachDepth, SectorModifier Modifier)
{
    public int ActNumber { get; } = ActNumber >= 1
        ? ActNumber
        : throw new ArgumentOutOfRangeException(nameof(ActNumber), ActNumber, "An act number counts from 1.");

    public int FloorIndex { get; } = FloorIndex >= 0
        ? FloorIndex
        : throw new ArgumentOutOfRangeException(nameof(FloorIndex), FloorIndex, "A floor index counts from 0.");

    /// <summary>Has no init, so a copy made <c>with</c> another depth cannot keep this depth's modifiers.</summary>
    public int BreachDepth { get; } = BreachDepth;

    /// <summary>
    /// What the Breach Depth changes. Looking them up refuses a depth outside the played range, so a sector is never
    /// built at one.
    /// </summary>
    public BreachDepthModifiers DepthModifiers { get; } = BreachDepthModifiers.ForDepth(BreachDepth);

    /// <summary>How this sector scales a battle, an elite or boss fight or any other.</summary>
    public SectorCombatScaling ScalingFor(bool isEliteOrBoss) =>
        SectorScalingPolicy.Compute(ActNumber, FloorIndex, isEliteOrBoss, Modifier, BreachDepth);
}
