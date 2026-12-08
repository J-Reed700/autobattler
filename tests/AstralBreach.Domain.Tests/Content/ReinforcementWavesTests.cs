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
    public void ADeepBreachBringsALateWaveSoonerButNeverBeforePulseTwo()
    {
        BreachEnemyModifiers accelerated = EnemiesAt(4);

        Assert.True(accelerated.WavePulseReduction > 0);
        Assert.Equal(4, ReinforcementWaves.Total([Spawn(1), Spawn(5)], accelerated));
        Assert.Equal(2, ReinforcementWaves.Total([Spawn(3)], accelerated));
        Assert.Equal(2, ReinforcementWaves.Total([Spawn(2)], accelerated));
    }

    [Fact]
    public void TheReinforcementsKeepTheirOrderAndLoseTheOpeningEnemies()
    {
        IReadOnlyList<EnemySpawnSpec> waves = ReinforcementWaves.Of([Spawn(1), Spawn(5), Spawn(2)], EnemiesAt(4));

        Assert.Equal([4, 2], waves.Select(spawn => spawn.SpawnPulse));
    }
}
