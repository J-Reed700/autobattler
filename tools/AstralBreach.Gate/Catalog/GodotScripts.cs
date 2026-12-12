namespace AstralBreach.Gate.Catalog;

/// <summary>The check scripts that play the built client in Godot. Each takes <c>--no-build</c>, since the gate builds once.</summary>
internal static class GodotScripts
{
    public const string Smoke = "tools/smoke.sh";
    public const string SfxGolden = "tools/sfx-golden.sh";
    public const string ClientGoldens = "tools/client-goldens.sh";
    public const string NoBuild = "--no-build";
}
