using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Ranks an encounter's baseline combat threat from its enemy spawns' stats and backline-dive pressure, so the map
/// generator can reserve the gentler half of Act 1 skirmishes for the opening floors without naming encounter IDs.
/// </summary>
internal static class EncounterThreat
{
    private const double DpsWeight = 5.0;
    private const double PhaseStalkerWeight = 30.0;

    /// <summary>Total threat score of <paramref name="encounter"/> from its spawns in <paramref name="units"/>.</summary>
    public static double Score(EncounterDefinition encounter, IReadOnlyDictionary<UnitDefId, UnitDefinition> units)
    {
        ArgumentNullException.ThrowIfNull(encounter);
        ArgumentNullException.ThrowIfNull(units);

        double total = 0.0;
        foreach (EnemySpawnSpec spawn in encounter.Spawns)
        {
            if (!units.TryGetValue(spawn.UnitDefId, out UnitDefinition? unit))
            {
                throw new InvalidOperationException($"Encounter {encounter.Id} names unknown unit {spawn.UnitDefId}.");
            }

            total += UnitThreat(unit);
        }

        return total;
    }

    private static double UnitThreat(UnitDefinition unit)
    {
        double dps = unit.BaseStats.Offense.Attack * unit.BaseStats.Offense.Haste;
        double stalkerPressure = unit.Profile.MovementArchetype == MovementArchetype.PhaseStalker ? PhaseStalkerWeight : 0.0;
        return unit.BaseStats.MaxHp + (DpsWeight * dps) + stalkerPressure;
    }
}
