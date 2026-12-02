using System.Text.RegularExpressions;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>A glossary entry with the pattern that finds it in running text.</summary>
/// <param name="Entry">The entry.</param>
/// <param name="Pattern">Matches the words that name the entry, whole words only and in any case.</param>
internal sealed record GlossaryTerm(GlossaryEntry Entry, Regex Pattern)
{
    /// <summary>The term for the entry made of these parts; <paramref name="pattern"/> is the alternation that names it.</summary>
    public static GlossaryTerm Of(
        string id,
        string title,
        GlossaryKind kind,
        GlossaryBadge badge,
        string pattern,
        string body,
        IReadOnlyList<string> relatedIds)
    {
        ArgumentNullException.ThrowIfNull(badge);
        return new GlossaryTerm(
            new GlossaryEntry(id, title, kind, badge.Meta, badge.Accent, body, relatedIds),
            new Regex(
                $@"\b(?:{pattern})\b",
                RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant));
    }
}
