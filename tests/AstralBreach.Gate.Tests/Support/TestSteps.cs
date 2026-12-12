using System.Collections.Immutable;
using AstralBreach.Gate.Catalog;
using AstralBreach.Gate.Inputs;

namespace AstralBreach.Gate.Tests.Support;

/// <summary>Steps made for a test, reading only the inputs it names.</summary>
internal static class TestSteps
{
    public static Step Test(string id, string project, params InputSpec[] inputs) =>
        new(new StepId(id), new TestRun(new BuildTarget(project, BuildConfigurations.Debug)), Inputs(inputs));

    public static Step Build(string id, string project, params InputSpec[] inputs) =>
        new(new StepId(id), new BuildCheck(new BuildTarget(project, BuildConfigurations.Debug)), Inputs(inputs));

    public static Step Godot(string id, params InputSpec[] inputs) =>
        new(new StepId(id), new GodotScript(new BuildTarget("client/Client.csproj", BuildConfigurations.Debug), "tools/play.sh", [id]), Inputs(inputs));

    private static ImmutableArray<StepInput> Inputs(InputSpec[] inputs) => [.. inputs.Select(spec => new StepInput(spec, "a test input"))];
}
