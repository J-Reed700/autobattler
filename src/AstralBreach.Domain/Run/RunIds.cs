using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The ID a run is known by: its seed and commander, so a run's ID always says which run it is. A restored run or
/// history entry whose ID doesn't match its seed and commander was not started by this build.
/// </summary>
public static class RunIds
{
    public static string For(ulong seed, CommanderDefId commanderId) => $"run-{seed:X16}-{commanderId.Value}";
}
