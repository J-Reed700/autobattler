using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Coverage;

/// <summary>
/// Accounts for a changed path: the gate's own source, read by steps (with those the change reaches, which for a
/// path read only by name excludes an edit), listed inert, or unknown. A path both read and listed inert is a
/// contradiction in what the gate declares, so it throws instead of picking one.
/// </summary>
internal sealed class PathClassifier(ImmutableArray<Step> steps, ImmutableArray<InertPath> inertPaths, ImmutableArray<InputSpec> gateSource)
{
    public PathCoverage Classify(PathChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        string path = change.Path;
        if (gateSource.Any(spec => spec.Claims(path)))
        {
            return new GatePath(path);
        }

        ImmutableArray<Claim> readers = [.. steps.SelectMany(step => step.Inputs.Where(input => input.Spec.Claims(path)).Select(input => new Claim(step.Id, input)))];
        ImmutableArray<InertPath> inert = [.. inertPaths.Where(entry => entry.Paths.Claims(path))];
        if (!readers.IsEmpty && !inert.IsEmpty)
        {
            throw new GateException(
                $"{path} is listed inert ({inert[0].Paths.Describe()}: {inert[0].Reason}) but {readers[0].Step} reads it ({readers[0].Input.Reason}); fix {nameof(InertPaths)}.");
        }

        if (!readers.IsEmpty)
        {
            return new ClaimedPath(path, [.. readers.Where(reader => reader.Input.Spec.IsChangedBy(change)).DistinctBy(reader => reader.Step)]);
        }

        return inert.IsEmpty ? new UnmappedPath(path) : new InertMatch(path, inert[0].Reason);
    }
}
