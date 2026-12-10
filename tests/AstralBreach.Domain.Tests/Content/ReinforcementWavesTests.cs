using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Content;

public sealed class ReinforcementWavesTests
{
    private static readonly UnitDefId Enemy = new("enemy");

    private static EnemySpawnSpec Spawn(int pulse) => new(Enemy, 0, 0, StartingTier: PromotionTiers.Base, SpawnPulse: pulse);

    private static BreachEnemyModifiers EnemiesAt(int depth) => BreachDepthModifiers.ForDepth(depth).Enemies;

    [Fact]
    public void OnlyEnemiesDueAfterTheOpeningPulseAreReinforcements()
    {
        Assert.False(ReinforcementWaves.IsReinforcement(Spawn(1)));
        Assert.True(ReinforcementWaves.IsReinforcement(Spawn(2)));
    }

    [Fact]
    public void AnEncounterOfOpeningEnemiesOnlyIsOneWave()
    {
        Assert.Equal(1, ReinforcementWaves.Total([Spawn(1), Spawn(1)], EnemiesAt(0)));
        Assert.Equal(1, ReinforcementWaves.Total([], EnemiesAt(0)));
    }

    [Fact]
    public void TheLastWavesPulseIsTheWaveCount()
    {
        Assert.Equal(4, ReinforcementWaves.Total([Spawn(1), Spawn(2), Spawn(4)], EnemiesAt(0)));
    }

    [Fact]
    public void ADeepBreachBringsPulseTwoAndLaterWavesSoonerIncludingIntoTheOpeningWave()
    {
        BreachEnemyModifiers accelerated = EnemiesAt(4);

        Assert.True(accelerated.WavePulseReduction > 0);
        Assert.Equal(4, ReinforcementWaves.Total([Spawn(1), Spawn(5)], accelerated));
        Assert.Equal(2, ReinforcementWaves.Total([Spawn(3)], accelerated));
        Assert.Equal(1, ReinforcementWaves.Total([Spawn(2)], accelerated));
    }

    [Fact]
    public void ADeepBreachFoldsPulseTwoReinforcementsIntoTheOpeningWaveAndKeepsLaterWavesPending()
    {
        BreachEnemyModifiers accelerated = EnemiesAt(4);
        EnemySpawnSpec[] spawns = [Spawn(1), Spawn(5), Spawn(2), Spawn(3)];

        IReadOnlyList<EnemySpawnSpec> opening = ReinforcementWaves.Opening(spawns, accelerated);
        IReadOnlyList<EnemySpawnSpec> pending = ReinforcementWaves.Of(spawns, accelerated);

        Assert.Equal([1, 1], opening.Select(spawn => spawn.SpawnPulse));
        Assert.Equal([4, 2], pending.Select(spawn => spawn.SpawnPulse));
    }

    [Fact]
    public void StandardBreachDepthLeavesOpeningAndReinforcementWavesUnchanged()
    {
        BreachEnemyModifiers standard = EnemiesAt(0);
        EnemySpawnSpec[] spawns = [Spawn(1), Spawn(2), Spawn(3)];

        Assert.Equal([1], ReinforcementWaves.Opening(spawns, standard).Select(spawn => spawn.SpawnPulse));
        Assert.Equal([2, 3], ReinforcementWaves.Of(spawns, standard).Select(spawn => spawn.SpawnPulse));
    }
}
