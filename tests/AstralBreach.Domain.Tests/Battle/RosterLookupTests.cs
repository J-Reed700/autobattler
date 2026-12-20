using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Looking up a unit the battle holds, its neighbours, and the list of every unit it has placed.</summary>
public sealed class RosterLookupTests
{
    [Fact]
    public void AUnitTheBattleNeverPlacedIsAFaultToAskFor()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        Assert.Throws<KeyNotFoundException>(() => battle.GetUnit(new UnitId(9_999)));
    }

    [Fact]
    public void AFallenUnitIsStillFoundById()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, enemy.Id, 10_000, DamageType.True, DamageOrigin.Attack);

        Assert.False(battle.GetUnit(enemy.Id).IsAlive);
    }

    [Fact]
    public void ANeighbourOfTheOtherSideIsNotAmongTheLivingNeighboursOfAFaction()
    {
        BattleBuilder builder = new();
        BattleAggregate battle = builder.Build();
        HexCoord centre = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;
        HexCoord foeHex = battle.Grid.GetValidNeighbors(centre).First(hex => !battle.Grid.IsOccupied(hex));
        Unit foe = battle.TryDeployUnitFromCard(BattleBuilder.EnemyId, Faction.Enemy, foeHex, new CardInstanceId(1), DeployedCardLoadouts.Plain)!;

        Assert.Equal([foe.Id], battle.LivingNeighbours(centre, Faction.Enemy).Select(unit => unit.Id));
        Assert.DoesNotContain(battle.LivingNeighbours(centre, Faction.Player), unit => unit.Id == foe.Id);
        Assert.Equal(
            [battle.PlayerCommanderId],
            battle.LivingNeighbours(foeHex, Faction.Player).Select(unit => unit.Id));
    }

    [Fact]
    public void AllUnitsIsACopyInIdOrderThatALaterArrivalLeavesAsItWas()
    {
        UnitDefId allyId = new("unit_net_listed");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new Combat.UnitDefinitionBuilder().Named(allyId, "Net Listed").Build())
            .Build();
        IReadOnlyList<Unit> before = battle.GetAllUnits();
        HexCoord freeHex = battle.Grid.AllHexes.First(hex => battle.Grid.IsInStartingZone(Faction.Player, hex) && !battle.Grid.IsOccupied(hex));

        Unit later = battle.TryDeployUnitFromCard(allyId, Faction.Player, freeHex, new CardInstanceId(1), DeployedCardLoadouts.Plain)!;

        Assert.Equal(2, before.Count);
        Assert.DoesNotContain(later, before);
        Assert.Equal(before.Select(unit => unit.Id).Order(), before.Select(unit => unit.Id));
        Assert.Equal(before.Select(unit => unit.Id).Append(later.Id), battle.GetAllUnits().Select(unit => unit.Id));
    }

    [Fact]
    public void LivingNeighboursComeInIdOrderAndLeaveOutTheFallen()
    {
        UnitDefId allyId = new("unit_net_neighbour");
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(new Combat.UnitDefinitionBuilder().Named(allyId, "Net Neighbour").Build())
            .Build();
        HexCoord centre = HexCoord.FromOffset(1, 2);
        var placed = new List<Unit>();
        int card = 1;
        foreach (HexCoord hex in battle.Grid.GetValidNeighbors(centre).Where(hex => battle.Grid.IsInStartingZone(Faction.Player, hex) && !battle.Grid.IsOccupied(hex)).Take(3))
        {
            placed.Add(battle.TryDeployUnitFromCard(allyId, Faction.Player, hex, new CardInstanceId(card++), DeployedCardLoadouts.Plain)!);
        }

        Assert.Equal(3, placed.Count);
        battle.DealDamage(null, placed[1].Id, 10_000, DamageType.True, DamageOrigin.Attack);

        IReadOnlyList<Unit> near = battle.LivingNeighbours(centre, Faction.Player);

        Assert.Equal([placed[0].Id, placed[2].Id], near.Where(unit => placed.Contains(unit)).Select(unit => unit.Id));
    }
}
