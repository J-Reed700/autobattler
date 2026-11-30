namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>
/// A measured executable body: block or expression body of a method, constructor, operator, finalizer,
/// accessor or local function.
/// </summary>
/// <param name="Owner">The member whose body this is.</param>
/// <param name="Suffix">Accessor suffix (<c>.get</c>, <c>.set</c>, ...) or empty.</param>
/// <param name="StartLine">Line of the token that opens the body (<c>{</c> or <c>=&gt;</c>).</param>
/// <param name="LineCount">
/// Physical lines of the body: lines strictly between the braces, plus a brace line when body code
/// shares it; for expression bodies, the lines from the first expression token to the <c>;</c>.
/// Blank and comment lines inside the body count — the limit is about what a reader has to scroll.
/// </param>
/// <param name="Complexity">See <see cref="ComplexityCounter"/>.</param>
internal sealed record CodeBody(MemberInfo Owner, string Suffix, int StartLine, int LineCount, int Complexity)
{
    public string Key => Owner.FullKey + Suffix;
}
