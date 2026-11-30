namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>
/// A member declaration's header: tokens [<see cref="Start"/>, <see cref="Terminator"/>), where the
/// terminator is the first <c>{</c>, <c>;</c>, <c>=&gt;</c> or <c>=</c> outside brackets.
/// <see cref="End"/> bounds the enclosing type body.
/// </summary>
internal sealed record MemberHeader(int Start, int Terminator, int End, TypeScope Container);
