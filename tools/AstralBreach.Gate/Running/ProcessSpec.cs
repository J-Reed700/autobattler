using System.Collections.Immutable;

namespace AstralBreach.Gate.Running;

/// <summary>A command the gate starts: what, with which arguments, where, and the environment it adds.</summary>
internal sealed record ProcessSpec(string FileName, ImmutableArray<string> Arguments, string WorkingDirectory, ImmutableDictionary<string, string> Environment)
{
    public override string ToString() => $"{FileName} {string.Join(' ', Arguments)}";
}
