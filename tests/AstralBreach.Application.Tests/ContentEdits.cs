using System.Globalization;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Loads copies of the real content files with a defect written into them, for tests of what each defect reports.
/// </summary>
internal static class ContentEdits
{
    // Stands in for raw JSON while a file is edited as nodes, which cannot hold a repeated field.
    private const string RawJsonMark = "__raw_json__";

    /// <summary>
    /// Loads a copy of the real content in which the first order card's order effects are
    /// <paramref name="effectsJson"/>, written exactly as given, so raw values and repeated fields survive.
    /// </summary>
    public static (LoadedContent<JsonContentCatalog> Content, string CardId) LoadWithOrderEffects(string effectsJson)
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string cardsPath = Path.Combine(dataCopy, "cards.json");
            JsonArray cards = JsonNode.Parse(File.ReadAllText(cardsPath))!.AsArray();
            JsonObject card = cards.Select(node => node!.AsObject()).First(node => node["orderEffects"] is JsonArray);
            card["orderEffects"] = RawJsonMark;
            File.WriteAllText(cardsPath, cards.ToJsonString().Replace($"\"{RawJsonMark}\"", effectsJson, StringComparison.Ordinal));
            return (JsonContentCatalog.LoadFromDirectory(dataCopy), card["id"]!.GetValue<string>());
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    /// <summary>Loads a copy of the real content in which the first two units that cast an ability both cast the first one's id.</summary>
    public static LoadedContent<JsonContentCatalog> LoadWithTwoUnitsCastingOneAbility()
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string unitsPath = Path.Combine(dataCopy, "units.json");
            JsonArray units = JsonNode.Parse(File.ReadAllText(unitsPath))!.AsArray();
            JsonObject[] casters = units.Select(node => node!.AsObject()).Where(node => node["activeAbility"] is JsonObject).Take(2).ToArray();
            casters[1]["activeAbility"]!["id"] = casters[0]["activeAbility"]!["id"]!.GetValue<string>();
            File.WriteAllText(unitsPath, units.ToJsonString());
            return JsonContentCatalog.LoadFromDirectory(dataCopy);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    /// <summary>
    /// Loads and validates a copy of the real content with <paramref name="edits"/> applied, separated by
    /// <c> | </c>. Each edit is <c>file ownerId op /pointer value</c>, where the pointer starts at the entry with
    /// that ID: <c>set</c> (value is JSON), <c>remove</c>, <c>rename</c> (value is the new key), <c>insert</c>
    /// (value is JSON, put in the array before the pointer's index) or <c>append</c> (value is JSON, added to the
    /// array at the pointer). <c>file ownerId text old =&gt; new</c> replaces the
    /// first raw <c>old</c> after the owner's ID, for JSON that nodes cannot hold.
    /// </summary>
    public static ContentValidationReport ValidateEdited(string edits)
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            foreach (string edit in edits.Split(" | "))
            {
                Apply(dataCopy, edit);
            }

            return ContentValidator.CreateDefault().Validate(JsonContentCatalog.LoadFromDirectory(dataCopy));
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    private static void Apply(string dataDirectory, string edit)
    {
        string[] parts = edit.Split(' ', 4);
        string path = Path.Combine(dataDirectory, parts[0]);
        string text = File.ReadAllText(path);
        File.WriteAllText(path, parts[2] == "text" ? ReplaceRaw(text, parts[1], parts[3]) : EditEntry(text, parts[1], parts[2], parts[3]));
    }

    private static string ReplaceRaw(string text, string ownerId, string change)
    {
        string[] sides = change.Split(" => ");
        int owner = text.IndexOf($"\"id\": \"{ownerId}\"", StringComparison.Ordinal);
        Assert.True(owner >= 0, $"No entry '{ownerId}' to edit.");
        int at = text.IndexOf(sides[0], owner, StringComparison.Ordinal);
        Assert.True(at >= 0, $"No '{sides[0]}' after '{ownerId}' to replace.");
        return string.Concat(text.AsSpan(0, at), sides[1], text.AsSpan(at + sides[0].Length));
    }

    private static string EditEntry(string text, string ownerId, string op, string change)
    {
        JsonArray entries = JsonNode.Parse(text)!.AsArray();
        JsonObject owner = entries.Select(node => node!.AsObject()).Single(node => node["id"]!.GetValue<string>() == ownerId);
        string[] args = change.Split(' ', 2);
        string pointer = args[0];
        string value = args.Length > 1 ? args[1] : string.Empty;
        int slash = pointer.LastIndexOf('/');
        JsonNode parent = At(owner, pointer[..slash]);
        string key = pointer[(slash + 1)..];
        switch (op)
        {
            case "set" when parent is JsonArray list:
                list[int.Parse(key, CultureInfo.InvariantCulture)] = JsonNode.Parse(value);
                break;
            case "set":
                parent[key] = JsonNode.Parse(value);
                break;
            case "remove":
                parent.AsObject().Remove(key);
                break;
            case "rename":
                JsonNode? moved = parent[key];
                parent.AsObject().Remove(key);
                parent[value] = moved;
                break;
            case "insert":
                parent.AsArray().Insert(int.Parse(key, CultureInfo.InvariantCulture), JsonNode.Parse(value));
                break;
            case "append":
                At(owner, pointer).AsArray().Add(JsonNode.Parse(value));
                break;
            default:
                throw new ArgumentException($"Unknown edit '{op}'.", nameof(op));
        }

        return entries.ToJsonString();
    }

    private static JsonNode At(JsonNode node, string pointer) =>
        pointer.Split('/', StringSplitOptions.RemoveEmptyEntries).Aggregate(node, (current, segment) =>
            current is JsonArray list ? list[int.Parse(segment, CultureInfo.InvariantCulture)]! : current[segment]!);
}
