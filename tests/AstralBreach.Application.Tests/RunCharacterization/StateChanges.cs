namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>Lists what changed between two recorded states of a run: each new or changed value, then each value gone.</summary>
internal static class StateChanges
{
    private const string Indent = "      ";

    public static IEnumerable<string> Between(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        foreach ((string key, string value) in after.OrderBy(static pair => pair.Key, StringComparer.Ordinal))
        {
            if (!before.TryGetValue(key, out string? previous) || previous != value)
            {
                yield return Indent + key + "=" + value;
            }
        }

        foreach (string key in before.Keys.Where(key => !after.ContainsKey(key)).Order(StringComparer.Ordinal))
        {
            yield return Indent + "-" + key;
        }
    }
}
