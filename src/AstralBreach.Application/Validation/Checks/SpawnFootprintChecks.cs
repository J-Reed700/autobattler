using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>
/// Checks that no multi-hex unit's spawn footprint overlaps any other spawn's occupied hexes in an encounter.
/// </summary>
internal sealed class SpawnFootprintChecks(ContentProblemLog log, IContentCatalog catalog)
{
    public void CheckOverlaps(string encounterLocation, EncounterDefinition encounter)
    {
        var entries = BuildEntries(encounter);
        for (int i = 0; i < entries.Count; i++)
        {
            for (int j = i + 1; j < entries.Count; j++)
            {
                if (!InvolvesMultiHex(entries[i], entries[j]))
                {
                    continue;
                }

                if (FirstSharedHex(entries[i].Hexes, entries[j].Hexes) is HexCoord shared)
                {
                    (int col, int row) = shared.ToOffset();
                    log.Report(
                        ContentProblemKind.OverlappingSpawnFootprint,
                        $"{encounterLocation}.Spawns[{entries[j].Index}]",
                        string.Create(CultureInfo.InvariantCulture, $"Spawns[{entries[i].Index}] at {col}, {row}"));
                }
            }
        }
    }

    private List<(int Index, UnitFootprint Footprint, ImmutableArray<HexCoord> Hexes)> BuildEntries(EncounterDefinition encounter)
    {
        var list = new List<(int, UnitFootprint, ImmutableArray<HexCoord>)>(encounter.Spawns.Count);
        for (int i = 0; i < encounter.Spawns.Count; i++)
        {
            EnemySpawnSpec spawn = encounter.Spawns[i];
            UnitFootprint footprint = catalog.Units.TryGetValue(spawn.UnitDefId, out UnitDefinition? unit)
                ? unit.Profile.Footprint
                : UnitFootprint.Single;
            HexCoord anchor = HexCoord.FromOffset(spawn.Col, spawn.Row);
            list.Add((i, footprint, UnitFootprints.OccupiedHexes(footprint, anchor)));
        }

        return list;
    }

    private static bool InvolvesMultiHex(
        (int Index, UnitFootprint Footprint, ImmutableArray<HexCoord> Hexes) first,
        (int Index, UnitFootprint Footprint, ImmutableArray<HexCoord> Hexes) second) =>
        UnitFootprints.HexCount(first.Footprint) > 1 || UnitFootprints.HexCount(second.Footprint) > 1;

    private static HexCoord? FirstSharedHex(ImmutableArray<HexCoord> first, ImmutableArray<HexCoord> second)
    {
        for (int i = 0; i < first.Length; i++)
        {
            if (second.Contains(first[i]))
            {
                return first[i];
            }
        }

        return null;
    }
}
