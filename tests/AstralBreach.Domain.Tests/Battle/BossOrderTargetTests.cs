using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// A boss entering a phase picks its squad order's target from the living foes on the board. Every living unit stands on
/// the board, so a living foe missing from it is a fault the phase shift reports, not a foe it quietly leaves out.
/// </summary>
public sealed class BossOrderTargetTests
{
    private static readonly UnitDefId AllyId = new("unit_net_order_ally");

    private static UnitDefinition Boss(BossSquadOrder order) => new(
        BattleBuilder.EnemyId,
        "Order Boss",
        new UnitProfile(UnitClass.Boss, MovementArchetype.Anchor, TargetingPriority.Nearest, [], Footprint: UnitFootprint.Single),
        new UnitStats(100, new UnitOffense(10, 10, 1.0, 0.0, 1.5), 0, new UnitMana(0, 0.0), 0.0, 1, 0),
        Reforming: false,
        new UnitKit(
            [],
            BossPhases: [new BossPhaseDefinition("Order", 0.60, MovementArchetype.Anchor, TargetingPriority.Nearest, new BossPhaseTransition(false, false, order), [], PhaseAbility: null)]));

    [Theory]
    [InlineData(BossSquadOrder.FocusAggressor)]
    [InlineData(BossSquadOrder.FocusWeakest)]
    [InlineData(BossSquadOrder.FocusCaster)]
    public void ALivingFoeOffTheBoardIsAFaultWhenTheBossPicksItsOrderTarget(BossSquadOrder order)
    {
        BattleBuilder builder = new BattleBuilder()
            .WithUnit(Boss(order))
            .WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Order Ally").Build());
        BattleAggregate battle = builder.Build();
        Unit boss = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        HexCoord freeHex = battle.Grid.AllHexes.First(hex => battle.Grid.IsInStartingZone(Faction.Player, hex) && !battle.Grid.IsOccupied(hex));
        Unit straggler = battle.TryDeployUnitFromCard(AllyId, Faction.Player, freeHex, new CardInstanceId(1), DeployedCardLoadouts.Plain)!;
        builder.Grid.Remove(straggler.Id);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        var thrown = Assert.Throws<InvalidOperationException>(
            () => battle.DealDamage(battle.PlayerCommanderId, boss.Id, 45, DamageType.True, DamageOrigin.Ability));

        Assert.Contains("is not on the board", thrown.Message, StringComparison.Ordinal);
    }
}
