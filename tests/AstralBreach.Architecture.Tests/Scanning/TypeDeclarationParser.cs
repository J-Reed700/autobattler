using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>Type declarations: classes, structs, interfaces, records (with primary constructors), enums and delegates.</summary>
internal sealed class TypeDeclarationParser
{
    /// <summary>Parses the members of a type body: (start, end, namespace, scope).</summary>
    internal delegate void ScopeParser(int start, int end, string ns, TypeScope scope);

    private readonly ParseContext _context;
    private readonly TokenStream _t;
    private readonly ScopeParser _parseBody;

    public TypeDeclarationParser(ParseContext context, ScopeParser parseBody)
    {
        _context = context;
        _t = context.Tokens;
        _parseBody = parseBody;
    }

    /// <summary>Parses the type whose header spans [<paramref name="start"/>, <paramref name="terminator"/>); returns the index after it.</summary>
    public int Parse(int start, int keyword, int terminator, string ns, TypeScope? container)
    {
        string kind = _t[keyword].Text;
        bool isPartial = _context.HeaderHas(start, keyword, "partial");
        if (kind == "delegate")
        {
            return ParseDelegate(keyword, terminator, new TypeContext(ns, container, isPartial));
        }

        int nameIndex = keyword + 1;
        if (kind == "record" && (_t[nameIndex].IsKeyword("class") || _t[nameIndex].IsKeyword("struct")))
        {
            nameIndex++;
        }

        int afterName = nameIndex + 1;
        List<string> typeParameters = ReadTypeParameters(ref afterName, terminator);
        TypeDeclaration type = AddType(_t[nameIndex], typeParameters, kind, new TypeContext(ns, container, isPartial));
        if (_t[afterName].Is("(") && kind is not ("enum" or "interface"))
        {
            _context.AddParameterList(type.Path, "ctor(primary)", afterName, withCount: false);
        }

        return ParseBody(type, terminator);
    }

    private sealed record TypeContext(string Namespace, TypeScope? Container, bool IsPartial);

    private int ParseBody(TypeDeclaration type, int terminator)
    {
        if (_t[terminator].Is(";"))
        {
            return terminator + 1;
        }

        if (!_t[terminator].Is("{"))
        {
            throw new ScanException($"line {_t[terminator].Line}: unexpected '{_t[terminator].Text}' in {type.Kind} header.");
        }

        int close = _t.Match(terminator);
        if (type.Kind != "enum")
        {
            _parseBody(terminator + 1, close, type.Namespace, new TypeScope(type.Path, type.Name));
        }

        return close + 1;
    }

    private int ParseDelegate(int keyword, int terminator, TypeContext context)
    {
        int open = _context.FindParameterListOpen(keyword + 1, terminator);
        if (open < 0)
        {
            throw new ScanException($"line {_t[keyword].Line}: delegate without parameter list.");
        }

        int nameIndex = open - 1;
        List<string> typeParameters = [];
        if (_t[nameIndex].Is(">"))
        {
            int angle = _t.FindAngleOpenerBackwards(nameIndex, keyword);
            nameIndex = angle - 1;
            typeParameters = ReadTypeParameters(ref angle, open + 1);
        }

        TypeDeclaration type = AddType(_t[nameIndex], typeParameters, "delegate", context);
        _context.AddParameterList(type.Path, "Invoke", open, withCount: true);
        return terminator + 1;
    }

    private TypeDeclaration AddType(Token name, List<string> typeParameters, string kind, TypeContext context)
    {
        var type = new TypeDeclaration(name.Text, typeParameters.Count, kind, context.Namespace, context.Container?.Path ?? string.Empty, name.Line)
        {
            IsPartial = context.IsPartial,
            TypeParameters = typeParameters,
        };
        _context.File.Types.Add(type);
        return type;
    }

    /// <summary>
    /// If <paramref name="index"/> is at <c>&lt;</c>, skips the type parameter list and returns the
    /// parameter names (the identifier before each depth-1 <c>,</c> and the closing <c>&gt;</c>, so
    /// variance and attributes are dropped); otherwise returns no names.
    /// </summary>
    private List<string> ReadTypeParameters(ref int index, int limit)
    {
        var names = new List<string>();
        if (!_t[index].Is("<"))
        {
            return names;
        }

        int start = index;
        if (!_t.TrySkipAngles(ref index, limit + 1))
        {
            throw new ScanException($"line {_t[start].Line}: unbalanced type parameter list.");
        }

        int depth = 0;
        for (int k = start; k < index; k++)
        {
            depth += _t[k].Is("<") ? 1 : _t[k].Is(">") ? -1 : 0;
            if ((depth == 1 && _t[k].Is(",")) || (depth == 0 && _t[k].Is(">")))
            {
                names.Add(_t[k - 1].Text);
            }
        }

        return names;
    }
}
