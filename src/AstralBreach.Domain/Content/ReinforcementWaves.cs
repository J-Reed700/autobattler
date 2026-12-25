namespace AstralBreach.Domain.Content;

/// <summary>
/// The waves an encounter sends after its opening enemies, as a breach depth brings them: the one rule the battle
/// schedules its reinforcements by and the map counts an encounter's waves by.
/// </summary>
public static class ReinforcementWaves
{
    /// <summary>The pulse a battle opens on: its first clash pulse, or the first of a real-time battle. Enemies due then are the opening wave.</summary>
    public const int OpeningPulse = 1;

    /// <summary>The first pulse whose wave a deep breach brings sooner; a wave due before it keeps its pulse.</summary>
    public const int FirstHastenedPulse = 2;

    /// <summary>The earliest pulse a hastened wave arrives on: the opening pulse.</summary>
    private const int EarliestHastenedArrival = OpeningPulse;

    /// <summary>Whether <paramref name="spawn"/> arrives after the battle's opening pulse.</summary>
    public static bool IsReinforcement(EnemySpawnSpec spawn)
    {
        ArgumentNullException.ThrowIfNull(spawn);
        return spawn.SpawnPulse > OpeningPulse;
    }

    /// <summary>
    /// The opening wave among <paramref name="spawns"/> at a breach whose enemies <paramref name="enemies"/> describes:
    /// every enemy already due on <see cref="OpeningPulse"/>, plus any reinforcement hastened onto it by a deep breach.
    /// </summary>
    public static IReadOnlyList<EnemySpawnSpec> Opening(IEnumerable<EnemySpawnSpec> spawns, BreachEnemyModifiers enemies)
    {
        ArgumentNullException.ThrowIfNull(spawns);
        ArgumentNullException.ThrowIfNull(enemies);
        return [.. spawns.Select(spawn => Hastened(spawn, enemies.WavePulseReduction)).Where(static spawn => !IsReinforcement(spawn))];
    }

    /// <summary>
    /// The reinforcements still arriving after <see cref="OpeningPulse"/> among <paramref name="spawns"/> at a breach
    /// whose enemies <paramref name="enemies"/> describes: a deep breach brings a wave due at
    /// <see cref="FirstHastenedPulse"/> or later sooner, folding Pulse 2 reinforcements into the opening wave.
    /// </summary>
    public static IReadOnlyList<EnemySpawnSpec> Of(IEnumerable<EnemySpawnSpec> spawns, BreachEnemyModifiers enemies)
    {
        ArgumentNullException.ThrowIfNull(spawns);
        ArgumentNullException.ThrowIfNull(enemies);
        return [.. spawns.Select(spawn => Hastened(spawn, enemies.WavePulseReduction)).Where(IsReinforcement)];
    }

    /// <summary>The pulse of the last wave of <paramref name="reinforcements"/>; the opening pulse when none is to come.</summary>
    public static int Total(IReadOnlyList<EnemySpawnSpec> reinforcements)
    {
        ArgumentNullException.ThrowIfNull(reinforcements);
        return reinforcements.Count > 0 ? reinforcements.Max(spawn => spawn.SpawnPulse) : OpeningPulse;
    }

    /// <summary>The waves a battle against <paramref name="spawns"/> brings at a breach whose enemies <paramref name="enemies"/> describes.</summary>
    public static int Total(IEnumerable<EnemySpawnSpec> spawns, BreachEnemyModifiers enemies) => Total(Of(spawns, enemies));

    private static EnemySpawnSpec Hastened(EnemySpawnSpec spawn, int pulseReduction)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pulseReduction);
        return pulseReduction > 0 && spawn.SpawnPulse >= FirstHastenedPulse
            ? spawn with { SpawnPulse = Math.Max(EarliestHastenedArrival, spawn.SpawnPulse - pulseReduction) }
            : spawn;
    }
}
