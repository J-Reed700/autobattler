using System.Globalization;
using System.Text.Json;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>
/// One JSON object of an effect, read strictly. Each getter reads one named field and reports a missing field,
/// a value of the wrong type, a value out of range or a list too short as a content problem at the field's
/// location, returning a stand-in value instead of throwing. Failed tells the caller whether this object, or any
/// object read through it, had a problem, so a broken part is never loaded.
/// </summary>
/// <remarks>
/// The getters both return a value and record a problem. That is deliberate: this is a diagnostics collector, so
/// one pass over the content finds every problem in it, where a reader that stopped at the first would make an
/// author fix the files one problem per start. The value a getter returns after a problem is a stand-in that
/// Failed keeps from ever loading.
/// </remarks>
internal sealed class JsonFields
{
    // The stand-in for a name that could not be read; the step holding it is left out, so it never loads.
    private const string UnloadedName = "unloaded";

    private readonly JsonElement _element;
    private readonly List<ContentProblem> _problems;
    private readonly HashSet<string> _read = new(StringComparer.Ordinal);
    private readonly List<JsonFields> _children = [];
    private bool _failed;
    private bool _kindUnknown;

    public JsonFields(JsonElement element, string location, List<ContentProblem> problems)
    {
        _element = element;
        _problems = problems;
        Location = location;
        if (element.ValueKind != JsonValueKind.Object)
        {
            Report(ContentProblemKind.WrongEffectFieldType, location, element.GetRawText());
            return;
        }

        ReportDuplicateFields();
    }

    /// <summary>The path of this object in the content, e.g. <c>cards.json: Cards[card_x].OrderEffects[0].Targets</c>.</summary>
    public string Location { get; }

    public bool Failed => _failed || _children.Any(child => child.Failed);

    public bool Has(string name) => IsObject && _element.TryGetProperty(name, out _);

    public int Int(string name, int min) => Int(name, min, int.MaxValue);

    public int Int(string name, int min, int max)
    {
        if (Value(name, JsonValueKind.Number) is not JsonElement value)
        {
            return 0;
        }

        if (!value.TryGetInt32(out int number))
        {
            Report(ContentProblemKind.WrongEffectFieldType, At(name), value.GetRawText());
            return 0;
        }

        CheckRange(name, value, number >= min && number <= max);
        return number;
    }

    /// <summary>An int field the object may leave out, which then counts as 0.</summary>
    public int OptionalInt(string name, int min) => Has(name) ? Int(name, min) : 0;

    public double Number(string name, double min) => Number(name, min, double.MaxValue);

    public double Number(string name, double min, double max)
    {
        if (Value(name, JsonValueKind.Number) is not JsonElement value)
        {
            return 0.0;
        }

        // A number too large for a double reads as infinity, which the range below refuses.
        double number = value.GetDouble();
        CheckRange(name, value, number >= min && number <= max);
        return number;
    }

    /// <summary>A number field the object may leave out, which then counts as 0.</summary>
    public double OptionalNumber(string name, double min) => Has(name) ? Number(name, min) : 0.0;

    /// <summary>A text field, such as a kind or an ID; blank text names nothing, so it is out of range.</summary>
    public string Text(string name)
    {
        if (Value(name, JsonValueKind.String) is not JsonElement value)
        {
            return string.Empty;
        }

        string text = value.GetString()!;
        CheckRange(name, value, !string.IsNullOrWhiteSpace(text));
        return text;
    }

    /// <summary>
    /// A field naming a unit. <see cref="UnitDefId"/> refuses a blank name, which <see cref="Text"/> has already
    /// reported, so the stand-in takes its place; it only fills a step that the problem leaves out.
    /// </summary>
    public UnitDefId UnitId(string name)
    {
        string text = Text(name);
        return new UnitDefId(string.IsNullOrWhiteSpace(text) ? UnloadedName : text);
    }

    /// <summary>An enum field, spelled exactly as one of the enum's names; numbers are not accepted.</summary>
    public TEnum Named<TEnum>(string name)
        where TEnum : struct, Enum
    {
        if (Value(name, JsonValueKind.String) is not JsonElement value)
        {
            return default;
        }

        return NameOf<TEnum>(value, At(name));
    }

    /// <summary>A non-empty array of enum names.</summary>
    public IReadOnlyList<TEnum> NamedList<TEnum>(string name)
        where TEnum : struct, Enum
    {
        if (Value(name, JsonValueKind.Array) is not JsonElement array)
        {
            return [];
        }

        CheckCount(name, array, 1);
        return [.. array.EnumerateArray().Select((item, i) => NameOf<TEnum>(item, $"{At(name)}[{i}]"))];
    }

    /// <summary>A nested object the field requires; null when it is missing or not an object.</summary>
    public JsonFields? Object(string name) =>
        Value(name, JsonValueKind.Object) is JsonElement value ? Child(value, At(name)) : null;

