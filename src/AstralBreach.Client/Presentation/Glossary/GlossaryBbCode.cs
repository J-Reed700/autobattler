using System.Text;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Writes text as a RichTextLabel's BBCode, its glossary words as links to their entries.</summary>
public static class GlossaryBbCode
{
    /// <summary>
    /// <paramref name="text"/> with each word that names an entry (other than <paramref name="excludeId"/>'s) a colored,
    /// underlined link to it. A "[" in the text is written "[lb]" so it is never read as a tag.
    /// </summary>
    public static string ToClickable(string text, string? excludeId = null)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        IReadOnlyList<GlossarySpan> spans = GlossarySpanFinder.Find(text, excludeId);
        var bbCode = new StringBuilder(text.Length + (spans.Count * 48));
        string linkColor = AstralPalette.GlossaryLink.ToHtml(false);
        int cursor = 0;
        foreach (GlossarySpan span in spans)
        {
            AppendEscaped(bbCode, text.AsSpan(cursor, span.Start - cursor));
            bbCode.Append("[url=").Append(span.Entry.Id).Append("][u][color=#").Append(linkColor).Append(']');
            AppendEscaped(bbCode, text.AsSpan(span.Start, span.Length));
            bbCode.Append("[/color][/u][/url]");
            cursor = span.Start + span.Length;
        }

        AppendEscaped(bbCode, text.AsSpan(cursor));
        return bbCode.ToString();
    }

    private static void AppendEscaped(StringBuilder bbCode, ReadOnlySpan<char> plain)
    {
        foreach (char c in plain)
        {
            if (c == '[')
            {
                bbCode.Append("[lb]");
            }
            else
            {
                bbCode.Append(c);
            }
        }
    }
}
