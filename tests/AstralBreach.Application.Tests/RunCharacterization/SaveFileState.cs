using System.Globalization;
using System.Text.Json;
using AstralBreach.Application.Tests.GoldenMaster;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Flattens a run save file into one line per value, keyed by its path in the file, so two moments of a run can be
/// compared value by value. The save holds everything the run keeps, which makes it the canonical dump of its state.
/// </summary>
internal static class SaveFileState
{
    // The map is generated outside the run, which only swaps it at an act transition; one hash shows when it does.
    private const string MapProperty = "map";

    public static SortedDictionary<string, string> Read(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        var state = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (JsonProperty property in document.RootElement.EnumerateObject())
        {
            if (property.NameEquals(MapProperty))
            {
                state[MapProperty] = Hash(property.Value);
            }
            else
            {
                Add(state, property.Name, property.Value);
            }
        }

        return state;
    }

    private static void Add(SortedDictionary<string, string> state, string path, JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty property in value.EnumerateObject())
            {
                Add(state, path + "." + property.Name, property.Value);
            }

            return;
        }

        if (value.ValueKind == JsonValueKind.Array && value.EnumerateArray().Any(static e => e.ValueKind == JsonValueKind.Object))
        {
            // A list of records (the deck, shop offers) gets a line per record, so one change doesn't rewrite the list.
            state[path] = string.Create(CultureInfo.InvariantCulture, $"[{value.GetArrayLength()}]");
            int index = 0;
            foreach (JsonElement element in value.EnumerateArray())
            {
                state[string.Create(CultureInfo.InvariantCulture, $"{path}[{index++}]")] = Compact(element);
            }

            return;
        }

        state[path] = Compact(value);
    }

    private static string Compact(JsonElement value) => JsonSerializer.Serialize(value);

    private static string Hash(JsonElement value)
    {
        var hash = new Fnv1aHash();
        hash.Add(Compact(value));
        return string.Create(CultureInfo.InvariantCulture, $"#{hash.Value:X16}");
    }
}
