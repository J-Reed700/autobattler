using System.Text.RegularExpressions;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The properties of a ShaderMaterial as a dump writes them, read without changing what the material holds. Its
/// property list cannot be used: building it swaps every cached parameter whose type differs from the uniform's
/// declared type (a Vector3 set on a <c>vec3 source_color</c>, which the shader declares as a Color) for the
/// rendering server's default, and a headless run's dummy server has none, so the parameter reads back as null from
/// then on. So the shader, render priority and next pass are read through their getters, and each uniform the shader
/// declares through <see cref="ShaderMaterial.GetShaderParameter"/>, with the value's own type beside it. A uniform
/// that was never set reads as null, and is written with the default its shader declares. Godot cannot tell a set
/// value that its property list dropped from one never set, so the board golden checks separately that a capture
/// leaves every parameter as it was; a set object that reads back as a null object is reported as an error.
/// </summary>
internal static partial class ShaderMaterialText
{
    private const string UniformNameKey = "name";
    private const string UniformTypeKey = "type";
    private const string NoDefault = "none";

    /// <summary>The compared properties of <paramref name="material"/>, in a fixed order.</summary>
    /// <exception cref="InvalidOperationException">The shader declares a uniform its code does not show.</exception>
    public static IReadOnlyList<PropertyText> Of(ShaderMaterial material, Func<GodotObject, string> describeObject)
    {
        ArgumentNullException.ThrowIfNull(material);
        ArgumentNullException.ThrowIfNull(describeObject);
        var properties = new List<PropertyText>
        {
            Plain("shader", material.Shader, describeObject),
            Plain("render_priority", material.RenderPriority, describeObject),
            Plain("next_pass", material.NextPass, describeObject),
        };
        if (material.Shader is { } shader)
        {
            properties.AddRange(shader.GetShaderUniformList().Select(uniform => Parameter(material, shader, uniform.AsGodotDictionary(), describeObject)));
        }

        return properties;
    }

    private static PropertyText Plain(string name, Variant value, Func<GodotObject, string> describeObject) =>
        new(name, value, VariantText.Format(value, describeObject));

    private static PropertyText Parameter(
        ShaderMaterial material,
        Shader shader,
        Godot.Collections.Dictionary uniform,
        Func<GodotObject, string> describeObject)
    {
        string name = uniform[UniformNameKey].AsString();
        var declared = (Variant.Type)uniform[UniformTypeKey].AsInt64();
        Variant value = material.GetShaderParameter(name);
        string text = value.VariantType == Variant.Type.Nil
            ? $"never set, shader default {DeclaredDefault(shader, name)}"
            : $"{value.VariantType} {VariantText.Format(value, describeObject)}";
        if (value.VariantType == Variant.Type.Object && value.AsGodotObject() is null)
        {
            GD.PushError($"Shader parameter {name} was set but reads back as a null object.");
        }

        return new PropertyText($"shader_parameter/{name}: {declared}", value, text);
    }

    private static string DeclaredDefault(Shader shader, string name)
    {
        Match declaration = UniformDeclaration().Matches(shader.Code).FirstOrDefault(m => m.Groups["name"].Value == name)
            ?? throw new InvalidOperationException($"{shader.ResourcePath} declares uniform {name}, but its code does not show it.");
        Group literal = declaration.Groups["default"];
        return literal.Success ? string.Join(' ', literal.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)) : NoDefault;
    }

    // One uniform declaration: optional qualifiers, the type, the name, optional hints after a colon, and an optional
    // default after an equals sign.
    [GeneratedRegex(@"\buniform\s+(?:\w+\s+)*?\w+\s+(?<name>\w+)\s*(?::[^=;]*)?(?:=\s*(?<default>[^;]+?))?\s*;")]
    private static partial Regex UniformDeclaration();
}
