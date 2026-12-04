namespace AstralBreach.Domain.Run;

/// <summary>The seeds a run's acts and battles draw from, each derived from the run's own.</summary>
public static class RunSeeds
{
    /// <summary>
    /// Odd 64-bit constant (the golden ratio's) that spreads the act across the seed's bits, so neighbouring acts draw
    /// unrelated maps and battles.
    /// </summary>
    internal const ulong ActSpread = 0x9E3779B97F4A7C15UL;

    private const ulong NodeSalt = 0xBADC0FFEEUL;

    /// <summary>The seed the battle at <paramref name="node"/> is fought from, in <paramref name="run"/>'s current act.</summary>
    public static ulong ForBattle(RunAggregate run, MapNode node)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(node);
        return run.Seed ^ ((ulong)run.ActNumber * ActSpread) ^ ((ulong)node.Id.Value * NodeSalt);
    }
}
