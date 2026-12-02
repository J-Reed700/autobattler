using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class UnitDeployedFormatterTests
{
    private static readonly UnitId Arrival = new(9);

    private readonly UnitDeployedFormatter _formatter = new();

    [Fact]
    public void DeploysThePlayersUnitUnderTheNameItsDefinitionGivesAndSightsItByThatName() =>
        Assert.Equal(
            LoggedEvent.Line($"{CombatLogMarkup.TimeTag(0)} [color=#6FACCF]DEPLOY[/color] [color=#ECEFF4]Astral Railgunner[/color]", isCommanderFocus: false) with
            {
                Sighting = new UnitSighting(Arrival, "Astral Railgunner", Faction.Player),
            },
            _formatter.Format(Deployed(tick: 0, Faction.Player), LogUnits.RosterWithContent()));

    [Fact]
    public void AnEnemyOnTheFieldFromTheStartIsAQuietBreach()
    {
        LoggedEvent logged = _formatter.Format(Deployed(tick: 0, Faction.Enemy), LogUnits.RosterWithContent());

        Assert.Equal(
            new CombatLogEntry($"{CombatLogMarkup.TimeTag(0)} [color=#C85360]BREACH[/color] [color=#ECEFF4]Astral Railgunner[/color]", IsCommanderFocus: false),
            logged.Entry);
        Assert.Equal(new UnitSighting(Arrival, "Astral Railgunner", Faction.Enemy), logged.Sighting);
    }

    [Fact]
    public void AnEnemyArrivingMidBattleIsABreachTheCommanderFilterKeeps() =>
        Assert.Equal(
            new CombatLogEntry($"{CombatLogMarkup.TimeTag(60)} [color=#C85360]BREACH[/color] [color=#ECEFF4]Astral Railgunner[/color]", IsCommanderFocus: true),
            _formatter.Format(Deployed(tick: 60, Faction.Enemy), LogUnits.RosterWithContent()).Entry);

    [Fact]
    public void ThePlayersUnitArrivingMidBattleIsAnOrdinaryDeploy() =>
        Assert.False(_formatter.Format(Deployed(tick: 60, Faction.Player), LogUnits.RosterWithContent()).Entry!.IsCommanderFocus);

    [Fact]
    public void AUnitTheContentDoesNotDefineGoesByItsDefinitionsId() =>
        Assert.Equal(
            new UnitSighting(Arrival, "railgunner", Faction.Player),
            _formatter.Format(Deployed(tick: 0, Faction.Player), LogUnits.Roster()).Sighting);

    private static UnitDeployedEvent Deployed(int tick, Faction faction) =>
        new(tick, Arrival, new UnitDefId("railgunner"), faction, new HexCoord(4, 0));
}
