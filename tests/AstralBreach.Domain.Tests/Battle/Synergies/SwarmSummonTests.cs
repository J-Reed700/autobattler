using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// Each side's Swarm synergy leaves that side's summon where one of its units falls, up to the side's cap each pulse:
/// the enemy's a mite, one a pulse at the first tier; the player's a bone drone, two a pulse. A summon that falls
/// leaves none, and one side's synergy summons nothing for the other. Content validation makes sure each side has exactly one summon
/// unit, so a battle whose catalog lacks one was given broken content and faults rather than summon nothing.
/// </summary>
public sealed class SwarmSummonTests
{
    [Fact]
    public void TheEnemysSwarmLeavesOneMiteAPulseAtItsFirstTier()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Enemy, UnitTrait.Swarm, 3).Build();

        squads.Kill(squads.EnemySquad[0]);
        Assert.Equal(1, squads.CountOf(Faction.Enemy, SquadBattle.MiteId));

        squads.Kill(squads.EnemySquad[1]);
        Assert.Equal(1, squads.CountOf(Faction.Enemy, SquadBattle.MiteId));
        Assert.Equal(0, squads.CountOf(Faction.Enemy, SquadBattle.DroneId));
    }

    /// <summary>A new pulse renews the cap, which the second fall shows; the mite's own fall, before it, leaves nothing.</summary>
    [Fact]
    public void AFallenMiteLeavesNoMite()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Enemy, UnitTrait.Swarm, 3).Build();
        squads.Kill(squads.EnemySquad[0]);
        squads.BeginPulse();

        squads.Kill(squads.Battle.GetAliveUnits(Faction.Enemy).Single(enemy => enemy.Definition.Id == SquadBattle.MiteId));
        Assert.Equal(0, squads.CountOf(Faction.Enemy, SquadBattle.MiteId));

        squads.Kill(squads.EnemySquad[1]);
        Assert.Equal(1, squads.CountOf(Faction.Enemy, SquadBattle.MiteId));
    }

    [Fact]
    public void ThePlayersSwarmLeavesTwoDronesAPulseAtItsFirstTier()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Player, UnitTrait.Swarm, 3).Build();

        foreach (Unit swarm in squads.PlayerSquad)
        {
            squads.Kill(swarm);
        }

        Assert.Equal(2, squads.CountOf(Faction.Player, SquadBattle.DroneId));
        Assert.Equal(0, squads.CountOf(Faction.Player, SquadBattle.MiteId));
    }

    [Theory]
    [InlineData(Faction.Player)]
    [InlineData(Faction.Enemy)]
    public void ASideWithoutTheSynergySummonsNothingBesideTheOtherSidesSwarm(Faction swarmSide)
    {
        FieldedSquads squads = new SquadBattle()
            .WithSquad(swarmSide, UnitTrait.Swarm, 3)
            .WithSquad(swarmSide.Opposing(), UnitTrait.Blight, 2)
            .Build();
        int units = squads.Battle.GetAliveUnits().Count;

        squads.Kill(squads.Squad(swarmSide.Opposing())[0]);

        Assert.Equal(units - 1, squads.Battle.GetAliveUnits().Count);
    }

    [Fact]
    public void ASwarmWhoseSummonTheCatalogLacksFaultsWhenItWouldSummon()
    {
        UnitDefId first = new("unit_net_swarm_0");
        UnitDefId second = new("unit_net_swarm_1");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new UnitDefinitionBuilder().Named(first, "Net Swarm 0").WithTraits(UnitTrait.Swarm).Build())
            .WithUnit(new UnitDefinitionBuilder().Named(second, "Net Swarm 1").WithTraits(UnitTrait.Swarm).Build())
            .WithSpawns(new EnemySpawnSpec(first, 6, 0, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(second, 6, 1, StartingTier: PromotionTiers.Base))
            .Build();
        Unit fallen = battle.GetAliveUnits(Faction.Enemy)[0];

        InvalidOperationException error =
            Assert.Throws<InvalidOperationException>(() => battle.DealDamage(null, fallen.Id, 10_000, DamageType.True, DamageOrigin.Attack));

        Assert.Contains(nameof(Faction.Enemy), error.Message, StringComparison.Ordinal);
    }
}
