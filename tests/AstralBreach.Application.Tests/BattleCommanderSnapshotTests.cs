using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>The battle's commander status names the commander's unit, so a screen never finds it by class.</summary>
public sealed class BattleCommanderSnapshotTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void TheCommanderStatusNamesThePlayersCommanderUnit()
    {
        BattleSnapshot snapshot = TestHelpers.CreateBattle(_catalog, TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId)).GetSnapshot();

        UnitSnapshot commander = Assert.IsType<UnitSnapshot>(snapshot.CommanderUnit);
        Assert.Equal(snapshot.Commander.UnitId, commander.Id);
        Assert.Equal(UnitClass.Commander, commander.Profile.UnitClass);
        Assert.Equal(Faction.Player, commander.Faction);
    }
}
