using System.Collections.Immutable;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// Every check of docs/ARCHITECTURE.md §4 as a step with its inputs, in the order the section lists them (the client
/// builds first, so its Godot steps can start early), with the client goldens split into a step per scene.
/// </summary>
internal static class StepCatalog
{
    private static readonly ImmutableArray<(string Id, string Project)> PlainTests =
    [
        ("test-domain", GateProjects.DomainTests),
        ("test-application", GateProjects.ApplicationTests),
    ];

    private static readonly ImmutableArray<(string Id, string Project)> LaterTests =
    [
        ("test-audio", GateProjects.AudioTests),
        ("test-art", GateProjects.ArtTests),
        ("test-client", GateProjects.ClientTests),
        ("test-test-support", GateProjects.TestSupportTests),
        ("test-balance-runner", GateProjects.BalanceRunnerTests),
        ("test-gate", GateProjects.GateTests),
        ("test-pixelforge", GateProjects.PixelForgeTests),
    ];

    public static ImmutableArray<Step> Build(RepositorySnapshot snapshot, ImmutableArray<GoldenScene> scenes)
    {
        TestProjectCoverage.Require(snapshot, [GateProjects.ArchitectureTests, .. PlainTests.Concat(LaterTests).Select(test => test.Project)]);
        var inputs = new BuildInputs(snapshot, DeclaredInputs.RunTimeReads);
        ImmutableArray<StepInput> client = inputs.ToRun(GateProjects.Client);
        return
        [
            new Step(new StepId("build-client"), new BuildCheck(Debug(GateProjects.Client)), inputs.ToBuild(GateProjects.Client)),
            new Step(new StepId("build-balance-runner"), new BuildCheck(Debug(GateProjects.BalanceRunner)), inputs.ToBuild(GateProjects.BalanceRunner)),
            .. PlainTests.Select(test => Test(inputs, test.Id, test.Project)),
            .. BuildConfigurations.All.Select(configuration => Architecture(inputs, configuration)),
            .. LaterTests.Select(test => Test(inputs, test.Id, test.Project)),
            Godot("smoke", GodotScripts.Smoke, [], client),
            Godot("sfx-golden", GodotScripts.SfxGolden, [], [.. client, DeclaredInputs.SoundGolden]),
            .. scenes.Select(scene => Godot($"golden-{scene.Name}", GodotScripts.ClientGoldens, [scene.Name], [.. client, .. Golden(scene)])),
        ];
    }

    private static BuildTarget Debug(string project) => new(project, BuildConfigurations.Debug);

    private static Step Test(BuildInputs inputs, string id, string project) =>
        new(new StepId(id), new TestRun(Debug(project)), inputs.ToRun(project));

    private static Step Architecture(BuildInputs inputs, string configuration) =>
        new(
            new StepId($"arch-{configuration}"),
            new TestRun(new BuildTarget(GateProjects.ArchitectureTests, configuration)),
            [.. inputs.ToRun(GateProjects.ArchitectureTests), .. DeclaredInputs.ArchitectureScan]);

    private static Step Godot(string id, string script, ImmutableArray<string> arguments, ImmutableArray<StepInput> inputs) =>
        new(
            new StepId(id),
            new GodotScript(Debug(GateProjects.Client), script, arguments),
            [.. inputs, new StepInput(new FileInput(script), "the script that runs the check")]);

    /// <summary>
    /// The scene's golden, and the names of every golden beside it (the script names them all as the scene's own,
    /// &lt;Scene&gt;&lt;suffix&gt;), since the script fails on a golden whose scene is gone.
    /// </summary>
    private static IEnumerable<StepInput> Golden(GoldenScene scene)
    {
        string name = RepositoryPath.NameOf(scene.GoldenPath);
        if (!name.StartsWith(scene.Name, StringComparison.Ordinal) || name.Length == scene.Name.Length)
        {
            throw new GateException($"The golden of {scene.Name}, {scene.GoldenPath}, is not named after its scene.");
        }

        return
        [
            new StepInput(new FileInput(scene.GoldenPath), "the golden the scene's recording must equal"),
            new StepInput(new ListingInput(RepositoryPath.ParentOf(scene.GoldenPath), name[scene.Name.Length..]), "the script fails on a golden with no scene"),
        ];
    }
}
