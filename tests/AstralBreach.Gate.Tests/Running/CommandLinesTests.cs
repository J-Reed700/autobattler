using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Running;

namespace AstralBreach.Gate.Tests.Running;

public sealed class CommandLinesTests
{
    private const string Root = "/repo";
    private const string Dotnet = "/sdk/dotnet";
    private const string Project = "tests/Arch/Arch.csproj";
    private static readonly CommandLines Commands = new(Root, new GateTools(Dotnet, "/bin/godot"));

    /// <summary>A configuration other than the one <c>dotnet</c> builds when none is named.</summary>
    private static readonly BuildTarget OtherThanDefault = new(Project, BuildConfigurations.All.First(configuration => configuration != BuildConfigurations.Debug));

    [Fact]
    public void TheRestoreRestoresTheWholeSolutionOnce()
    {
        ProcessSpec restore = Commands.Restore();

        Assert.Equal(Dotnet, restore.FileName);
        Assert.Equal<string>(["restore", GateProjects.Solution], restore.Arguments.Take(2));
        Assert.Equal(Root, restore.WorkingDirectory);
    }

    [Fact]
    public void RestoreAcceptsAnExplicitProjectTarget()
    {
        ProcessSpec restore = Commands.Restore(GateProjects.PixelForgeTests);

        Assert.Equal(Dotnet, restore.FileName);
        Assert.Equal<string>(["restore", GateProjects.PixelForgeTests], restore.Arguments.Take(2));
        Assert.Equal(Root, restore.WorkingDirectory);
    }

    [Fact]
    public void ABuildBuildsItsOwnConfigurationOnTheOneRestore()
    {
        ProcessSpec build = Commands.Build(OtherThanDefault);

        Assert.Equal(Dotnet, build.FileName);
        Assert.Equal<string>(["build", Project], build.Arguments.Take(2));
        Assert.Equal(OtherThanDefault.Configuration, ValueOf(build, "-c"));
        Assert.Contains("--no-restore", build.Arguments);
    }

    [Fact]
    public void ATestRunsTheBuildOfItsOwnConfigurationWithoutBuildingAgain()
    {
        ProcessSpec test = Commands.Test(OtherThanDefault);

        Assert.Equal(Dotnet, test.FileName);
        Assert.Equal<string>(["test", Project], test.Arguments.Take(2));
        Assert.Equal(OtherThanDefault.Configuration, ValueOf(test, "-c"));
        Assert.Contains("--no-build", test.Arguments);
        Assert.Equal(Root, test.WorkingDirectory);
    }

    [Fact]
    public void AGodotCheckPlaysItsScriptOnTheGatesBuild()
    {
        var script = new GodotScript(new BuildTarget("client/Client.csproj", BuildConfigurations.Debug), GodotScripts.ClientGoldens, ["BoardGolden"]);

        ProcessSpec play = Commands.Play(script);

        Assert.Equal("bash", play.FileName);
        Assert.Equal<string>([GodotScripts.ClientGoldens, GodotScripts.NoBuild, "BoardGolden"], play.Arguments);
        Assert.Equal(Root, play.WorkingDirectory);
    }

    private static string ValueOf(ProcessSpec spec, string option)
    {
        int at = spec.Arguments.IndexOf(option);
        Assert.True(at >= 0 && at + 1 < spec.Arguments.Length, $"{spec} names no {option} value.");
        return spec.Arguments[at + 1];
    }
}
