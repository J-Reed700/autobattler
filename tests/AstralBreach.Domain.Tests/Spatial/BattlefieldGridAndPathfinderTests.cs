using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Spatial;

public sealed class BattlefieldGridAndPathfinderTests
{
    [Fact]
    public void StartingZonesEnforcePlayerCols0To2NeutralCol3EnemyCols4To6()
    {
        var grid = new BattlefieldGrid();

        Assert.Equal(42, grid.AllHexes.Count);

        for (int row = 0; row < grid.Rows; row++)
        {
            for (int col = 0; col < grid.Columns; col++)
            {
                HexCoord hex = HexCoord.FromOffset(col, row);
                bool playerZone = grid.IsInStartingZone(Faction.Player, hex);
                bool enemyZone = grid.IsInStartingZone(Faction.Enemy, hex);

                if (col <= 2)
                {
                    Assert.True(playerZone);
                    Assert.False(enemyZone);
                }
                else if (col == 3)
                {
                    Assert.False(playerZone);
                    Assert.False(enemyZone);
                }
                else
                {
                    Assert.False(playerZone);
                    Assert.True(enemyZone);
                }
            }
        }

        HexCoord outOfBounds = HexCoord.FromOffset(7, 0);
        Assert.False(grid.IsInStartingZone(Faction.Player, outOfBounds));
        Assert.False(grid.IsInStartingZone(Faction.Enemy, outOfBounds));
    }

    [Fact]
    public void PlacementMoveSwapRemoveEnforceSpatialInvariants()
    {
        var grid = new BattlefieldGrid();
        var unitA = new UnitId(1);
        var unitB = new UnitId(2);
        var unitC = new UnitId(3);

        HexCoord aStart = HexCoord.FromOffset(1, 2);
        HexCoord bStart = HexCoord.FromOffset(4, 2);
        HexCoord openHex = HexCoord.FromOffset(2, 2);
        HexCoord outOfBounds = HexCoord.FromOffset(-1, 0);

        Assert.False(grid.TryPlace(unitA, outOfBounds));
        Assert.True(grid.TryPlace(unitA, aStart));
        Assert.False(grid.TryPlace(unitA, openHex)); // Same unit cannot occupy two hexes.
        Assert.False(grid.TryPlace(unitB, aStart));  // Occupied hex cannot be double-booked.

        Assert.True(grid.TryPlace(unitB, bStart));
        Assert.Equal(unitA, grid.GetOccupant(aStart));
        Assert.Equal(aStart, grid.GetUnitPosition(unitA));

        // Move invariants
        Assert.False(grid.TryMove(unitA, outOfBounds));
        Assert.False(grid.TryMove(unitA, bStart));
        Assert.False(grid.TryMove(unitC, openHex));
        Assert.True(grid.TryMove(unitA, openHex));
        Assert.False(grid.IsOccupied(aStart));
        Assert.Equal(unitA, grid.GetOccupant(openHex));
        Assert.Equal(openHex, grid.GetUnitPosition(unitA));

        // Swap invariants
        Assert.False(grid.TrySwap(unitA, unitC));
        Assert.True(grid.TrySwap(unitA, unitB));
        Assert.Equal(bStart, grid.GetUnitPosition(unitA));
        Assert.Equal(openHex, grid.GetUnitPosition(unitB));
        Assert.Equal(unitA, grid.GetOccupant(bStart));
        Assert.Equal(unitB, grid.GetOccupant(openHex));

        // Remove invariants
        Assert.False(grid.Remove(unitC));
        Assert.True(grid.Remove(unitA));
        Assert.Null(grid.GetUnitPosition(unitA));
        Assert.False(grid.IsOccupied(bStart));
        Assert.True(grid.TryPlace(unitA, aStart));
    }

    [Fact]
    public void PathfinderAlreadyInRangeReturnsNull()
    {
        var grid = new BattlefieldGrid();
        var pathfinder = new AStarHexPathfinder();

        HexCoord start = HexCoord.FromOffset(2, 2);
        HexCoord goal = HexCoord.FromOffset(4, 2); // distance 2

        Assert.Null(pathfinder.FindNextStep(grid, start, goal, desiredRange: 2));
        Assert.Null(pathfinder.FindNextStep(grid, start, goal, desiredRange: 3));
    }

    [Fact]
    public void PathfinderRoutesAroundBlockingFrontline()
    {
        var grid = new BattlefieldGrid();
        var pathfinder = new AStarHexPathfinder();

        HexCoord start = HexCoord.FromOffset(1, 2);
        HexCoord goal = HexCoord.FromOffset(5, 2);

        // Build a wall across column 3 for rows 0..4, leaving only row 5 open.
        int nextId = 1;
        for (int row = 0; row <= 4; row++)
        {
            Assert.True(grid.TryPlace(new UnitId(nextId++), HexCoord.FromOffset(3, row)));
        }

        HexCoord? nextStep = pathfinder.FindNextStep(grid, start, goal, desiredRange: 1);

        Assert.NotNull(nextStep);
        Assert.Equal(1, start.DistanceTo(nextStep.Value));
        Assert.False(grid.IsOccupied(nextStep.Value));

        // Simulate full walk to verify pathfinder actually reaches desired range around the wall.
        HexCoord cursor = start;
        int steps = 0;
        while (cursor.DistanceTo(goal) > 1 && steps < 20)
        {
            HexCoord? step = pathfinder.FindNextStep(grid, cursor, goal, desiredRange: 1);
            Assert.NotNull(step);
            Assert.Equal(1, cursor.DistanceTo(step.Value));
            Assert.False(grid.IsOccupied(step.Value));
            cursor = step.Value;
            steps++;
        }

        Assert.True(cursor.DistanceTo(goal) <= 1);
        Assert.True(steps > 3);
    }

    [Fact]
    public void PathfinderDeterministicTieBreakingMatchesAcrossRepeatedRuns()
    {
        var grid = new BattlefieldGrid();
        var pathfinder = new AStarHexPathfinder();

        // Place start and goal with symmetric open routes above and below a single center blocker.
        HexCoord start = HexCoord.FromOffset(2, 2);
        HexCoord blocker = HexCoord.FromOffset(3, 2);
        HexCoord goal = HexCoord.FromOffset(4, 2);

        Assert.True(grid.TryPlace(new UnitId(1), start));
        Assert.True(grid.TryPlace(new UnitId(2), blocker));
        Assert.True(grid.TryPlace(new UnitId(3), goal));

        HexCoord? firstResult = pathfinder.FindNextStep(grid, start, goal, desiredRange: 1);
        Assert.NotNull(firstResult);

        for (int i = 0; i < 10; i++)
        {
            HexCoord? repeat = pathfinder.FindNextStep(grid, start, goal, desiredRange: 1);
            Assert.Equal(firstResult, repeat);
        }

        // Verify the lower R coordinate wins the symmetric tie (row 1 has smaller R than row 3).
        Assert.Equal(1, firstResult.Value.ToOffset().Row);
    }

    [Fact]
    public void PathfinderCompletelyBoxedInReturnsNull()
    {
        var grid = new BattlefieldGrid();
        var pathfinder = new AStarHexPathfinder();

        HexCoord start = HexCoord.FromOffset(2, 2);
        HexCoord goal = HexCoord.FromOffset(5, 2);

        int id = 1;
        foreach (HexCoord neighbor in grid.GetValidNeighbors(start))
        {
            Assert.True(grid.TryPlace(new UnitId(id++), neighbor));
        }

        Assert.Null(pathfinder.FindNextStep(grid, start, goal, desiredRange: 1));
    }
}
