using System.Collections.Immutable;
using AstralBreach.Gate.Inputs;

namespace AstralBreach.Gate.Catalog;

/// <summary>
/// The paths a change may touch without selecting a step, each checked against the code: nothing a step builds, runs
/// or scans reads them. A changed path that is neither claimed by a step nor listed here selects every step, so this
/// list stays short and every entry says why it is safe.
/// </summary>
internal static class InertPaths
{
    private const string ReadByNoStep = "no build, test or Godot check opens it";

    public static readonly ImmutableArray<InertPath> All =
    [
        new(new DirectoryInput("docs"), $"prose for people: {ReadByNoStep}"),
        new(new FileInput("README.md"), $"prose for people: {ReadByNoStep}"),
        new(new FileInput("CONTRIBUTING.md"), $"prose for people: {ReadByNoStep}"),
        new(new FileInput("AGENTS.md"), $"instructions for agents: {ReadByNoStep}"),
        new(new FileInput("CLAUDE.md"), $"instructions for agents: {ReadByNoStep}"),
        new(new FileInput(".gitignore"), $"git's list of untracked files to ignore: {ReadByNoStep}"),
        new(new FileInput(".gitattributes"), $"git's checkout and diff settings: {ReadByNoStep}"),
        new(new DirectoryInput("art"), $"the unit forge's workshop, whose output reaches the game as files committed under the client's Assets: {ReadByNoStep}"),
        new(new DirectoryInput("external/PixelForge/tests"), "PixelForge's own tests, which docs/ARCHITECTURE.md §4 does not run; the engine they test is built by the steps whose projects reference it"),
        new(new FileInput("external/PixelForge/PixelForge.slnx"), $"PixelForge's own solution: {ReadByNoStep}"),
        new(new FileInput("external/PixelForge/README.md"), $"prose for people: {ReadByNoStep}"),
        new(new FileInput("external/PixelForge/.gitignore"), $"git's list of untracked files to ignore: {ReadByNoStep}"),
    ];
}
