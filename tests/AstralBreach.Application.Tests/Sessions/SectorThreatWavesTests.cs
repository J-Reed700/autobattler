using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The act map's snapshot says how many waves the battle at each node brings, counted as the battle counts them, so the
/// map's dossier never counts them itself.
/// </summary>
public sealed class SectorThreatWavesTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261201UL;

    private readonly RealContentFixture _content;

    public SectorThreatWavesTests(RealContentFixture content) => _content = content;

    private ActMapSnapshot MapAt(int breachDepth) =>
        _content.StartRun(new InMemoryRunRepository(), Seed, breachDepth: breachDepth).GetSnapshot().Map;

    private int WavesOf(string encounter, int depth) =>
        MapAt(depth).Nodes.Single(node => node.EncounterId == new EncounterDefId(encounter)).Threat.TotalWaves;

    [Fact]
    public void ARoomWithNoBattleBringsNoWave()
    {
        ActMapSnapshot map = MapAt(0);

        Assert.All(map.Nodes.Where(node => node.EncounterId is null), node => Assert.Equal(0, node.Threat.TotalWaves));
    }

    // An encounter spawning at pulses 1 and 2 brings 2 waves; one whose last wave is due at pulse 3 brings 3, or 2 at a
    // breach deep enough to hasten it.
    [Theory]
    [InlineData("enc_elite_rift_stalkers", 0, 3)]
    [InlineData("enc_elite_rift_stalkers", 5, 2)]
    public void ABattleBringsTheWavesItsEncounterSpawnsAtTheBreachDepth(string encounter, int depth, int waves)
    {
        Assert.Equal(waves, WavesOf(encounter, depth));
    }

    [Fact]
    public void ADeepBreachBringsALateWaveSoonerThanTheStandardBreachDoes()
    {
        ActMapSnapshot standard = MapAt(0);
        ActMapSnapshot deep = MapAt(5);

        MapNodeSnapshot lateWaves = standard.Nodes.First(node =>
            node.EncounterId is { } id && _content.Catalog.GetEncounter(id).Spawns.Any(spawn => spawn.SpawnPulse >= 3));

        Assert.True(deep.GetNode(lateWaves.Id).Threat.TotalWaves < lateWaves.Threat.TotalWaves);
    }
}
