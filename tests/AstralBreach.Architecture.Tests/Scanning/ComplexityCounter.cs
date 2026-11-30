using System.Collections.Frozen;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Approximate cyclomatic complexity over a token range of sanitized source:
/// <c>1 + branch points</c>, where a branch point is
/// <list type="bullet">
/// <item>the keywords <c>if</c>, <c>case</c>, <c>when</c>, <c>for</c>, <c>foreach</c>, <c>while</c>,
/// <c>do</c>, <c>catch</c> (the <c>while</c> that closes a <c>do</c> loop is not counted again);</item>
/// <item>the operators <c>&amp;&amp;</c>, <c>||</c>, <c>??</c>, <c>??=</c>;</item>
/// <item>a conditional-operator <c>?</c> (see <see cref="IsConditionalOperator"/>);</item>
/// <item>each arm of a switch expression, except a final <c>_ =&gt;</c> discard arm (mirroring
/// <c>default:</c>, which is not counted either).</item>
/// </list>
/// Not counted: <c>else</c>, <c>default</c>, <c>goto</c>, pattern combinators <c>and</c>/<c>or</c>, LINQ
/// query <c>where</c>, <c>?.</c>. Lambdas are part of the enclosing body; local functions are measured on
/// their own and excluded through <c>excluded</c>. Escaped identifiers (<c>@if</c>) never count.
/// </summary>
internal static class ComplexityCounter
{
    private static readonly FrozenSet<string> BranchKeywords =
        new[] { "if", "case", "when", "for", "foreach", "while", "do", "catch" }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> BranchOperators = new[] { "&&", "||", "??", "??=" }.ToFrozenSet(StringComparer.Ordinal);

    /// <param name="tokens">The sanitized tokens of one file.</param>
    /// <param name="first">First token index, inclusive.</param>
    /// <param name="last">Last token index, inclusive.</param>
    /// <param name="excluded">Inclusive token ranges to skip (nested local functions).</param>
    public static int Count(TokenStream tokens, int first, int last, IReadOnlyList<(int Start, int End)> excluded)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(excluded);
        var doLoopTails = new HashSet<int>();
        int complexity = 1;
        for (int i = first; i <= last; i++)
        {
            int skipTo = excluded.Where(r => r.Start == i).Select(r => r.End).DefaultIfEmpty(-1).Max();
            if (skipTo >= 0)
            {
                i = skipTo;
                continue;
            }

            complexity += BranchesAt(tokens, i, last, doLoopTails);
        }

        return complexity;
    }

    private static int BranchesAt(TokenStream tokens, int i, int last, HashSet<int> doLoopTails)
    {
        Token token = tokens[i];
        if (token.Kind == TokenKind.Punctuation)
        {
            if (BranchOperators.Contains(token.Text))
            {
                return 1;
            }

            return token.Is("?") && IsConditionalOperator(tokens, i, last) ? 1 : 0;
        }

        if (token.IsVerbatimIdentifier || token.Kind != TokenKind.Identifier)
        {
            return 0;
        }

        if (token.Is("switch") && tokens[i + 1].Is("{"))
        {
            return CountSwitchExpressionArms(tokens, i + 1);
        }

        if (token.Is("do"))
        {
            MarkDoLoopTail(tokens, i, last, doLoopTails);
        }

        if (token.Is("while") && doLoopTails.Contains(i))
        {
            return 0;
        }

        return BranchKeywords.Contains(token.Text) ? 1 : 0;
    }

    private static void MarkDoLoopTail(TokenStream tokens, int doIndex, int last, HashSet<int> doLoopTails)
    {
        int bodyEnd = tokens[doIndex + 1].Is("{")
            ? tokens.Match(doIndex + 1)
            : tokens.FindStatementEnd(doIndex + 1, last + 1);
        if (tokens[bodyEnd + 1].Is("while"))
        {
            doLoopTails.Add(bodyEnd + 1);
        }
    }

    /// <summary>
    /// Distinguishes the conditional operator from nullable type annotations (<c>int?</c>), which share the
    /// token. Null-conditional <c>?.</c> is a separate token; <c>?[</c> is treated as null-conditional.
    /// Scans forward at the same bracket depth: the operator's own <c>:</c> must come before a <c>;</c>,
    /// a <c>,</c>, or the end of the enclosing bracket. Nested <c>?</c>/<c>:</c> pairs are balanced, so in
    /// <c>int? x = c ? a : b;</c> only the second <c>?</c> counts.
    /// </summary>
    internal static bool IsConditionalOperator(TokenStream tokens, int index, int last)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        if (tokens[index + 1].Is("["))
        {
            return false;
        }

        int pending = 0;
        for (int i = index + 1; i <= last; i++)
        {
            Token t = tokens[i];
            if (TokenStream.IsOpener(t))
            {
                i = tokens.Match(i);
            }
            else if (t.Is(")") || t.Is("]") || t.Is("}") || t.Is(";") || t.Is(","))
            {
                return false;
            }
            else if (t.Is("?") && !tokens[i + 1].Is("["))
            {
                pending++;
            }
            else if (t.Is(":") && pending == 0)
            {
                return true;
            }
            else if (t.Is(":"))
            {
                pending--;
            }
        }

        return false;
    }

    /// <summary>
    /// Arms are the depth-0 comma-separated segments of the switch block that contain a depth-0 <c>=&gt;</c>
    /// (so a comma inside an unparenthesized generic argument list does not create a phantom arm).
    /// </summary>
    private static int CountSwitchExpressionArms(TokenStream tokens, int openBrace)
    {
        int close = tokens.Match(openBrace);
        int arms = 0;
        int segmentStart = openBrace + 1;
        bool segmentHasArrow = false;
        for (int i = openBrace + 1; i <= close; i++)
        {
            Token t = tokens[i];
            if (TokenStream.IsOpener(t))
            {
                i = tokens.Match(i);
            }
            else if (t.Is("=>"))
            {
                segmentHasArrow = true;
            }
            else if (t.Is(",") || i == close)
            {
                bool isDiscard = tokens[segmentStart].Is("_") && tokens[segmentStart + 1].Is("=>");
                arms += segmentHasArrow && !isDiscard ? 1 : 0;
                segmentStart = i + 1;
                segmentHasArrow = false;
            }
        }

        return arms;
    }
}
