using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The encounter's doctrine in this battle: the one spawn marked its bearer arrives carrying the doctrine's triggers,
/// which hold while it lives. A bearer that never arrives, its hex lost to a full board, never brings the doctrine.
/// </summary>
internal sealed class EncounterDoctrine
{
    private readonly DoctrineDefinition? _doctrine;

    /// <exception cref="ArgumentException">
    /// The spawns mark no bearer for a doctrine, more than one, or one for no doctrine; content validation reports each.
    /// </exception>
    public EncounterDoctrine(DoctrineDefinition? doctrine, IReadOnlyList<EnemySpawnSpec> spawns)
    {
        int bearers = spawns.Count(spawn => spawn.IsDoctrineBearer);
        int expected = doctrine is null ? 0 : 1;
        if (bearers != expected)
        {
            throw new ArgumentException(
                $"Doctrine '{doctrine?.Id}' needs {expected} bearer(s) among the encounter's spawns; {bearers} are marked.", nameof(spawns));
        }

        _doctrine = doctrine;
    }

    /// <summary>The bearer once it has arrived; null before, and for good when it never does.</summary>
    public UnitId? BearerId { get; private set; }

    /// <summary>The arrival of <paramref name="spawn"/>'s unit, carrying its starting tier and any doctrine triggers.</summary>
    public UnitArrival ArrivalOf(EnemySpawnSpec spawn, UnitDefinition definition, HexCoord at)
    {
        UnitArrival arrival = UnitArrival.Fresh(definition, Faction.Enemy, at) with { StartingTier = spawn.StartingTier };
        return spawn.IsDoctrineBearer ? arrival with { DoctrineTriggers = _doctrine!.Triggers } : arrival;
    }

    /// <summary>Notes the bearer when <paramref name="spawn"/> is it and its unit arrived.</summary>
    public void Arrived(EnemySpawnSpec spawn, Unit unit)
    {
        if (spawn.IsDoctrineBearer)
        {
            BearerId = unit.Id;
        }
    }
}
