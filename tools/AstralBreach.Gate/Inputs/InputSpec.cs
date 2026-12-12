using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>
/// A set of paths a step reads, named by rule rather than listed, so files added later are read too. It answers both
/// questions the gate asks of an input: could a change to this path change the step (<see cref="Claims"/>), and what
/// does the step read in a given state of the repository (<see cref="FingerprintLines"/>).
/// </summary>
internal abstract record InputSpec
{
    /// <summary>Whether <paramref name="path"/>, present or not, falls inside this input.</summary>
    public abstract bool Claims(string path);

    /// <summary>
    /// Whether <paramref name="change"/> can change what this input reads. An input that reads a file's bytes is
    /// changed by any change to a path it claims; one that reads only names says otherwise.
    /// </summary>
    public virtual bool IsChangedBy(PathChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        return Claims(change.Path);
    }

    /// <summary>One line per file this input reads in <paramref name="snapshot"/>, naming what of it counts.</summary>
    public abstract IEnumerable<string> FingerprintLines(RepositorySnapshot snapshot);

    /// <summary>How <c>--list</c> and <c>--explain</c> name this input.</summary>
    public abstract string Describe();

    /// <summary>The line for a file whose bytes count.</summary>
    protected static string ContentLine(RepositorySnapshot snapshot, string path)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return $"file {path} {snapshot.BlobOf(path)}";
    }
}
