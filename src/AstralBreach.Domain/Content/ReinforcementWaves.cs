namespace AstralBreach.Domain.Content;

/// <summary>
/// The waves an encounter sends after its opening enemies, as a breach depth brings them: the one rule the battle
/// schedules its reinforcements by and the map counts an encounter's waves by.
/// </summary>
public static class ReinforcementWaves
{
    /// <summary>Whether <paramref name="spawn"/> arrives after the battle's opening pulse.</summary>
    public static bool IsReinforcement(EnemySpawnSpec spawn)
    {
        ArgumentNullException.ThrowIfNull(spawn);
        return spawn.SpawnPulse > 1;
    }

    /// <summary>
    /// The reinforcements among <paramref name="spawns"/> at a breach whose enemies <paramref name="enemies"/> describes:
    /// a deep breach brings a wave due at pulse 3 or later sooner, though never before pulse 2.
    /// </summary>
    public static IReadOnlyList<EnemySpawnSpec> Of(IEnumerable<EnemySpawnSpec> spawns, BreachEnemyModifiers enemies)
    {
        ArgumentNullException.ThrowIfNull(spawns);
        ArgumentNullException.ThrowIfNull(enemies);
        return [.. spawns.Where(IsReinforcement).Select(spawn => Hastened(spawn, enemies.WavePulseReduction))];
    }

    /// <summary>The pulse of the last wave of <paramref name="reinforcements"/>; 1 when none is to come.</summary>
    public static int Total(IReadOnlyList<EnemySpawnSpec> reinforcements)
    {
        ArgumentNullException.ThrowIfNull(reinforcements);
        return reinforcements.Count > 0 ? reinforcements.Max(spawn => spawn.SpawnPulse) : 1;
    }

    /// <summary>The waves a battle against <paramref name="spawns"/> brings at a breach whose enemies <paramref name="enemies"/> describes.</summary>
    public static int Total(IEnumerable<EnemySpawnSpec> spawns, BreachEnemyModifiers enemies) => Total(Of(spawns, enemies));

    private static EnemySpawnSpec Hastened(EnemySpawnSpec spawn, int pulseReduction) =>
        pulseReduction > 0 && spawn.SpawnPulse >= 3
            ? spawn with { SpawnPulse = Math.Max(2, spawn.SpawnPulse - pulseReduction) }
            : spawn;
}
