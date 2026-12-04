namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Matches a declared member type that is an array (<c>T[]</c>, <c>T[]?</c>) or a mutable BCL collection
/// (<c>Dictionary&lt;K, V&gt;</c>, <c>IList&lt;T&gt;</c>, <c>BitArray</c>, etc.), so static readonly fields and
/// get-only static auto-properties share one definition.
/// </summary>
internal static class MutableCollectionTypeMatcher
{
    public static bool Matches(TokenStream tokens, int headerStart, int nameIndex)
    {
        int i = headerStart;
        while (i < nameIndex && CSharpVocabulary.MemberModifiers.Contains(tokens[i].Text))
        {
            i++;
        }

        return i < nameIndex && (IsArrayType(tokens, nameIndex) || IsMutableCollectionName(tokens, i));
    }

    private static bool IsArrayType(TokenStream tokens, int nameIndex)
    {
        int last = tokens[nameIndex - 1].Is("?") ? nameIndex - 2 : nameIndex - 1;
        return tokens[last].Is("]");
    }

    private static bool IsMutableCollectionName(TokenStream tokens, int typeStart)
    {
        int i = typeStart;
        while ((tokens[i + 1].Is(".") || tokens[i + 1].Is("::")) && tokens[i + 2].IsIdentifier)
        {
            i += 2;
        }

        Token type = tokens[i];
        bool isCollection = type.IsIdentifier && CSharpVocabulary.MutableCollectionTypes.Contains(type.Text);
        bool isGenericOrNonGeneric = tokens[i + 1].Is("<") || CSharpVocabulary.NonGenericMutableCollectionTypes.Contains(type.Text);
        return isCollection && isGenericOrNonGeneric;
    }
}
