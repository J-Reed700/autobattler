using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>Fields: only static ones matter, as candidate static mutable state.</summary>
internal sealed class FieldParser
{
    private readonly ParseContext _context;
    private readonly TokenStream _t;

    public FieldParser(ParseContext context)
    {
        _context = context;
        _t = context.Tokens;
    }

    public int Parse(MemberHeader header)
    {
        int semicolon = _t.FindStatementEnd(header.Start, header.End);
        List<int> names = DeclaratorScanner.Names(_t, header.Start, semicolon);
        StaticStateKind? kind = Classify(header.Start, header.Terminator, names.Count > 0 ? names[0] : header.Terminator);
        if (kind is StaticStateKind k)
        {
            foreach (int nameIndex in names)
            {
                _context.File.StaticState.Add(new StaticStateDeclaration(header.Container.Path, _t[nameIndex].Text, k, _t[nameIndex].Line));
            }
        }

        return semicolon + 1;
    }

    private StaticStateKind? Classify(int start, int terminator, int firstName)
    {
        bool isStatic = _context.HeaderHas(start, terminator, "static") && !_context.HeaderHas(start, terminator, "const");
        if (!isStatic)
        {
            return null;
        }

        if (!_context.HeaderHas(start, terminator, "readonly"))
        {
            return StaticStateKind.MutableField;
        }

        return IsMutableCollection(start, firstName) ? StaticStateKind.ReadonlyMutableCollection : null;
    }

    /// <summary>
    /// A static readonly field is shared mutable state when its declared type (tokens after the modifiers
    /// up to <paramref name="name"/>) is an array (<c>T[]</c>, <c>(string A, int B)[]</c>,
    /// <c>List&lt;int&gt;[]</c>, <c>T[]?</c>: any caller can overwrite an element) or a mutable BCL
    /// collection (<c>static readonly Dictionary&lt;K, V&gt; Cache = new();</c>). Only the outermost declared
    /// type counts: <c>IReadOnly*</c>, <c>Frozen*</c> and <c>Immutable*</c> fields (use
    /// <c>ImmutableArray&lt;T&gt;</c> for lookup tables) are accepted whatever their type arguments or
    /// initialisers are.
    /// </summary>
    private bool IsMutableCollection(int start, int name)
    {
        int i = start;
        while (i < name && CSharpVocabulary.MemberModifiers.Contains(_t[i].Text))
        {
            i++;
        }

        return IsArrayType(name) || IsMutableCollectionName(i);
    }

    /// <summary>The declared type ends in a rank specifier, ignoring a trailing nullable <c>?</c>.</summary>
    private bool IsArrayType(int name)
    {
        int last = _t[name - 1].Is("?") ? name - 2 : name - 1;
        return _t[last].Is("]");
    }

    private bool IsMutableCollectionName(int typeStart)
    {
        int i = typeStart;
        while ((_t[i + 1].Is(".") || _t[i + 1].Is("::")) && _t[i + 2].IsIdentifier)
        {
            i += 2;
        }

        Token type = _t[i];
        bool isCollection = type.IsIdentifier && CSharpVocabulary.MutableCollectionTypes.Contains(type.Text);
        bool isGenericOrLegacy = _t[i + 1].Is("<") || type.Is("ArrayList") || type.Is("Hashtable");
        return isCollection && isGenericOrLegacy;
    }
}

