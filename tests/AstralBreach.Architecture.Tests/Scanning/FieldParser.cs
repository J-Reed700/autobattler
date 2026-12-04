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

        return MutableCollectionTypeMatcher.Matches(_t, start, firstName) ? StaticStateKind.ReadonlyMutableCollection : null;
    }
}

