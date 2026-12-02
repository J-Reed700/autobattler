using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The ID a run is known by: its seed and commander, then a stamp drawn once as it starts, so a run's ID says which
/// seed and commander it plays and no two runs share one, a replay of the same seed and commander included. A
/// restored run or history entry whose ID is not of that form for its seed and commander was not started by this build.
/// </summary>
public static class RunIds
{
    public static string For(ulong seed, CommanderDefId commanderId, Guid stamp) => $"{NamePrefix(seed, commanderId)}{stamp:N}";

    /// <summary>Whether <paramref name="runId"/> is exactly the ID of a run of <paramref name="seed"/> and <paramref name="commanderId"/>.</summary>
    public static bool Names(string runId, ulong seed, CommanderDefId commanderId)
    {
        ArgumentNullException.ThrowIfNull(runId);
        string prefix = NamePrefix(seed, commanderId);
        return runId.StartsWith(prefix, StringComparison.Ordinal) &&
               Guid.TryParseExact(runId[prefix.Length..], "N", out Guid stamp) &&
               runId == For(seed, commanderId, stamp);
    }

    private static string NamePrefix(ulong seed, CommanderDefId commanderId) => $"run-{seed:X16}-{commanderId.Value}-";
}
