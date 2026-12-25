using System.Globalization;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Checks that capturing a scene leaves every shader parameter of its materials as it was. A ShaderMaterial's
/// property list swaps a parameter whose type differs from its uniform's for the rendering server's default, which a
/// headless run doesn't have, so a dump that read it would change what it observes and record a null; this reads each
/// parameter before and after every capture and fails the run on any difference. It also makes sure the check met a
/// Vector3 set on a colour uniform, the case that loses its value, so it can't pass by meeting none.
/// </summary>
internal sealed class ShaderParameterGuard
{
    private const string UniformNameKey = "name";

    private readonly Node _root;
    private readonly Func<GoldenState> _capture;
    private readonly Dictionary<ulong, string[]> _uniformsByShader = [];
    private int _vector3sCompared;

    public ShaderParameterGuard(Node root, Func<GoldenState> capture)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(capture);
        _root = root;
        _capture = capture;
    }

    /// <summary>The scene's state, captured between two readings of every shader parameter that must agree.</summary>
    /// <exception cref="InvalidOperationException">The capture changed a shader parameter.</exception>
    public GoldenState Capture()
    {
        List<(string Key, Variant.Type Type, string Text)> before = Parameters();
        GoldenState state = _capture();
        List<(string Key, Variant.Type Type, string Text)> after = Parameters();
        string? changed = before.Count != after.Count
            ? $"count from {before.Count} to {after.Count}"
            : before.Zip(after).Where(p => p.First != p.Second).Select(p => $"{p.First.Key} from {p.First.Type} {p.First.Text} to {p.Second.Type} {p.Second.Text}").FirstOrDefault();
        if (changed is not null)
        {
            throw new InvalidOperationException($"Capturing the scene changed a shader parameter: {changed}.");
        }

        _vector3sCompared += before.Count(p => p.Type == Variant.Type.Vector3);
        return state;
    }

    /// <summary>A last scenario step that fails if no capture compared a Vector3 parameter.</summary>
    public IEnumerable<GoldenCue> MetAVector3()
    {
        if (_vector3sCompared == 0)
        {
            throw new InvalidOperationException("No capture compared a Vector3 shader parameter, so the guard proved nothing.");
        }

        yield break;
    }

    private List<(string Key, Variant.Type Type, string Text)> Parameters()
    {
        var parameters = new List<(string, Variant.Type, string)>();
        foreach (ShaderMaterial material in Materials(_root).Distinct())
        {
            foreach (string name in UniformsOf(material.Shader))
            {
                Variant value = material.GetShaderParameter(name);
                parameters.Add(($"{material.GetInstanceId()}/{name}", value.VariantType, VariantText.Format(value, static o => o.GetInstanceId().ToString(CultureInfo.InvariantCulture))));
            }
        }

        return parameters;
    }

    private string[] UniformsOf(Shader? shader)
    {
        if (shader is null)
        {
            return [];
        }

        ulong id = shader.GetInstanceId();
        if (!_uniformsByShader.TryGetValue(id, out string[]? names))
        {
            names = [.. shader.GetShaderUniformList().Select(u => u.AsGodotDictionary()[UniformNameKey].AsString())];
            _uniformsByShader.Add(id, names);
        }

        return names;
    }

    // Every ShaderMaterial a node under root draws with, next passes included.
    private static IEnumerable<ShaderMaterial> Materials(Node root)
    {
        IEnumerable<Material?> own = root switch
        {
            MeshInstance3D mesh => [mesh.MaterialOverride, mesh.MaterialOverlay, .. SurfaceMaterials(mesh)],
            GeometryInstance3D geometry => [geometry.MaterialOverride, geometry.MaterialOverlay],
            CanvasItem item => [item.Material],
            _ => [],
        };
        return own.SelectMany(Chain).Concat(root.GetChildren().SelectMany(Materials));
    }

    private static IEnumerable<Material?> SurfaceMaterials(MeshInstance3D mesh) =>
        Enumerable.Range(0, mesh.GetSurfaceOverrideMaterialCount())
            .Select(mesh.GetSurfaceOverrideMaterial)
            .Concat(mesh.Mesh is { } shape ? Enumerable.Range(0, shape.GetSurfaceCount()).Select(shape.SurfaceGetMaterial) : []);

    private static IEnumerable<ShaderMaterial> Chain(Material? material)
    {
        for (Material? pass = material; pass is not null; pass = pass.NextPass)
        {
            if (pass is ShaderMaterial shader)
            {
                yield return shader;
            }
        }
    }
}
