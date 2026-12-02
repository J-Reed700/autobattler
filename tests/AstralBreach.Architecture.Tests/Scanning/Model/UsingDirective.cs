namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>A <c>using</c> directive. <see cref="Target"/> is the dotted name without <c>global::</c>.</summary>
internal sealed record UsingDirective(string Target, string? Alias, bool IsGlobal, bool IsStatic, int Line);
