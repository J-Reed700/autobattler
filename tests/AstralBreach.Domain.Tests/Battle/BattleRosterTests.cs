using System.Globalization;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>The roster's lists of the units it holds: which units each one leaves out, and the order they come in.</summary>
public sealed class BattleRosterTests
{
    private static readonly UnitDefinition Soldier = new UnitDefinitionBuilder().Build();

    private static Unit Place(BattleRoster roster, Faction faction, int col, int row) =>
        roster.TryPlace(UnitArrival.Fresh(Soldier, faction, HexCoord.FromOffset(col, row)), Soldier.BaseStats)
        ?? throw new InvalidOperationException($"Hex ({col}, {row}) is free in a new roster.");

    private static void Kill(Unit unit) => unit.ApplyDamage(unit.CurrentHp * 10, DamageType.True);

    private static BattleRoster NewRoster() => new(new BattlefieldGrid(BattlefieldLayout.Standard7x6));

    [Fact]
    public void PositionedAliveListsOneSidesLivingUnitsOnTheBoardInIdOrderWithoutTheExcludedOne()
    {
        BattleRoster roster = NewRoster();
        Unit first = Place(roster, Faction.Player, 0, 0);
        _ = Place(roster, Faction.Enemy, 6, 0);
        Unit fallen = Place(roster, Faction.Player, 0, 1);
        Unit excluded = Place(roster, Faction.Player, 0, 2);
        Unit offBoard = Place(roster, Faction.Player, 0, 3);
        Unit last = Place(roster, Faction.Player, 1, 4);
        Kill(fallen);
        roster.RemoveFromBoard(offBoard.Id);

        List<PositionedUnit> positioned = roster.GetPositionedAlive(Faction.Player, excluding: excluded.Id);

        Assert.Equal(
            [(first.Id, HexCoord.FromOffset(0, 0)), (last.Id, HexCoord.FromOffset(1, 4))],
            positioned.Select(p => (p.Unit.Id, p.Pos)));
        Assert.Equal(
            [first.Id, excluded.Id, last.Id],
            roster.GetPositionedAlive(Faction.Player).Select(p => p.Unit.Id));
    }

    [Fact]
    public void PlacedAliveListsOneSidesLivingUnitsAndALivingUnitOffTheBoardIsAFault()
    {
        BattleRoster roster = NewRoster();
        Unit ally = Place(roster, Faction.Player, 0, 0);
        _ = Place(roster, Faction.Enemy, 6, 0);
        Unit fallen = Place(roster, Faction.Player, 0, 1);
        Kill(fallen);
        roster.RemoveFromBoard(fallen.Id);

        Assert.Equal([(ally.Id, HexCoord.FromOffset(0, 0))], roster.GetPlacedAlive(Faction.Player).Select(p => (p.Unit.Id, p.Pos)));

        Unit straggler = Place(roster, Faction.Player, 0, 2);
        roster.RemoveFromBoard(straggler.Id);

        var thrown = Assert.Throws<InvalidOperationException>(() => roster.GetPlacedAlive(Faction.Player));
        Assert.Contains($"Unit {straggler.Id.Value.ToString(CultureInfo.InvariantCulture)} ", thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AllUnitsIsACopyInIdOrderThatALaterArrivalLeavesAsItWas()
    {
        BattleRoster roster = NewRoster();
        Unit fallen = Place(roster, Faction.Player, 0, 0);
        Unit foe = Place(roster, Faction.Enemy, 6, 0);
        Kill(fallen);

        IReadOnlyList<Unit> before = roster.GetAll();
        Unit later = Place(roster, Faction.Player, 0, 1);

        Assert.Equal([fallen.Id, foe.Id], before.Select(u => u.Id));
        Assert.Equal([fallen.Id, foe.Id, later.Id], roster.GetAll().Select(u => u.Id));
    }

    /// <summary>
    /// The later arrival stands on the side of (3, 2) the scan of its neighbours reaches first, yet the earlier arrival
    /// still comes first; a foe and a fallen ally beside the hex are left out.
    /// </summary>
    [Fact]
    public void LivingNeighboursAreOneSidesLivingUnitsBesideTheHexInIdOrder()
    {
        BattleRoster roster = NewRoster();
        Unit earlier = Place(roster, Faction.Player, 3, 3);
        Unit later = Place(roster, Faction.Player, 4, 2);
        _ = Place(roster, Faction.Enemy, 2, 2);
        Kill(Place(roster, Faction.Player, 3, 1));

        IReadOnlyList<Unit> neighbours = roster.LivingNeighbours(HexCoord.FromOffset(3, 2), Faction.Player);

        Assert.Equal([earlier.Id, later.Id], neighbours.Select(u => u.Id));
    }

    /// <summary>A unit covering several hexes is on the frontline when any of them is, though its anchor hex is not.</summary>
    [Fact]
    public void AUnitIsOnTheFrontlineWhenAnyHexItCoversIs()
    {
        UnitDefinition colossus = new UnitDefinitionBuilder().WithFootprint(UnitFootprint.ColossalDiamond).Build();
        BattleRoster roster = NewRoster();
        HexCoord anchor = HexCoord.FromOffset(1, 3);
        Unit big = roster.TryPlace(UnitArrival.Fresh(colossus, Faction.Player, anchor), colossus.BaseStats)!;
        Unit small = Place(roster, Faction.Player, 1, 0);
        Assert.False(roster.Grid.IsOnFrontline(anchor));
        Assert.Contains(roster.Grid.OccupiedHexesOf(big.Id), roster.Grid.IsOnFrontline);

        Assert.True(roster.IsOnFrontline(big));
        Assert.False(roster.IsOnFrontline(small));
    }

    [Fact]
    public void TheEnemyLeaderIsItsFirstLivingBossOrCommander()
    {
        UnitDefinition commander = new UnitDefinitionBuilder().OfClass(UnitClass.Commander).Build();
        BattleRoster roster = NewRoster();
        _ = Place(roster, Faction.Player, 0, 0);
        Unit fallenLeader = roster.TryPlace(UnitArrival.Fresh(commander, Faction.Enemy, HexCoord.FromOffset(6, 0)), commander.BaseStats)!;
        Unit leader = roster.TryPlace(UnitArrival.Fresh(commander, Faction.Enemy, HexCoord.FromOffset(6, 1)), commander.BaseStats)!;
        Kill(fallenLeader);

        Assert.Same(leader, roster.EnemyLeader());
    }
}
