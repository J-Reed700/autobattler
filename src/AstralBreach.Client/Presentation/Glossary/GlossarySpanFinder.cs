using System.Text.RegularExpressions;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Finds the words of a text that name glossary entries.</summary>
public static class GlossarySpanFinder
{
    /// <summary>
    /// The entries' names in <paramref name="text"/>, left to right and not overlapping: of names that overlap the earliest
    /// wins, and of those that start together the longest. Nothing names <paramref name="excludeId"/>'s entry.
    /// </summary>
    public static IReadOnlyList<GlossarySpan> Find(string text, string? excludeId)
    {
        ArgumentNullException.ThrowIfNull(text);
        List<GlossarySpan> candidates = Candidates(text, excludeId);
        candidates.Sort(static (a, b) => a.Start != b.Start ? a.Start.CompareTo(b.Start) : b.Length.CompareTo(a.Length));

        var accepted = new List<GlossarySpan>(candidates.Count);
        int end = 0;
        foreach (GlossarySpan span in candidates)
        {
            if (span.Start >= end)
            {
                accepted.Add(span);
                end = span.Start + span.Length;
            }
        }

        return accepted;
    }

    private static List<GlossarySpan> Candidates(string text, string? excludeId)
    {
        var candidates = new List<GlossarySpan>();
        foreach (GlossaryTerm term in GlossaryCatalog.Terms)
        {
            if (!string.IsNullOrWhiteSpace(excludeId) && string.Equals(term.Entry.Id, excludeId, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (Match match in term.Pattern.Matches(text))
            {
                if (match.Length > 0)
                {
                    candidates.Add(new GlossarySpan(match.Index, match.Length, term.Entry));
                }
            }
        }

        return candidates;
    }
}
