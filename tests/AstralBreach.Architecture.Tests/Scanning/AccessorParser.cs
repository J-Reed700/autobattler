using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>Properties, indexers and events: their accessor lists, expression bodies and static state.</summary>
internal sealed class AccessorParser
{
    private readonly ParseContext _context;
    private readonly TokenStream _t;

    public AccessorParser(ParseContext context)
    {
        _context = context;
        _t = context.Tokens;
    }

    public int ParsePropertyBody(MemberInfo member, MemberHeader header)
    {
        int terminator = header.Terminator;
        if (_t[terminator].Is("=>"))
        {
            return _context.Bodies.AnalyzeExpression(member, ".get", terminator, header.End) + 1;
        }

        if (!_t[terminator].Is("{"))
        {
            throw new ScanException($"line {_t[terminator].Line}: property '{member.Name}' without accessors.");
        }

        bool hasAutoSetter = ParseAccessors(member, terminator);
        if (hasAutoSetter && _context.HeaderHas(header.Start, terminator, "static"))
        {
            AddStaticState(header, member.Name, StaticStateKind.MutableAutoProperty, member.Line);
        }

        int close = _t.Match(terminator);
        return _t[close + 1].Is("=") ? _t.FindStatementEnd(close + 1, header.End) + 1 : close + 1;
    }

    public int ParseEvent(MemberHeader header)
    {
        bool isStatic = _context.HeaderHas(header.Start, header.Terminator, "static");
        if (_t[header.Terminator].Is("{"))
        {
            MemberInfo member = _context.AddMember(header.Container.Path, header.Terminator - 1);
            if (isStatic)
            {
                AddStaticState(header, member.Name, StaticStateKind.Event, member.Line);
            }

            ParseAccessors(member, header.Terminator);
            return _t.Match(header.Terminator) + 1;
        }

        int semicolon = _t.FindStatementEnd(header.Start, header.End);
        foreach (int nameIndex in isStatic ? DeclaratorScanner.Names(_t, header.Start, semicolon) : [])
        {
            AddStaticState(header, _t[nameIndex].Text, StaticStateKind.Event, _t[nameIndex].Line);
        }

        return semicolon + 1;
    }

    private void AddStaticState(MemberHeader header, string name, StaticStateKind kind, int line) =>
        _context.File.StaticState.Add(new StaticStateDeclaration(header.Container.Path, name, kind, line));

    /// <summary>Parses <c>{ get; set { ... } init =&gt; ...; }</c>; returns true when there is a bodiless <c>set</c>.</summary>
    private bool ParseAccessors(MemberInfo member, int open)
    {
        int close = _t.Match(open);
        bool autoSetter = false;
        int i = open + 1;
        while (i < close)
        {
            if (_t[i].Is("["))
            {
                i = _t.Match(i) + 1;
            }
            else if (CSharpVocabulary.MemberModifiers.Contains(_t[i].Text))
            {
                i++;
            }
            else
            {
                autoSetter |= _t[i].Is("set") && _t[i + 1].Is(";");
                i = ParseAccessor(member, i, close);
            }
        }

        return autoSetter;
    }

    /// <summary>Parses one accessor starting at its keyword; returns the index after it.</summary>
    private int ParseAccessor(MemberInfo member, int keyword, int close)
    {
        if (!CSharpVocabulary.AccessorKeywords.Contains(_t[keyword].Text))
        {
            throw new ScanException($"line {_t[keyword].Line}: unexpected '{_t[keyword].Text}' in accessor list of '{member.Name}'.");
        }

        string suffix = "." + _t[keyword].Text;
        int i = keyword + 1;
        if (_t[i].Is(";"))
        {
            return i + 1;
        }

        if (_t[i].Is("=>"))
        {
            return _context.Bodies.AnalyzeExpression(member, suffix, i, close) + 1;
        }

        if (_t[i].Is("{"))
        {
            _context.Bodies.AnalyzeBlock(member, suffix, i);
            return _t.Match(i) + 1;
        }

        throw new ScanException($"line {_t[i].Line}: malformed accessor '{suffix}' of '{member.Name}'.");
    }
}
