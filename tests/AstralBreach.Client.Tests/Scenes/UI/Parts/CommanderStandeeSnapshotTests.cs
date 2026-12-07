using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Parts;

public sealed class CommanderStandeeSnapshotTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void BuildsCommanderStandeeSnapshotFromCatalogDefinition()
    {
        CommanderDefinition commander = _catalog.GetCommander(new CommanderDefId("vaelis"));
        UnitDefinition unit = _catalog.GetUnit(commander.UnitDefId);

        UnitSnapshot snapshot = CommanderStandeeSnapshot.For(commander, _catalog);

        Assert.Equal(new UnitId(1), snapshot.Id);
        Assert.Equal(Faction.Player, snapshot.Faction);
        Assert.Equal(commander.UnitDefId, snapshot.Profile.DefId);
        Assert.Equal(UnitClass.Commander, snapshot.Profile.UnitClass);
        Assert.True(snapshot.Profile.IsLegendaryHero);
        Assert.Equal(unit.BaseStats.MaxHp, snapshot.Stats.MaxHp);
        Assert.Equal(unit.BaseStats.Mana.Max, snapshot.Stats.MaxMana);
        Assert.Equal(PromotionStage.Base, snapshot.Loadout.Stage);
    }
}
