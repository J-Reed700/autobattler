using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The properties of a Godot object that a golden compares: the ones Godot itself stores when it saves the object
/// (<see cref="PropertyUsageFlags.Storage"/>), in Godot's own order. Those are its whole state without the derived
/// duplicates (a node stores its transform, not also its position and rotation). Callables, signals and RIDs carry
/// no comparable value, and the script and node name are written in a node's header instead.
/// </summary>
internal sealed class StoredProperties
{
    private const string NameKey = "name";
    private const string TypeKey = "type";
    private const string UsageKey = "usage";
    private const string ScriptProperty = "script";
    private const string NodeNameProperty = "name";

    // An ArrayMesh stores its surfaces as one property of vertex bytes packed the way the rendering server keeps them.
    // ResourceText reads them through SurfaceGetArrays instead, as arrays whose reals are rounded like any other.
    private const string MeshSurfacesProperty = "_surfaces";

    // Reading a property list entry by entry costs several engine calls per property, which made up most of a
    // capture. A list's shape repeats across the objects of a class and across frames, so the names it yields are
    // kept by the list's class, length and engine-computed hash, which covers every name, type and usage flag.
    private readonly Dictionary<(string EngineClass, int Count, int Hash), string[]> _namesByShape = [];

    /// <summary>Every compared property of <paramref name="target"/> with its current value.</summary>
    /// <exception cref="ArgumentException">
    /// <paramref name="target"/> is a ShaderMaterial, which reading its property list changes; see <see cref="ShaderMaterialText"/>.
    /// </exception>
    public IReadOnlyList<KeyValuePair<string, Variant>> Of(GodotObject target)
    {
        ArgumentNullException.ThrowIfNull(target);
        if (target is ShaderMaterial)
        {
            throw new ArgumentException("Reading a ShaderMaterial's property list changes what it holds, so ShaderMaterialText reads it.", nameof(target));
        }

        Godot.Collections.Array list = (Godot.Collections.Array)target.GetPropertyList();
        (string, int, int) shape = (target.GetClass(), list.Count, GD.Hash(list));
        if (!_namesByShape.TryGetValue(shape, out string[]? names))
        {
            names = ComparedNames(target, list);
            _namesByShape.Add(shape, names);
        }

        return [.. names.Select(name => new KeyValuePair<string, Variant>(name, target.Get(name)))];
    }

    private static string[] ComparedNames(GodotObject target, Godot.Collections.Array list) =>
    [
        .. list.Select(entry => entry.AsGodotDictionary())
            .Where(info => IsCompared(target, info[NameKey].AsString(), (PropertyUsageFlags)info[UsageKey].AsInt64(), (Variant.Type)info[TypeKey].AsInt64()))
            .Select(info => info[NameKey].AsString()),
    ];

    private static bool IsCompared(GodotObject target, string name, PropertyUsageFlags usage, Variant.Type type)
    {
        if ((usage & PropertyUsageFlags.Storage) == 0 || type is Variant.Type.Callable or Variant.Type.Signal or Variant.Type.Rid)
        {
            return false;
        }

        return name switch
        {
            ScriptProperty => false,
            NodeNameProperty => target is not Node,
            MeshSurfacesProperty => target is not ArrayMesh,
            _ => true,
        };
    }
}
