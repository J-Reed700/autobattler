using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>When two units deployed in this Command Phase may trade hexes.</summary>
public sealed class RepositionTradeTests
{
    private static readonly UnitDefId BannerId = new("unit_net_banner");
    private static readonly UnitDefId AllyId = new("unit_net_ally");

    /// <summary>
    /// A trade must leave both units in the deploy zone. An ally beside a Banner, past the starting columns, stands in
    /// the zone only because of that Banner, so the Banner cannot take the ally's hex.
    /// </summary>
    [Fact]
    public void AUnitCannotTradeHexesWithTheBannerThatPutsItsHexInTheZone()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder().Named(BannerId, "Net Banner").OfClass(UnitClass.Banner).Build())
            .WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build())
            .Build();
        battle.BeginCommandPhase();
        HexCoord bannerHex = HexCoord.FromOffset(2, 0);
        Assert.NotNull(battle.TryDeployUnitFromCard(BannerId, Faction.Player, bannerHex, new CardInstanceId(1), DeployedCardLoadouts.Plain));
        Unit? ally = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(3, 0), new CardInstanceId(2), DeployedCardLoadouts.Plain);
        Assert.NotNull(ally);

        Assert.False(battle.IsValidRepositionDestination(ally.Id, bannerHex));
    }

    /// <summary>Only a unit deployed in this Command Phase trades hexes, so none trades with the commander.</summary>
    [Fact]
    public void AUnitCannotTradeHexesWithTheCommander()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build()).Build();
        battle.BeginCommandPhase();
        HexCoord commanderHex = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        Unit? ally = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(1, 0), new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(ally);

        Assert.False(battle.IsValidRepositionDestination(ally.Id, commanderHex));
    }

    /// <summary>A trade of hexes is reported as two moves, one for each unit.</summary>
    [Fact]
    public void ATradeOfHexesIsReportedAsAMoveOfEachUnit()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build()).Build();
        battle.BeginCommandPhase();
        HexCoord first = HexCoord.FromOffset(1, 0);
        HexCoord second = HexCoord.FromOffset(1, 1);
        Unit? mover = battle.TryDeployUnitFromCard(AllyId, Faction.Player, first, new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Unit? other = battle.TryDeployUnitFromCard(AllyId, Faction.Player, second, new CardInstanceId(2), DeployedCardLoadouts.Plain);
        Assert.NotNull(mover);
        Assert.NotNull(other);
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        Assert.True(battle.TryRepositionUnit(mover.Id, second));

        (UnitId, HexCoord, HexCoord)[] moves = [(mover.Id, first, second), (other.Id, second, first)];
        Assert.Equal(moves, events.Events.OfType<UnitMovedEvent>().Select(moved => (moved.UnitId, moved.From, moved.To)));
    }
}
