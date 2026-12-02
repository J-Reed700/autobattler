using System.Collections.Frozen;
using System.Text;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Reads a parameter list delimited by <c>(...)</c> or <c>[...]</c> (indexers). Parameters are split on
/// commas at depth zero; inside a parameter's type <c>&lt;...&gt;</c> is tracked so
/// <c>Dictionary&lt;int, string&gt; map</c> is one parameter. Default values are skipped (their
/// <c>&lt;</c>/<c>&gt;</c> are not treated as generics), so a comparison in a default value cannot split a parameter.
/// </summary>
internal static class ParameterParser
{
    private static readonly FrozenSet<string> Modifiers =
        new[] { "this", "ref", "out", "in", "params", "scoped", "readonly" }.ToFrozenSet(StringComparer.Ordinal);

    public static (int Count, string Signature) Parse(TokenStream tokens, int open)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        int close = tokens.Match(open);
        if (close == open + 1)
        {
            return (0, string.Empty);
        }

        var types = new List<string>();
        int segmentStart = open + 1;
        int angle = 0;
        bool inDefault = false;
        for (int i = open + 1; i <= close; i++)
        {
            Token t = tokens[i];
            if (i < close && TokenStream.IsOpener(t))
            {
                i = tokens.Match(i);
            }
            else if (i == close || (t.Is(",") && angle == 0))
            {
                types.Add(TypeText(tokens, segmentStart, i));
                segmentStart = i + 1;
                inDefault = false;
            }
            else if (!inDefault && t.Is("<"))
            {
                angle++;
            }
            else if (!inDefault && t.Is(">"))
            {
                angle--;
            }
            else if (angle == 0 && t.Is("="))
            {
                inDefault = true;
            }
        }

        return (types.Count, string.Join(",", types));
    }

    /// <summary>The parameter's type: tokens up to the name, without attributes, modifiers or default value.</summary>
    private static string TypeText(TokenStream tokens, int start, int end)
    {
        List<Token> parts = TypeAndNameTokens(tokens, start, DefaultValueStart(tokens, start, end));
        if (parts.Count > 1 && parts[^1].IsIdentifier)
        {
            parts.RemoveAt(parts.Count - 1);
        }

        return Join(parts);
    }

    private static int DefaultValueStart(TokenStream tokens, int start, int end)
    {
        for (int i = start; i < end; i++)
        {
            if (tokens[i].Is("="))
            {
                return i;
            }
        }

        return end;
    }

    /// <summary>Tokens of [start, stop) without attributes and leading modifiers; array ranks are kept.</summary>
    private static List<Token> TypeAndNameTokens(TokenStream tokens, int start, int stop)
    {
        var parts = new List<Token>();
        for (int i = start; i < stop; i++)
        {
            if (tokens[i].Is("["))
            {
                // Attribute ([NotNull] T x) or array rank (T[] x): keep ranks, drop attributes.
                int close = tokens.Match(i);
                parts.AddRange(parts.Count > 0 ? Enumerable.Range(i, close - i + 1).Select(j => tokens[j]) : []);
                i = close;
            }
            else if (!(parts.Count == 0 && tokens[i].IsIdentifier && Modifiers.Contains(tokens[i].Text)))
            {
                parts.Add(tokens[i]);
            }
        }

        return parts;
    }

    private static string Join(List<Token> parts)
    {
        var text = new StringBuilder();
        for (int i = 0; i < parts.Count; i++)
        {
            bool needsSpace = i > 0 && parts[i].IsIdentifier && parts[i - 1].IsIdentifier;
            text.Append(needsSpace ? " " : string.Empty).Append(parts[i].Text);
        }

        return text.ToString();
    }
}
