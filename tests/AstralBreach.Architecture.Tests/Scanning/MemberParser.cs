using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Members of a type. The header decides the kind: <c>event</c> makes an event; <c>this[</c> an indexer;
/// a parenthesis directly after a name (or after <c>operator</c> and its symbol) a method, constructor,
/// finalizer or operator; otherwise a <c>{</c> or <c>=&gt;</c> makes a property and a <c>;</c> or
/// <c>=</c> a field. Properties, indexers and events go to <see cref="AccessorParser"/>, fields to
/// <see cref="FieldParser"/>.
/// </summary>
internal sealed class MemberParser
{
    private readonly ParseContext _context;
    private readonly TokenStream _t;
    private readonly AccessorParser _accessors;
    private readonly FieldParser _fields;

    public MemberParser(ParseContext context)
    {
        _context = context;
        _t = context.Tokens;
        _accessors = new AccessorParser(context);
        _fields = new FieldParser(context);
    }

    /// <summary>Parses the member whose header spans [<paramref name="start"/>, <paramref name="terminator"/>); returns the index after it.</summary>
    public int Parse(int start, int terminator, int end, TypeScope container)
    {
        var header = new MemberHeader(start, terminator, end, container);
        if (_context.HeaderHas(start, terminator, "event"))
        {
            return _accessors.ParseEvent(header);
        }

        int open = _context.FindParameterListOpen(start, terminator);
        int indexer = FindIndexerBracket(start, terminator);
        if (indexer >= 0 && (open < 0 || indexer < open))
        {
            MemberInfo member = _context.AddParameterList(container.Path, "this[]", indexer, withCount: true);
            return _accessors.ParsePropertyBody(member, header);
        }

        if (open >= 0)
        {
            return ParseMethod(header, open);
        }

        if (_t[terminator].Is("{") || _t[terminator].Is("=>"))
        {
            return _accessors.ParsePropertyBody(_context.AddMember(container.Path, terminator - 1), header);
        }

        return _fields.Parse(header);
    }

    private int ParseMethod(MemberHeader header, int open)
    {
        MemberInfo member = _context.AddParameterList(header.Container.Path, MethodName(header, open), open, withCount: true);
        Token terminator = _t[header.Terminator];
        if (terminator.Is("{"))
        {
            _context.Bodies.AnalyzeBlock(member, string.Empty, header.Terminator);
            return _t.Match(header.Terminator) + 1;
        }

        if (terminator.Is("=>"))
        {
            return _context.Bodies.AnalyzeExpression(member, string.Empty, header.Terminator, header.End) + 1;
        }

        if (terminator.Is(";"))
        {
            return header.Terminator + 1;
        }

        throw new ScanException($"line {terminator.Line}: unexpected '{terminator.Text}' after method header.");
    }

    /// <summary><c>operator +</c>, <c>~Name</c>, <c>ctor</c>/<c>cctor</c>, or the (interface-qualified) method name.</summary>
    private string MethodName(MemberHeader header, int open)
    {
        int operatorIndex = _context.FindToken(header.Start, open, "operator");
        if (operatorIndex >= 0)
        {
            return "operator " + _context.JoinTokens(operatorIndex + 1, open);
        }

        int nameIndex = open - 1;
        if (_t[nameIndex].Is(">"))
        {
            nameIndex = _t.FindAngleOpenerBackwards(nameIndex, header.Start) - 1;
        }

        string name = _t[nameIndex].Text;
        if (_t[nameIndex - 1].Is("~"))
        {
            return "~" + name;
        }

        if (name == header.Container.Name && !_t[nameIndex - 1].Is("."))
        {
            return _context.HeaderHas(header.Start, nameIndex, "static") ? "cctor" : "ctor";
        }

        return _context.QualifiedNameEndingAt(nameIndex);
    }

    private int FindIndexerBracket(int start, int terminator)
    {
        for (int i = start; i < terminator; i++)
        {
            if (_t[i].IsKeyword("this") && _t[i + 1].Is("["))
            {
                return i + 1;
            }
        }

        return -1;
    }
}
