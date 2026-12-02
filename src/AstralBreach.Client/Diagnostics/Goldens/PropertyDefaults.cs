using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The canonical text of every stored property of a freshly made instance of each engine class, so a dump can list
/// only what differs from it: that difference is the object's whole state, at a fraction of the length. One instance
/// per class is made the first time the class is met and is freed straight away.
/// </summary>
internal sealed class PropertyDefaults
{
    // A fresh instance's own object values (a default mesh or font) are never the dumped object's, so they are all
    // written as this marker, which no real object description equals. So an object property is written even when it
    // holds the class's own default. That over-reporting is safe: it only lengthens a block, and every recording of
    // the same state writes it alike, so it can never hide a difference.
    private const string DefaultObject = "<default object>";

    private readonly StoredProperties _properties;
    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _byClass = new(StringComparer.Ordinal);

    public PropertyDefaults(StoredProperties properties)
    {
        ArgumentNullException.ThrowIfNull(properties);
        _properties = properties;
    }

    /// <summary>
    /// The compared properties of <paramref name="target"/> whose text differs from a fresh instance of its engine
    /// class, in Godot's order. A property a fresh instance lacks (a theme override) always differs.
    /// </summary>
    public IReadOnlyList<PropertyText> Changed(GodotObject target, Func<GodotObject, string> describeObject)
    {
        ArgumentNullException.ThrowIfNull(target);
        IReadOnlyDictionary<string, string> defaults = For(target.GetClass());
        var changed = new List<PropertyText>();
        foreach ((string name, Variant value) in _properties.Of(target))
        {
            string text = VariantText.Format(value, describeObject);
            if (!defaults.TryGetValue(name, out string? defaultText) || defaultText != text)
            {
                changed.Add(new PropertyText(name, value, text));
            }
        }

        return changed;
    }

    private IReadOnlyDictionary<string, string> For(string engineClass)
    {
        if (!_byClass.TryGetValue(engineClass, out IReadOnlyDictionary<string, string>? defaults))
        {
            defaults = Capture(engineClass);
            _byClass.Add(engineClass, defaults);
        }

        return defaults;
    }

    private Dictionary<string, string> Capture(string engineClass)
    {
        var defaults = new Dictionary<string, string>(StringComparer.Ordinal);
        if (!ClassDB.CanInstantiate(engineClass))
        {
            return defaults;
        }

        GodotObject fresh = ClassDB.Instantiate(engineClass).AsGodotObject();
        foreach ((string name, Variant value) in _properties.Of(fresh))
        {
            defaults[name] = VariantText.Format(value, _ => DefaultObject);
        }

        if (fresh is RefCounted)
        {
            fresh.Dispose();
        }
        else
        {
            fresh.Free();
        }

        return defaults;
    }
}
