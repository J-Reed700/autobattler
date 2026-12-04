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
    private readonly IReadOnlyList<EnemySpawnSpec> _spawns;
    private readonly EncounterDoctrine _doctrine;
    private readonly UnitCatalog _units;
    private readonly BattleRoster _roster;
    private readonly UnitSpawner _spawner;
    private readonly List<EnemySpawnSpec> _pending;
    private readonly List<SkippedSpawn> _skipped = [];

    public EnemyWaves(
        IReadOnlyList<EnemySpawnSpec> spawns,
        BreachDepthModifiers depth,
        EncounterDoctrine doctrine,
        UnitCatalog units,
        BattleRoster roster,
        UnitSpawner spawner)
    {
        _spawns = spawns;
        _doctrine = doctrine;
        _units = units;
        _roster = roster;
        _spawner = spawner;
        _pending = [.. ReinforcementWaves.Of(spawns, depth.Enemies)];
        TotalWaves = ReinforcementWaves.Total(_pending);
    }

    /// <summary>The pulse of the last wave, counted when the battle opens; the opening pulse when no wave is to come.</summary>
    public int TotalWaves { get; }

    public IReadOnlyList<EnemySpawnSpec> Pending => _pending.AsReadOnly();

    /// <summary>The spawns that never arrived, each with its reason, in the order they were due.</summary>
    public IReadOnlyList<SkippedSpawn> Skipped => _skipped.AsReadOnly();

    public bool AnyPending => _pending.Count > 0;

    public bool HasPendingBoss => _pending.Any(spawn => _units.Get(spawn.UnitDefId).Profile.UnitClass == UnitClass.Boss);

    public int? NextWavePulse => AnyPending ? _pending.Min(spawn => spawn.SpawnPulse) : null;

    public int NextWaveCount => NextWavePulse is int next ? _pending.Count(spawn => spawn.SpawnPulse == next) : 0;

    public int CurrentWave(int pulseNumber) => Math.Clamp(pulseNumber, ReinforcementWaves.OpeningPulse, TotalWaves);

    public UnitId? DoctrineBearerId => _doctrine.BearerId;

    /// <summary>
    /// Places the enemies of the first pulse, each by the one spawn rule: on its own hex, or on the nearest open hex
    /// when that is taken; when the board is full it does not arrive and is reported in <see cref="Skipped"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">A spawn names a hex off the board.</exception>
    public void SpawnOpening()
    {
        foreach (EnemySpawnSpec spawn in _spawns.Where(spawn => !ReinforcementWaves.IsReinforcement(spawn)))
        {
            Spawn(spawn);
        }
    }

    /// <summary>Brings in every wave due by <paramref name="pulseNumber"/>, the last listed first, by the same spawn rule.</summary>
    public void SpawnDue(int pulseNumber)
    {
        for (int i = _pending.Count - 1; i >= 0; i--)
        {
            EnemySpawnSpec spawn = _pending[i];
            if (spawn.SpawnPulse <= pulseNumber)
            {
                _pending.RemoveAt(i);
                Spawn(spawn);
            }
        }
    }

    private void Spawn(EnemySpawnSpec spawn)
    {
        HexCoord preferred = HexCoord.FromOffset(spawn.Col, spawn.Row);
        if (!_roster.Grid.IsInBounds(preferred))
        {
            throw new InvalidOperationException($"The spawn of {spawn.UnitDefId.Value} names hex ({spawn.Col}, {spawn.Row}), which is off the board.");
        }

        HexCoord? hex = _roster.Grid.IsOccupied(preferred) ? _roster.Grid.FindNearestOpenHex(preferred) : preferred;
        if (!hex.HasValue)
        {
            _skipped.Add(new SkippedSpawn(spawn, SpawnSkipReason.NoOpenHex));
            return;
        }

        Unit unit = _spawner.TrySpawn(_doctrine.ArrivalOf(spawn, _units.Get(spawn.UnitDefId), hex.Value))
            ?? throw new InvalidOperationException($"The spawn of {spawn.UnitDefId.Value} found hex {hex.Value} open, yet it was not placed.");
        _doctrine.Arrived(spawn, unit);
    }
}
