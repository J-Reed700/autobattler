using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Which units a knockback moves, and what it reports.</summary>
public sealed class KnockbackTests
{
    private static readonly HexCoord EnemyHex = HexCoord.FromOffset(5, 2);

    /// <summary>
    /// A unit whose definition gives it no health enters the board already fallen, and nothing takes it off. A
    /// knockback leaves it where it lies.
    /// </summary>
    [Fact]
    public void AFallenUnitStillOnTheBoardIsNotKnockedBack()
    {
        UnitDefinition fallen = new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy").WithMaxHp(0).Build();
        BattleAggregate battle = new BattleBuilder().WithUnit(fallen).Build();
        UnitId enemyId = battle.Grid.GetOccupant(EnemyHex)!.Value;

        int collisions = battle.KnockbackUnit(null, enemyId, HexCoord.FromOffset(4, 2), distance: 1, collisionDamage: 0);

        Assert.Equal(0, collisions);
        Assert.Equal(EnemyHex, battle.Grid.GetUnitPosition(enemyId));
    }

    /// <summary>A push stops at the board's edge and counts one collision there, however far it had left to go.</summary>
    [Fact]
    public void AKnockbackStopsAtTheBoardsEdge()
    {
        BattleAggregate battle = new BattleBuilder().WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 2)).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        int collisions = battle.KnockbackUnit(null, enemy.Id, HexCoord.FromOffset(5, 2), distance: 3, collisionDamage: 0);

        Assert.Equal(1, collisions);
        Assert.Equal(HexCoord.FromOffset(6, 2), battle.Grid.GetUnitPosition(enemy.Id));
    }

    /// <summary>
    /// A knockback with no source that drives an enemy into the board's edge counts as the player's, so the player's
    /// Kinetic synergy raises the collision from 10 to 15.
    /// </summary>
    [Fact]
    public void ASourcelessKnockbackOfAnEnemyTakesThePlayersKineticSynergy()
    {
        BattleAggregate battle = KineticSquadAgainstAnEnemyAtTheEdge();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        int collisions = battle.KnockbackUnit(null, enemy.Id, HexCoord.FromOffset(5, 2), distance: 1, collisionDamage: 10);

        Assert.Equal(1, collisions);
        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp - 15, enemy.CurrentHp);
    }

    /// <summary>
    /// The commander and three allies, each a different Kinetic unit, reach the synergy's second tier, against one
    /// unarmoured enemy on the board's eastern edge.
    /// </summary>
    private static BattleAggregate KineticSquadAgainstAnEnemyAtTheEdge()
    {
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .Build() with { Traits = [UnitTrait.Kinetic] };
        BattleBuilder builder = new BattleBuilder()
            .WithUnit(commander)
            .WithUnit(new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy").WithArmor(0).Build())
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 2));
        UnitDefId[] allies = [new("unit_net_kinetic_1"), new("unit_net_kinetic_2"), new("unit_net_kinetic_3")];
        foreach (UnitDefId ally in allies)
        {
            builder.WithUnit(new UnitDefinitionBuilder().Named(ally, "Net Kinetic").Build() with { Traits = [UnitTrait.Kinetic] });
        }

        BattleAggregate battle = builder.Build();
        for (int i = 0; i < allies.Length; i++)
        {
            Assert.NotNull(battle.DeployUnitFromCard(allies[i], Faction.Player, HexCoord.FromOffset(0, i), new CardInstanceId(i + 1)));
        }

        return battle;
    }
}
