using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Spatial;

/// <summary>
/// The A* pathfinder's next step for every start and goal on seeded random grids with holes and occupied hexes, at
/// every range from 1 to 4, against Golden/astar-next-steps.golden.txt, which was recorded from the pathfinder before
/// its search was split into named steps. Each grid gets a header naming its holes and occupied hexes, then one line
/// per range and start: one character per goal, in the rectangle's row order, '.' for no step and otherwise the index
/// in <see cref="HexCoord.Directions"/> of the step taken.
/// </summary>
public sealed class AStarNextStepGoldenTests
{
    private const string TestProject = "AstralBreach.Domain.Tests";
    private const string GoldenName = "astar-next-steps";
    private const int GridCount = 8;
    private const ulong FirstSeed = 4100;
    private const int MinRange = 1;
    private const int MaxRange = 4;
    private const char NoStep = '.';
    private const char NotANeighbor = '!';

    private static readonly ImmutableArray<(int Columns, int Rows)> Sizes = [(7, 6), (5, 4), (9, 6), (6, 5)];
    private static readonly ImmutableArray<double> HoleChances = [0.0, 0.1, 0.2];
    private static readonly ImmutableArray<double> OccupiedChances = [0.0, 0.15, 0.3, 0.45];

    [Fact]
    public void EveryNextStepOnTheSeededGridsMatchesTheGolden()
    {
        var pathfinder = new AStarHexPathfinder();
        var lines = new List<string>();
        for (int index = 0; index < GridCount; index++)
        {
            (HoledHexGrid grid, string header) = BuildGrid(index);
            lines.Add(header);
            for (int range = MinRange; range <= MaxRange; range++)
            {
                foreach (HexCoord start in grid.AllHexes)
                {
                    lines.Add(DescribeSteps(pathfinder, grid, start, range));
                }
            }
        }

        GoldenFile.AssertMatches(TestProject, GoldenName, lines);
    }

    private static (HoledHexGrid Grid, string Header) BuildGrid(int index)
    {
        var rng = new DeterministicRng(FirstSeed + (ulong)index);
        (int columns, int rows) = Sizes[rng.NextInt(Sizes.Length)];
        double holeChance = HoleChances[rng.NextInt(HoleChances.Length)];
        double occupiedChance = OccupiedChances[rng.NextInt(OccupiedChances.Length)];

        var holes = new HashSet<HexCoord>();
        var occupied = new HashSet<HexCoord>();
        foreach (HexCoord hex in HoledHexGrid.Rectangle(columns, rows))
        {
            if (rng.NextDouble() < holeChance)
            {
                holes.Add(hex);
            }
            else if (rng.NextDouble() < occupiedChance)
            {
                occupied.Add(hex);
            }
        }

        string header = string.Create(CultureInfo.InvariantCulture,
            $"grid {index}: {columns}x{rows} holes [{string.Join(' ', holes.Order())}] occupied [{string.Join(' ', occupied.Order())}]");
        return (new HoledHexGrid(columns, rows, holes, occupied), header);
    }

    private static string DescribeSteps(AStarHexPathfinder pathfinder, HoledHexGrid grid, HexCoord start, int range)
    {
        var line = new StringBuilder();
        line.Append(CultureInfo.InvariantCulture, $"r{range} {start}: ");
        foreach (HexCoord goal in HoledHexGrid.Rectangle(grid.Columns, grid.Rows))
        {
            line.Append(StepCode(start, pathfinder.FindNextStep(grid, start, goal, range)));
        }

        return line.ToString();
    }

    private static char StepCode(HexCoord start, HexCoord? step)
    {
        if (step is not HexCoord next)
        {
            return NoStep;
        }

        int direction = HexCoord.Directions.IndexOf(new HexCoord(next.Q - start.Q, next.R - start.R));
        return direction < 0 ? NotANeighbor : (char)('0' + direction);
    }
}
