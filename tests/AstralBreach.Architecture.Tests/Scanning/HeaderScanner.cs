namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>Finds where a declaration header ends and whether it declares a type.</summary>
internal static class HeaderScanner
{
    /// <summary>First <c>{</c>, <c>;</c>, <c>=&gt;</c> or <c>=</c> outside brackets.</summary>
    public static int FindTerminator(TokenStream tokens, int start, int end)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        for (int i = start; i < end; i++)
        {
            Token t = tokens[i];
            if (t.Is("(") || t.Is("["))
            {
                i = tokens.Match(i);
            }
            else if (t.Is("{") || t.Is(";") || t.Is("=>") || t.Is("="))
            {
                return i;
            }
        }

        throw new ScanException($"line {tokens[start].Line}: declaration without body or ';'.");
    }

    /// <summary>
    /// The type keyword of a type header, or -1. Only tokens before the first parenthesis count, so a
    /// <c>where T : class</c> constraint on a method is ignored. <c>record</c> is contextual: it is a type
    /// keyword only when followed by a name (optionally after <c>class</c>/<c>struct</c>) that is itself
    /// followed by <c>(</c>, <c>&lt;</c>, <c>{</c>, <c>:</c>, <c>;</c> or <c>where</c>; a field or
    /// property named <c>record</c> therefore stays a member.
    /// </summary>
    public static int FindTypeKeyword(TokenStream tokens, int start, int terminator)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        for (int i = start; i < terminator; i++)
        {
            Token t = tokens[i];
            if (t.Is("(") || t.Is("["))
            {
                return -1;
            }

            bool isTypeKeyword = !t.IsVerbatimIdentifier && CSharpVocabulary.TypeKeywords.Contains(t.Text);
            if (isTypeKeyword && (!t.Is("record") || IsRecordDeclaration(tokens, i)))
            {
                return i;
            }
        }

        return -1;
    }

    private static bool IsRecordDeclaration(TokenStream tokens, int recordIndex)
    {
        int name = recordIndex + 1;
        if (tokens[name].IsKeyword("class") || tokens[name].IsKeyword("struct"))
        {
            name++;
        }

        Token next = tokens[name + 1];
        return tokens[name].IsIdentifier &&
               (next.Is("(") || next.Is("<") || next.Is("{") || next.Is(":") || next.Is(";") || next.IsKeyword("where"));
    }
}