    public JsonFields? OptionalObject(string name) => Has(name) ? Object(name) : null;

    /// <summary>An array of objects with at least minCount of them.</summary>
    public IReadOnlyList<JsonFields> Objects(string name, int minCount)
    {
        if (Value(name, JsonValueKind.Array) is not JsonElement array)
        {
            return [];
        }

        CheckCount(name, array, minCount);
        return [.. array.EnumerateArray().Select((item, i) => Child(item, $"{At(name)}[{i}]"))];
    }

    /// <summary>An array of objects the object may leave out, which then counts as empty.</summary>
    public IReadOnlyList<JsonFields> OptionalObjects(string name) => Has(name) ? Objects(name, 0) : [];

    /// <summary>
    /// Reports each field no getter read, in this object and in every object read through it: a field its kind
    /// does not have. Call it once, on a step, after the whole step is read, so no part can forget to. A field is
    /// reported alongside any other problem of its object, since each is a defect of its own, except in an object
    /// whose kind is marked unknown: none of its fields is known, so a field is not also unknown because its
    /// object's kind is.
    /// </summary>
    public void ReportUnreadFields()
    {
        if (IsObject && !_kindUnknown)
        {
            foreach (JsonProperty property in _element.EnumerateObject().Where(property => !_read.Contains(property.Name)))
            {
                Report(ContentProblemKind.UnknownField, At(property.Name), property.Name);
            }
        }

        foreach (JsonFields child in _children)
        {
            child.ReportUnreadFields();
        }
    }

    /// <summary>Reports that a field names a kind the reader does not know.</summary>
    public void ReportUnknownKind(string name, string kind) => Report(ContentProblemKind.UnknownEffectKind, At(name), kind);

    /// <summary>
    /// Marks this object as one whose kind is missing, not text, blank or unknown, which has been reported, so it
    /// reports none of its fields as unknown.
    /// </summary>
    public void MarkKindUnknown() => _kindUnknown = true;

    /// <summary>Reports the whole object as out of range unless <paramref name="inRange"/>, for a rule over several fields.</summary>
    public void CheckRange(bool inRange)
    {
        if (!inRange)
        {
            Report(ContentProblemKind.EffectValueOutOfRange, Location, _element.GetRawText());
        }
    }

    /// <summary>The location of the field <paramref name="name"/> of the object at <paramref name="location"/>.</summary>
    public static string PathOf(string location, string name) =>
        $"{location}.{char.ToUpper(name[0], CultureInfo.InvariantCulture)}{name[1..]}";

    private bool IsObject => _element.ValueKind == JsonValueKind.Object;

    private JsonElement? Value(string name, JsonValueKind kind)
    {
        _read.Add(name);
        if (!IsObject)
        {
            return null;
        }

        if (!_element.TryGetProperty(name, out JsonElement value))
        {
            Report(ContentProblemKind.MissingEffectField, At(name), string.Empty);
            return null;
        }

        if (value.ValueKind != kind)
        {
            Report(ContentProblemKind.WrongEffectFieldType, At(name), value.GetRawText());
            return null;
        }

        return value;
    }

    private TEnum NameOf<TEnum>(JsonElement value, string location)
        where TEnum : struct, Enum
    {
        string? text = value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        if (text is not null && Array.IndexOf(Enum.GetNames<TEnum>(), text) >= 0)
        {
            return Enum.Parse<TEnum>(text);
        }

        Report(ContentProblemKind.WrongEffectFieldType, location, value.GetRawText());
        return default;
    }

    private JsonFields Child(JsonElement value, string location)
    {
        var child = new JsonFields(value, location, _problems);
        _children.Add(child);
        return child;
    }

    private void CheckRange(string name, JsonElement value, bool inRange)
    {
        if (!inRange)
        {
            Report(ContentProblemKind.EffectValueOutOfRange, At(name), value.GetRawText());
        }
    }

    private void CheckCount(string name, JsonElement array, int minimum)
    {
        int count = array.GetArrayLength();
        if (count < minimum)
        {
            Report(ContentProblem.TooFewEntries(At(name), count, minimum));
        }
    }

    private string At(string name) => PathOf(Location, name);

    // JSON allows a name twice and a lookup would quietly take one of the values, so a repeat is a problem.
    private void ReportDuplicateFields()
    {
        IEnumerable<string> repeated = _element.EnumerateObject()
            .GroupBy(property => property.Name, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);
        foreach (string name in repeated)
        {
            Report(ContentProblemKind.DuplicateEffectField, At(name), name);
        }
    }

    private void Report(ContentProblemKind kind, string location, string value) =>
        Report(new ContentProblem(kind, location, value));

    private void Report(ContentProblem problem)
    {
        _failed = true;
        _problems.Add(problem);
    }
}
