using System.Collections.Immutable;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Splits sanitized source (see <see cref="SourceSanitizer"/>) into identifiers, numbers and punctuation.
/// Multi-character operators that matter to the metrics are kept whole (<c>&amp;&amp;</c>, <c>||</c>,
/// <c>??</c>, <c>??=</c>, <c>?.</c>, <c>=&gt;</c>, <c>::</c>, comparisons). <c>&gt;&gt;</c> is deliberately
/// left as two tokens so nested generic argument lists close correctly.
/// </summary>
internal static class Tokenizer
{
    private static readonly ImmutableArray<string> Operators =
    [
        "??=", "<<=", "&&", "||", "??", "?.", "=>", "::", "==", "!=", "<=", ">=", "->", "++", "--",
        "+=", "-=", "*=", "/=", "%=", "&=", "|=", "^=", "<<",
    ];

    public static IReadOnlyList<Token> Tokenize(string sanitized)
    {
        ArgumentNullException.ThrowIfNull(sanitized);
        var tokens = new List<Token>();
        int line = 1;
        int i = 0;
        while (i < sanitized.Length)
        {
            char c = sanitized[i];
            if (c == '\n')
            {
                line++;
                i++;
            }
            else if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else
            {
                Token token = ReadToken(sanitized, i, line);
                tokens.Add(token);
                i = token.Start + token.Text.Length + (token.IsVerbatimIdentifier ? 1 : 0);
            }
        }

        return tokens;
    }

    private static Token ReadToken(string text, int start, int line)
    {
        char c = text[start];
        if (c == '@' && start + 1 < text.Length && IsIdentifierPart(text[start + 1]))
        {
            int end = ScanWord(text, start + 1);
            return new Token(TokenKind.Identifier, text[(start + 1)..end], start, line, IsVerbatimIdentifier: true);
        }

        if (char.IsDigit(c))
        {
            return new Token(TokenKind.Number, text[start..ScanWord(text, start)], start, line, false);
        }

        if (IsIdentifierPart(c))
        {
            return new Token(TokenKind.Identifier, text[start..ScanWord(text, start)], start, line, false);
        }

        foreach (string op in Operators)
        {
            if (string.CompareOrdinal(text, start, op, 0, op.Length) == 0)
            {
                return new Token(TokenKind.Punctuation, op, start, line, false);
            }
        }

        return new Token(TokenKind.Punctuation, c.ToString(), start, line, false);
    }

    private static int ScanWord(string text, int start)
    {
        int end = start;
        while (end < text.Length && IsIdentifierPart(text[end]))
        {
            end++;
        }

        return end;
    }

    private static bool IsIdentifierPart(char c) => char.IsLetterOrDigit(c) || c == '_';
}
