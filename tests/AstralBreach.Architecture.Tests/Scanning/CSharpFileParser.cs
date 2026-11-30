using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// Entry point of the lightweight scanner (Roslyn is not available offline here): sanitize, tokenize,
/// parse declarations (<see cref="DeclarationParser"/>), collect dotted names
/// (<see cref="QualifiedReferenceCollector"/>) and assign stable member keys (<see cref="MemberKeyAssigner"/>).
/// </summary>
internal static class CSharpFileParser
{
    public static ParsedSourceFile Parse(string relativePath, string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        string sanitized = SourceSanitizer.Sanitize(text);
        var tokens = new TokenStream(Tokenizer.Tokenize(sanitized), relativePath);
        var file = new ParsedSourceFile(relativePath, text, sanitized, tokens);
        var context = new ParseContext(file);
        try
        {
            new DeclarationParser(context).ParseFile();
        }
        catch (ScanException ex)
        {
            throw new ScanException($"{relativePath}: {ex.Message}", ex);
        }

        QualifiedReferenceCollector.Collect(context);
        MemberKeyAssigner.Assign(file.Members);
        return file;
    }
}
