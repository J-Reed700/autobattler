using System.Text.RegularExpressions;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Per-dump cache of each <see cref="Shader"/>'s declared uniform defaults, parsed once from <see cref="Shader.Code"/>
/// so dumping many <see cref="ShaderMaterial"/> instances never re-marshals shader source or re-runs regex matching per
/// unset uniform.
/// </summary>
internal sealed partial class ShaderUniformDefaults
{
    private const string NoDefault = "none";

    private readonly Dictionary<ulong, IReadOnlyDictionary<string, string>> _byShader = [];

    /// <summary>The declared default literal for <paramref name="uniformName"/> on <paramref name="shader"/>.</summary>
    /// <exception cref="InvalidOperationException">The shader's code does not declare <paramref name="uniformName"/>.</exception>
    public string DefaultOf(Shader shader, string uniformName)
    {
        ArgumentNullException.ThrowIfNull(shader);
        IReadOnlyDictionary<string, string> defaults = For(shader);
        if (!defaults.TryGetValue(uniformName, out string? literal))
        {
            throw new InvalidOperationException($"{shader.ResourcePath} declares uniform {uniformName}, but its code does not show it.");
        }

        return literal;
    }

    private IReadOnlyDictionary<string, string> For(Shader shader)
    {
        ulong id = shader.GetInstanceId();
        if (!_byShader.TryGetValue(id, out IReadOnlyDictionary<string, string>? defaults))
        {
            defaults = Parse(shader.Code);
            _byShader.Add(id, defaults);
        }

        return defaults;
    }

    private static Dictionary<string, string> Parse(string code)
    {
        var defaults = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match match in UniformDeclaration().Matches(code))
        {
            string name = match.Groups["name"].Value;
            Group literal = match.Groups["default"];
            defaults.TryAdd(
                name,
                literal.Success
                    ? string.Join(' ', literal.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                    : NoDefault);
        }

        return defaults;
    }

    // One uniform declaration: optional qualifiers, the type, the name, optional hints after a colon, and an optional
    // default after an equals sign.
    [GeneratedRegex(@"\buniform\s+(?:\w+\s+)*?\w+\s+(?<name>\w+)\s*(?::[^=;]*)?(?:=\s*(?<default>[^;]+?))?\s*;")]
    private static partial Regex UniformDeclaration();
}
