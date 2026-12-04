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
            int semicolon = _context.Bodies.AnalyzeExpression(member, ".get", terminator, header.End);
            if (_context.HeaderHas(header.Start, terminator, "static") && ContainsFieldKeyword(terminator + 1, semicolon - 1))
            {
                AddStaticState(header, member.Name, StaticStateKind.MutableAutoProperty, member.Line);
            }

            return semicolon + 1;
        }

        if (!_t[terminator].Is("{"))
        {
            throw new ScanException($"line {_t[terminator].Line}: property '{member.Name}' without accessors.");
        }

        AccessorSummary summary = ParseAccessors(member, terminator);
        if (_context.HeaderHas(header.Start, terminator, "static"))
        {
            StaticStateKind? kind = ClassifyStaticProperty(header, summary);
            if (kind is StaticStateKind k)
            {
                AddStaticState(header, member.Name, k, member.Line);
            }
        }

        int close = _t.Match(terminator);
        return _t[close + 1].Is("=") ? _t.FindStatementEnd(close + 1, header.End) + 1 : close + 1;
    }

    private StaticStateKind? ClassifyStaticProperty(MemberHeader header, AccessorSummary summary)
    {
        if (summary.HasAutoSetter || summary.UsesFieldKeyword)
        {
            return StaticStateKind.MutableAutoProperty;
        }

        int nameIndex = header.Terminator - 1;
        bool isGetOnlyAutoProperty = summary.HasAutoGetter && !summary.HasBodyGetter && !summary.HasSetterOrInit;
        if (isGetOnlyAutoProperty && MutableCollectionTypeMatcher.Matches(_t, header.Start, nameIndex))
        {
            return StaticStateKind.ReadonlyMutableCollection;
        }

        return null;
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

    /// <summary>Parses <c>{ get; set { ... } init =&gt; ...; }</c> and summarizes auto-accessors and C# 14 <c>field</c> backing.</summary>
    private AccessorSummary ParseAccessors(MemberInfo member, int open)
    {
        int close = _t.Match(open);
        bool autoSetter = false;
        bool autoGetter = false;
        bool setterOrInit = false;
        bool bodyGetter = false;
        bool usesField = false;
        int i = open + 1;
        while (i < close)
        {
            if (_t[i].Is("["))
            {
                i = _t.Match(i) + 1;
                continue;
            }

            if (CSharpVocabulary.MemberModifiers.Contains(_t[i].Text))
            {
                i++;
                continue;
            }

            string keyword = _t[i].Text;
            bool isAuto = _t[i + 1].Is(";");
            autoSetter |= keyword == "set" && isAuto;
            autoGetter |= keyword == "get" && isAuto;
            setterOrInit |= keyword is "set" or "init";
            bodyGetter |= keyword == "get" && !isAuto;
            (i, bool accessorUsesField) = ParseAccessor(member, i, close);
            usesField |= accessorUsesField;
        }

        return new AccessorSummary(autoSetter, autoGetter, setterOrInit, bodyGetter, usesField);
    }

    /// <summary>Parses one accessor starting at its keyword; returns the index after it and whether it uses <c>field</c>.</summary>
    private (int Next, bool UsesField) ParseAccessor(MemberInfo member, int keyword, int close)
    {
        if (!CSharpVocabulary.AccessorKeywords.Contains(_t[keyword].Text))
        {
            throw new ScanException($"line {_t[keyword].Line}: unexpected '{_t[keyword].Text}' in accessor list of '{member.Name}'.");
        }

        string suffix = "." + _t[keyword].Text;
        int i = keyword + 1;
        if (_t[i].Is(";"))
        {
            return (i + 1, false);
        }

        if (_t[i].Is("=>"))
        {
            int semicolon = _context.Bodies.AnalyzeExpression(member, suffix, i, close);
            return (semicolon + 1, ContainsFieldKeyword(i + 1, semicolon - 1));
        }

        if (_t[i].Is("{"))
        {
            int blockClose = _t.Match(i);
            _context.Bodies.AnalyzeBlock(member, suffix, i);
            return (blockClose + 1, ContainsFieldKeyword(i + 1, blockClose - 1));
        }

        throw new ScanException($"line {_t[i].Line}: malformed accessor '{suffix}' of '{member.Name}'.");
    }

    private bool ContainsFieldKeyword(int start, int end)
    {
        for (int i = start; i <= end; i++)
        {
            if (_t[i].IsKeyword("field") && !_t[i - 1].Is(".") && !_t[i - 1].Is("?.") && !_t[i - 1].Is("::"))
            {
                return true;
            }
        }

        return false;
    }

    private readonly record struct AccessorSummary(
        bool HasAutoSetter,
        bool HasAutoGetter,
        bool HasSetterOrInit,
        bool HasBodyGetter,
        bool UsesFieldKeyword);
}
