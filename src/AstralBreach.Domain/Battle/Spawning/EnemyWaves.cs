using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Spawning;

/// <summary>
/// The encounter's enemies: those on the board when the battle opens, and the waves still to come, each due at its
/// pulse. A deep breach brings the later waves sooner.
/// </summary>
internal sealed class EnemyWaves
{
    private readonly IReadOnlyList<EnemySpawnSpec> _spawns;
    private readonly UnitCatalog _units;
    private readonly BattleRoster _roster;
    private readonly UnitSpawner _spawner;
    private readonly List<EnemySpawnSpec> _pending;

    public EnemyWaves(IReadOnlyList<EnemySpawnSpec> spawns, BreachDepthModifiers depth, UnitCatalog units, BattleRoster roster, UnitSpawner spawner)
    {
        _spawns = spawns;
        _units = units;
        _roster = roster;
        _spawner = spawner;
        _pending = [.. spawns.Where(IsReinforcement).Select(spawn => Hastened(spawn, depth.WavePulseReduction))];
        TotalWaves = _pending.Count > 0 ? _pending.Max(spawn => spawn.SpawnPulse) : 1;
    }

    /// <summary>The pulse of the last wave, counted when the battle opens; 1 when no wave is to come.</summary>
    public int TotalWaves { get; }

    public IReadOnlyList<EnemySpawnSpec> Pending => _pending;

    public bool AnyPending => _pending.Count > 0;

    public int? NextWavePulse => AnyPending ? _pending.Min(spawn => spawn.SpawnPulse) : null;

    public int NextWaveCount => NextWavePulse is int next ? _pending.Count(spawn => spawn.SpawnPulse == next) : 0;

    public int CurrentWave(int pulseNumber) => Math.Clamp(pulseNumber, 1, TotalWaves);

    /// <summary>
    /// Places the enemies of the first pulse. One whose hex is taken stands on the nearest open hex; when the board
    /// is full it is offered its own hex, which is refused, so it never arrives, though its unit id is spent.
    /// </summary>
    public void SpawnOpening()
    {
        foreach (EnemySpawnSpec spawn in _spawns.Where(spawn => !IsReinforcement(spawn)))
        {
            UnitDefinition definition = _units.Get(spawn.UnitDefId);
            HexCoord hex = HexCoord.FromOffset(spawn.Col, spawn.Row);
            HexCoord at = _roster.Grid.IsOccupied(hex) ? _roster.Grid.FindNearestOpenHex(hex) ?? hex : hex;
            _spawner.TrySpawn(UnitArrival.Fresh(definition, Faction.Enemy, at));
        }
    }

    /// <summary>
    /// Brings in every wave due by <paramref name="pulseNumber"/>, the last listed first. One whose hex is taken
    /// stands on the nearest open hex; when the board is full it does not arrive.
    /// </summary>
    public void SpawnDue(int pulseNumber)
    {
        for (int i = _pending.Count - 1; i >= 0; i--)
        {
            EnemySpawnSpec spawn = _pending[i];
            if (spawn.SpawnPulse > pulseNumber)
            {
                continue;
            }

            _pending.RemoveAt(i);
            UnitDefinition definition = _units.Get(spawn.UnitDefId);
            HexCoord preferred = HexCoord.FromOffset(spawn.Col, spawn.Row);
            HexCoord? hex = _roster.Grid.IsOccupied(preferred) ? _roster.Grid.FindNearestOpenHex(preferred) : preferred;
            if (hex.HasValue)
            {
                _spawner.TrySpawn(UnitArrival.Fresh(definition, Faction.Enemy, hex.Value));
            }
        }
    }

    private static bool IsReinforcement(EnemySpawnSpec spawn) => spawn.SpawnPulse > 1;

    /// <summary>A deep breach brings a wave due at pulse 3 or later sooner, though never before pulse 2.</summary>
    private static EnemySpawnSpec Hastened(EnemySpawnSpec spawn, int pulseReduction) =>
        pulseReduction > 0 && spawn.SpawnPulse >= 3
            ? spawn with { SpawnPulse = Math.Max(2, spawn.SpawnPulse - pulseReduction) }
            : spawn;
}
