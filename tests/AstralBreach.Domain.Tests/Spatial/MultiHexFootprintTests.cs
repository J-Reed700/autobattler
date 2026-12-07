using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Spatial;

public sealed class MultiHexFootprintTests
{
    private static readonly UnitId BossId = new(1);
    private static readonly UnitId AllyId = new(2);
    private static readonly UnitId OtherId = new(3);

    [Fact]
    public void UnitFootprintsDefineGeometryImmovabilityAndThrowOnUnknown()
    {
        Assert.Equal(1, UnitFootprints.HexCount(UnitFootprint.Single));
        Assert.Equal(4, UnitFootprints.HexCount(UnitFootprint.ColossalDiamond));
        Assert.Equal(7, UnitFootprints.HexCount(UnitFootprint.LeviathanRing));
        Assert.False(UnitFootprints.IsImmovable(UnitFootprint.Single));
        Assert.True(UnitFootprints.IsImmovable(UnitFootprint.ColossalDiamond));
        Assert.True(UnitFootprints.IsImmovable(UnitFootprint.LeviathanRing));

        HexCoord anchor = HexCoord.FromOffset(6, 3);
        ImmutableArray<HexCoord> occupied = UnitFootprints.OccupiedHexes(UnitFootprint.ColossalDiamond, anchor);
        Assert.Equal<HexCoord>(
            [anchor, anchor.Add(new(1, 0)), anchor.Add(new(0, -1)), anchor.Add(new(1, -1))],
            occupied);

        HexCoord leviathanAnchor = HexCoord.FromOffset(8, 4);
        ImmutableArray<HexCoord> ring = UnitFootprints.OccupiedHexes(UnitFootprint.LeviathanRing, leviathanAnchor);
        Assert.Equal(7, ring.Length);
        Assert.Equal(leviathanAnchor, ring[0]);
        Assert.Equal(7, ring.Distinct().Count());
        foreach (HexCoord dir in HexCoord.Directions)
        {
            Assert.Contains(leviathanAnchor.Add(dir), ring);
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => UnitFootprints.Offsets((UnitFootprint)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitFootprints.IsImmovable((UnitFootprint)99));
    }

    [Fact]
    public void BattlefieldLayoutsExposeStandardColossalAndLeviathanDimensionsAndDeployZones()
    {
        Assert.Equal(7, BattlefieldLayouts.Columns(BattlefieldLayout.Standard7x6));
        Assert.Equal(6, BattlefieldLayouts.Rows(BattlefieldLayout.Standard7x6));
        Assert.Equal(3, BattlefieldLayouts.PlayerDeployColumns(BattlefieldLayout.Standard7x6));

        Assert.Equal(9, BattlefieldLayouts.Columns(BattlefieldLayout.Colossal9x7));
        Assert.Equal(7, BattlefieldLayouts.Rows(BattlefieldLayout.Colossal9x7));
        Assert.Equal(4, BattlefieldLayouts.PlayerDeployColumns(BattlefieldLayout.Colossal9x7));

        Assert.Equal(11, BattlefieldLayouts.Columns(BattlefieldLayout.Leviathan11x8));
        Assert.Equal(8, BattlefieldLayouts.Rows(BattlefieldLayout.Leviathan11x8));
        Assert.Equal(5, BattlefieldLayouts.PlayerDeployColumns(BattlefieldLayout.Leviathan11x8));
        Assert.Equal(6, BattlefieldLayouts.EnemyMinColumn(BattlefieldLayout.Leviathan11x8));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattlefieldLayouts.Columns((BattlefieldLayout)99));

        var colossalGrid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        Assert.Equal(9, colossalGrid.Columns);
        Assert.Equal(7, colossalGrid.Rows);
        Assert.Equal(63, colossalGrid.AllHexes.Count);
        Assert.True(colossalGrid.IsInStartingZone(Faction.Player, HexCoord.FromOffset(3, 3)));
        Assert.False(colossalGrid.IsInStartingZone(Faction.Player, HexCoord.FromOffset(4, 3)));
        Assert.False(colossalGrid.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(4, 3)));
        Assert.True(colossalGrid.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(5, 3)));

        var leviathanGrid = new BattlefieldGrid(BattlefieldLayout.Leviathan11x8);
        Assert.Equal(11, leviathanGrid.Columns);
        Assert.Equal(8, leviathanGrid.Rows);
        Assert.Equal(88, leviathanGrid.AllHexes.Count);
        Assert.True(leviathanGrid.IsInStartingZone(Faction.Player, HexCoord.FromOffset(4, 4)));
        Assert.False(leviathanGrid.IsInStartingZone(Faction.Player, HexCoord.FromOffset(5, 4)));
        Assert.False(leviathanGrid.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(5, 4)));
        Assert.True(leviathanGrid.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(6, 4)));
    }

    [Fact]
    public void LeviathanRingOccupiesSevenHexesAndHasExactTwelveSurroundingNeighborsOn11x8()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Leviathan11x8);
        HexCoord anchor = HexCoord.FromOffset(8, 4);

        grid.PlaceUnit(BossId, anchor, UnitFootprint.LeviathanRing);

        ImmutableArray<HexCoord> occupied = grid.OccupiedHexesOf(BossId);
        Assert.Equal(7, occupied.Length);
        Assert.All(occupied, hex => Assert.True(grid.IsInStartingZone(Faction.Enemy, hex)));

        IReadOnlyList<HexCoord> surround = grid.NeighborsOf(BossId);
        Assert.Equal(12, surround.Count);
        foreach (HexCoord hex in surround)
        {
            Assert.DoesNotContain(hex, occupied);
            Assert.Equal(1, grid.DistanceFromHexToUnit(hex, BossId));
        }

        Assert.True(grid.Remove(BossId));
        Assert.All(occupied, hex => Assert.False(grid.IsOccupied(hex)));
    }

    [Fact]
    public void ColossalDiamondOccupiesFourHexesAndHasExactTenSurroundingNeighbors()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        HexCoord anchor = HexCoord.FromOffset(6, 3);

        grid.PlaceUnit(BossId, anchor, UnitFootprint.ColossalDiamond);

        ImmutableArray<HexCoord> occupied = grid.OccupiedHexesOf(BossId);
        Assert.Equal(4, occupied.Length);
        Assert.Equal(UnitFootprint.ColossalDiamond, grid.FootprintOf(BossId));
        Assert.Equal(anchor, grid.GetUnitPosition(BossId));
        foreach (HexCoord hex in occupied)
        {
            Assert.True(grid.IsOccupied(hex));
            Assert.Equal(BossId, grid.GetOccupant(hex));
            Assert.Equal(0, grid.DistanceFromHexToUnit(hex, BossId));
        }

        IReadOnlyList<HexCoord> surround = grid.NeighborsOf(BossId);
        Assert.Equal(10, surround.Count);
        foreach (HexCoord hex in surround)
        {
            Assert.DoesNotContain(hex, occupied);
            Assert.Equal(1, grid.DistanceFromHexToUnit(hex, BossId));
        }

        Assert.True(grid.Remove(BossId));
        foreach (HexCoord hex in occupied)
        {
            Assert.False(grid.IsOccupied(hex));
        }
    }

    [Fact]
    public void PlaceUnitThrowsOnOutOfBoundsOrOverlappingFootprintWithoutCorruptingGrid()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        HexCoord topEdge = HexCoord.FromOffset(5, 0);
        HexCoord rightEdge = HexCoord.FromOffset(8, 3);

        Assert.Throws<InvalidOperationException>(() => grid.PlaceUnit(BossId, topEdge, UnitFootprint.ColossalDiamond));
        Assert.Throws<InvalidOperationException>(() => grid.PlaceUnit(BossId, rightEdge, UnitFootprint.ColossalDiamond));
        Assert.False(grid.IsOccupied(topEdge));
        Assert.False(grid.IsOccupied(rightEdge));

        HexCoord anchor = HexCoord.FromOffset(6, 3);
        HexCoord blockerHex = anchor.Add(new(1, -1));
        grid.PlaceUnit(AllyId, blockerHex);

        Assert.Throws<InvalidOperationException>(() => grid.PlaceUnit(BossId, anchor, UnitFootprint.ColossalDiamond));
        Assert.False(grid.IsOccupied(anchor));
        Assert.Equal(AllyId, grid.GetOccupant(blockerHex));
        Assert.Throws<KeyNotFoundException>(() => grid.FootprintOf(BossId));
    }

    [Fact]
    public void DistanceBetweenUnitsUsesMinimumFootprintDistanceAndRejectsSwappingColossal()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        HexCoord anchor = HexCoord.FromOffset(6, 3);
        grid.PlaceUnit(BossId, anchor, UnitFootprint.ColossalDiamond);

        IReadOnlyList<HexCoord> surround = grid.NeighborsOf(BossId);
        HexCoord farSideNeighbor = surround.OrderByDescending(h => h.DistanceTo(anchor)).First();
        Assert.True(farSideNeighbor.DistanceTo(anchor) >= 2);

        grid.PlaceUnit(AllyId, farSideNeighbor);
        Assert.Equal(1, grid.DistanceBetween(AllyId, BossId));
        Assert.Equal(1, grid.DistanceBetween(BossId, AllyId));
        Assert.False(grid.TrySwap(AllyId, BossId));
        Assert.False(grid.TrySwap(BossId, AllyId));
    }

    [Fact]
    public void PathfinderRoutesMeleeUnitToNearestOpenSurroundHexOfColossalBossOn9x7()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        var pathfinder = new AStarHexPathfinder();
        HexCoord bossAnchor = HexCoord.FromOffset(6, 3);
        grid.PlaceUnit(BossId, bossAnchor, UnitFootprint.ColossalDiamond);

        // Already standing adjacent to the far-north-east hex of the footprint -> in melee range.
        HexCoord neHex = bossAnchor.Add(new(1, -1));
        HexCoord farAdjacent = neHex.Add(new(1, -1));
        Assert.True(farAdjacent.DistanceTo(bossAnchor) > 1);
        Assert.Null(pathfinder.FindNextStep(grid, farAdjacent, bossAnchor, UnitFootprint.ColossalDiamond, desiredRange: 1));

        // Walk from the player side until adjacent to any of the 4 boss hexes.
        HexCoord cursor = HexCoord.FromOffset(1, 2);
        grid.PlaceUnit(AllyId, cursor);
        int steps = 0;
        while (pathfinder.FindNextStep(grid, cursor, bossAnchor, UnitFootprint.ColossalDiamond, desiredRange: 1) is { } next)
        {
            Assert.True(grid.TryMove(AllyId, next));
            cursor = next;
            steps++;
            Assert.True(steps <= 10);
        }

        Assert.True(steps > 0);
        Assert.Equal(1, grid.DistanceBetween(AllyId, BossId));
    }

    [Fact]
    public void PathfinderRoutesAroundBlockedSurroundHexesToAnotherOpenSurroundHex()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        var pathfinder = new AStarHexPathfinder();
        HexCoord bossAnchor = HexCoord.FromOffset(6, 3);
        grid.PlaceUnit(BossId, bossAnchor, UnitFootprint.ColossalDiamond);

        HexCoord start = HexCoord.FromOffset(3, 3);
        grid.PlaceUnit(AllyId, start);
        HexCoord directApproach = bossAnchor.Add(new(-1, 0));
        grid.PlaceUnit(OtherId, directApproach);

        HexCoord? firstStep = pathfinder.FindNextStep(grid, start, bossAnchor, UnitFootprint.ColossalDiamond, desiredRange: 1);
        Assert.NotNull(firstStep);
        Assert.NotEqual(directApproach, firstStep.Value);
    }
}
