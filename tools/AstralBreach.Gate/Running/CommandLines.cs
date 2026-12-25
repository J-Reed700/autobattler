using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;

namespace AstralBreach.Gate.Running;

/// <summary>
/// The commands of docs/ARCHITECTURE.md §4 in one checkout, split so each project builds once: one restore of the
/// solution, builds with restore off, tests run on the build of their own configuration, and the Godot scripts told
/// not to build.
/// </summary>
internal sealed class CommandLines(string repositoryRoot, GateTools tools)
{
    private static readonly ImmutableDictionary<string, string> NoEnvironment = ImmutableDictionary<string, string>.Empty;

    public ProcessSpec Restore() => Restore(GateProjects.Solution);

    public ProcessSpec Restore(string target) => Dotnet(["restore", target, "-nologo", "-v", "q"]);

    /// <summary>Node reuse is off so no build node outlives the gate holding a project's files.</summary>
    public ProcessSpec Build(BuildTarget target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return Dotnet(["build", target.Project, "-c", target.Configuration, "--no-restore", "-nologo", "-v", "q", "-nr:false"]);
    }

    public ProcessSpec Test(BuildTarget target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return Dotnet(["test", target.Project, "-c", target.Configuration, "--no-build", "--nologo"]);
    }

    public ProcessSpec Play(GodotScript script)
    {
        ArgumentNullException.ThrowIfNull(script);
        return new ProcessSpec("bash", [script.Script, GodotScripts.NoBuild, .. script.Arguments], repositoryRoot, GodotPatience.Environment());
    }

    private ProcessSpec Dotnet(ImmutableArray<string> arguments) => new(tools.Dotnet, arguments, repositoryRoot, NoEnvironment);
}
