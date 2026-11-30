namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>A token of sanitized source. <see cref="Line"/> is 1-based.</summary>
internal sealed record Token(TokenKind Kind, string Text, int Start, int Line, bool IsVerbatimIdentifier)
{
    public bool Is(string text) => string.Equals(Text, text, StringComparison.Ordinal);

    /// <summary>An identifier or keyword spelled exactly <paramref name="keyword"/> and not escaped with <c>@</c>.</summary>
    public bool IsKeyword(string keyword) => Kind == TokenKind.Identifier && !IsVerbatimIdentifier && Is(keyword);

    public bool IsIdentifier => Kind == TokenKind.Identifier;

    public override string ToString() => $"{Text}@{Line}";
}
