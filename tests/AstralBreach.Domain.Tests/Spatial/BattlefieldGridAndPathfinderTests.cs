using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Tests.Spatial;

public sealed class BattlefieldGridAndPathfinderTests
{
    [Fact]
    public void StartingZonesEnforcePlayerCols0To2NeutralCol3EnemyCols4To6()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);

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
        var board = new InvariantBoard();

        board.AssertPlacementRejectsInvalidAndDuplicatePlacements();
        board.AssertMoveRejectsInvalidMovesAndVacatesTheOldHex();
        board.AssertSwapExchangesHexesAndRejectsUnplacedUnits();
        board.AssertRemoveFreesTheHexAndAllowsReplacing();
    }

    /// <summary>Units A and B on a fresh grid, with the hexes the invariant checks play against; each check builds on the last.</summary>
    private sealed class InvariantBoard
    {
        private readonly UnitId _unitA = new(1);
        private readonly UnitId _unitB = new(2);
        private readonly UnitId _unitC = new(3);

        private readonly BattlefieldGrid _grid = new(BattlefieldLayout.Standard7x6);
        private readonly HexCoord _aStart = HexCoord.FromOffset(1, 2);
        private readonly HexCoord _bStart = HexCoord.FromOffset(4, 2);
        private readonly HexCoord _openHex = HexCoord.FromOffset(2, 2);
        private readonly HexCoord _outOfBounds = HexCoord.FromOffset(-1, 0);

        public void AssertPlacementRejectsInvalidAndDuplicatePlacements()
        {
            Assert.False(_grid.TryPlace(_unitA, _outOfBounds, UnitFootprint.Single));
            Assert.True(_grid.TryPlace(_unitA, _aStart, UnitFootprint.Single));
            Assert.False(_grid.TryPlace(_unitA, _openHex, UnitFootprint.Single)); // Same unit cannot occupy two hexes.
            Assert.False(_grid.TryPlace(_unitB, _aStart, UnitFootprint.Single));  // Occupied hex cannot be double-booked.

            Assert.True(_grid.TryPlace(_unitB, _bStart, UnitFootprint.Single));
            Assert.Equal(_unitA, _grid.GetOccupant(_aStart));
            Assert.Equal(_aStart, _grid.GetUnitPosition(_unitA));
        }

        public void AssertMoveRejectsInvalidMovesAndVacatesTheOldHex()
        {
            Assert.False(_grid.TryMove(_unitA, _outOfBounds));
            Assert.False(_grid.TryMove(_unitA, _bStart));
            Assert.False(_grid.TryMove(_unitC, _openHex));
            Assert.True(_grid.TryMove(_unitA, _openHex));
            Assert.False(_grid.IsOccupied(_aStart));
            Assert.Equal(_unitA, _grid.GetOccupant(_openHex));
            Assert.Equal(_openHex, _grid.GetUnitPosition(_unitA));
        }

        public void AssertSwapExchangesHexesAndRejectsUnplacedUnits()
        {
            Assert.False(_grid.TrySwap(_unitA, _unitC));
            Assert.True(_grid.TrySwap(_unitA, _unitB));
            Assert.Equal(_bStart, _grid.GetUnitPosition(_unitA));
            Assert.Equal(_openHex, _grid.GetUnitPosition(_unitB));
            Assert.Equal(_unitA, _grid.GetOccupant(_bStart));
            Assert.Equal(_unitB, _grid.GetOccupant(_openHex));
        }

        public void AssertRemoveFreesTheHexAndAllowsReplacing()
        {
            Assert.False(_grid.Remove(_unitC));
            Assert.True(_grid.Remove(_unitA));
            Assert.Null(_grid.GetUnitPosition(_unitA));
            Assert.False(_grid.IsOccupied(_bStart));
            Assert.True(_grid.TryPlace(_unitA, _aStart, UnitFootprint.Single));
        }
    }

    [Fact]
    public void PathfinderAlreadyInRangeReturnsNull()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();

        HexCoord start = HexCoord.FromOffset(2, 2);
        HexCoord goal = HexCoord.FromOffset(4, 2); // distance 2

        Assert.Null(pathfinder.FindNextStep(grid, start, goal, desiredRange: 2));
        Assert.Null(pathfinder.FindNextStep(grid, start, goal, desiredRange: 3));
    }

    [Fact]
    public void PathfinderAdvancesTowardTheGoalWhenEveryHexInRangeIsTaken()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();
        HexCoord start = HexCoord.FromOffset(1, 2);
        HexCoord goal = HexCoord.FromOffset(5, 2);

        int nextId = 1;
        Assert.True(grid.TryPlace(new UnitId(nextId++), goal, UnitFootprint.Single));
        foreach (HexCoord neighbor in grid.GetValidNeighbors(goal))
        {
            Assert.True(grid.TryPlace(new UnitId(nextId++), neighbor, UnitFootprint.Single));
        }

        HexCoord? step = pathfinder.FindNextStep(grid, start, goal, desiredRange: 1);

        Assert.NotNull(step);
        Assert.Equal(1, start.DistanceTo(step.Value));
        Assert.False(grid.IsOccupied(step.Value));
        Assert.True(step.Value.DistanceTo(goal) < start.DistanceTo(goal));
    }

    [Fact]
    public void PathfinderRoutesAroundBlockingFrontline()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();

        HexCoord start = HexCoord.FromOffset(1, 2);
        HexCoord goal = HexCoord.FromOffset(5, 2);

        // Build a wall across column 3 for rows 0..4, leaving only row 5 open.
        int nextId = 1;
        for (int row = 0; row <= 4; row++)
        {
            Assert.True(grid.TryPlace(new UnitId(nextId++), HexCoord.FromOffset(3, row), UnitFootprint.Single));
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
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();

        // Place start and goal with symmetric open routes above and below a single center blocker.
        HexCoord start = HexCoord.FromOffset(2, 2);
        HexCoord blocker = HexCoord.FromOffset(3, 2);
        HexCoord goal = HexCoord.FromOffset(4, 2);

        Assert.True(grid.TryPlace(new UnitId(1), start, UnitFootprint.Single));
        Assert.True(grid.TryPlace(new UnitId(2), blocker, UnitFootprint.Single));
        Assert.True(grid.TryPlace(new UnitId(3), goal, UnitFootprint.Single));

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
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var pathfinder = new AStarHexPathfinder();

        HexCoord start = HexCoord.FromOffset(2, 2);
        HexCoord goal = HexCoord.FromOffset(5, 2);

        int id = 1;
        foreach (HexCoord neighbor in grid.GetValidNeighbors(start))
        {
            Assert.True(grid.TryPlace(new UnitId(id++), neighbor, UnitFootprint.Single));
        }

        Assert.Null(pathfinder.FindNextStep(grid, start, goal, desiredRange: 1));
    }

    [Theory]
    [InlineData(BattlefieldLayout.Standard7x6)]
    [InlineData(BattlefieldLayout.Colossal9x7)]
    [InlineData(BattlefieldLayout.Leviathan11x8)]
    public void IsInBoundsMatchesAllHexesAcrossBorderInteriorAndExtremeCoords(BattlefieldLayout layout)
    {
        var grid = new BattlefieldGrid(layout);
        var allHexes = new HashSet<HexCoord>(grid.AllHexes);

        for (int row = -1; row <= grid.Rows; row++)
        {
            for (int col = -1; col <= grid.Columns; col++)
            {
                HexCoord hex = HexCoord.FromOffset(col, row);
                Assert.Equal(allHexes.Contains(hex), grid.IsInBounds(hex));
            }
        }

        HexCoord[] extremes =
        [
            HexCoord.FromOffset(-100, 0),
            HexCoord.FromOffset(100, 0),
            HexCoord.FromOffset(0, -100),
            HexCoord.FromOffset(0, 100),
            HexCoord.FromOffset(-100, -100),
            HexCoord.FromOffset(100, 100),
            new HexCoord(int.MinValue, 0),
            new HexCoord(int.MaxValue, 0),
            new HexCoord(0, int.MinValue),
            new HexCoord(0, int.MaxValue),
        ];
        foreach (HexCoord hex in extremes)
        {
            Assert.False(grid.IsInBounds(hex));
            Assert.DoesNotContain(hex, allHexes);
        }
    }

    [Fact]
    public void TrySwapRejectsSameUnitAndPathfinderRejectsInvalidRangeOrFootprint()
    {
        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        var unit = new UnitId(1);
        var hex = HexCoord.FromOffset(1, 1);
        grid.PlaceUnit(unit, hex, UnitFootprint.Single);

        Assert.False(grid.TrySwap(unit, unit));
        Assert.Equal(hex, grid.GetUnitPosition(unit));

        var pathfinder = new AStarHexPathfinder();
        Assert.Throws<ArgumentOutOfRangeException>(() => pathfinder.FindNextStep(grid, hex, HexCoord.FromOffset(3, 1), desiredRange: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => pathfinder.FindNextStep(grid, hex, HexCoord.FromOffset(3, 1), (UnitFootprint)99, desiredRange: 1));
    }
}
