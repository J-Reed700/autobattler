namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>
/// A dotted identifier chain in code (outside directives), e.g. <c>AstralBreach.Domain.Run.RunAggregate</c>
/// or <c>unit.Stats.Hp</c>. The chain may run past a namespace into type and member names; rules resolve
/// it against the declared namespaces (see <c>NamespaceIndex</c>).
/// </summary>
internal sealed record QualifiedReference(string Name, int Line);
