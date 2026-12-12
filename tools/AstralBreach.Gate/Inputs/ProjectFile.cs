using System.Collections.Immutable;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>A C# project file as the input map reads it: the projects it references and the paths outside its folder it reaches.</summary>
internal sealed record ProjectFile(string Path, ImmutableArray<string> References, ImmutableArray<InputSpec> Reaches)
{
    public string Directory => RepositoryPath.ParentOf(Path);
}
