using System.Collections.Immutable;
using AstralBreach.Gate.Inputs;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// The one place for inputs no project file names, each found by reading the code that opens it. Everything else a
/// step reads is derived (<see cref="BuildInputs"/>) or comes from the script that owns it (<see cref="GoldenScenes"/>).
/// When <c>tools/gate.sh</c> reports a changed path no step claims, and some step does read it, it belongs here.
/// </summary>
internal static class DeclaredInputs
{
    private const string ContentFolder = "data";

    /// <summary>Paths outside its folder that a project's code opens while it runs.</summary>
    public static readonly ImmutableArray<RunTimeRead> RunTimeReads =
    [
        Read(GateProjects.TestSupport, new DirectoryInput(ContentFolder), "ShippedContent loads the shipped catalog"),
        Read(GateProjects.TestSupport, new FileInput(GateProjects.Solution), "RepositoryRoot finds the root by the solution file"),
        Read(GateProjects.ArtTests, new DirectoryInput(ContentFolder), "UnitPortraitTests reads the unit list"),
        Read(GateProjects.BalanceRunner, new DirectoryInput(ContentFolder), "DataDirectoryLocator loads the shipped catalog"),
        Read(GateProjects.Client, new DirectoryInput(ContentFolder), "ContentDataDirectory and SdfOverrideApplier load the content and art overrides"),
    ];

    /// <summary>
    /// The architecture tests walk every file under these folders (ScannedFiles), whatever its kind, so every file
    /// there is theirs, not only the projects they reference.
    /// </summary>
    public static readonly ImmutableArray<StepInput> ArchitectureScan =
    [
        .. new[] { "src", "tools", "tests", "external/PixelForge/src", "external/PixelForge/tests" }
            .Select(folder => new StepInput(new DirectoryInput(folder), "the architecture tests scan every file here")),
    ];

    /// <summary>The sound golden the sfx check compares Godot's cues with lives in the Audio tests, its one writer.</summary>
    public static StepInput SoundGolden { get; } =
        new(new DirectoryInput(RepositoryPath.ParentOf(GateProjects.AudioTests)), "holds the sound golden the check compares against");

    private static RunTimeRead Read(string project, InputSpec spec, string reason) => new(project, new StepInput(spec, reason));
}
