using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The encounter's enemies: those on the board when the battle opens, and the waves still to come, each due at its
/// pulse. A deep breach brings the later waves sooner. The doctrine's bearer arrives with its triggers.
/// </summary>
internal sealed class EnemyWaves
{
    private readonly IReadOnlyList<EnemySpawnSpec> _opening;
    private readonly EncounterDoctrine _doctrine;
    private readonly UnitCatalog _units;
    private readonly BattleRoster _roster;
    private readonly UnitSpawner _spawner;
    private readonly List<EnemySpawnSpec> _pending;
    private readonly List<SkippedSpawn> _skipped = [];
    private int _highestSpawnedPulse = ReinforcementWaves.OpeningPulse;

    public EnemyWaves(
        IReadOnlyList<EnemySpawnSpec> spawns,
        BreachDepthModifiers depth,
        EncounterDoctrine doctrine,
        UnitCatalog units,
        BattleRoster roster,
        UnitSpawner spawner)
    {
        _opening = [.. ReinforcementWaves.Opening(spawns, depth.Enemies)];
        _doctrine = doctrine;
        _units = units;
        _roster = roster;
        _spawner = spawner;
        _pending = [.. ReinforcementWaves.Of(spawns, depth.Enemies)];
        Pending = _pending.AsReadOnly();
        Skipped = _skipped.AsReadOnly();
        TotalWaves = ReinforcementWaves.Total(_pending);
    }

    /// <summary>The pulse of the last wave, counted when the battle opens; the opening pulse when no wave is to come.</summary>
    public int TotalWaves { get; }

    public IReadOnlyList<EnemySpawnSpec> Pending { get; }

    /// <summary>The spawns that never arrived, each with its reason, in the order they were due.</summary>
    public IReadOnlyList<SkippedSpawn> Skipped { get; }

    public bool AnyPending => _pending.Count > 0;

    public bool HasPendingBoss => _pending.Any(spawn => _units.Get(spawn.UnitDefId).Profile.UnitClass == UnitClass.Boss);

    public int? NextWavePulse => AnyPending ? _pending.Min(spawn => spawn.SpawnPulse) : null;

    public int NextWaveCount => NextWavePulse is int next ? _pending.Count(spawn => spawn.SpawnPulse == next) : 0;

    public int CurrentWave(int pulseNumber) =>
        Math.Clamp(Math.Max(pulseNumber, _highestSpawnedPulse), ReinforcementWaves.OpeningPulse, TotalWaves);

    public UnitId? DoctrineBearerId => _doctrine.BearerId;

    /// <summary>
    /// Places the enemies of the first pulse, each by the one spawn rule: on its own hex, or on the nearest open hex
    /// when that is taken; when the board is full it does not arrive and is reported in <see cref="Skipped"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">A spawn names a hex off the board.</exception>
    public void SpawnOpening()
    {
        foreach (EnemySpawnSpec spawn in _opening)
        {
            Spawn(spawn);
        }
    }

    /// <summary>Brings in every wave due by <paramref name="pulseNumber"/>, the last listed first, by the same spawn rule.</summary>
    public IReadOnlyList<Unit> SpawnDue(int pulseNumber) =>
        SpawnWhere(spawn => spawn.SpawnPulse <= pulseNumber, pulseNumber);

    /// <summary>Brings in the earliest pending wave ahead of its scheduled pulse, if any remain.</summary>
    public IReadOnlyList<Unit> SpawnNextWave()
    {
        if (NextWavePulse is not int nextPulse)
        {
            return [];
        }

        return SpawnWhere(spawn => spawn.SpawnPulse == nextPulse, nextPulse);
    }

    private List<Unit> SpawnWhere(Func<EnemySpawnSpec, bool> due, int wavePulse)
    {
        var spawned = new List<Unit>();
        bool anyMatched = false;
        for (int i = _pending.Count - 1; i >= 0; i--)
        {
            EnemySpawnSpec spawn = _pending[i];
            if (due(spawn))
            {
                anyMatched = true;
                _pending.RemoveAt(i);
                if (Spawn(spawn) is { } arrived)
                {
                    spawned.Add(arrived);
                }
            }
        }

        if (anyMatched)
        {
            _highestSpawnedPulse = Math.Max(_highestSpawnedPulse, wavePulse);
        }

        return spawned;
    }

    private Unit? Spawn(EnemySpawnSpec spawn)
    {
        UnitDefinition definition = _units.Get(spawn.UnitDefId);
        UnitFootprint footprint = definition.Profile.Footprint;
        HexCoord preferred = HexCoord.FromOffset(spawn.Col, spawn.Row);
        if (!UnitFootprints.OccupiedHexes(footprint, preferred).All(_roster.Grid.IsInBounds))
        {
            throw new InvalidOperationException($"The spawn of {spawn.UnitDefId.Value} names hex ({spawn.Col}, {spawn.Row}), which is off the board.");
        }

        HexCoord? hex = _roster.Grid.CanPlace(preferred, footprint)
            ? preferred
            : _roster.Grid.FindNearestOpenAnchor(preferred, footprint);
        if (!hex.HasValue)
        {
            _skipped.Add(new SkippedSpawn(spawn, SpawnSkipReason.NoOpenHex));
            return null;
        }

        Unit unit = _spawner.TrySpawn(_doctrine.ArrivalOf(spawn, definition, hex.Value))
            ?? throw new InvalidOperationException($"The spawn of {spawn.UnitDefId.Value} found hex {hex.Value} open, yet it was not placed.");
        _doctrine.Arrived(spawn, unit);
        return unit;
    }
}
