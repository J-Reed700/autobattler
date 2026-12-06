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
        Assert.False(UnitFootprints.IsImmovable(UnitFootprint.Single));
        Assert.True(UnitFootprints.IsImmovable(UnitFootprint.ColossalDiamond));

        HexCoord anchor = HexCoord.FromOffset(6, 3);
        ImmutableArray<HexCoord> occupied = UnitFootprints.OccupiedHexes(UnitFootprint.ColossalDiamond, anchor);
        Assert.Equal<HexCoord>(
            [anchor, anchor.Add(new(1, 0)), anchor.Add(new(0, -1)), anchor.Add(new(1, -1))],
            occupied);

        Assert.Throws<ArgumentOutOfRangeException>(() => UnitFootprints.Offsets((UnitFootprint)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitFootprints.IsImmovable((UnitFootprint)99));
    }

    [Fact]
    public void BattlefieldLayoutsExposeStandardAndColossalDimensionsAndDeployZones()
    {
        Assert.Equal(7, BattlefieldLayouts.Columns(BattlefieldLayout.Standard7x6));
        Assert.Equal(6, BattlefieldLayouts.Rows(BattlefieldLayout.Standard7x6));
        Assert.Equal(3, BattlefieldLayouts.PlayerDeployColumns(BattlefieldLayout.Standard7x6));

        Assert.Equal(9, BattlefieldLayouts.Columns(BattlefieldLayout.Colossal9x7));
        Assert.Equal(7, BattlefieldLayouts.Rows(BattlefieldLayout.Colossal9x7));
        Assert.Equal(4, BattlefieldLayouts.PlayerDeployColumns(BattlefieldLayout.Colossal9x7));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattlefieldLayouts.Columns((BattlefieldLayout)99));

        var grid = new BattlefieldGrid(BattlefieldLayout.Colossal9x7);
        Assert.Equal(9, grid.Columns);
        Assert.Equal(7, grid.Rows);
        Assert.Equal(63, grid.AllHexes.Count);
        Assert.True(grid.IsInStartingZone(Faction.Player, HexCoord.FromOffset(3, 3)));
        Assert.False(grid.IsInStartingZone(Faction.Player, HexCoord.FromOffset(4, 3)));
        Assert.False(grid.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(4, 3)));
        Assert.True(grid.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(5, 3)));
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
