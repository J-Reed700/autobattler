using System.Collections.Immutable;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// The configurations the projects are built in: Debug for editor play and plain <c>dotnet test</c>, the rest for
/// release and Godot's exported games. The architecture tests run once in each, because the rules that read built
/// assemblies see only what one configuration compiled.
/// </summary>
internal static class BuildConfigurations
{
    public const string Debug = "Debug";

    public static readonly ImmutableArray<string> All = [Debug, "Release", "ExportDebug", "ExportRelease"];
}
