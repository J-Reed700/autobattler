namespace AstralBreach.Gate;

/// <summary>The dotnet and Godot executables, as tools/gate.sh resolves them for the gate and every script it runs.</summary>
internal sealed record GateTools(string Dotnet, string Godot)
{
    public const string DotnetVariable = "DOTNET";
    public const string GodotVariable = "GODOT";

    public static GateTools FromEnvironment() => new(Required(DotnetVariable), Required(GodotVariable));

    private static string Required(string variable)
    {
        string? value = Environment.GetEnvironmentVariable(variable);
        return string.IsNullOrEmpty(value)
            ? throw new GateException($"{variable} is not set: run the gate through tools/gate.sh, which sets it.")
            : value;
    }
}
