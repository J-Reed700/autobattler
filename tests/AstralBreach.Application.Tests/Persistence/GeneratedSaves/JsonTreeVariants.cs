using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json.Nodes;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// Names and builds the damaged copies of a JSON file that a buggy writer or a damaged disk could produce.
/// Structural damage: every member, dictionary entries included, missing and null, and every list with a null
/// element added. Value damage: every leaf value, list elements included, replaced by a value of the wrong
/// type or range. Nodes are addressed by JSON Pointer (RFC 6901), so names with '/' or '~' are escaped.
/// </summary>
internal static class JsonTreeVariants
{
    private const string Missing = "missing";
    private const string Null = "null";
    private const string NullElement = "nullElement";
    private const char OperationSeparator = ':';
    private const char PointerSeparator = '/';
    private const string GenericIndex = "[]";

    /// <summary>The replacement values of value damage, named for the variant: wrong type, empty, out of range.</summary>
    private static readonly FrozenDictionary<string, Func<JsonNode>> Replacements = new Dictionary<string, Func<JsonNode>>
    {
        ["emptyString"] = static () => JsonValue.Create(string.Empty),
        ["blankString"] = static () => JsonValue.Create(" "),
        ["negative"] = static () => JsonValue.Create(-1),
        ["beyondInt32"] = static () => JsonValue.Create(2147483648L),
        ["fraction"] = static () => JsonValue.Create(1.5),
        ["true"] = static () => JsonValue.Create(true),
        ["emptyObject"] = static () => new JsonObject(),
        ["emptyArray"] = static () => new JsonArray()
    }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Every variant of <paramref name="root"/>, in document order.</summary>
    public static IReadOnlyList<JsonTreeVariant> All(JsonObject root)
    {
        ArgumentNullException.ThrowIfNull(root);
        var variants = new List<JsonTreeVariant>();
        Collect(root, pointer: string.Empty, shape: string.Empty, variants);
        return variants;
    }

    /// <summary>A copy of <paramref name="source"/> with the variant named <paramref name="name"/> applied.</summary>
    /// <exception cref="InvalidOperationException">The variant addresses no node of <paramref name="source"/>.</exception>
    public static JsonObject Apply(JsonObject source, string name)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(name);
        JsonObject root = source.DeepClone().AsObject();
        int separator = name.IndexOf(OperationSeparator, StringComparison.Ordinal);
        string operation = name[..separator];
        string[] segments = [.. name[(separator + 1)..].Split(PointerSeparator)[1..].Select(Unescape)];
        JsonNode parent = segments[..^1].Aggregate((JsonNode)root, (node, segment) => Child(node, segment, name));
        string last = segments[^1];
        switch (operation)
        {
            case Missing:
                Require(parent.AsObject().Remove(last), name);
                break;
            case Null:
                Require(parent.AsObject().ContainsKey(last), name);
                parent.AsObject()[last] = null;
                break;
            case NullElement:
                Child(parent, last, name).AsArray().Add(null);
                break;
            default:
                Replace(parent, last, Replacements.TryGetValue(operation, out Func<JsonNode>? value)
                    ? value()
                    : throw new ArgumentException($"'{name}' is not a variant name.", nameof(name)), name);
                break;
        }

        return root;
    }

    private static void Collect(JsonNode? node, string pointer, string shape, List<JsonTreeVariant> variants)
    {
        switch (node)
        {
            case JsonObject owner:
                foreach ((string member, JsonNode? child) in owner)
                {
                    string childPointer = pointer + PointerSeparator + Escape(member);
                    string childShape = shape + PointerSeparator + Escape(member);
                    Add(variants, Missing, childPointer, childShape);
                    if (child is not null)
                    {
                        // Nulling a null member would leave the file as it is.
                        Add(variants, Null, childPointer, childShape);
                    }

                    Collect(child, childPointer, childShape, variants);
                }

                break;
            case JsonArray array:
                Add(variants, NullElement, pointer, shape);
                for (int index = 0; index < array.Count; index++)
                {
                    string elementPointer = pointer + PointerSeparator + index.ToString(CultureInfo.InvariantCulture);
                    Collect(array[index], elementPointer, shape + PointerSeparator + GenericIndex, variants);
                }

                break;
            default:
                // A replacement equal to the leaf, such as true on a flag already set, would leave the file as it is.
                foreach ((string replacement, Func<JsonNode> value) in Replacements)
                {
                    if (!JsonNode.DeepEquals(node, value()))
                    {
                        Add(variants, replacement, pointer, shape);
                    }
                }

                break;
        }
    }

    private static void Add(List<JsonTreeVariant> variants, string operation, string pointer, string shape) =>
        variants.Add(new JsonTreeVariant(
            operation + OperationSeparator + pointer,
            operation + OperationSeparator + shape,
            ReplacesValue: Replacements.ContainsKey(operation)));

    private static void Replace(JsonNode parent, string segment, JsonNode value, string name)
    {
        if (parent is JsonArray array)
        {
            int index = Index(segment);
            Require(index >= 0 && index < array.Count, name);
            array[index] = value;
            return;
        }

        Require(parent.AsObject().ContainsKey(segment), name);
        parent[segment] = value;
    }

    private static JsonNode Child(JsonNode parent, string segment, string name)
    {
        JsonNode? child = parent switch
        {
            JsonArray array => Index(segment) is var index && index >= 0 && index < array.Count ? array[index] : null,
            JsonObject owner => owner[segment],
            _ => null
        };
        return child ?? throw new InvalidOperationException($"'{name}' addresses no node: '{segment}' is missing or null.");
    }

    private static int Index(string segment) =>
        int.TryParse(segment, NumberStyles.None, CultureInfo.InvariantCulture, out int index) ? index : -1;

    private static void Require(bool addressed, string name)
    {
        if (!addressed)
        {
            throw new InvalidOperationException($"'{name}' addresses no node.");
        }
    }

    private static string Escape(string member) => member.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal);

    private static string Unescape(string segment) => segment.Replace("~1", "/", StringComparison.Ordinal).Replace("~0", "~", StringComparison.Ordinal);
}
