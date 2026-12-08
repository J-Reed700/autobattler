using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How a reposition onto an open hex is reported.</summary>
public sealed class RepositionMoveTests
{
    private static readonly UnitDefId AllyId = new("unit_net_ally");

    /// <summary>A reposition is reported as it is made: its move reaches listeners with no later flush to wait for.</summary>
    [Fact]
    public void AMoveOntoAnOpenHexIsReportedAtOnce()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build()).Build();
        battle.BeginCommandPhase();
        HexCoord origin = HexCoord.FromOffset(1, 0);
        HexCoord destination = HexCoord.FromOffset(1, 1);
        Unit? ally = battle.TryDeployUnitFromCard(AllyId, Faction.Player, origin, new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(ally);
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        Assert.True(battle.TryRepositionUnit(ally.Id, destination));

        UnitMovedEvent moved = Assert.Single(events.Events.OfType<UnitMovedEvent>());
        Assert.Equal((ally.Id, origin, destination), (moved.UnitId, moved.From, moved.To));
    }
}
