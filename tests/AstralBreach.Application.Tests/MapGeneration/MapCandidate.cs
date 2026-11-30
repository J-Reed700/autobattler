using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>A map the generator built and the violations the game's rules found in it; none means it was returned.</summary>
internal sealed record MapCandidate(ActMap Map, IReadOnlyList<ActMapRuleViolation> Violations);
