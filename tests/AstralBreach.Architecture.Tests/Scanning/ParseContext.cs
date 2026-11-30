using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// State shared by the declaration parsers of one file: the tokens, the file being filled in, the body
/// analyzer, which tokens belong to directives, and small header-reading helpers.
/// </summary>
internal sealed class ParseContext
{
    private readonly bool[] _inDirective;

    public ParseContext(ParsedSourceFile file)
    {
        File = file;
        Tokens = file.Tokens;
        Bodies = new BodyAnalyzer(Tokens, file);
        _inDirective = new bool[Tokens.Count];
    }

    public ParsedSourceFile File { get; }

    public TokenStream Tokens { get; }

    public BodyAnalyzer Bodies { get; }

    public bool IsInDirective(int index) => _inDirective[index];

    /// <summary>Marks [start, endInclusive] as a directive (excluded from qualified references); returns <paramref name="endInclusive"/>.</summary>
    public int MarkDirective(int start, int endInclusive)
    {
        for (int k = start; k <= endInclusive && k < _inDirective.Length; k++)
        {
            _inDirective[k] = true;
        }

        return endInclusive;
    }

    public string JoinTokens(int start, int endExclusive) =>
        string.Concat(Enumerable.Range(start, Math.Max(0, endExclusive - start)).Select(k => Tokens[k].Text));

    public bool HeaderHas(int start, int endExclusive, string keyword) => FindToken(start, endExclusive, keyword) >= 0;

    /// <summary>First unescaped <paramref name="keyword"/> outside brackets in [start, endExclusive), or -1.</summary>
    public int FindToken(int start, int endExclusive, string keyword)
    {
        for (int i = start; i < endExclusive; i++)
        {
            if (Tokens[i].Is("(") || Tokens[i].Is("["))
            {
                i = Tokens.Match(i);
            }
            else if (Tokens[i].IsKeyword(keyword))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Name at <paramref name="index"/> including an explicit interface qualifier (<c>IFoo.Bar</c>).</summary>
    public string QualifiedNameEndingAt(int index)
    {
        int first = index;
        while (Tokens[first - 1].Is(".") && Tokens[first - 2].IsIdentifier)
        {
            first -= 2;
        }

        return JoinTokens(first, index + 1);
    }

    /// <summary>Registers a member with the parameter list opening at <paramref name="open"/>.</summary>
    public MemberInfo AddParameterList(string typePath, string name, int open, bool withCount)
    {
        (int count, string signature) = ParameterParser.Parse(Tokens, open);
        var member = new MemberInfo(typePath, name, withCount ? count : null, signature, Tokens[open].Line);
        File.Members.Add(member);
        File.ParameterLists.Add(new ParameterList(member, count));
        return member;
    }

    public MemberInfo AddMember(string typePath, int nameIndex)
    {
        var member = new MemberInfo(typePath, QualifiedNameEndingAt(nameIndex), null, string.Empty, Tokens[nameIndex].Line);
        File.Members.Add(member);
        return member;
    }

    /// <summary>
    /// The parameter list of a method-like header: the first depth-0 <c>(</c> that directly follows a name,
    /// a generic argument list, or <c>operator</c> plus its symbol. Returns -1 for properties and fields,
    /// including those with a tuple type such as <c>(int, int) Pair =&gt; ...</c>.
    /// </summary>
    public int FindParameterListOpen(int start, int terminator)
    {
        int operatorIndex = FindToken(start, terminator, "operator");
        for (int i = start; i < terminator; i++)
        {
            if (Tokens[i].Is("["))
            {
                i = Tokens.Match(i);
            }
            else if (Tokens[i].Is("(") && IsParameterListOpen(i, start, operatorIndex))
            {
                return i;
            }
            else if (Tokens[i].Is("("))
            {
                i = Tokens.Match(i);
            }
        }

        return -1;
    }

    private bool IsParameterListOpen(int open, int start, int operatorIndex)
    {
        if (open <= start)
        {
            return false;
        }

        Token previous = Tokens[open - 1];
        bool followsName = previous.IsIdentifier &&
                           (previous.IsVerbatimIdentifier || !CSharpVocabulary.MemberModifiers.Contains(previous.Text));
        bool followsGeneric = previous.Is(">") && Tokens.FindAngleOpenerBackwards(open - 1, start) > start;
        return followsName || followsGeneric || (operatorIndex >= 0 && open > operatorIndex);
    }
}
