using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests;

/// <summary>The act map snapshot carries each act's Domain-owned floor layout, so a screen never re-derives it.</summary>
public sealed class ActMapSnapshotTests(RealContentFixture content) : IClassFixture<RealContentFixture>
{
    [Fact]
    public void StandardActMapSnapshotCarriesDomainMilestoneAndBossFloors()
    {
        RunSession session = content.StartRun(new InMemoryRunRepository(), seed: 7UL);
        ActMapSnapshot map = session.GetSnapshot().Map;
        ActMapSpec expected = ActMapLayout.ForAct(1);

        Assert.Equal(expected.TotalFloors, map.TotalFloors);
        Assert.Equal(expected.LanesPerFloor, map.LanesPerFloor);
        Assert.Equal(expected.BossFloor, map.BossFloor);
        Assert.Equal(expected.MidActVaultFloor, map.VaultFloor);
        Assert.Equal(expected.PreBossForgeFloor, map.ForgeFloor);
        Assert.Equal(expected.SectorSpans.Length, map.Layout.SectorSpans.Count);
    }

    [Fact]
    public void MythicActMapLayoutOmitsStandardMilestonesAndUsesMythicBossFloor()
    {
        ActMapSpec mythic = ActMapLayout.ForAct(RunActs.Total);

        Assert.Equal(ActMapLayout.MythicTotalFloors, mythic.TotalFloors);
        Assert.Equal(ActMapLayout.MythicBossFloor, mythic.BossFloor);
        Assert.Null(mythic.MidActVaultFloor);
        Assert.Null(mythic.PreBossForgeFloor);
        Assert.Equal(3, mythic.SectorSpans.Length);
    }
}
