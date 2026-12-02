namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>The type whose body is being parsed: its dotted path (for keys) and simple name (to spot constructors).</summary>
internal sealed record TypeScope(string Path, string Name);
