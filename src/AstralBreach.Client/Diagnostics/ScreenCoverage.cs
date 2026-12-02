using System.Collections.Frozen;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Records which checkpoints the smoke run reached. The required set does not depend on the map layout or on
/// winning fights, so a content or balance change cannot fail the smoke run; route-dependent screens are
/// reported instead, which keeps a coverage drop visible in the log.
/// </summary>
public sealed class ScreenCoverage
{
    private static readonly FrozenSet<SmokeCheckpoint> Required = new[]
    {
        SmokeCheckpoint.Title,
        SmokeCheckpoint.ActMap,
        SmokeCheckpoint.DeckViewer,
        SmokeCheckpoint.Glossary,
        SmokeCheckpoint.TacticalBattle,
        SmokeCheckpoint.BlitzBattle,
        SmokeCheckpoint.SaveAndContinue
    }.ToFrozenSet();

    private readonly HashSet<SmokeCheckpoint> _covered = [];

    /// <summary>Records <paramref name="checkpoint"/>; returns true the first time it is reached.</summary>
    public bool Mark(SmokeCheckpoint checkpoint) => _covered.Add(checkpoint);

    public bool IsCovered(SmokeCheckpoint checkpoint) => _covered.Contains(checkpoint);

    public void EnsureRequiredCovered()
    {
        // Enum order rather than set order, so the failure message is stable from run to run.
        SmokeCheckpoint[] missing = Enum.GetValues<SmokeCheckpoint>()
            .Where(c => Required.Contains(c) && !_covered.Contains(c))
            .ToArray();
        if (missing.Length > 0)
        {
            throw new SmokeTestFailure($"required checkpoints not reached: {string.Join(", ", missing)}");
        }
    }

    public string Describe()
    {
        IEnumerable<SmokeCheckpoint> all = Enum.GetValues<SmokeCheckpoint>();
        string covered = string.Join(", ", all.Where(_covered.Contains));
        string notReached = string.Join(", ", all.Where(c => !_covered.Contains(c)));
        return notReached.Length == 0
            ? $"covered {covered}"
            : $"covered {covered}; not reached {notReached}";
    }
}
