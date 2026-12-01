using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog;

public sealed class CombatLogRosterTests
{
    private readonly CombatLogRoster _roster = new();

    [Fact]
    public void NamesAUnitItHasNotSeenByItsIdAndDoesNotCountItThePlayers()
    {
        Assert.Equal("Unit#7", _roster.NameOf(new UnitId(7)));
        Assert.False(_roster.IsPlayerUnit(new UnitId(7)));
        Assert.False(_roster.IsCommander(new UnitId(7)));
    }

    [Fact]
    public void KnowsEachUnitOnASnapshotByItsNameAndSide()
    {
        _roster.Index(LogUnits.Battle());

        Assert.Equal("Astral Railgunner", _roster.NameOf(LogUnits.Railgunner.Id));
        Assert.True(_roster.IsPlayerUnit(LogUnits.Railgunner.Id));
        Assert.Equal("Rift Hound", _roster.NameOf(LogUnits.Hound.Id));
        Assert.False(_roster.IsPlayerUnit(LogUnits.Hound.Id));
    }

    [Fact]
    public void ALaterSightingOfAUnitReplacesTheEarlierOne()
    {
        _roster.Sight(LogUnits.Hound);
        _roster.Sight(LogUnits.Hound with { Name = "Turned Hound", Faction = Faction.Player });

        Assert.Equal("Turned Hound", _roster.NameOf(LogUnits.Hound.Id));
        Assert.True(_roster.IsPlayerUnit(LogUnits.Hound.Id));
    }

    [Fact]
    public void TellsACommanderOnlyByANameThatSaysSoInAnyCase()
    {
        var shouting = new UnitSighting(new UnitId(4), "Void COMMANDER", Faction.Enemy);
        var unnamed = new UnitSighting(new UnitId(5), "Kaelen, The Reef Symbiont", Faction.Player);
        _roster.Sight(LogUnits.Commander);
        _roster.Sight(shouting);
        _roster.Sight(unnamed);

        Assert.True(_roster.IsCommander(LogUnits.Commander.Id));
        Assert.True(_roster.IsCommander(shouting.Id));
        // Going by the name misses a commander whose name doesn't say so.
        Assert.False(_roster.IsCommander(unnamed.Id));
    }

    [Fact]
    public void NamesDefinitionsAndAbilitiesByTheirIdsWhileItHasNoContent()
    {
        Assert.Equal("railgunner", _roster.UnitDefinitionName(new UnitDefId("railgunner")));
        Assert.Equal("ab_rail_pierce", _roster.AbilityName(new AbilityDefId("ab_rail_pierce")));
    }

    [Fact]
    public void NamesDefinitionsAndAbilitiesFromItsContentAndTheRestByTheirIds()
    {
        _roster.Reset(TestContent.LoadCatalog());

        Assert.Equal("Astral Railgunner", _roster.UnitDefinitionName(new UnitDefId("railgunner")));
        Assert.Equal("Hypervelocity Lance", _roster.AbilityName(new AbilityDefId("ab_rail_pierce")));
        Assert.Equal("unit_missing", _roster.UnitDefinitionName(new UnitDefId("unit_missing")));
        Assert.Equal("ab_missing", _roster.AbilityName(new AbilityDefId("ab_missing")));
    }

    [Fact]
    public void ResetForgetsEveryUnitItHasSeen()
    {
        _roster.Sight(LogUnits.Commander);

        _roster.Reset(TestContent.LoadCatalog());

        Assert.Equal("Unit#1", _roster.NameOf(LogUnits.Commander.Id));
    }
}
