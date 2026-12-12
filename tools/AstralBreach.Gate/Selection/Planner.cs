using System.Collections.Immutable;
using AstralBreach.Gate.Caching;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Coverage;
using AstralBreach.Gate.Fingerprints;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Selection;

/// <summary>
/// Decides which steps a run executes. For a change, a step runs when the change reaches it and no pass is recorded
/// on its inputs as they are now. A changed path reaches the steps that read it; a change to the gate itself reaches
/// every step, whose recorded passes then count only if this gate recorded them (its source is in each fingerprint);
/// a changed path nothing accounts for reaches every step too, and joins each one's inputs. A full run executes every
/// step and reads no recorded pass.
/// </summary>
internal sealed class Planner(ImmutableArray<Step> steps, PathClassifier classifier, FingerprintCalculator fingerprints, PassCache cache)
{
    private const string InputChanged = "an input changed";
    private const string GateChanged = "the gate itself changed";
    private const string PathUnaccounted = "a changed path no step accounts for";

    public GatePlan ForChange(ChangeSet changes)
    {
        ImmutableArray<PathCoverage> coverage = Classify(changes);
        ImmutableArray<string> unmapped = UnmappedIn(coverage);
        bool gateChanged = coverage.OfType<GatePath>().Any();
        var reached = coverage.OfType<ClaimedPath>().SelectMany(path => path.Claims).Select(claim => claim.Step).ToHashSet();
        ImmutableArray<(PlannedStep Step, DamagedEntry? Damage)> decisions = [.. steps.Select(step => Decide(step, reached, gateChanged, unmapped))];
        return new GatePlan([.. decisions.Select(decision => decision.Step)], unmapped, [.. decisions.Select(decision => decision.Damage).OfType<DamagedEntry>()]);
    }

    public GatePlan Full(ChangeSet changes)
    {
        ImmutableArray<string> unmapped = UnmappedIn(Classify(changes));
        return new([.. steps.Select(step => new StepToRun(step, fingerprints.Of(step, unmapped), "--full"))], unmapped, []);
    }

    private ImmutableArray<PathCoverage> Classify(ChangeSet changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        return [.. changes.Changes.Select(classifier.Classify)];
    }

    private static ImmutableArray<string> UnmappedIn(ImmutableArray<PathCoverage> coverage) =>
        [.. coverage.OfType<UnmappedPath>().Select(path => path.Path)];

    /// <summary>What the change does to <paramref name="step"/>, named by the most direct way it reaches it.</summary>
    private (PlannedStep Step, DamagedEntry? Damage) Decide(Step step, HashSet<StepId> reached, bool gateChanged, ImmutableArray<string> unmapped)
    {
        if (reached.Contains(step.Id))
        {
            return Reached(step, unmapped, InputChanged);
        }

        if (gateChanged)
        {
            return Reached(step, unmapped, GateChanged);
        }

        return unmapped.IsEmpty ? (new UnaffectedStep(step), null) : Reached(step, unmapped, PathUnaccounted);
    }

    /// <summary>A step the change reaches, with the damaged cache entry that made it run, if one did.</summary>
    private (PlannedStep Step, DamagedEntry? Damage) Reached(Step step, ImmutableArray<string> unmapped, string why)
    {
        Fingerprint fingerprint = fingerprints.Of(step, unmapped);
        return cache.Lookup(step.Id, fingerprint) switch
        {
            CacheHit hit => (new CachedStep(step, hit.Pass), null),
            CacheMiss => (new StepToRun(step, fingerprint, why), null),
            DamagedEntry entry => (new StepToRun(step, fingerprint, "its cache entry is damaged"), entry),
            CacheLookup other => throw new InvalidOperationException($"Unknown cache lookup {other} for {step.Id}."),
        };
    }
}
