using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Measures one executable body and every local function inside it (recursively). A local function's
/// lines still count toward the enclosing body's length (they are physically part of it), but its
/// branches are excluded from the enclosing complexity because it is measured on its own.
/// </summary>
internal sealed class BodyAnalyzer
{
    private readonly TokenStream _tokens;
    private readonly ParsedSourceFile _file;

    public BodyAnalyzer(TokenStream tokens, ParsedSourceFile file)
    {
        _tokens = tokens;
        _file = file;
    }

    /// <summary>Block body: <paramref name="bodyStart"/> is the <c>{</c>.</summary>
    public void AnalyzeBlock(MemberInfo owner, string suffix, int bodyStart)
    {
        int close = _tokens.Match(bodyStart);
        Analyze(owner, suffix, bodyStart + 1, close - 1, BlockLineCount(bodyStart, close));
    }

    /// <summary>Expression body: <paramref name="arrow"/> is the <c>=&gt;</c>; returns the index of the closing <c>;</c>.</summary>
    public int AnalyzeExpression(MemberInfo owner, string suffix, int arrow, int limit)
    {
        int semicolon = _tokens.FindStatementEnd(arrow + 1, limit);
        int lines = semicolon > arrow + 1 ? _tokens[semicolon].Line - _tokens[arrow + 1].Line + 1 : 0;
        Analyze(owner, suffix, arrow + 1, semicolon - 1, lines);
        return semicolon;
    }

    private void Analyze(MemberInfo owner, string suffix, int first, int last, int lineCount)
    {
        var excluded = new List<(int Start, int End)>();
        for (int i = first; i <= last; i++)
        {
            bool atStatementStart = i == first || _tokens[i - 1].Is("{") || _tokens[i - 1].Is("}") || _tokens[i - 1].Is(";");
            LocalFunctionMatcher.Match? match = atStatementStart ? LocalFunctionMatcher.TryMatch(_tokens, i, last) : null;
            if (match is not { } local)
            {
                continue;
            }

            AnalyzeLocalFunction(owner, suffix, local);
            excluded.Add((i, local.End));
            i = local.End;
        }

        int complexity = last >= first ? ComplexityCounter.Count(_tokens, first, last, excluded) : 1;
        _file.Bodies.Add(new CodeBody(owner, suffix, _tokens[Math.Max(first - 1, 0)].Line, lineCount, complexity));
    }

    private void AnalyzeLocalFunction(MemberInfo owner, string suffix, LocalFunctionMatcher.Match local)
    {
        (int count, string signature) = ParameterParser.Parse(_tokens, local.ParameterOpen);
        var member = new MemberInfo(owner.TypePath, _tokens[local.NameIndex].Text, count, signature, _tokens[local.NameIndex].Line)
        {
            Parent = owner,
            ParentSuffix = suffix,
        };
        _file.Members.Add(member);
        _file.ParameterLists.Add(new ParameterList(member, count));
        if (local.IsBlock)
        {
            AnalyzeBlock(member, string.Empty, local.BodyStart);
        }
        else
        {
            AnalyzeExpression(member, string.Empty, local.BodyStart, local.End + 1);
        }
    }

    private int BlockLineCount(int open, int close)
    {
        if (close == open + 1)
        {
            return 0;
        }

        int openLine = _tokens[open].Line;
        int closeLine = _tokens[close].Line;
        if (openLine == closeLine)
        {
            return 1;
        }

        int inner = closeLine - openLine - 1;
        int openShared = _tokens[open + 1].Line == openLine ? 1 : 0;
        int closeShared = _tokens[close - 1].Line == closeLine ? 1 : 0;
        return inner + openShared + closeShared;
    }
}
