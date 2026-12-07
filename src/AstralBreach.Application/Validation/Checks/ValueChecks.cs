using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>Checks that a number or a count lies where the rules that use it allow.</summary>
internal sealed class ValueChecks
{
    private readonly ContentProblemLog _log;

    public ValueChecks(ContentProblemLog log)
    {
        _log = log;
    }

    public void AtLeast(string location, int count, int minimum)
    {
        if (count < minimum)
        {
            _log.Report(ContentProblem.TooFewEntries(location, count, minimum));
        }
    }

    /// <summary>A number lies in the range the rules that use it allow; one outside it is reported as stated.</summary>
    public void InRange(string location, bool inRange, IFormattable value)
    {
        if (!inRange)
        {
            _log.Report(ContentProblemKind.ValueOutOfRange, location, value.ToString(null, CultureInfo.InvariantCulture));
        }
    }

    public void NotNegativeCost(string location, int cost)
    {
        if (cost < 0)
        {
            _log.Report(ContentProblemKind.NegativeCost, location, cost.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>An enemy spawns with its anchor (and full footprint, when its unit definition exists) inside the encounter's battlefield layout.</summary>
    public void OnBoard(string location, EnemySpawnSpec spawn, BattlefieldLayout layout, UnitFootprint? footprint)
    {
        bool onBoard = BattlefieldLayouts.IsInBounds(layout, spawn.Col, spawn.Row)
            && (footprint is null || BattlefieldLayouts.IsFootprintInBounds(layout, footprint.Value, HexCoord.FromOffset(spawn.Col, spawn.Row)));
        if (!onBoard)
        {
            _log.Report(ContentProblemKind.SpawnOffBoard, location, string.Create(CultureInfo.InvariantCulture, $"{spawn.Col}, {spawn.Row}"));
        }
    }
}
