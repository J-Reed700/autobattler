using System.Text.Json;
using System.Text.Json.Nodes;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// What a run save exercises, read from its JSON so the measure doesn't depend on the types that wrote it:
/// its phase, and every run member path holding a non-default value (not null, false, zero, "" or []).
/// </summary>
internal static class SaveCoverage
{
    public const string RunPathPrefix = "run.";
    public const string PhaseKeyPrefix = "phase:";

    public static IEnumerable<string> RunKeys(JsonObject runSaveRoot)
    {
        ArgumentNullException.ThrowIfNull(runSaveRoot);
        string phase = runSaveRoot["run"]?["phase"]?.GetValue<string>()
            ?? throw new InvalidDataException("Run save has no run phase.");
        yield return PhaseKeyPrefix + phase;

        foreach (string path in NonDefaultPaths(runSaveRoot))
        {
            if (path.StartsWith(RunPathPrefix, StringComparison.Ordinal))
            {
                yield return path;
            }
        }
    }

    /// <summary>
    /// The member paths of any save that hold a non-default value at least once. Paths are generic, so
    /// <c>run.deck[].upgradeLevel</c> covers that member of every deck card.
    /// </summary>
    public static IEnumerable<string> NonDefaultPaths(JsonObject saveRoot)
    {
        ArgumentNullException.ThrowIfNull(saveRoot);
        return Members(saveRoot, prefix: string.Empty)
            .Where(static member => IsNonDefault(member.Value))
            .Select(static member => member.Path)
            .Distinct(StringComparer.Ordinal);
    }

    private static IEnumerable<(string Path, JsonNode? Value)> Members(JsonObject owner, string prefix)
    {
        foreach ((string name, JsonNode? value) in owner)
        {
            string path = prefix + name;
            yield return (path, value);
            IEnumerable<(string Path, JsonNode? Value)> nested = value switch
            {
                JsonObject child => Members(child, path + "."),
                JsonArray array => array.OfType<JsonObject>().SelectMany(element => Members(element, path + "[].")),
                _ => []
            };
            foreach ((string Path, JsonNode? Value) member in nested)
            {
                yield return member;
            }
        }
    }

    private static bool IsNonDefault(JsonNode? value) => value switch
    {
        null => false,
        JsonArray array => array.Count > 0,
        JsonObject => true,
        JsonValue scalar => scalar.GetValueKind() switch
        {
            JsonValueKind.False => false,
            JsonValueKind.Number => scalar.GetValue<double>() != 0,
            JsonValueKind.String => scalar.GetValue<string>().Length > 0,
            _ => true
        },
        _ => true
    };
}
