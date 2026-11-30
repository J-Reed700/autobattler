using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// The fight a battle stages and where in the run it sits: the act, the floor and the Breach Depth scale its
/// enemies, and the sector's modifier changes its rules.
/// </summary>
public sealed record BattleEncounterSetup(
    EncounterDefId EncounterId,
    int ActNumber,
    int FloorIndex,
    int BreachDepth,
    SectorModifier SectorModifier)
{
    /// <summary>
    /// <paramref name="encounter"/> fought at <paramref name="breachDepth"/> on <paramref name="floorIndex"/>, with no
    /// sector modifier.
    /// </summary>
    public static BattleEncounterSetup AtFloor(EncounterDefinition encounter, int floorIndex, int breachDepth)
    {
        ArgumentNullException.ThrowIfNull(encounter);
        return new(encounter.Id, encounter.ActNumber, floorIndex, breachDepth, SectorModifier.None);
    }
}
