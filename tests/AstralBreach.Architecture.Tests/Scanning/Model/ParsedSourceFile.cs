namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>Everything the source rules need to know about one file. Built by <see cref="CSharpFileParser"/>.</summary>
internal sealed class ParsedSourceFile
{
    public ParsedSourceFile(string relativePath, string text, string sanitized, TokenStream tokens)
    {
        RelativePath = relativePath;
        Text = text;
        Sanitized = sanitized;
        Tokens = tokens;
        LineCount = CountLines(text);
    }

    /// <summary>Repository-relative path with forward slashes.</summary>
    public string RelativePath { get; }

    public string Text { get; }

    public string Sanitized { get; }

    public TokenStream Tokens { get; }

    /// <summary>Physical lines, as an editor shows them (a trailing newline does not start a new line).</summary>
    public int LineCount { get; }

    public List<UsingDirective> Usings { get; } = [];

    /// <summary>Declared namespaces (file-scoped or block), fully qualified, in order of appearance.</summary>
    public List<string> Namespaces { get; } = [];

    public List<TypeDeclaration> Types { get; } = [];

    public List<MemberInfo> Members { get; } = [];

    public List<CodeBody> Bodies { get; } = [];

    public List<ParameterList> ParameterLists { get; } = [];

    public List<StaticStateDeclaration> StaticState { get; } = [];

    public List<QualifiedReference> QualifiedReferences { get; } = [];

    public bool HasTopLevelStatements { get; set; }

    public IEnumerable<TypeDeclaration> TopLevelTypes => Types.Where(t => t.IsTopLevel);

    public string FileStem => Path.GetFileNameWithoutExtension(RelativePath);

    private static int CountLines(string text)
    {
        if (text.Length == 0)
        {
            return 0;
        }

        int newlines = text.Count(c => c == '\n');
        return text[^1] == '\n' ? newlines : newlines + 1;
    }
}
