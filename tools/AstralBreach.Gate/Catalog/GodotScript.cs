using System.Collections.Immutable;

namespace AstralBreach.Gate.Catalog;

/// <summary>A step that plays the built client in Godot through one of the check scripts.</summary>
internal sealed record GodotScript(BuildTarget Build, string Script, ImmutableArray<string> Arguments) : StepAction(Build)
{
    public override string Describe() => $"godot {Script} {string.Join(' ', Arguments)}".TrimEnd();
}
