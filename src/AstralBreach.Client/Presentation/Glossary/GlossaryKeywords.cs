namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Lists the glossary entries a text names.</summary>
public static class GlossaryKeywords
{
    /// <summary>The distinct entries <paramref name="text"/> names, in order of first appearance.</summary>
    public static IReadOnlyList<GlossaryEntry> In(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        return [.. GlossarySpanFinder.Find(text, excludeId: null)
            .Select(static span => span.Entry)
            .DistinctBy(static entry => entry.Id, StringComparer.OrdinalIgnoreCase)];
    }
}
