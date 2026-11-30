using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Walks namespace and type scopes. Each declaration is split at its header terminator — the first
/// <c>{</c>, <c>;</c>, <c>=&gt;</c> or <c>=</c> outside brackets — and classified: a type keyword before
/// any parameter list makes it a type (<see cref="TypeDeclarationParser"/>), anything else inside a type is a
/// member (<see cref="MemberParser"/>), and anything else at namespace level is a top-level statement.
/// Using, extern alias and namespace directives are handled here.
/// </summary>
internal sealed class DeclarationParser
{
    private readonly ParseContext _context;
    private readonly TokenStream _t;
    private readonly TypeDeclarationParser _types;
    private readonly MemberParser _members;

    public DeclarationParser(ParseContext context)
    {
        _context = context;
        _t = context.Tokens;
        _types = new TypeDeclarationParser(context, ParseScope);
        _members = new MemberParser(context);
    }

    public void ParseFile() => ParseScope(0, _t.Count, string.Empty, null);

    private void ParseScope(int start, int end, string ns, TypeScope? container)
    {
        int i = start;
        while (i < end)
        {
            i = ParseDeclaration(i, end, ref ns, container);
        }
    }

    private int ParseDeclaration(int i, int end, ref string ns, TypeScope? container)
    {
        if (_t[i].Is("["))
        {
            return _t.Match(i) + 1;
        }

        if (_t[i].Is(";"))
        {
            return i + 1;
        }

        int directiveEnd = container is null ? TryParseDirective(i, end, ref ns) : -1;
        if (directiveEnd >= 0)
        {
            return directiveEnd;
        }

        int terminator = HeaderScanner.FindTerminator(_t, i, end);
        int typeKeyword = HeaderScanner.FindTypeKeyword(_t, i, terminator);
        if (typeKeyword >= 0)
        {
            return _types.Parse(i, typeKeyword, terminator, ns, container);
        }

        if (container is null)
        {
            _context.File.HasTopLevelStatements = true;
            return _t[terminator].Is("{") ? _t.Match(terminator) + 1 : _t.FindStatementEnd(i, end) + 1;
        }

        return _members.Parse(i, terminator, end, container);
    }

    /// <summary>Returns the index after a using/extern/namespace directive, or -1 if <paramref name="i"/> starts none.</summary>
    private int TryParseDirective(int i, int end, ref string ns)
    {
        Token token = _t[i];
        if (token.IsKeyword("using") || (token.IsKeyword("global") && _t[i + 1].IsKeyword("using")))
        {
            return ParseUsing(i, end);
        }

        if (token.IsKeyword("extern") && _t[i + 1].IsKeyword("alias"))
        {
            return _context.MarkDirective(i, _t.FindStatementEnd(i, end)) + 1;
        }

        return token.IsKeyword("namespace") ? ParseNamespace(i, ref ns) : -1;
    }

    private int ParseNamespace(int i, ref string ns)
    {
        int nameEnd = i + 1;
        while (!_t[nameEnd].Is(";") && !_t[nameEnd].Is("{"))
        {
            nameEnd++;
        }

        _context.MarkDirective(i, nameEnd);
        string name = _context.JoinTokens(i + 1, nameEnd);
        string qualified = ns.Length == 0 ? name : $"{ns}.{name}";
        _context.File.Namespaces.Add(qualified);
        if (_t[nameEnd].Is(";"))
        {
            ns = qualified;
            return nameEnd + 1;
        }

        ParseScope(nameEnd + 1, _t.Match(nameEnd), qualified, null);
        return _t.Match(nameEnd) + 1;
    }

    private int ParseUsing(int i, int end)
    {
        int semicolon = _t.FindStatementEnd(i, end);
        _context.MarkDirective(i, semicolon);
        bool isGlobal = _t[i].IsKeyword("global");
        int j = i + (isGlobal ? 2 : 1);
        bool isStatic = _t[j].IsKeyword("static");
        j += isStatic ? 1 : 0;
        string? alias = null;
        if (_t[j + 1].Is("="))
        {
            alias = _t[j].Text;
            j += 2;
        }

        string target = StripGlobal(_context.JoinTokens(j, semicolon));
        _context.File.Usings.Add(new UsingDirective(target, alias, isGlobal, isStatic, _t[i].Line));
        return semicolon + 1;
    }

    private static string StripGlobal(string name) =>
        name.StartsWith("global::", StringComparison.Ordinal) ? name["global::".Length..] : name;
}
