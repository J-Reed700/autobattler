using System.Text;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The canonical text of the resources one capture meets. A resource is keyed by its class and the hash of its text,
/// so equal resources share a key whether or not they are one instance, and a golden writes each distinct resource
/// once. A resource loaded from a file is keyed by its path instead and has no block.
/// </summary>
internal sealed class ResourceText
{
    private const string FontDataProperty = "data";

    private readonly PropertyDefaults _defaults;
    private readonly ShaderUniformDefaults _shaderDefaults;
    private readonly Func<Node, string> _describeNode;

    // Each resource's text is worked out once per capture: a resource is met again for every node that refers to it.
    private readonly Dictionary<ulong, ResourceEntry> _entries = [];
    private readonly HashSet<ulong> _inProgress = [];

    public ResourceText(PropertyDefaults defaults, ShaderUniformDefaults shaderDefaults, Func<Node, string> describeNode)
    {
        _defaults = defaults;
        _shaderDefaults = shaderDefaults;
        _describeNode = describeNode;
    }

    /// <summary>The key of <paramref name="resource"/>.</summary>
    /// <exception cref="InvalidOperationException">The resource refers back to itself.</exception>
    public string KeyOf(Resource resource) => EntryOf(resource).Key;

    /// <summary>How a property value that is an object reads: a resource by its key, a node by its tree path.</summary>
    /// <exception cref="InvalidOperationException">The object is neither a resource nor a node.</exception>
    public string DescribeObject(GodotObject value) => value switch
    {
        Resource resource => KeyOf(resource),
        Node node => _describeNode(node),
        _ => throw new InvalidOperationException($"A property holds a {value.GetClass()}, which has no canonical text."),
    };

    /// <summary>
    /// The block of every distinct resource reachable from <paramref name="roots"/>, each after the resources it
    /// refers to. A resource loaded from a file has none.
    /// </summary>
    public IReadOnlyList<GoldenBlock> BlocksOf(IEnumerable<Resource> roots)
    {
        var blocks = new List<GoldenBlock>();
        var visited = new HashSet<ulong>();
        var written = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<(Resource Resource, bool ReferencesDone)>(roots.Reverse().Select(root => (root, false)));
        while (pending.TryPop(out (Resource Resource, bool ReferencesDone) next))
        {
            ResourceEntry entry = EntryOf(next.Resource);
            if (next.ReferencesDone)
            {
                if (entry.Body is not null && written.Add(entry.Key))
                {
                    blocks.Add(new GoldenBlock(entry.Key, entry.Body.Length == 0 ? $"resource {entry.Key}" : $"resource {entry.Key}\n{entry.Body}"));
                }
            }
            else if (visited.Add(next.Resource.GetInstanceId()))
            {
                pending.Push((next.Resource, true));
                foreach (Resource reference in entry.References.Reverse())
                {
                    pending.Push((reference, false));
                }
            }
        }

        return blocks;
    }

    /// <summary>Every resource <paramref name="value"/> holds, directly or inside its arrays and dictionaries.</summary>
    public static IEnumerable<Resource> ResourcesIn(Variant value) => value.VariantType switch
    {
        Variant.Type.Object => value.AsGodotObject() is Resource resource ? [resource] : [],
        Variant.Type.Array => value.AsGodotArray().SelectMany(ResourcesIn),
        Variant.Type.Dictionary => value.AsGodotDictionary().SelectMany(e => ResourcesIn(e.Key).Concat(ResourcesIn(e.Value))),
        _ => [],
    };

    private ResourceEntry EntryOf(Resource resource)
    {
        ulong id = resource.GetInstanceId();
        if (_entries.TryGetValue(id, out ResourceEntry? known))
        {
            return known;
        }

        if (!_inProgress.Add(id))
        {
            throw new InvalidOperationException($"A {resource.GetClass()} refers back to itself, so it has no canonical text.");
        }

        ResourceEntry entry = Describe(resource);
        _inProgress.Remove(id);
        _entries.Add(id, entry);
        return entry;
    }

    private ResourceEntry Describe(Resource resource)
    {
        string path = resource.ResourcePath;
        if (path.Length > 0 && !path.Contains("::", StringComparison.Ordinal))
        {
            return new ResourceEntry($"{resource.GetClass()} {VariantText.Text(path)}", null, []);
        }

        IReadOnlyList<PropertyText> properties = Properties(resource);
        string body = string.Join('\n', properties.Select(p => $"  {p.Name} = {p.Text}"));
        string key = $"{resource.GetClass()}#{VariantText.Hash(Encoding.UTF8.GetBytes(body))}";
        return new ResourceEntry(key, body, [.. properties.SelectMany(p => ResourcesIn(p.Value))]);
    }

    private IReadOnlyList<PropertyText> Properties(Resource resource) => resource switch
    {
        // A font's stored properties include the glyph caches that fill as any text is drawn with it, so they
        // depend on everything else on screen. The font file's bytes are what the font is.
        FontFile font => [Text(FontDataProperty, font.Get(FontDataProperty))],
        ShaderMaterial material => ShaderMaterialText.Of(material, DescribeObject, _shaderDefaults),
        ArrayMesh mesh => [.. _defaults.Changed(mesh, DescribeObject), .. MeshSurfaces(mesh)],
        _ => _defaults.Changed(resource, DescribeObject),
    };

    // An ArrayMesh's surfaces, read back as the arrays they were built from, so every vertex is compared.
    private IEnumerable<PropertyText> MeshSurfaces(ArrayMesh mesh)
    {
        if (mesh.GetBlendShapeCount() > 0)
        {
            throw new NotSupportedException("An ArrayMesh with blend shapes has surface data this dump does not read.");
        }

        yield return new PropertyText("aabb", mesh.GetAabb(), VariantText.Bounds(mesh.GetAabb()));
        for (int i = 0; i < mesh.GetSurfaceCount(); i++)
        {
            yield return new PropertyText($"surface/{i}", default, $"{mesh.SurfaceGetPrimitiveType(i)} format={(ulong)mesh.SurfaceGetFormat(i)}");
            yield return Text($"surface/{i}/material", mesh.SurfaceGetMaterial(i));
            Godot.Collections.Array arrays = mesh.SurfaceGetArrays(i);
            for (int k = 0; k < arrays.Count; k++)
            {
                if (arrays[k].VariantType != Variant.Type.Nil)
                {
                    yield return Text($"surface/{i}/{(Mesh.ArrayType)k}", arrays[k]);
                }
            }
        }
    }

    private PropertyText Text(string name, Variant value) => new(name, value, VariantText.Format(value, DescribeObject));

    // A resource's key, its block's body (null for a resource loaded from a file, which has no block), and the
    // resources its properties refer to.
    private sealed record ResourceEntry(string Key, string? Body, IReadOnlyList<Resource> References);
}
