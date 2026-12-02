namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Token list plus bracket matching for <c>()</c>, <c>[]</c> and <c>{}</c>. Angle brackets are never
/// matched globally (they double as comparison operators); callers use <see cref="TrySkipAngles"/> where
/// the context makes them unambiguous.
/// </summary>
internal sealed class TokenStream
{
    private readonly int[] _match;

    public TokenStream(IReadOnlyList<Token> tokens, string path)
    {
        Tokens = tokens;
        _match = BuildMatches(tokens, path);
    }

    public IReadOnlyList<Token> Tokens { get; }

    public int Count => Tokens.Count;

    public Token this[int index] => index >= 0 && index < Tokens.Count ? Tokens[index] : EndToken;

    private static Token EndToken { get; } = new(TokenKind.Punctuation, "<eof>", -1, -1, false);

    public int Match(int index) => _match[index];

    public static bool IsOpener(Token token) => token.Is("(") || token.Is("[") || token.Is("{");

    /// <summary>Index of the first <c>;</c> at bracket depth zero, starting at <paramref name="start"/>.</summary>
    public int FindStatementEnd(int start, int limit)
    {
        for (int i = start; i < limit; i++)
        {
            if (IsOpener(this[i]))
            {
                i = Match(i);
            }
            else if (this[i].Is(";"))
            {
                return i;
            }
        }

        throw new ScanException($"Missing ';' after line {this[start].Line}.");
    }

    /// <summary>
    /// Skips a generic argument/parameter list starting at <c>&lt;</c>. Fails (returns false) as soon as a
    /// token appears that cannot occur inside a type argument list, which rejects comparisons.
    /// </summary>
    public bool TrySkipAngles(ref int index, int limit)
    {
        if (!this[index].Is("<"))
        {
            return false;
        }

        int depth = 0;
        for (int i = index; i < limit; i++)
        {
            Token t = this[i];
            if (t.Is("<"))
            {
                depth++;
            }
            else if (t.Is(">"))
            {
                depth--;
                if (depth == 0)
                {
                    index = i + 1;
                    return true;
                }
            }
            else if (t.Is("(") || t.Is("["))
            {
                i = Match(i);
            }
            else if (!(t.IsIdentifier || t.Is(",") || t.Is(".") || t.Is("?") || t.Is("::") || t.Is("*")))
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>Walks back from a <c>&gt;</c> to its <c>&lt;</c>; returns -1 if unbalanced.</summary>
    public int FindAngleOpenerBackwards(int closeIndex, int lowerBound)
    {
        int depth = 0;
        for (int i = closeIndex; i >= lowerBound; i--)
        {
            if (this[i].Is(">"))
            {
                depth++;
            }
            else if (this[i].Is("<"))
            {
                depth--;
                if (depth == 0)
                {
                    return i;
                }
            }
            else if (this[i].Is(")") || this[i].Is("]"))
            {
                i = Match(i);
            }
        }

        return -1;
    }

    private static int[] BuildMatches(IReadOnlyList<Token> tokens, string path)
    {
        var match = new int[tokens.Count];
        Array.Fill(match, -1);
        var stack = new Stack<int>();
        for (int i = 0; i < tokens.Count; i++)
        {
            Token t = tokens[i];
            if (IsOpener(t))
            {
                stack.Push(i);
                continue;
            }

            string? opener = t.Text switch
            {
                ")" => "(",
                "]" => "[",
                "}" => "{",
                _ => null,
            };
            if (opener is null)
            {
                continue;
            }

            if (stack.Count == 0 || !tokens[stack.Peek()].Is(opener))
            {
                throw new ScanException($"{path}:{t.Line}: unbalanced '{t.Text}'.");
            }

            int open = stack.Pop();
            match[open] = i;
            match[i] = open;
        }

        if (stack.Count > 0)
        {
            throw new ScanException($"{path}:{tokens[stack.Peek()].Line}: unclosed '{tokens[stack.Peek()].Text}'.");
        }

        return match;
    }
}
