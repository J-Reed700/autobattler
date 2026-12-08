using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>A unit may be repositioned only in the Command Phase it was deployed in; the fighting that follows fixes it in place.</summary>
public sealed class RepositionWindowTests
{
    private static readonly UnitDefId AllyId = new("unit_net_ally");

    [Fact]
    public void AUnitDeployedInTheCommandPhaseIsFixedOnceTheClashBegins()
    {
        (BattleAggregate battle, Unit ally) = AnAllyDeployedThisCommandPhase();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.False(battle.CanRepositionUnit(ally.Id));
    }

    [Fact]
    public void AUnitDeployedInTheCommandPhaseIsFixedOnceTheBattleTurnsRealTime()
    {
        (BattleAggregate battle, Unit ally) = AnAllyDeployedThisCommandPhase();

        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);

        Assert.False(battle.CanRepositionUnit(ally.Id));
    }

    [Fact]
    public void AUnitDeployedInTheCommandPhaseIsFixedOnceTheNextOneOpens()
    {
        (BattleAggregate battle, Unit ally) = AnAllyDeployedThisCommandPhase();

        battle.BeginCommandPhase();

        Assert.False(battle.CanRepositionUnit(ally.Id));
    }

    private static (BattleAggregate Battle, Unit Ally) AnAllyDeployedThisCommandPhase()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build()).Build();
        battle.BeginCommandPhase();
        Unit? ally = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(1, 0), new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(ally);
        Assert.True(battle.CanRepositionUnit(ally.Id));
        return (battle, ally);
    }
}
