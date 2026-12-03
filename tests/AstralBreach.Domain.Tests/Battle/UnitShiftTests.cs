using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Which swaps and dashes the battle refuses, and which moves it does not count as a shift.</summary>
public sealed class UnitShiftTests
{
    private static readonly HexCoord EnemyHex = HexCoord.FromOffset(5, 2);

    [Fact]
    public void AUnitIsNotSwappedWithItself()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        Assert.False(battle.TrySwapUnits(battle.PlayerCommanderId, battle.PlayerCommanderId));
    }

    /// <summary>A unit whose definition gives it no health enters the board already fallen; a swap leaves it where it lies.</summary>
    [Fact]
    public void AFallenUnitStillOnTheBoardIsNotSwapped()
    {
        UnitDefinition fallen = new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy").WithMaxHp(0).Build();
        BattleAggregate battle = new BattleBuilder().WithUnit(fallen).Build();
        UnitId enemyId = battle.Grid.GetOccupant(EnemyHex)!.Value;

        bool swapped = battle.TrySwapUnits(battle.PlayerCommanderId, enemyId);

        Assert.False(swapped);
        Assert.Equal(EnemyHex, battle.Grid.GetUnitPosition(enemyId));
    }

    /// <summary>A unit that ends where it began has not shifted, so nothing is reported.</summary>
    [Fact]
    public void AShiftThatEndsWhereItBeganIsNotReported()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        HexCoord commanderHex = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        battle.NotifyUnitShifted(battle.PlayerCommanderId, commanderHex, commanderHex, wasForced: true);
        battle.EventBus.Flush();

        Assert.DoesNotContain(events.Events, e => e is UnitShiftedEvent);
    }

    /// <summary>A dash that leaves the unit where it stood, as one toward its own hex does, is no dash.</summary>
    [Fact]
    public void ADashThatLeavesTheUnitWhereItStoodIsNoDash()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        HexCoord commanderHex = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;

        bool dashed = battle.TryDashUnitToward(battle.PlayerCommanderId, commanderHex, maxSteps: 3);

        Assert.False(dashed);
        Assert.Equal(commanderHex, battle.Grid.GetUnitPosition(battle.PlayerCommanderId));
    }
}
