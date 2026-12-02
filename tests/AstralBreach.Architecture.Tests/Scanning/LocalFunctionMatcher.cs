using System.Collections.Frozen;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Recognises a local function declaration at a statement start (the token after <c>{</c>, <c>}</c> or
/// <c>;</c>): <c>[attributes] [static|async|unsafe|extern|ref|readonly]* Type Name[&lt;T&gt;](params)
/// [where ...] {</c> or <c>=&gt;</c>. A statement that starts with a statement keyword (<c>return</c>,
/// <c>await</c>, <c>new</c>, <c>var</c>, ...) is never a local function, and a call such as
/// <c>Foo(x);</c> has no separate return type, so neither matches. Object initializers and switch-expression
/// arms that follow a <c>{</c> are rejected because they contain <c>=</c>, <c>:</c> or a single identifier
/// before the parenthesis.
/// </summary>
internal static class LocalFunctionMatcher
{
    private static readonly FrozenSet<string> LeadingModifiers =
        new[] { "static", "async", "unsafe", "extern", "ref", "readonly" }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly FrozenSet<string> StatementKeywords = new[]
    {
        "if", "else", "for", "foreach", "while", "do", "switch", "case", "default", "return", "throw", "try",
        "catch", "finally", "using", "lock", "fixed", "checked", "unchecked", "yield", "await", "new", "goto",
        "break", "continue", "var", "const", "this", "base", "typeof", "sizeof", "nameof", "is", "as", "out",
        "in", "when", "not", "and", "or", "null", "true", "false", "stackalloc", "delegate", "operator", "get",
        "set", "init", "add", "remove", "with", "from", "select", "where", "let", "join", "orderby", "group",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>A matched local function: its name and parameter-list tokens, its body, and its last token.</summary>
    internal readonly record struct Match(int NameIndex, int ParameterOpen, int BodyStart, bool IsBlock, int End);

    public static Match? TryMatch(TokenStream tokens, int start, int limit)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        int i = SkipAttributesAndModifiers(tokens, start, limit);
        if (!TrySkipType(tokens, ref i, limit) || !IsName(tokens[i]))
        {
            return null;
        }

        int nameIndex = i++;
        if (tokens[i].Is("<") && !tokens.TrySkipAngles(ref i, limit))
        {
            return null;
        }

        return tokens[i].Is("(") ? MatchBody(tokens, nameIndex, i, limit) : null;
    }

    private static int SkipAttributesAndModifiers(TokenStream tokens, int start, int limit)
    {
        int i = start;
        while (tokens[i].Is("[") && i < limit)
        {
            i = tokens.Match(i) + 1;
        }

        while (tokens[i].IsKeyword(tokens[i].Text) && LeadingModifiers.Contains(tokens[i].Text))
        {
            i++;
        }

        return i;
    }

    private static Match? MatchBody(TokenStream tokens, int nameIndex, int open, int limit)
    {
        int i = SkipConstraints(tokens, tokens.Match(open) + 1, limit);
        if (tokens[i].Is("{"))
        {
            return new Match(nameIndex, open, i, IsBlock: true, End: tokens.Match(i));
        }

        if (tokens[i].Is("=>"))
        {
            return new Match(nameIndex, open, i, IsBlock: false, End: tokens.FindStatementEnd(i + 1, limit + 1));
        }

        return null;
    }

    private static bool IsName(Token token) =>
        token.IsIdentifier && (token.IsVerbatimIdentifier || !StatementKeywords.Contains(token.Text));

    private static bool TrySkipType(TokenStream tokens, ref int i, int limit)
    {
        if (tokens[i].Is("("))
        {
            i = tokens.Match(i) + 1;
        }
        else if (IsName(tokens[i]))
        {
            i++;
            while ((tokens[i].Is(".") || tokens[i].Is("::")) && tokens[i + 1].IsIdentifier)
            {
                i += 2;
            }

            if (tokens[i].Is("<") && !tokens.TrySkipAngles(ref i, limit))
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        while (tokens[i].Is("?") || tokens[i].Is("*") || (tokens[i].Is("[") && IsRankSpecifier(tokens, i)))
        {
            i = tokens[i].Is("[") ? tokens.Match(i) + 1 : i + 1;
        }

        return i < limit;
    }

    private static bool IsRankSpecifier(TokenStream tokens, int open)
    {
        for (int i = open + 1; i < tokens.Match(open); i++)
        {
            if (!tokens[i].Is(","))
            {
                return false;
            }
        }

        return true;
    }

    private static int SkipConstraints(TokenStream tokens, int i, int limit)
    {
        if (!tokens[i].IsKeyword("where"))
        {
            return i;
        }

        while (i < limit && !tokens[i].Is("{") && !tokens[i].Is("=>") && !tokens[i].Is(";"))
        {
            i = tokens[i].Is("(") ? tokens.Match(i) + 1 : i + 1;
        }

        return i;
    }
}
