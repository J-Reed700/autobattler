using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Checks a well-formed save against the running build before it is resumed. The repository only knows
/// the file is valid JSON of the right schema; it can't know whether content still matches or whether the
/// memento and map stored side by side actually belong together.
/// </summary>
internal static class SavedRunCompatibility
{
    /// <returns>The first problem found, or null when the save can be resumed.</returns>
    public static SaveProblem? FindProblem(SavedRun savedRun, IContentCatalog catalog)
    {
        string? mapInconsistency = DescribeMapInconsistency(savedRun.Memento, savedRun.Map);
        return mapInconsistency is null
            ? SavedRunContentReferences.FindProblem(savedRun, catalog)
            : SaveProblem.Corrupt(mapInconsistency);
    }

    /// <summary>
    /// Caught here rather than when the player next moves, where it would surface as a crash mid-run.
    /// </summary>
    private static string? DescribeMapInconsistency(RunMemento memento, ActMap map)
    {
        if (map.ActNumber != memento.ActNumber)
        {
            return $"Saved map is for Act {map.ActNumber} but the run is in Act {memento.ActNumber}.";
        }

        if (memento.CurrentNodeId is { } currentNodeId && map.TryGetNode(currentNodeId) is null)
        {
            return $"Saved current node {currentNodeId} is not on the saved map.";
        }

        foreach (MapNodeId visitedId in memento.VisitedNodeIds)
        {
            if (map.TryGetNode(visitedId) is null)
            {
                return $"Saved visited node {visitedId} is not on the saved map.";
            }
        }

        return null;
    }
}
